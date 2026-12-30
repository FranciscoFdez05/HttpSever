using System.Buffers;
using System.Globalization;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace HttpServer.Core;

// Recepción de archivos enviados desde la página web o con «curl -T».
public sealed partial class ServidorArchivos
{
    private const int LongitudMaximaNombre = 200;

    private async Task RecibirArchivoAsync(SolicitudHttp solicitud, TcpClient cliente, NetworkStream flujo, string ruta, string ip, string resumen,
        Func<string, string, string> t, CancellationToken token)
    {
        async Task RechazarAsync(int codigo, string estado, string mensaje)
        {
            Registrar(NivelRegistro.Advertencia, $"{resumen} {codigo}");
            await EnviarTextoAsync(flujo, codigo, estado, mensaje, false, token).ConfigureAwait(false);
            await DescartarCuerpoAsync(cliente, flujo, token).ConfigureAwait(false);
        }

        string? nombre = NombreSeguro(ruta);
        if (nombre == null)
        {
            await RechazarAsync(400, "Bad Request", t("Nombre de archivo no válido.", "Invalid file name.")).ConfigureAwait(false);
            return;
        }

        if (solicitud.Cabecera("Transfer-Encoding") != null ||
            !long.TryParse(solicitud.Cabecera("Content-Length"), NumberStyles.None, CultureInfo.InvariantCulture, out long longitud))
        {
            await RechazarAsync(411, "Length Required", t("Falta el tamaño del archivo.", "The file size is missing.")).ConfigureAwait(false);
            return;
        }

        if (longitud > opciones.TamanoMaximoSubida)
        {
            string maximo = UtilidadesRed.FormatearTamano(opciones.TamanoMaximoSubida);
            await RechazarAsync(413, "Content Too Large", t($"El archivo supera el máximo de {maximo}.", $"The file exceeds the {maximo} limit.")).ConfigureAwait(false);
            return;
        }

        string carpeta = opciones.CarpetaRecepcion!;
        if (EspacioLibre(carpeta) is long libre && longitud > libre)
        {
            await RechazarAsync(507, "Insufficient Storage", t("No hay espacio suficiente en el equipo.", "There is not enough disk space.")).ConfigureAwait(false);
            return;
        }

        if (string.Equals(solicitud.Cabecera("Expect"), "100-continue", StringComparison.OrdinalIgnoreCase))
        {
            await flujo.WriteAsync("HTTP/1.1 100 Continue\r\n\r\n"u8.ToArray(), token).ConfigureAwait(false);
        }

        // Se escribe con un nombre provisional, así nunca queda un archivo a medias con el nombre bueno.
        string temporal = Path.Combine(carpeta, $".httpserver-{Guid.NewGuid():N}.tmp");
        Transferencia transferencia = IniciarTransferencia(ip, nombre, longitud, true, out long id);
        bool completa = false;
        string guardado;
        try
        {
            FileStream escritura = new(temporal, FileMode.CreateNew, FileAccess.Write, FileShare.None, TamanoBuffer, FileOptions.Asynchronous);
            await using (escritura.ConfigureAwait(false))
            {
                await CopiarCuerpoAsync(solicitud.Sobrante, flujo, escritura, longitud, transferencia, token).ConfigureAwait(false);
            }

            guardado = MoverSinSobrescribir(temporal, carpeta, nombre);
            completa = true;
        }
        catch (EndOfStreamException)
        {
            return;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException && ex.InnerException is not SocketException)
        {
            Registrar(NivelRegistro.Error, Textos.T($"No se pudo guardar {nombre}: {ex.Message}", $"Could not save {nombre}: {ex.Message}"));
            await RechazarAsync(500, "Internal Server Error", t("No se pudo guardar el archivo.", "The file could not be saved.")).ConfigureAwait(false);
            return;
        }
        finally
        {
            transferencias.TryRemove(id, out _);
            if (!completa)
            {
                BorrarSinError(temporal);
                Registrar(NivelRegistro.Advertencia, Textos.T($"{ip} no ha completado el envío de {nombre}", $"{ip} did not finish sending {nombre}"));
            }
        }

        MarcarComoDescargado(guardado);
        RegistrarFin(transferencia, Textos.T("ha enviado", "sent"));
        await EnviarTextoAsync(flujo, 201, "Created", Path.GetFileName(guardado) + "\n", false, token).ConfigureAwait(false);
    }

