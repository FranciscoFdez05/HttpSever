using System.Net;
using System.Net.Sockets;
using System.Text;
using HttpServer.Core;

namespace HttpServer.Tests;

/// <summary>Carpeta temporal y servidor en un puerto libre, que se limpian al terminar cada prueba.</summary>
public sealed class Entorno : IAsyncDisposable
{
    private static int siguientePuerto = 21000;

    private readonly List<ServidorArchivos> servidores = [];

    public Entorno() => Directory.CreateDirectory(Carpeta);

    public string Carpeta { get; } = Path.Combine(Path.GetTempPath(), "HttpServer.Tests-" + Guid.NewGuid().ToString("N"));

    public HttpClient Cliente { get; } = new(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(20) };

    public string Crear(string nombre, string contenido = "contenido") => Crear(nombre, Encoding.UTF8.GetBytes(contenido));

    public string Crear(string nombre, byte[] contenido)
    {
        string ruta = Path.Combine(Carpeta, nombre);
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
        File.WriteAllBytes(ruta, contenido);
        return ruta;
    }

    public ServidorArchivos Iniciar(Func<OpcionesServidor, OpcionesServidor> configurar, Action<ServidorArchivos>? antes = null)
    {
        int puerto;
        do
        {
            puerto = Interlocked.Increment(ref siguientePuerto);
        }
        while (!UtilidadesRed.PuertoDisponible(puerto));

        ServidorArchivos servidor = new(configurar(new OpcionesServidor { Puerto = puerto }));
        antes?.Invoke(servidor);
        servidor.Iniciar();
        servidores.Add(servidor);
        return servidor;
    }

    public static string Url(ServidorArchivos servidor, string ruta = "") =>
        GeneradorComandos.UrlPagina("127.0.0.1", servidor.Puerto, servidor.Clave) + ruta;

    /// <summary>Envía bytes tal cual y devuelve toda la respuesta, para probar lo que HttpClient no permite.</summary>
    public static async Task<string> EnviarCrudoAsync(ServidorArchivos servidor, string texto)
    {
        using CancellationTokenSource limite = new(TimeSpan.FromSeconds(20));
        using TcpClient cliente = new();
        await cliente.ConnectAsync(IPAddress.Loopback, servidor.Puerto, limite.Token);
        NetworkStream flujo = cliente.GetStream();
        await flujo.WriteAsync(Encoding.Latin1.GetBytes(texto), limite.Token);
        using StreamReader lector = new(flujo, Encoding.UTF8);
        return await lector.ReadToEndAsync(limite.Token);
    }

    public async ValueTask DisposeAsync()
    {
        foreach (ServidorArchivos servidor in servidores)
        {
            await servidor.DisposeAsync();
        }

        Cliente.Dispose();
        Directory.Delete(Carpeta, true);
    }
}
