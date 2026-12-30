using System.Buffers;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace HttpServer.Core;

/// <summary>
/// Servidor HTTP/1.1 mínimo que publica archivos en la red local y, si se activa, también los recibe.
/// </summary>
/// <remarks>
/// Rutas disponibles, todas precedidas de <c>/{clave}</c> si se ha elegido una:
/// <list type="bullet">
///   <item><c>/</c>: página HTML con los archivos.</item>
///   <item><c>/?zip</c>: todo en un ZIP generado al vuelo.</item>
///   <item><c>/?sha256</c>: hashes SHA-256 de los archivos.</item>
///   <item><c>/{ruta}</c>: un archivo, con soporte de descargas parciales (Range) para reanudar.</item>
///   <item><c>PUT /{nombre}</c>: recibe un archivo, si hay carpeta de recepción.</item>
/// </list>
/// Cada conexión atiende una única petición (<c>Connection: close</c>).
/// </remarks>
public sealed partial class ServidorArchivos : IAsyncDisposable
{
    private const int LongitudMaximaCabeceras = 16 * 1024;
    private const int TamanoBuffer = 128 * 1024;
    private static readonly TimeSpan TiempoMaximoCabeceras = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan TiempoMaximoParada = TimeSpan.FromSeconds(3);
    private const int MaximoConexiones = 128;
    private const int MaximoErroresAceptacion = 10;
    private const int LongitudMaximaResumen = 200;

    // Por encima de estos límites, los hashes solo se calculan cuando alguien los pide.
    private const long TamanoMaximoHashInicial = 2L * 1024 * 1024 * 1024;
    private const int ArchivosMaximosHashInicial = 20;