    private static async Task CopiarCuerpoAsync(byte[] sobrante, NetworkStream flujo, FileStream escritura, long longitud, Transferencia transferencia, CancellationToken token)
    {
        int inicial = (int)Math.Min(sobrante.Length, longitud);
        await escritura.WriteAsync(sobrante.AsMemory(0, inicial), token).ConfigureAwait(false);
        transferencia.Sumar(inicial);

        long restante = longitud - inicial;
        byte[] buffer = ArrayPool<byte>.Shared.Rent(TamanoBuffer);
        using CancellationTokenSource limite = CancellationTokenSource.CreateLinkedTokenSource(token);
        try
        {
            while (restante > 0)
            {
                limite.CancelAfter(TiempoMaximoInactividad);
                int leidos = await flujo.ReadAsync(buffer.AsMemory(0, (int)Math.Min(buffer.Length, restante)), limite.Token).ConfigureAwait(false);
                if (leidos == 0)
                {
                    throw new EndOfStreamException();
                }

                await escritura.WriteAsync(buffer.AsMemory(0, leidos), limite.Token).ConfigureAwait(false);
                restante -= leidos;
                transferencia.Sumar(leidos);
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    /// <summary>
    /// Lee un poco de lo que el cliente siga enviando: si se cerrara de golpe, no llegaría a ver la respuesta.
    /// </summary>
    private static async Task DescartarCuerpoAsync(TcpClient cliente, NetworkStream flujo, CancellationToken token)
    {
        using CancellationTokenSource limite = CancellationTokenSource.CreateLinkedTokenSource(token);
        limite.CancelAfter(TimeSpan.FromSeconds(2));
        byte[] buffer = new byte[16 * 1024];
        try
        {
            cliente.Client.Shutdown(SocketShutdown.Send);
            while (await flujo.ReadAsync(buffer, limite.Token).ConfigureAwait(false) > 0)
            {
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or OperationCanceledException)
        {
            // Ya se ha esperado bastante.
        }
    }

    /// <summary>
    /// Convierte el nombre recibido en uno válido dentro de la carpeta, o devuelve null si no es posible.
    /// </summary>
    internal static string? NombreSeguro(string ruta)
    {
        string nombre = ruta[(ruta.LastIndexOfAny(['/', '\\']) + 1)..];

        // Algunos curl de Windows envían los acentos en ANSI (%F1) en lugar de UTF-8, y quedan sin decodificar.
        nombre = ByteAnsi().Replace(nombre, m => ((char)Convert.ToByte(m.Value[1..], 16)).ToString());
        char[] prohibidos = Path.GetInvalidFileNameChars();
        nombre = string.Concat(nombre.Select(c => prohibidos.Contains(c) ? '_' : c)).Trim().TrimEnd('.', ' ');
        if (nombre.Length == 0)
        {
            return null;
        }

        if (nombre.Length > LongitudMaximaNombre)
        {
            string extension = Path.GetExtension(nombre);
            extension = extension.Length > 20 ? string.Empty : extension;
            nombre = nombre[..(LongitudMaximaNombre - extension.Length)] + extension;
        }

        return NombreDispositivo().IsMatch(nombre) ? "_" + nombre : nombre;
    }

    [GeneratedRegex("%[A-F][0-9A-F]", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ByteAnsi();

    [GeneratedRegex(@"^(CON|PRN|AUX|NUL|CONIN\$|CONOUT\$|COM[0-9¹²³]|LPT[0-9¹²³])\s*(\.|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex NombreDispositivo();

    private static string MoverSinSobrescribir(string origen, string carpeta, string nombre)
    {
        for (int i = 1; ; i++)
        {
            string destino = Path.Combine(carpeta, i == 1 ? nombre : $"{Path.GetFileNameWithoutExtension(nombre)} ({i}){Path.GetExtension(nombre)}");
            try
            {
                File.Move(origen, destino, overwrite: false);
                return destino;
            }
            catch (IOException) when (Path.Exists(destino) && i < 10_000)
            {
                // Ya existe: se prueba con el siguiente número.
            }
        }
    }

    /// <summary>Marca el archivo como procedente de otro equipo, para que Windows avise antes de ejecutarlo.</summary>
    private static void MarcarComoDescargado(string ruta)
    {
        try
        {
            File.WriteAllText(ruta + ":Zone.Identifier", "[ZoneTransfer]\r\nZoneId=3\r\n");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            // El disco no lo admite (FAT32, exFAT…).
        }
    }

    private static long? EspacioLibre(string carpeta)
    {
        try
        {
            return new DriveInfo(Path.GetFullPath(carpeta)).AvailableFreeSpace;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Carpeta de red: no se puede saber de antemano.
            return null;
        }
    }

    private static void BorrarSinError(string ruta)
    {
        try
        {
            File.Delete(ruta);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Se quedará el archivo provisional.
        }
    }
}
