using System.IO.Compression;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using HttpServer.Core;
using Xunit;

namespace HttpServer.Tests;

public sealed class DescargaTests : IAsyncLifetime
{
    private readonly Entorno entorno = new();
    private readonly byte[] datos = RandomNumberGenerator.GetBytes(300_000);

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await entorno.DisposeAsync();

    [Theory]
    [InlineData("simple.bin")]
    [InlineData("año ñandú 100% & #1.bin")]
    [InlineData("日本語 😀.bin")]
    [InlineData("{{CUERPO}} 'x'.bin")]
    public async Task DescargaElArchivoConCualquierNombre(string nombre)
    {
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [entorno.Crear(nombre, datos)] });

        using HttpResponseMessage respuesta = await entorno.Cliente.GetAsync(
            GeneradorComandos.UrlDescarga("127.0.0.1", servidor.Puerto, null, servidor.Contenido));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(datos, await respuesta.Content.ReadAsByteArrayAsync());
        Assert.Equal(nombre, respuesta.Content.Headers.ContentDisposition?.FileNameStar);
        Assert.Contains(WebUtility.HtmlEncode(nombre).Split(' ')[0].Replace("{{", "{"), (await entorno.Cliente.GetStringAsync(Entorno.Url(servidor))).Replace("{{", "{").Replace("&#123;", ""));
    }

    [Theory]
    [InlineData("bytes=0-99", 0, 100)]
    [InlineData("bytes=1000-", 1000, 299_000)]
    [InlineData("bytes=-500", 299_500, 500)]
    [InlineData("bytes=299999-999999", 299_999, 1)]
    public async Task AdmiteRangos(string rango, int inicio, int cantidad)
    {
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [entorno.Crear("a.bin", datos)] });
        using HttpRequestMessage peticion = new(HttpMethod.Get, Entorno.Url(servidor, "a.bin"));
        peticion.Headers.TryAddWithoutValidation("Range", rango);

        using HttpResponseMessage respuesta = await entorno.Cliente.SendAsync(peticion);

        Assert.Equal(HttpStatusCode.PartialContent, respuesta.StatusCode);
        Assert.Equal(datos[inicio..(inicio + cantidad)], await respuesta.Content.ReadAsByteArrayAsync());
        Assert.Equal(new ContentRangeHeaderValue(inicio, inicio + cantidad - 1, datos.Length), respuesta.Content.Headers.ContentRange);
    }

    [Fact]
    public async Task RechazaUnRangoFueraDelArchivo()
    {
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [entorno.Crear("a.bin", datos)] });
        using HttpRequestMessage peticion = new(HttpMethod.Get, Entorno.Url(servidor, "a.bin"));
        peticion.Headers.TryAddWithoutValidation("Range", "bytes=300000-");
        using HttpResponseMessage respuesta = await entorno.Cliente.SendAsync(peticion);
        Assert.Equal(HttpStatusCode.RequestedRangeNotSatisfiable, respuesta.StatusCode);
    }

    [Fact]
    public async Task SirveArchivosVacios()
    {
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [entorno.Crear("vacio.txt", [])] });
        Assert.Empty(await entorno.Cliente.GetByteArrayAsync(Entorno.Url(servidor, "vacio.txt")));
    }

    [Fact]
    public async Task ComparteCarpetasYArchivosEnUnZip()
    {
        entorno.Crear("fotos/uno.bin", datos);
        entorno.Crear("fotos/sub año/dos.txt", "dos");
        entorno.Crear("fotos/vacio.txt", []);
        File.SetAttributes(entorno.Crear("fotos/oculto.txt"), FileAttributes.Hidden);
        string suelto = entorno.Crear("suelto.txt", "suelto");
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [Path.Combine(entorno.Carpeta, "fotos"), suelto] });

        Assert.Equal("dos", await entorno.Cliente.GetStringAsync(Entorno.Url(servidor, "fotos/sub%20a%C3%B1o/dos.txt")));

        using HttpResponseMessage respuesta = await entorno.Cliente.GetAsync(Entorno.Url(servidor, "?zip"));
        Assert.Equal("HttpServer.zip", respuesta.Content.Headers.ContentDisposition?.FileNameStar);
        using ZipArchive zip = new(new MemoryStream(await respuesta.Content.ReadAsByteArrayAsync()));
        Assert.Equal(["fotos/sub año/dos.txt", "fotos/uno.bin", "fotos/vacio.txt", "suelto.txt"], zip.Entries.Select(e => e.FullName).Order(StringComparer.Ordinal));
        using MemoryStream uno = new();
        using (Stream entrada = zip.GetEntry("fotos/uno.bin")!.Open())
        {
            entrada.CopyTo(uno);
        }
        Assert.Equal(datos, uno.ToArray());

        string pagina = await entorno.Cliente.GetStringAsync(Entorno.Url(servidor));
        Assert.Contains("./fotos/sub%20a%C3%B1o/dos.txt", pagina);
        Assert.DoesNotContain("oculto", pagina);
    }

    [Theory]
    [InlineData("/fotos/../secreto.txt")]
    [InlineData("/fotos/..%2Fsecreto.txt")]
    [InlineData("/fotos/..%5Csecreto.txt")]
    [InlineData("/fotos/%2e%2e/secreto.txt")]
    [InlineData("/../secreto.txt")]
    [InlineData("/secreto.txt")]
    [InlineData("/fotos/oculto.txt")]
    [InlineData("/fotos/uno.txt.")]
    [InlineData("/fotos/uno.txt%20")]
    [InlineData("/fotos/uno.txt::$DATA")]
    [InlineData("/fotos//uno.txt")]
    [InlineData("/fotos/NUL")]
    [InlineData("/fotos")]
    [InlineData("/fotos/")]
    [InlineData("/C:/Windows/win.ini")]
    public async Task NoDaAccesoANadaMas(string ruta)
    {
        entorno.Crear("fotos/uno.txt");
        entorno.Crear("secreto.txt", "SECRETO");
        File.SetAttributes(entorno.Crear("fotos/oculto.txt", "SECRETO"), FileAttributes.Hidden);
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [Path.Combine(entorno.Carpeta, "fotos")] });

        string respuesta = await Entorno.EnviarCrudoAsync(servidor, $"GET {ruta} HTTP/1.1\r\nHost: x\r\n\r\n");

        Assert.StartsWith("HTTP/1.1 404", respuesta);
        Assert.DoesNotContain("SECRETO", respuesta);
    }

    [Fact]
    public async Task PublicaLosHashes()
    {
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [entorno.Crear("a.bin", datos), entorno.Crear("b.txt", "b")] });
        string esperado = Convert.ToHexStringLower(SHA256.HashData(datos));
        Assert.Contains($"{esperado}  a.bin\n", await entorno.Cliente.GetStringAsync(Entorno.Url(servidor, "?sha256")));
    }

    [Fact]
    public async Task LaPaginaSigueElIdiomaDelVisitante()
    {
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [entorno.Crear("a.txt")] });
        foreach ((string idioma, string texto) in new[] { ("en-US,en;q=0.9", "Download file"), ("es-ES,es;q=0.9", "Descargar archivo") })
        {
            using HttpRequestMessage peticion = new(HttpMethod.Get, Entorno.Url(servidor));
            peticion.Headers.TryAddWithoutValidation("Accept-Language", idioma);
            using HttpResponseMessage respuesta = await entorno.Cliente.SendAsync(peticion);
            Assert.Contains(texto, await respuesta.Content.ReadAsStringAsync());
        }
    }

    [Theory]
    [InlineData("BASURA\r\n\r\n", "400")]
    [InlineData("GET / HTTP/2.0\r\n\r\n", "400")]
    [InlineData("GET  / HTTP/1.1\r\n\r\n", "400")]
    [InlineData("POST / HTTP/1.1\r\nHost: x\r\nContent-Length: 0\r\n\r\n", "405")]
    [InlineData("PUT /x.txt HTTP/1.1\r\nHost: x\r\nContent-Length: 0\r\n\r\n", "405")]
    public async Task RechazaPeticionesIncorrectas(string peticion, string codigo)
    {
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [entorno.Crear("a.txt")] });
        Assert.StartsWith($"HTTP/1.1 {codigo} ", await Entorno.EnviarCrudoAsync(servidor, peticion));
        Assert.Equal("contenido", await entorno.Cliente.GetStringAsync(Entorno.Url(servidor, "a.txt")));
    }

    [Fact]
    public async Task RechazaCabecerasEnormes()
    {
        ServidorArchivos servidor = entorno.Iniciar(o => o with { Rutas = [entorno.Crear("a.txt")] });
        Assert.StartsWith("HTTP/1.1 400 ", await Entorno.EnviarCrudoAsync(servidor, "GET / HTTP/1.1\r\nX: ".PadRight(16 * 1024, 'x')));
    }
}
