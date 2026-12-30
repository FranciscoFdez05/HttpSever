using System.Text.Json;

namespace HttpServer.Core;

/// <summary>
/// Consulta en GitHub si hay una versión más reciente. Solo informa: no descarga ni instala nada.
/// </summary>
public static class Actualizaciones
{
    private const string UrlApi = "https://api.github.com/repos/FranciscoFdez05/HttpSever/releases/latest";
    private const string UrlVersiones = "https://github.com/FranciscoFdez05/HttpSever/releases/tag/";

    /// <returns>El número de la versión nueva (<c>X.Y.Z</c>), o null si no hay o no se pudo consultar.</returns>
    public static async Task<string?> BuscarAsync(Version actual, CancellationToken token = default)
    {
        try
        {
            using HttpClient cliente = new() { Timeout = TimeSpan.FromSeconds(10), MaxResponseContentBufferSize = 1024 * 1024 };
            cliente.DefaultRequestHeaders.UserAgent.ParseAdd("HttpServer");
            using JsonDocument respuesta = JsonDocument.Parse(await cliente.GetStringAsync(UrlApi, token).ConfigureAwait(false));
            return VersionNueva(respuesta.RootElement.GetProperty("tag_name").GetString(), actual);
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            // Sin conexión o respuesta inesperada: no es motivo para molestar.
            return null;
        }
    }

    public static string? VersionNueva(string? etiqueta, Version actual) =>
        Version.TryParse(etiqueta?.TrimStart('v'), out Version? publicada) && publicada > new Version(actual.ToString(3))
            ? publicada.ToString()
            : null;

    public static string UrlVersion(string version) => $"{UrlVersiones}v{version}";
}
