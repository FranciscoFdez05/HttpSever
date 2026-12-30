using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using HttpServer.Core;
using static HttpServer.Core.Textos;

namespace HttpServer.Cli;

internal static class Program
{
    private const int CodigoCorrecto = 0;
    private const int CodigoError = 1;
    private const int CodigoUsoIncorrecto = 2;
    private const int MinutosMaximos = 7 * 24 * 60;

    private static readonly Lock Consola = new();

    private static string Ayuda => T("""
        Comparte archivos y carpetas con otros equipos de la red local mediante HTTP.

        Uso:
          httpserver-cli <archivo o carpeta>... [opciones]
          httpserver-cli --recibir <carpeta> [opciones]

        Opciones:
          -p, --puerto <n>        Puerto (1-65535). Si se omite, usa el primero libre desde el 8888.
          -c, --clave             Añade una clave aleatoria al enlace; sin ella no se puede descargar.
          -u, --una-vez           Se detiene cuando se ha descargado todo.
          -t, --tiempo <min>      Se detiene pasados esos minutos.
          -r, --recibir <carpeta> Permite que otros equipos envíen archivos a esa carpeta.
              --max-mb <n>        Tamaño máximo de cada archivo recibido, en MB (4096 por defecto).
              --idioma <es|en>    Idioma de los mensajes. Si se omite, el del sistema.
          -h, --help              Muestra esta ayuda.
          -v, --version           Muestra la versión.
              --licencias         Muestra la licencia y las de los componentes incluidos.

        Pulsa Ctrl+C para detener el servidor.
        """, """
        Share files and folders with other computers on the local network over HTTP.

        Usage:
          httpserver-cli <file or folder>... [options]
          httpserver-cli --receive <folder> [options]

        Options:
          -p, --port <n>          Port (1-65535). By default, the first free one from 8888.
          -c, --key               Add a random key to the link; downloads are refused without it.
          -u, --once              Stop once everything has been downloaded.
          -t, --time <min>        Stop after that many minutes.
          -r, --receive <folder>  Let other computers send files to that folder.
              --max-mb <n>        Maximum size of each received file, in MB (4096 by default).
              --language <es|en>  Language of the messages. By default, the system one.
          -h, --help              Show this help.
          -v, --version           Show the version.
              --licenses          Show the license and those of the bundled components.

        Press Ctrl+C to stop the server.
        """);

    private static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        // El idioma se aplica antes que nada, para que también valga en la ayuda y los errores.
        int idioma = Array.FindIndex(args, a => a is "--idioma" or "--language");
        if (idioma >= 0)
        {
            if (idioma + 1 >= args.Length || args[idioma + 1] is not ("es" or "en"))
            {
                return UsoIncorrecto(T("El idioma debe ser «es» o «en».", "The language must be \"es\" or \"en\"."));
            }
            Elegir(args[idioma + 1]);
        }

        List<string> rutas = [];
        int? puerto = null;
        int? minutos = null;
        long maximoSubida = OpcionesServidor.TamanoMaximoSubidaPredeterminado;
        string? recepcion = null;
        bool clave = false;
        bool unaVez = false;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "-h" or "--help":
                    Console.WriteLine(Ayuda);
                    return CodigoCorrecto;

                case "-v" or "--version":
                    Console.WriteLine(Assembly.GetExecutingAssembly().GetName().Version?.ToString(3));
                    return CodigoCorrecto;

                case "--licencias" or "--licenses":
                    Console.WriteLine(Licencias.Texto);
                    return CodigoCorrecto;

                case "--idioma" or "--language":
                    i++;
                    break;

                case "-p" or "--puerto" or "--port":
                    if (LeerNumero(args, ref i, IPEndPoint.MaxPort) is not int valorPuerto)
                    {
                        return UsoIncorrecto(T("El puerto debe ser un número entre 1 y 65535.", "The port must be a number from 1 to 65535."));
                    }
                    puerto = valorPuerto;
                    break;

                case "-t" or "--tiempo" or "--time":
                    if (LeerNumero(args, ref i, MinutosMaximos) is not int valorMinutos)
                    {
                        return UsoIncorrecto(T($"El tiempo debe ser un número de minutos entre 1 y {MinutosMaximos}.", $"The time must be a number of minutes from 1 to {MinutosMaximos}."));
                    }
                    minutos = valorMinutos;
                    break;

                case "--max-mb":
                    if (LeerNumero(args, ref i, int.MaxValue) is not int megas)
                    {
                        return UsoIncorrecto(T("El tamaño máximo debe ser un número de MB mayor que 0.", "The maximum size must be a number of MB greater than 0."));
                    }
                    maximoSubida = megas * 1024L * 1024;
                    break;

                case "-r" or "--recibir" or "--receive":
                    if (++i >= args.Length || args[i].Length == 0 || args[i][0] == '-')
                    {
                        return UsoIncorrecto(T("Falta la carpeta donde guardar lo recibido.", "The folder for received files is missing."));
                    }
                    recepcion = Path.GetFullPath(args[i]);
                    break;

                case "-c" or "--clave" or "--key":
                    clave = true;
                    break;

                case "-u" or "--una-vez" or "--once":
                    unaVez = true;
                    break;

                case ['-', ..]:
                    return UsoIncorrecto(T($"Opción desconocida: {args[i]}", $"Unknown option: {args[i]}"));

