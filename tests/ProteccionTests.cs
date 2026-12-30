using System.Net;
using System.Text;
using HttpServer.Core;
using Xunit;

namespace HttpServer.Tests;

public sealed class ProteccionTests : IAsyncLifetime
{
    private readonly Entorno entorno = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await entorno.DisposeAsync();

    [Fact]
    public async Task SinLaClaveNoSePuedeDescargarNada()
    {
        List<string> registro = [];
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [entorno.Crear("a.txt")], Clave = OpcionesServidor.GenerarClave() },
            s => s.Registro += (_, e) => { lock (registro) { registro.Add(e.Mensaje); } });
        string raiz = $"http://127.0.0.1:{servidor.Puerto}/";

        foreach (string ruta in new[] { "", "a.txt", "?zip", "?sha256", "incorrecta/a.txt", servidor.Clave!.ToUpperInvariant() + "/a.txt", servidor.Clave[..^1] + "/a.txt" })
        {
            using HttpResponseMessage respuesta = await entorno.Cliente.GetAsync(raiz + ruta);
            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
            Assert.DoesNotContain("a.txt", await respuesta.Content.ReadAsStringAsync());
        }

        Assert.Equal("contenido", await entorno.Cliente.GetStringAsync(Entorno.Url(servidor, "a.txt")));
        using HttpResponseMessage sinBarra = await entorno.Cliente.GetAsync(raiz + servidor.Clave);
        Assert.Equal($"/{servidor.Clave}/", sinBarra.Headers.Location?.OriginalString);
        lock (registro)
        {
            Assert.DoesNotContain(registro, m => m.Contains(servidor.Clave));
        }
    }

    [Fact]
    public async Task SeDetieneAlDescargarElArchivoCompletoAunqueSeaPorPartes()
    {
        TaskCompletionSource fin = new(TaskCreationOptions.RunContinuationsAsynchronously);
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [entorno.Crear("a.txt", "0123456789")], DetenerTrasDescarga = true },
            s => s.ParadaAutomatica += (_, _) => fin.TrySetResult());

        Assert.Equal("56789", await PedirRangoAsync(servidor, "bytes=5-"));
        await Task.Delay(300);
        Assert.True(servidor.Activo);
        Assert.Equal("01234", await PedirRangoAsync(servidor, "bytes=0-4"));

        await fin.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.False(servidor.Activo);
        Assert.True(UtilidadesRed.PuertoDisponible(servidor.Puerto));
    }

    [Fact]
    public async Task ConVariosArchivosEsperaATodosOAlZip()
    {
        string[] rutas = [entorno.Crear("a.txt"), entorno.Crear("b.txt")];
        foreach (string[] peticiones in new[] { new[] { "a.txt", "b.txt" }, ["?zip"] })
        {
            TaskCompletionSource fin = new(TaskCreationOptions.RunContinuationsAsynchronously);
            ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = rutas, DetenerTrasDescarga = true },
                s => s.ParadaAutomatica += (_, _) => fin.TrySetResult());
            foreach (string peticion in peticiones)
            {
                Assert.True(servidor.Activo);
                await entorno.Cliente.GetByteArrayAsync(Entorno.Url(servidor, peticion));
                if (peticion == "a.txt")
                {
                    await Task.Delay(300);
                }
            }
            await fin.Task.WaitAsync(TimeSpan.FromSeconds(10));
        }
    }

    [Fact]
    public async Task SeDetieneAlCumplirseElTiempo()
    {
        TaskCompletionSource fin = new(TaskCreationOptions.RunContinuationsAsynchronously);
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [entorno.Crear("a.txt")], LimiteTiempo = TimeSpan.FromMilliseconds(400) },
            s => s.ParadaAutomatica += (_, _) => fin.TrySetResult());
        await fin.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.False(servidor.Activo);
    }

    [Fact]
    public async Task GuardaLoRecibidoSinSobrescribir()
    {
        string buzon = Path.Combine(entorno.Carpeta, "buzón");
        ServidorArchivos servidor = entorno.Iniciar(o => o with { CarpetaRecepcion = buzon, Clave = OpcionesServidor.GenerarClave() });

        Assert.Equal("nota ñ.txt", await SubirAsync(servidor, "nota%20%C3%B1.txt", "uno"));
        Assert.Equal("nota ñ (2).txt", await SubirAsync(servidor, "nota%20%C3%B1.txt", "dos"));
        Assert.Equal("fuera.txt", await SubirAsync(servidor, "..%2F..%5Cfuera.txt", "tres"));

        Assert.Equal(["fuera.txt", "nota ñ (2).txt", "nota ñ.txt"], Directory.GetFiles(buzon).Select(Path.GetFileName).Order(StringComparer.Ordinal));
        Assert.Equal("uno", File.ReadAllText(Path.Combine(buzon, "nota ñ.txt")));
        Assert.Equal("dos", File.ReadAllText(Path.Combine(buzon, "nota ñ (2).txt")));
        Assert.False(File.Exists(Path.Combine(entorno.Carpeta, "fuera.txt")));

        using HttpResponseMessage sinClave = await entorno.Cliente.PutAsync($"http://127.0.0.1:{servidor.Puerto}/x.txt", new StringContent("x"));
        Assert.Equal(HttpStatusCode.NotFound, sinClave.StatusCode);
        // Lo recibido no se vuelve a compartir.
        using HttpResponseMessage lectura = await entorno.Cliente.GetAsync(Entorno.Url(servidor, "fuera.txt"));
        Assert.Equal(HttpStatusCode.NotFound, lectura.StatusCode);
    }

    [Fact]
    public async Task RespetaElTamanoMaximoYNoDejaRestos()
    {
        string buzon = Path.Combine(entorno.Carpeta, "buzon");
        ServidorArchivos servidor = entorno.Iniciar(o => o with { CarpetaRecepcion = buzon, TamanoMaximoSubida = 10 });

        Assert.StartsWith("HTTP/1.1 413 ", await Entorno.EnviarCrudoAsync(servidor, "PUT /a.txt HTTP/1.1\r\nContent-Length: 11\r\n\r\n01234567890"));
        Assert.StartsWith("HTTP/1.1 411 ", await Entorno.EnviarCrudoAsync(servidor, "PUT /a.txt HTTP/1.1\r\nTransfer-Encoding: chunked\r\n\r\n0\r\n\r\n"));
        Assert.StartsWith("HTTP/1.1 400 ", await Entorno.EnviarCrudoAsync(servidor, "PUT /carpeta/ HTTP/1.1\r\nContent-Length: 0\r\n\r\n"));

        using (System.Net.Sockets.TcpClient cortado = new("127.0.0.1", servidor.Puerto))
        {
            await cortado.GetStream().WriteAsync(Encoding.ASCII.GetBytes("PUT /cortado.txt HTTP/1.1\r\nContent-Length: 10\r\n\r\n123"));
            await Task.Delay(200);
        }

        for (int i = 0; i < 50 && servidor.ConexionesActivas > 0; i++)
        {
            await Task.Delay(100);
        }
        Assert.Empty(Directory.GetFiles(buzon));
    }

    private async Task<string> PedirRangoAsync(ServidorArchivos servidor, string rango)
    {
        using HttpRequestMessage peticion = new(HttpMethod.Get, Entorno.Url(servidor, "a.txt"));
        peticion.Headers.TryAddWithoutValidation("Range", rango);
        using HttpResponseMessage respuesta = await entorno.Cliente.SendAsync(peticion);
        return await respuesta.Content.ReadAsStringAsync();
    }

    private async Task<string> SubirAsync(ServidorArchivos servidor, string nombre, string contenido)
    {
        using HttpResponseMessage respuesta = await entorno.Cliente.PutAsync(Entorno.Url(servidor, nombre), new StringContent(contenido));
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        return (await respuesta.Content.ReadAsStringAsync()).Trim();
    }
}
