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