                default:
                    rutas.Add(args[i]);
                    break;
            }
        }

        if (rutas.TrueForAll(string.IsNullOrWhiteSpace) && recepcion == null)
        {
            return UsoIncorrecto(T("Falta el archivo o la carpeta que quieres compartir.", "The file or folder to share is missing."));
        }

        if (unaVez && rutas.Count == 0)
        {
            return UsoIncorrecto(T("«--una-vez» necesita algo que descargar.", "\"--once\" needs something to download."));
        }

        try
        {
            return await CompartirAsync(new OpcionesServidor
            {
                Rutas = rutas,
                Puerto = puerto ?? UtilidadesRed.BuscarPuertoLibre(),
                Clave = clave ? OpcionesServidor.GenerarClave() : null,
                CarpetaRecepcion = recepcion,
                TamanoMaximoSubida = maximoSubida,
                DetenerTrasDescarga = unaVez,
                LimiteTiempo = minutos is int m ? TimeSpan.FromMinutes(m) : null
            });
        }
        catch (SocketException ex)
        {
            return MostrarError(T($"No se pudo abrir el puerto: {ex.Message}", $"Could not open the port: {ex.Message}"));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return MostrarError(ex.Message);
        }
    }

    private static int? LeerNumero(string[] args, ref int i, int maximo) =>
        ++i < args.Length && int.TryParse(args[i], NumberStyles.None, CultureInfo.InvariantCulture, out int valor) && valor >= 1 && valor <= maximo
            ? valor
            : null;

    private static async Task<int> CompartirAsync(OpcionesServidor opciones)
    {
        TaskCompletionSource<int> fin = new(TaskCreationOptions.RunContinuationsAsynchronously);

        await using ServidorArchivos servidor = new(opciones);
        servidor.Registro += (_, e) => Escribir($"[{e.Fecha:HH:mm:ss}] {e.Mensaje}");
        servidor.Fallo += (_, _) => fin.TrySetResult(CodigoError);
        servidor.ParadaAutomatica += (_, _) => fin.TrySetResult(CodigoCorrecto);
        Console.CancelKeyPress += (_, e) =>
        {
            // Se cancela el cierre inmediato para detener el servidor de forma ordenada.
            e.Cancel = true;
            fin.TrySetResult(CodigoCorrecto);
        };

        servidor.Iniciar();
        MostrarComandos(servidor);

        // El progreso se reescribe en la misma línea, así que no tiene sentido en un archivo.
        using Timer? progreso = Console.IsOutputRedirected ? null : new Timer(_ => MostrarProgreso(servidor), null, 500, 500);
        return await fin.Task;
    }

    private static void MostrarProgreso(ServidorArchivos servidor)
    {
        lock (Consola)
        {
            BorrarProgreso();
            string texto = string.Join("  |  ", servidor.Transferencias.Select(t =>
                $"{(t.EsSubida ? "↓" : "↑")} {t.Equipo} {t.Nombre} {t.Progreso} {UtilidadesRed.FormatearTamano(t.Velocidad)}/s"));
            if (texto.Length == 0)
            {
                return;
            }

            int ancho = Math.Max(10, Console.WindowWidth - 1);
            texto = texto.Length > ancho ? texto[..ancho] : texto;
            Console.Write(texto);
            longitudProgreso = texto.Length;
        }
    }

    private static int longitudProgreso;

    private static void BorrarProgreso()
    {
        if (longitudProgreso > 0)
        {
            Console.Write('\r' + new string(' ', longitudProgreso) + '\r');
            longitudProgreso = 0;
        }
    }

    private static void Escribir(string texto)
    {
        lock (Consola)
        {
            BorrarProgreso();
            Console.WriteLine(texto);
        }
    }

    private static void MostrarComandos(ServidorArchivos servidor)
    {
        IReadOnlyList<DireccionLocal> direcciones = UtilidadesRed.ObtenerDireccionesLocales();
        StringBuilder texto = new();

        texto.AppendLine().AppendLine(T("Direcciones (ábrelas en un navegador):", "Addresses (open them in a browser):"));
        foreach (DireccionLocal direccion in direcciones)
        {
            texto.AppendLine($"  {GeneradorComandos.UrlPagina(direccion.Direccion.ToString(), servidor.Puerto, servidor.Clave)}  ({direccion.Interfaz})");
        }

        string host = direcciones[0].Direccion.ToString();
        if (!servidor.Contenido.Vacio)
        {
            string url = GeneradorComandos.UrlDescarga(host, servidor.Puerto, servidor.Clave, servidor.Contenido);
            texto.AppendLine().AppendLine(T("Comandos de descarga:", "Download commands:"));
            foreach (TipoComando tipo in Enum.GetValues<TipoComando>())
            {
                texto.AppendLine($"  {GeneradorComandos.Descripcion(tipo) + ":",-22} {GeneradorComandos.Generar(tipo, url, servidor.Contenido.NombreDescarga)}");
            }
        }
        else
        {
            texto.AppendLine().AppendLine(T("Para enviar un archivo desde otra terminal:", "To send a file from another terminal:"));
            texto.AppendLine($"  curl -T {T("archivo", "file")} {GeneradorComandos.UrlPagina(host, servidor.Puerto, servidor.Clave)}");
        }

        texto.AppendLine().AppendLine(T("Pulsa Ctrl+C para detener el servidor.", "Press Ctrl+C to stop the server."));
        Escribir(texto.ToString());
    }

    private static int UsoIncorrecto(string mensaje)
    {
        MostrarError(mensaje);
        Console.Error.WriteLine(T("Usa --help para ver la ayuda.", "Use --help to see the help."));
        return CodigoUsoIncorrecto;
    }

    private static int MostrarError(string mensaje)
    {
        Console.Error.WriteLine($"Error: {mensaje}");
        return CodigoError;
    }
}
