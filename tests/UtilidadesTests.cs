using System.Security.Cryptography;
using System.Text;
using HttpServer.Core;
using Xunit;

namespace HttpServer.Tests;

public sealed class UtilidadesTests
{
    [Theory]
    [InlineData("informe.pdf", "informe.pdf")]
    [InlineData("../../a.txt", "a.txt")]
    [InlineData(@"C:\x\a.txt", "a.txt")]
    [InlineData("a:b?.txt", "a_b_.txt")]
    [InlineData("a%F1o 100%.txt", "año 100%.txt")]
    [InlineData("nul.txt", "_nul.txt")]
    [InlineData("COM1", "_COM1")]
    [InlineData("console.txt", "console.txt")]
    [InlineData("final. . ", "final")]
    [InlineData("..", null)]
    [InlineData("carpeta/", null)]
    [InlineData("", null)]
    public void LimpiaLosNombresRecibidos(string recibido, string? esperado) =>
        Assert.Equal(esperado, ServidorArchivos.NombreSeguro(recibido));

    [Fact]
    public void AcortaLosNombresLargosSinPerderLaExtension()
    {
        string nombre = ServidorArchivos.NombreSeguro(new string('a', 300) + ".pdf")!;
        Assert.Equal(200, nombre.Length);
        Assert.EndsWith(".pdf", nombre);
    }

    [Theory]
    [InlineData("v2.4.1", "2.4.1")]
    [InlineData("v3.0.0", "3.0.0")]
    [InlineData("v2.4.0", null)]
    [InlineData("v2.3.9", null)]
    [InlineData("2.10.0", "2.10.0")]
    [InlineData("https://ejemplo", null)]
    [InlineData(null, null)]
    public void DetectaVersionesNuevas(string? etiqueta, string? esperado) =>
        Assert.Equal(esperado, Actualizaciones.VersionNueva(etiqueta, new Version(2, 4, 0, 0)));

    [Fact]
    public void SoloAceptaArchivosConHashYDelRepositorio()
    {
        const string Base = "https://github.com/FranciscoFdez05/HttpSever/releases/download/v2.5.0/";
        string json = $$"""
            {"tag_name":"v2.5.0","assets":[
              {"name":"bueno.exe","size":3,"digest":"sha256:abc","browser_download_url":"{{Base}}bueno.exe"},
              {"name":"sinhash.exe","size":3,"digest":null,"browser_download_url":"{{Base}}sinhash.exe"},
              {"name":"ajeno.exe","size":3,"digest":"sha256:abc","browser_download_url":"https://ejemplo.com/ajeno.exe"}]}
            """;

        VersionPublicada version = Actualizaciones.Interpretar(json, new Version(2, 4, 0, 0))!;
        Assert.Equal("2.5.0", version.Numero);
        Assert.Equal("abc", Assert.Single(version.Archivos).Sha256);
        Assert.NotNull(version.Archivo("bueno.exe"));
        Assert.Null(Actualizaciones.Interpretar(json, new Version(2, 5, 0, 0)));
    }

    [Theory]
    [InlineData("nueva", "nueva", true)]
    [InlineData("otra!", "nueva", false)]
    [InlineData("nue", "nueva", false)]
    [InlineData("nueva y más larga", "nueva", false)]
    public async Task SoloConservaLaActualizacionSiCoincideConLaPublicada(string recibido, string publicado, bool valida)
    {
        byte[] esperado = Encoding.UTF8.GetBytes(publicado);
        ArchivoPublicado archivo = new("a.exe", new Uri("https://github.com/a.exe"), esperado.Length, Convert.ToHexStringLower(SHA256.HashData(esperado)));
        string carpeta = Directory.CreateTempSubdirectory().FullName;
        string destino = Path.Combine(carpeta, archivo.Nombre);
        try
        {
            using CanalFijo canal = new(recibido);
            if (valida)
            {
                using FileStream descargado = await Actualizaciones.DescargarAsync(archivo, destino, canal: canal);
                Assert.Throws<IOException>(() => File.WriteAllText(destino, "cambiado"));
                Assert.Equal(publicado, File.ReadAllText(destino));
            }
            else
            {
                await Assert.ThrowsAsync<InvalidDataException>(() => Actualizaciones.DescargarAsync(archivo, destino, canal: canal));
                Assert.False(File.Exists(destino));
            }
        }
        finally
        {
            Directory.Delete(carpeta, recursive: true);
        }
    }

    private sealed class CanalFijo(string contenido) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage { Content = new StringContent(contenido) });
    }

    [Fact]
    public void UneLosTramosDescargados()
    {
        RegistroDescargas registro = new();
        Assert.False(registro.Anotar("ip", "a", "1", 50, 100, 100));
        Assert.False(registro.Anotar("ip", "a", "1", 0, 40, 100));
        Assert.False(registro.Anotar("otra", "a", "1", 40, 50, 100));
        Assert.False(registro.Anotar("ip", "a", "2", 40, 50, 100));
        Assert.True(registro.Anotar("ip", "a", "1", 40, 50, 100));
        Assert.True(registro.Anotar("ip", "vacio", "1", 0, 0, 0));
    }

    [Fact]
    public void LasClavesSonDistintasYValidasEnUnaUrl()
    {
        string[] claves = [.. Enumerable.Range(0, 100).Select(_ => OpcionesServidor.GenerarClave())];
        Assert.Equal(100, claves.Distinct().Count());
        Assert.All(claves, c => Assert.Matches("^[a-z2-9]{12}$", c));
    }

    [Fact]
    public void LosComandosEscapanLasComillas()
    {
        Assert.Equal(@"wget -O 'l'\''a.txt' 'http://x/'", GeneradorComandos.Generar(TipoComando.Wget, "http://x/", "l'a.txt"));
        Assert.Equal("Invoke-WebRequest -Uri 'http://x/' -OutFile 'l''a.txt'", GeneradorComandos.Generar(TipoComando.PowerShell, "http://x/", "l'a.txt"));
    }
}
