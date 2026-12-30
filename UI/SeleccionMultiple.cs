using System.IO.Pipes;
using System.Text;

namespace HttpServer.UI;

/// <summary>
/// Al elegir «Compartir con HttpServer» con varios elementos seleccionados, el Explorador abre un
/// proceso por cada uno. El primero espera unos segundos y reúne en su ventana los del resto.
/// </summary>
internal sealed class SeleccionMultiple : IDisposable
{
    private const string Nombre = "HttpServer.Seleccion";
    private const int EsperaEnvioMs = 5000;
    private const int LongitudMaxima = 1024 * 1024;
    private static readonly TimeSpan EsperaRecepcion = TimeSpan.FromSeconds(3);
    private static readonly string Tuberia = $"{Nombre}.{System.Diagnostics.Process.GetCurrentProcess().SessionId}";

    private readonly Mutex marca;
    private readonly CancellationTokenSource cancelacion = new();

    private SeleccionMultiple(Mutex marca) => this.marca = marca;

    /// <summary>
    /// Entrega las rutas a otra ventana recién abierta, si la hay. En ese caso devuelve true y este
    /// proceso ya no hace falta. Si no, <paramref name="receptor"/> puede recibir las de los siguientes.
    /// </summary>
    public static bool Entregar(string[] rutas, out SeleccionMultiple? receptor)
    {
        receptor = null;
        Mutex marca;
        try
        {
            marca = new Mutex(false, $@"Local\{Nombre}", out bool primero);
            if (primero)
            {
                receptor = new SeleccionMultiple(marca);
                return false;
            }
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or WaitHandleCannotBeOpenedException or IOException)
        {
            return false;
        }

        using (marca)
        {
            try
            {
                using NamedPipeClientStream tuberia = new(".", Tuberia, PipeDirection.Out, PipeOptions.CurrentUserOnly);
                tuberia.Connect(EsperaEnvioMs);
                tuberia.Write(Encoding.UTF8.GetBytes(string.Join('\n', rutas)));
                return true;
            }
            catch (Exception ex) when (ex is IOException or TimeoutException or UnauthorizedAccessException)
            {
                // La otra ventana ya no espera más: se abre una propia.
                return false;
            }
        }
    }

    /// <summary>Recibe rutas hasta que pasan unos segundos sin que llegue ninguna.</summary>
    public async Task RecibirAsync(Action<string[]> alRecibir)
    {
        try
        {
            while (true)
            {
                using CancellationTokenSource limite = CancellationTokenSource.CreateLinkedTokenSource(cancelacion.Token);
                limite.CancelAfter(EsperaRecepcion);
                await using NamedPipeServerStream tuberia = new(Tuberia, PipeDirection.In, 1, PipeTransmissionMode.Byte,
                    PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await tuberia.WaitForConnectionAsync(limite.Token);

                using MemoryStream datos = new();
                byte[] buffer = new byte[4096];
                int leidos;
                while (datos.Length < LongitudMaxima && (leidos = await tuberia.ReadAsync(buffer, limite.Token)) > 0)
                {
                    datos.Write(buffer, 0, leidos);
                }
                alRecibir(Encoding.UTF8.GetString(datos.ToArray()).Split('\n', StringSplitOptions.RemoveEmptyEntries));
            }
        }
        catch (Exception ex) when (ex is OperationCanceledException or IOException or UnauthorizedAccessException)
        {
            // Ya no llegan más.
        }
        finally
        {
            marca.Dispose();
        }
    }

    public void Dispose()
    {
        cancelacion.Cancel();
        marca.Dispose();
    }
}
