using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using HttpServer.Core;

namespace HttpServer.Cli;

internal static class Program
{
    private const int CodigoCorrecto = 0;
    private const int CodigoError = 1;
    private const int CodigoUsoIncorrecto = 2;

    private const string Ayuda = """
        Comparte un archivo con otros equipos de la red local mediante HTTP.

        Uso:
          httpserver-cli <archivo> [opciones]

        Opciones:
          -p, --puerto <n>   Puerto (1-65535). Si se omite, usa el primero libre desde el 8888.
          -h, --help         Muestra esta ayuda.
          -v, --version      Muestra la versión.
          --licencias        Muestra la licencia y las de los componentes incluidos.

        Pulsa Ctrl+C para detener el servidor.
        """;

    private static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        string? archivo = null;
        int? puerto = null;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "-h" or "--help":
                    Console.WriteLine(Ayuda);
                    return CodigoCorrecto;

                case "-v" or "--version":
                    Console.WriteLine($"v{Assembly.GetExecutingAssembly().GetName().Version?.ToString(3)}");
                    return CodigoCorrecto;

                case "--licencias":
                    Console.WriteLine(Licencias.Texto);
                    return CodigoCorrecto;

                case "-p" or "--puerto":
                    if (++i >= args.Length ||
                        !int.TryParse(args[i], NumberStyles.None, CultureInfo.InvariantCulture, out int valor) ||
                        valor is < 1 or > IPEndPoint.MaxPort)
                    {
                        return UsoIncorrecto("El puerto debe ser un número entre 1 y 65535.");
                    }
                    puerto = valor;
                    break;

                case ['-', ..]:
                    return UsoIncorrecto($"Opción desconocida: {args[i]}");

                default:
                    if (archivo != null)
                    {
                        return UsoIncorrecto("Solo se puede compartir un archivo a la vez.");
                    }
                    archivo = args[i];
                    break;
            }
        }

        if (string.IsNullOrWhiteSpace(archivo))
        {
            return UsoIncorrecto("Falta el archivo que quieres compartir.");
        }

        try
        {
            return await CompartirAsync(archivo, puerto);
        }
        catch (SocketException ex)
        {
            return MostrarError($"No se pudo abrir el puerto: {ex.Message}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return MostrarError(ex.Message);
        }
    }

    private static async Task<int> CompartirAsync(string archivo, int? puerto)
    {
        TaskCompletionSource<int> fin = new(TaskCreationOptions.RunContinuationsAsynchronously);

        await using ServidorArchivos servidor = new(archivo, puerto ?? UtilidadesRed.BuscarPuertoLibre());
        servidor.Registro += (_, e) => Console.WriteLine($"[{e.Fecha:HH:mm:ss}] {e.Mensaje}");
        servidor.Fallo += (_, _) => fin.TrySetResult(CodigoError);
        Console.CancelKeyPress += (_, e) =>
        {
            // Se cancela el cierre inmediato para detener el servidor de forma ordenada.
            e.Cancel = true;
            fin.TrySetResult(CodigoCorrecto);
        };

        servidor.Iniciar();
        MostrarComandos(servidor);
        return await fin.Task;
    }

    private static void MostrarComandos(ServidorArchivos servidor)
    {
        IReadOnlyList<DireccionLocal> direcciones = UtilidadesRed.ObtenerDireccionesLocales();
        StringBuilder texto = new();

        texto.AppendLine().AppendLine("Direcciones (ábrelas en un navegador):");
        foreach (DireccionLocal direccion in direcciones)
        {
            texto.AppendLine($"  http://{direccion.Direccion}:{servidor.Puerto}/  ({direccion.Interfaz})");
        }

        string url = GeneradorComandos.ConstruirUrl(direcciones[0].Direccion.ToString(), servidor.Puerto, servidor.NombreArchivo);
        texto.AppendLine().AppendLine("Comandos de descarga:");
        foreach (TipoComando tipo in Enum.GetValues<TipoComando>())
        {
            texto.AppendLine($"  {GeneradorComandos.Descripcion(tipo) + ":",-22} {GeneradorComandos.Generar(tipo, url, servidor.NombreArchivo)}");
        }

        texto.AppendLine().AppendLine("Pulsa Ctrl+C para detener el servidor.");
        Console.WriteLine(texto);
    }

    private static int UsoIncorrecto(string mensaje)
    {
        MostrarError(mensaje);
        Console.Error.WriteLine("Usa --help para ver la ayuda.");
        return CodigoUsoIncorrecto;
    }

    private static int MostrarError(string mensaje)
    {
        Console.Error.WriteLine($"Error: {mensaje}");
        return CodigoError;
    }
}