    /// <summary>Tiempo sin avanzar tras el que se corta una descarga (cliente colgado o sin red).</summary>
    private static readonly TimeSpan TiempoMaximoInactividad = TimeSpan.FromMinutes(2);
    private static readonly string NombreServidor =
        $"HttpServer/{Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0"}";

    private readonly ConcurrentDictionary<long, (TcpClient Cliente, Task Tarea)> conexiones = new();
    private readonly Lock candado = new();
    private TcpListener? listener;
    private CancellationTokenSource? cancelacion;
    private Task? tareaAceptacion;
    private Task? tareaParada;
    private long siguienteIdConexion;
    private int descargasCompletadas;
    private long bytesEnviados;
    private int finalizando;

    private readonly OpcionesServidor opciones;
    private readonly ConcurrentDictionary<long, Transferencia> transferencias = new();
    private long siguienteIdTransferencia;
    private readonly CalculadoraHash hashes = new();
    private readonly RegistroDescargas registroDescargas = new();
    private readonly ConcurrentDictionary<string, bool> archivosDescargados = new(StringComparer.Ordinal);

    /// <exception cref="FileNotFoundException">Alguno de los archivos o carpetas no existe.</exception>
    public ServidorArchivos(OpcionesServidor opciones)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(opciones.Puerto, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(opciones.Puerto, IPEndPoint.MaxPort);

        this.opciones = opciones;
        Contenido = new ContenidoCompartido(opciones.Rutas);
        if (Contenido.Vacio && opciones.CarpetaRecepcion == null)
        {
            throw new ArgumentException(Textos.T("No hay nada que compartir.", "There is nothing to share."));
        }
    }

    /// <summary>
    /// Se produce cada vez que el servidor genera una entrada de registro.
    /// Se invoca desde hilos del pool, no desde el hilo de la interfaz.
    /// </summary>
    public event EventHandler<RegistroEventArgs>? Registro;

    /// <summary>
    /// Se produce si el servidor deja de escuchar por un error irrecuperable; el puerto ya está cerrado.
    /// Se invoca desde un hilo del pool.
    /// </summary>
    public event EventHandler? Fallo;

    /// <summary>
    /// Se produce cuando el servidor ha terminado por sí mismo (descarga completada o tiempo agotado)
    /// y ya no quedan conexiones. Se invoca desde un hilo del pool.
    /// </summary>
    public event EventHandler? ParadaAutomatica;

    public ContenidoCompartido Contenido { get; }

    public int Puerto => opciones.Puerto;

    public string? Clave => opciones.Clave;

    /// <summary>Descargas y subidas en curso, por orden de llegada.</summary>
    public IReadOnlyList<Transferencia> Transferencias => [.. transferencias.OrderBy(t => t.Key).Select(t => t.Value)];

    public bool Activo => Volatile.Read(ref listener) != null;

    public int ConexionesActivas => conexiones.Count;

    public int DescargasCompletadas => Volatile.Read(ref descargasCompletadas);

    public long BytesEnviados => Interlocked.Read(ref bytesEnviados);

    /// <summary>
    /// Empieza a escuchar en todas las interfaces IPv4.
    /// </summary>
    /// <exception cref="SocketException">El puerto está ocupado o no se tiene permiso para usarlo.</exception>
    public void Iniciar()
    {
        if (listener != null)
        {
            throw new InvalidOperationException(Textos.T("El servidor ya está iniciado.", "The server is already running."));
        }

        if (opciones.CarpetaRecepcion != null)
        {
            // Antes de abrir el puerto: si no se puede crear, no queda nada que cerrar.
            Directory.CreateDirectory(opciones.CarpetaRecepcion);
        }

        TcpListener nuevo = new(IPAddress.Any, Puerto) { ExclusiveAddressUse = true };
        try
        {
            nuevo.Start();
        }
        catch
        {
            nuevo.Dispose();
            throw;
        }

        CancellationTokenSource cts = new();
        tareaParada = null;
        finalizando = 0;
        cancelacion = cts;
        listener = nuevo;
        tareaAceptacion = Task.Run(() => BucleAceptacionAsync(nuevo, cts.Token));

        Registrar(NivelRegistro.Exito, Textos.T($"Servidor escuchando en 0.0.0.0:{Puerto}", $"Server listening on 0.0.0.0:{Puerto}"));
        if (opciones.CarpetaRecepcion != null)
        {
            Registrar(NivelRegistro.Info, Textos.T($"Los archivos recibidos se guardan en {opciones.CarpetaRecepcion}", $"Received files are saved to {opciones.CarpetaRecepcion}"));
            if (Clave == null)
            {
                Registrar(NivelRegistro.Advertencia, Textos.T(
                    "Sin clave en el enlace, cualquiera de la red puede enviarte archivos.",
                    "Without a key in the link, anyone on the network can send you files."));
            }
        }

        if (!Contenido.Vacio)
        {
            _ = Task.Run(() => DescribirContenidoAsync(cts.Token));
        }

        if (opciones.LimiteTiempo is TimeSpan limite)
        {
            _ = Task.Run(async () =>
            {
                await Task.Delay(limite, cts.Token).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
                if (!cts.IsCancellationRequested)
                {
                    PararAutomaticamente(Textos.T("Se ha cumplido el tiempo límite.", "The time limit has been reached."));
                }
            });
        }
    }

    /// <summary>
    /// Cierra el puerto y cancela las descargas sin esperar a que terminen. No lanza excepciones y
    /// puede llamarse desde cualquier hilo, también al terminar el proceso por un error.
    /// </summary>
    public void CerrarPuerto()
    {
        try
        {
            cancelacion?.Cancel();
        }
        catch (Exception ex) when (ex is AggregateException or ObjectDisposedException)
        {
            // Un fallo al cancelar una descarga no debe impedir cerrar el puerto.
        }

        CerrarEscucha();
    }

    private void CerrarEscucha()
    {
        try
        {
            Interlocked.Exchange(ref listener, null)?.Stop();
        }
        catch (SocketException)
        {
            // El socket ya no era válido.
        }
    }

    /// <summary>
    /// Deja de aceptar conexiones y, cuando acaban las que hay en curso, avisa con <see cref="ParadaAutomatica"/>.
    /// </summary>
    private void PararAutomaticamente(string motivo)
    {
        if (Interlocked.Exchange(ref finalizando, 1) != 0 || cancelacion is not { IsCancellationRequested: false } cts)
        {
            return;
        }

        CerrarEscucha();
        Registrar(NivelRegistro.Info, motivo);
        _ = Task.Run(async () =>
        {
            if (tareaAceptacion != null)
            {
                await tareaAceptacion.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            }
            await Task.WhenAll(conexiones.Values.Select(c => c.Tarea)).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            if (!cts.IsCancellationRequested)
            {
                ParadaAutomatica?.Invoke(this, EventArgs.Empty);
            }
        });
    }

    /// <summary>Muestra en el registro lo que se comparte y, si no es demasiado, sus hashes.</summary>
    private async Task DescribirContenidoAsync(CancellationToken token)
    {
        try
        {
            List<ArchivoCompartido> archivos = [.. Contenido.Listar()];
            long total = archivos.Sum(a => a.Archivo.Length);
            Registrar(NivelRegistro.Info, Contenido.EsArchivoUnico
                ? Textos.T($"Archivo publicado: {Contenido.Nombre} ({UtilidadesRed.FormatearTamano(total)})", $"Sharing file: {Contenido.Nombre} ({UtilidadesRed.FormatearTamano(total)})")
                : Textos.T($"Archivos publicados: {archivos.Count} ({UtilidadesRed.FormatearTamano(total)})", $"Sharing files: {archivos.Count} ({UtilidadesRed.FormatearTamano(total)})"));

            if (archivos.Count <= ArchivosMaximosHashInicial && total <= TamanoMaximoHashInicial)
            {
                foreach (ArchivoCompartido archivo in archivos)
                {
                    string hash = await hashes.ObtenerAsync(archivo.Archivo, token).ConfigureAwait(false);
                    Registrar(NivelRegistro.Info, $"SHA-256 {archivo.RutaPublica}: {hash}");
                }
            }
        }
        catch (OperationCanceledException)
        {
            // El servidor se ha detenido.
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Registrar(NivelRegistro.Advertencia, Textos.T($"No se pudo leer un archivo compartido: {ex.Message}", $"Could not read a shared file: {ex.Message}"));
        }
    }

    /// <summary>
    /// Cierra el puerto, cancela las descargas en curso y espera (con límite) a que terminen.
    /// Es seguro llamarlo varias veces: todas las llamadas esperan a la misma parada.
    /// </summary>
    public Task DetenerAsync()
    {
        CerrarPuerto();
        lock (candado)
        {
            if (tareaAceptacion == null)
            {
                return Task.CompletedTask;
            }

            return tareaParada ??= EsperarCierreAsync(tareaAceptacion);
        }
    }

    private async Task EsperarCierreAsync(Task aceptacion)
    {
        try
        {
            // Primero el bucle de aceptación, para que no aparezcan conexiones nuevas después.
            await aceptacion.WaitAsync(TiempoMaximoParada).ConfigureAwait(false);
            await Task.WhenAll(conexiones.Values.Select(c => c.Tarea)).WaitAsync(TiempoMaximoParada).ConfigureAwait(false);
        }
        catch (TimeoutException)
        {
            foreach ((TcpClient cliente, _) in conexiones.Values)
            {
                CerrarBruscamente(cliente);
            }

            Registrar(NivelRegistro.Advertencia, Textos.T("Algunas conexiones no respondían y se han cerrado a la fuerza.", "Some connections were not responding and were forced to close."));
        }
        catch (Exception ex)
        {
            Registrar(NivelRegistro.Advertencia, Textos.T($"Error al cerrar las conexiones: {ex.Message}", $"Error closing connections: {ex.Message}"));
        }

        Registrar(NivelRegistro.Info, Textos.T($"Servidor detenido. Puerto {Puerto} cerrado.", $"Server stopped. Port {Puerto} closed."));
    }

    /// <summary>
    /// Cierra la conexión con RST, sin dejarla a medio cerrar ocupando el puerto.
    /// </summary>
    private static void CerrarBruscamente(TcpClient cliente)
    {
        try
        {
            cliente.LingerState = new LingerOption(true, 0);
        }
        catch (Exception ex) when (ex is SocketException or ObjectDisposedException or NullReferenceException)
        {
            // La conexión ya estaba cerrada.
        }

        cliente.Dispose();
    }

    public async ValueTask DisposeAsync() => await DetenerAsync().ConfigureAwait(false);

    private async Task BucleAceptacionAsync(TcpListener escucha, CancellationToken token)
    {
        int erroresSeguidos = 0;
        long ultimoAvisoSaturacion = long.MinValue;

        while (!token.IsCancellationRequested)
        {
            TcpClient cliente;
            try
            {
                cliente = await escucha.AcceptTcpClientAsync(token).ConfigureAwait(false);
            }
            catch (Exception) when (token.IsCancellationRequested || Volatile.Read(ref finalizando) != 0)
            {
                break;
            }
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionReset)
            {
                // El cliente se fue antes de ser aceptado: no es un problema del servidor.
                continue;
            }
            catch (Exception ex)
            {
                erroresSeguidos++;
                if (erroresSeguidos >= MaximoErroresAceptacion || ex is ObjectDisposedException)
                {
                    CerrarPuerto();
                    Registrar(NivelRegistro.Error, Textos.T($"El servidor ya no puede aceptar conexiones y se ha detenido: {ex.Message}", $"The server can no longer accept connections and has stopped: {ex.Message}"));
                    Fallo?.Invoke(this, EventArgs.Empty);
                    break;
                }

                // Espera creciente para no saturar la CPU ni el registro si el error persiste.
                Registrar(NivelRegistro.Error, Textos.T($"Error aceptando conexión: {ex.Message}", $"Error accepting a connection: {ex.Message}"));
                await Task.Delay(100 * erroresSeguidos, token).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
                continue;
            }

            erroresSeguidos = 0;

            if (conexiones.Count >= MaximoConexiones)
            {
                CerrarBruscamente(cliente);
                long ahora = Environment.TickCount64;
                if (ultimoAvisoSaturacion == long.MinValue || ahora - ultimoAvisoSaturacion > 5000)
                {
                    ultimoAvisoSaturacion = ahora;
                    Registrar(NivelRegistro.Advertencia, Textos.T($"Límite de {MaximoConexiones} conexiones simultáneas alcanzado; se rechazan las nuevas.", $"Limit of {MaximoConexiones} simultaneous connections reached; new ones are rejected."));
                }
                continue;
            }

            long id = Interlocked.Increment(ref siguienteIdConexion);
            Task tarea = Task.Run(() => AtenderClienteAsync(cliente, token), CancellationToken.None);
            conexiones[id] = (cliente, tarea);
            _ = tarea.ContinueWith(_ => conexiones.TryRemove(id, out var _), TaskScheduler.Default);
        }
    }

    private async Task AtenderClienteAsync(TcpClient cliente, CancellationToken token)
    {
        using (cliente)
        {
            string ip = "?";

            try
            {
                ip = (cliente.Client.RemoteEndPoint as IPEndPoint)?.Address.ToString() ?? ip;
                cliente.NoDelay = true;
                NetworkStream flujo = cliente.GetStream();

                SolicitudHttp? solicitud;
                using (CancellationTokenSource limite = CancellationTokenSource.CreateLinkedTokenSource(token))
                {
                    limite.CancelAfter(TiempoMaximoCabeceras);
                    try
                    {
                        solicitud = await SolicitudHttp.LeerAsync(flujo, LongitudMaximaCabeceras, limite.Token).ConfigureAwait(false);
                    }
                    catch (FormatException ex)
                    {
                        Registrar(NivelRegistro.Advertencia, Textos.T($"{ip} solicitud no válida: {ex.Message}", $"{ip} invalid request: {ex.Message}"));
                        await EnviarTextoAsync(flujo, 400, "Bad Request", Textos.T("Solicitud no válida.", "Bad request."), false, token).ConfigureAwait(false);
                        return;
                    }
                    catch (OperationCanceledException) when (!token.IsCancellationRequested)
                    {
                        Registrar(NivelRegistro.Advertencia, Textos.T($"{ip} no envió la solicitud a tiempo; conexión cerrada.", $"{ip} did not send its request in time; connection closed."));
                        return;
                    }
                }

                if (solicitud != null)
                {
                    await ProcesarAsync(solicitud, cliente, flujo, ip, token).ConfigureAwait(false);
                }
            }
            catch (Exception ex) when (ex is OperationCanceledException or IOException or SocketException)
            {
                // El cliente cerró la conexión o el servidor se está deteniendo.
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                {
                    Registrar(NivelRegistro.Error, Textos.T($"Error atendiendo a {ip}: {ex.Message}", $"Error serving {ip}: {ex.Message}"));
                }
            }

            if (token.IsCancellationRequested)
            {
                // Al detener, las descargas a medias se abortan para liberar el puerto de inmediato.
                CerrarBruscamente(cliente);
            }
        }
    }

    private async Task ProcesarAsync(SolicitudHttp solicitud, TcpClient cliente, NetworkStream flujo, string ip, CancellationToken token)
    {
        bool soloCabeceras = solicitud.Metodo == "HEAD";
        bool ingles = Textos.PrefiereIngles(solicitud.Cabecera("Accept-Language"));
        string T(string es, string en) => ingles ? en : es;

        if (!QuitarClave(solicitud.Ruta, out string ruta))
        {
            // No se registra la ruta pedida: podría ser la clave con una errata.
            if (solicitud.Ruta != "/favicon.ico")
            {
                Registrar(NivelRegistro.Advertencia, Textos.T($"{ip} 404 — sin la clave del enlace", $"{ip} 404 — missing the key in the link"));
            }
            await EnviarTextoAsync(flujo, 404, "Not Found",
                T("No encontrado. Comprueba que has abierto el enlace completo.", "Not found. Check that you opened the full link."), soloCabeceras, token).ConfigureAwait(false);
            return;
        }

        string resumen = $"{ip} \"{LimpiarParaRegistro($"{solicitud.Metodo} /{ruta}{(solicitud.Consulta.Length > 0 ? "?" + solicitud.Consulta : string.Empty)}")}\"";

        if (solicitud.Metodo == "PUT" && opciones.CarpetaRecepcion != null)
        {
            await RecibirArchivoAsync(solicitud, cliente, flujo, ruta, ip, resumen, T, token).ConfigureAwait(false);
            return;
        }

        if (solicitud.Metodo is not ("GET" or "HEAD"))
        {
            Registrar(NivelRegistro.Advertencia, $"{resumen} 405");
            await EnviarTextoAsync(flujo, 405, "Method Not Allowed", T("Método no permitido.", "Method not allowed."), false, token,
                opciones.CarpetaRecepcion != null ? "Allow: GET, HEAD, PUT" : "Allow: GET, HEAD").ConfigureAwait(false);
            return;
        }

        if (ruta.Length == 0)
        {
            if (Clave != null && !solicitud.Ruta.EndsWith('/'))
            {
                // Sin la barra final, los enlaces relativos de la página no funcionarían.
                await EnviarTextoAsync(flujo, 301, "Moved Permanently", string.Empty, soloCabeceras, token, $"Location: /{Clave}/").ConfigureAwait(false);
                return;
            }

            switch (solicitud.Consulta)
            {
                case "zip" when !Contenido.Vacio:
                    await EnviarZipAsync(solicitud, flujo, ip, resumen, soloCabeceras, token).ConfigureAwait(false);
                    return;

                case "sha256" when !Contenido.Vacio:
                    await EnviarHashesAsync(flujo, resumen, soloCabeceras, token).ConfigureAwait(false);
                    return;
            }

            byte[] html = Encoding.UTF8.GetBytes(PaginaIndice.Generar(Contenido, hashes.Conocido, opciones.CarpetaRecepcion != null ? opciones.TamanoMaximoSubida : null, ingles));
            await EnviarRespuestaAsync(flujo, 200, "OK", "text/html; charset=utf-8", html, soloCabeceras, token, PaginaIndice.Cabeceras).ConfigureAwait(false);
            Registrar(NivelRegistro.Peticion, $"{resumen} 200");
            return;
        }

        FileInfo? archivo = Contenido.Resolver(ruta);
        if (archivo == null)
        {
            if (ruta != "favicon.ico")
            {
                Registrar(NivelRegistro.Advertencia, $"{resumen} 404");
            }
            await EnviarTextoAsync(flujo, 404, "Not Found", T("Archivo no encontrado.", "File not found."), soloCabeceras, token).ConfigureAwait(false);
            return;
        }

        await EnviarArchivoAsync(solicitud, flujo, archivo, ruta, ip, resumen, soloCabeceras, token).ConfigureAwait(false);
    }

    /// <summary>
    /// Separa la clave de la ruta. Devuelve false si se exige una clave y no es la correcta.
    /// </summary>
    private bool QuitarClave(string rutaCompleta, out string ruta)
    {
        ruta = rutaCompleta[1..];
        if (Clave == null)
        {
            return true;
        }

        string[] partes = ruta.Split('/', 2);
        ruta = partes.Length == 2 ? partes[1] : string.Empty;
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(partes[0]), Encoding.UTF8.GetBytes(Clave));
    }

    private Transferencia IniciarTransferencia(string ip, string nombre, long? total, bool esSubida, out long id)
    {
        Transferencia transferencia = new(ip, nombre, total, esSubida);
        id = Interlocked.Increment(ref siguienteIdTransferencia);
        transferencias[id] = transferencia;
        return transferencia;
    }

    private void ComprobarTodoDescargado(string rutaPublica)
    {
        archivosDescargados[rutaPublica] = true;
        if (opciones.DetenerTrasDescarga && Contenido.Listar().All(a => archivosDescargados.ContainsKey(a.RutaPublica)))
        {
            PararAutomaticamente(Textos.T("Descarga completada: el servidor se detiene.", "Download completed: the server is stopping."));
        }
    }

    private async Task EnviarArchivoAsync(SolicitudHttp solicitud, NetworkStream flujo, FileInfo archivo, string rutaPublica, string ip, string resumen, bool soloCabeceras, CancellationToken token)
    {
        FileStream lectura;
        try
        {
            lectura = new FileStream(archivo.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete,
                TamanoBuffer, FileOptions.Asynchronous | FileOptions.SequentialScan);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Registrar(NivelRegistro.Error, Textos.T($"{resumen} 500 — no se pudo abrir el archivo: {ex.Message}", $"{resumen} 500 — could not open the file: {ex.Message}"));
            await EnviarTextoAsync(flujo, 500, "Internal Server Error", Textos.T("No se pudo leer el archivo.", "The file could not be read."), soloCabeceras, token).ConfigureAwait(false);
            return;
        }

        await using (lectura.ConfigureAwait(false))
        {
            long longitud = lectura.Length;
            DateTime modificado = archivo.LastWriteTimeUtc;
            string ultimaModificacion = modificado.ToString("R", CultureInfo.InvariantCulture);
            string etag = $"\"{modificado.Ticks:x}-{longitud:x}\"";

            long inicio = 0;
            long fin = longitud - 1;
            bool parcial = false;

            string? rango = solicitud.Cabecera("Range");
            string? siRango = solicitud.Cabecera("If-Range");
            if (rango != null && (siRango == null || siRango == etag || siRango == ultimaModificacion))
            {
                switch (InterpretarRango(rango, longitud, out long inicioRango, out long finRango))
                {
                    case ResultadoRango.Valido:
                        (inicio, fin, parcial) = (inicioRango, finRango, true);
                        break;

                    case ResultadoRango.NoSatisfacible:
                        Registrar(NivelRegistro.Advertencia, $"{resumen} 416");
                        await EnviarTextoAsync(flujo, 416, "Range Not Satisfiable", Textos.T("Rango no satisfacible.", "Range not satisfiable."), soloCabeceras, token,
                            $"Content-Range: bytes */{longitud}").ConfigureAwait(false);
                        return;
                }
            }

            long cantidad = Math.Max(0, fin - inicio + 1);

            StringBuilder cabeceras = new();
            cabeceras.Append(parcial ? "HTTP/1.1 206 Partial Content\r\n" : "HTTP/1.1 200 OK\r\n");
            AgregarCabecerasComunes(cabeceras, TiposMime.Obtener(archivo.Extension), cantidad);
            cabeceras.Append("Content-Disposition: ").Append(ContentDisposition(archivo.Name)).Append("\r\n");
            cabeceras.Append("Accept-Ranges: bytes\r\n");
            cabeceras.Append("Last-Modified: ").Append(ultimaModificacion).Append("\r\n");
            cabeceras.Append("ETag: ").Append(etag).Append("\r\n");
            if (parcial)
            {
                cabeceras.Append(CultureInfo.InvariantCulture, $"Content-Range: bytes {inicio}-{fin}/{longitud}\r\n");
            }
            cabeceras.Append("\r\n");

            await flujo.WriteAsync(Encoding.ASCII.GetBytes(cabeceras.ToString()), token).ConfigureAwait(false);

            int codigo = parcial ? 206 : 200;
            if (soloCabeceras)
            {
                Registrar(NivelRegistro.Peticion, $"{resumen} {codigo}");
                return;
            }

            string detalle = parcial ? Textos.T($" desde el byte {inicio:N0}", $" from byte {inicio:N0}") : string.Empty;
            Registrar(NivelRegistro.Peticion, Textos.T($"{resumen} {codigo} — enviando {UtilidadesRed.FormatearTamano(cantidad)}{detalle}", $"{resumen} {codigo} — sending {UtilidadesRed.FormatearTamano(cantidad)}{detalle}"));

            lectura.Seek(inicio, SeekOrigin.Begin);
            byte[] buffer = ArrayPool<byte>.Shared.Rent(TamanoBuffer);
            long restante = cantidad;
            Transferencia transferencia = IniciarTransferencia(ip, archivo.Name, cantidad, false, out long idTransferencia);
            string motivo = string.Empty;
            using CancellationTokenSource limite = CancellationTokenSource.CreateLinkedTokenSource(token);

            try
            {
                while (restante > 0)
                {
                    limite.CancelAfter(TiempoMaximoInactividad);

                    int leidos;
                    try
                    {
                        leidos = await lectura.ReadAsync(buffer.AsMemory(0, (int)Math.Min(buffer.Length, restante)), limite.Token).ConfigureAwait(false);
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        motivo = Textos.T($" — error leyendo el archivo: {ex.Message}", $" — error reading the file: {ex.Message}");
                        break;
                    }

                    if (leidos == 0)
                    {
                        motivo = Textos.T(" — el archivo se ha acortado durante la descarga", " — the file got shorter during the download");
                        break;
                    }

                    await flujo.WriteAsync(buffer.AsMemory(0, leidos), limite.Token).ConfigureAwait(false);
                    restante -= leidos;
                    transferencia.Sumar(leidos);
                    Interlocked.Add(ref bytesEnviados, leidos);
                }
            }
            catch (Exception ex) when (ex is IOException or SocketException or OperationCanceledException)
            {
                // Se informa más abajo como descarga interrumpida.
                if (limite.IsCancellationRequested && !token.IsCancellationRequested)
                {
                    motivo = Textos.T(" — sin actividad durante demasiado tiempo", " — no activity for too long");
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
                transferencias.TryRemove(idTransferencia, out _);
            }

            long enviados = cantidad - restante;
            bool completo = registroDescargas.Anotar(ip, rutaPublica, etag, inicio, inicio + enviados, longitud);

            if (restante > 0)
            {
                Registrar(NivelRegistro.Advertencia,
                    Textos.T($"{ip} descarga interrumpida tras", $"{ip} download interrupted after") +
                    $" {UtilidadesRed.FormatearTamano(enviados)} / {UtilidadesRed.FormatearTamano(cantidad)}{motivo}");
                return;
            }

            Interlocked.Increment(ref descargasCompletadas);
            RegistrarFin(transferencia, Textos.T("descarga completada", "download completed"));
            if (completo)
            {
                ComprobarTodoDescargado(rutaPublica);
            }
        }
    }

    private void RegistrarFin(Transferencia transferencia, string que) => Registrar(NivelRegistro.Exito,
        $"{transferencia.Equipo} {que}: {transferencia.Nombre}, {UtilidadesRed.FormatearTamano(transferencia.Bytes)} " +
        $"{Textos.T("en", "in")} {transferencia.Duracion.TotalSeconds:0.0} s ({UtilidadesRed.FormatearTamano(transferencia.Velocidad)}/s)");

    private enum ResultadoRango
    {
        Ignorar,
        Valido,
        NoSatisfacible
    }

    /// <summary>
    /// Interpreta una cabecera <c>Range</c> de un único rango (RFC 9110 §14.1.2).
    /// Los rangos múltiples o mal formados se ignoran y se sirve el archivo completo.
    /// </summary>
    private static ResultadoRango InterpretarRango(string valor, long longitud, out long inicio, out long fin)
    {
        inicio = 0;
        fin = longitud - 1;

        const string prefijo = "bytes=";
        if (!valor.StartsWith(prefijo, StringComparison.OrdinalIgnoreCase))
        {
            return ResultadoRango.Ignorar;
        }

        string especificacion = valor[prefijo.Length..].Trim();
        int guion = especificacion.IndexOf('-');
        if (guion < 0 || especificacion.Contains(','))
        {
            return ResultadoRango.Ignorar;
        }

        string desde = especificacion[..guion].Trim();
        string hasta = especificacion[(guion + 1)..].Trim();

        if (desde.Length == 0)
        {
            // bytes=-N: los últimos N bytes
            if (!long.TryParse(hasta, NumberStyles.None, CultureInfo.InvariantCulture, out long sufijo))
            {
                return ResultadoRango.Ignorar;
            }

            if (sufijo == 0 || longitud == 0)
            {
                return ResultadoRango.NoSatisfacible;
            }

            inicio = Math.Max(0, longitud - sufijo);
            return ResultadoRango.Valido;
        }

        if (!long.TryParse(desde, NumberStyles.None, CultureInfo.InvariantCulture, out inicio))
        {
            return ResultadoRango.Ignorar;
        }

        if (hasta.Length > 0)
        {
            if (!long.TryParse(hasta, NumberStyles.None, CultureInfo.InvariantCulture, out long finSolicitado) || finSolicitado < inicio)
            {
                return ResultadoRango.Ignorar;
            }

            fin = Math.Min(finSolicitado, longitud - 1);
        }

        return inicio >= longitud ? ResultadoRango.NoSatisfacible : ResultadoRango.Valido;
    }

    /// <summary>
    /// Cabecera Content-Disposition con nombre ASCII de respaldo y nombre UTF-8 (RFC 6266).
    /// </summary>
    private static string ContentDisposition(string nombre)
    {
        StringBuilder ascii = new(nombre.Length);
        foreach (char c in nombre)
        {
            ascii.Append(c is >= ' ' and <= '~' and not '"' and not '\\' ? c : '_');
        }

        return $"attachment; filename=\"{ascii}\"; filename*=UTF-8''{Uri.EscapeDataString(nombre)}";
    }

    private static void AgregarCabecerasComunes(StringBuilder cabeceras, string tipoContenido, long? longitudContenido)
    {
        cabeceras.Append("Server: ").Append(NombreServidor).Append("\r\n");
        cabeceras.Append("Date: ").Append(DateTime.UtcNow.ToString("R", CultureInfo.InvariantCulture)).Append("\r\n");
        cabeceras.Append("Content-Type: ").Append(tipoContenido).Append("\r\n");
        if (longitudContenido != null)
        {
            cabeceras.Append(CultureInfo.InvariantCulture, $"Content-Length: {longitudContenido}\r\n");
        }
        cabeceras.Append("Cache-Control: no-cache\r\n");
        cabeceras.Append("X-Content-Type-Options: nosniff\r\n");
        cabeceras.Append("Connection: close\r\n");
    }

    private static Task EnviarTextoAsync(NetworkStream flujo, int codigo, string estado, string texto, bool soloCabeceras,
        CancellationToken token, params string[] cabecerasExtra) =>
        EnviarRespuestaAsync(flujo, codigo, estado, "text/plain; charset=utf-8", Encoding.UTF8.GetBytes(texto), soloCabeceras, token, cabecerasExtra);

    private static async Task EnviarRespuestaAsync(NetworkStream flujo, int codigo, string estado, string tipoContenido, byte[] cuerpo,
        bool soloCabeceras, CancellationToken token, params string[] cabecerasExtra)
    {
        StringBuilder cabeceras = new();
        cabeceras.Append(CultureInfo.InvariantCulture, $"HTTP/1.1 {codigo} {estado}\r\n");
        AgregarCabecerasComunes(cabeceras, tipoContenido, cuerpo.Length);
        foreach (string extra in cabecerasExtra)
        {
            cabeceras.Append(extra).Append("\r\n");
        }
        cabeceras.Append("\r\n");

        await flujo.WriteAsync(Encoding.ASCII.GetBytes(cabeceras.ToString()), token).ConfigureAwait(false);
        if (!soloCabeceras)
        {
            await flujo.WriteAsync(cuerpo, token).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Evita que una petición inyecte saltos de línea o textos enormes en el registro.
    /// </summary>
    private static string LimpiarParaRegistro(string texto)
    {
        if (texto.Length > LongitudMaximaResumen)
        {
            texto = texto[..LongitudMaximaResumen] + "…";
        }

        return string.Concat(texto.Select(c => char.IsControl(c) ? '?' : c));
    }

    private void Registrar(NivelRegistro nivel, string mensaje)
    {
        try
        {
            Registro?.Invoke(this, new RegistroEventArgs(nivel, mensaje));
        }
        catch (Exception ex)
        {
            // Un fallo al mostrar el registro no debe tumbar el servidor.
            Debug.WriteLine(ex);
        }
    }
}
