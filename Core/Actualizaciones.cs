using System.Security.Cryptography;
using System.Text.Json;

namespace HttpServer.Core;

/// <summary>Archivo de una release, con el hash SHA-256 que publica GitHub.</summary>
public sealed record ArchivoPublicado(string Nombre, Uri Url, long Tamano, string Sha256);

/// <summary>Versión más reciente que la instalada (<c>X.Y.Z</c>) y sus archivos.</summary>
public sealed record VersionPublicada(string Numero, IReadOnlyList<ArchivoPublicado> Archivos)
{
    public ArchivoPublicado? Archivo(string nombre) => Archivos.FirstOrDefault(a => a.Nombre == nombre);
}

/// <summary>
/// Consulta en GitHub si hay una versión más reciente y descarga sus archivos. No instala nada.
/// </summary>
public static class Actualizaciones
{
    private const string UrlApi = "https://api.github.com/repos/FranciscoFdez05/HttpSever/releases/latest";
    private const string UrlVersiones = "https://github.com/FranciscoFdez05/HttpSever/releases/tag/";
    private const string UrlDescargas = "https://github.com/FranciscoFdez05/HttpSever/releases/download/";
    private const string PrefijoHash = "sha256:";

    private static readonly TimeSpan EsperaMaxima = TimeSpan.FromSeconds(30);

    /// <returns>La versión nueva, o null si no hay o no se pudo consultar.</returns>
    public static async Task<VersionPublicada?> BuscarAsync(Version actual, CancellationToken token = default)
    {
        try
        {
            using HttpClient cliente = CrearCliente(null);
            cliente.Timeout = TimeSpan.FromSeconds(10);
            cliente.MaxResponseContentBufferSize = 1024 * 1024;
            return Interpretar(await cliente.GetStringAsync(UrlApi, token).ConfigureAwait(false), actual);
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            // Sin conexión o respuesta inesperada: no es motivo para molestar.
            return null;
        }
    }

    /// <summary>Lee la respuesta de la API. Omite los archivos sin hash o alojados en otro sitio.</summary>
    internal static VersionPublicada? Interpretar(string json, Version actual)
    {
        using JsonDocument respuesta = JsonDocument.Parse(json);
        if (VersionNueva(respuesta.RootElement.GetProperty("tag_name").GetString(), actual) is not string numero)
        {
            return null;
        }

        List<ArchivoPublicado> archivos = [];
        if (respuesta.RootElement.TryGetProperty("assets", out JsonElement publicados))
        {
            foreach (JsonElement publicado in publicados.EnumerateArray())
            {
                string? hash = publicado.TryGetProperty("digest", out JsonElement digest) ? digest.GetString() : null;
                if (hash?.StartsWith(PrefijoHash, StringComparison.Ordinal) == true
                    && Uri.TryCreate(publicado.GetProperty("browser_download_url").GetString(), UriKind.Absolute, out Uri? url)
                    && url.AbsoluteUri.StartsWith(UrlDescargas, StringComparison.Ordinal))
                {
                    archivos.Add(new ArchivoPublicado(
                        publicado.GetProperty("name").GetString() ?? string.Empty,
                        url,
                        publicado.GetProperty("size").GetInt64(),
                        hash[PrefijoHash.Length..]));
                }
            }
        }

        return new VersionPublicada(numero, archivos);
    }

    /// <summary>Descarga un archivo y comprueba su tamaño y su hash. Si algo falla, lo borra.</summary>
    /// <param name="progreso">Recibe el porcentaje descargado, de 0 a 100.</param>
    /// <returns>
    /// El archivo abierto. Mientras no se cierre, nadie puede modificarlo ni borrarlo, pero sí ejecutarlo.
    /// </returns>
    /// <exception cref="InvalidDataException">Lo descargado no coincide con lo publicado.</exception>
    /// <exception cref="TimeoutException">El servidor ha dejado de responder.</exception>
    public static async Task<FileStream> DescargarAsync(
        ArchivoPublicado archivo, string destino, IProgress<int>? progreso = null, HttpMessageHandler? canal = null, CancellationToken token = default)
    {
        FileStream? verificado = null;
        try
        {
            await GuardarAsync(archivo, destino, progreso, canal, token).ConfigureAwait(false);

            // El hash se calcula con el archivo ya protegido contra cambios.
            verificado = new FileStream(destino, FileMode.Open, FileAccess.Read, FileShare.Read, 128 * 1024, useAsync: true);
            string hash = Convert.ToHexString(await SHA256.HashDataAsync(verificado, token).ConfigureAwait(false));
            if (verificado.Length != archivo.Tamano || !hash.Equals(archivo.Sha256, StringComparison.OrdinalIgnoreCase))
            {
                throw NoCoincide();
            }

            return verificado;
        }
        catch
        {
            verificado?.Dispose();
            try
            {
                File.Delete(destino);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Se intentará de nuevo al abrir la aplicación.
            }
            throw;
        }
    }

    private static async Task GuardarAsync(
        ArchivoPublicado archivo, string destino, IProgress<int>? progreso, HttpMessageHandler? canal, CancellationToken token)
    {
        // El plazo se renueva con cada bloque: limita el tiempo sin recibir nada, no el total.
        using CancellationTokenSource plazo = CancellationTokenSource.CreateLinkedTokenSource(token);
        try
        {
            using HttpClient cliente = CrearCliente(canal);
            cliente.Timeout = Timeout.InfiniteTimeSpan;
            plazo.CancelAfter(EsperaMaxima);
            using HttpResponseMessage respuesta = await cliente.GetAsync(archivo.Url, HttpCompletionOption.ResponseHeadersRead, plazo.Token).ConfigureAwait(false);
            respuesta.EnsureSuccessStatusCode();

            using Stream origen = await respuesta.Content.ReadAsStreamAsync(plazo.Token).ConfigureAwait(false);
            using FileStream salida = new(destino, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            byte[] bloque = new byte[128 * 1024];
            long recibido = 0;
            int anterior = -1;
            int leidos;
            while ((leidos = await origen.ReadAsync(bloque, plazo.Token).ConfigureAwait(false)) > 0)
            {
                plazo.CancelAfter(EsperaMaxima);
                recibido += leidos;
                if (recibido > archivo.Tamano)
                {
                    throw NoCoincide();
                }

                await salida.WriteAsync(bloque.AsMemory(0, leidos), plazo.Token).ConfigureAwait(false);
                int porcentaje = (int)(recibido * 100 / archivo.Tamano);
                if (porcentaje != anterior)
                {
                    progreso?.Report(anterior = porcentaje);
                }
            }
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            throw new TimeoutException(Textos.T("GitHub ha dejado de responder.", "GitHub stopped responding."));
        }
    }

    private static HttpClient CrearCliente(HttpMessageHandler? canal)
    {
        HttpClient cliente = canal == null ? new HttpClient() : new HttpClient(canal, disposeHandler: false);
        cliente.DefaultRequestHeaders.UserAgent.ParseAdd("HttpServer");
        return cliente;
    }

    private static InvalidDataException NoCoincide() => new(Textos.T(
        "El archivo descargado no coincide con el publicado. No se ha instalado nada.",
        "The downloaded file does not match the published one. Nothing was installed."));

    public static string? VersionNueva(string? etiqueta, Version actual) =>
        Version.TryParse(etiqueta?.TrimStart('v'), out Version? publicada) && publicada > new Version(actual.ToString(3))
            ? publicada.ToString()
            : null;

    public static string UrlVersion(string version) => $"{UrlVersiones}v{version}";
}
