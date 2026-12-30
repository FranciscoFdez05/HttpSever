using System.Globalization;

namespace HttpServer.Core;

/// <summary>
/// Textos en español e inglés. Las dos versiones van juntas en el código, así no se desincronizan.
/// </summary>
public static class Textos
{
    // Idiomas del sistema con los que se muestra la aplicación en español.
    private static readonly string[] IdiomasEnEspanol = ["es", "ca", "gl", "eu"];

    public static bool Ingles { get; private set; } = SistemaEnIngles;

    private static bool SistemaEnIngles =>
        !IdiomasEnEspanol.Contains(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);

    /// <summary>Fija el idioma: <c>es</c>, <c>en</c> o cualquier otro valor para usar el del sistema.</summary>
    public static void Elegir(string? idioma) => Ingles = idioma switch
    {
        "es" => false,
        "en" => true,
        _ => SistemaEnIngles
    };

    public static string T(string espanol, string ingles) => Ingles ? ingles : espanol;

    /// <summary>
    /// Indica si la página web debe ir en inglés, según la cabecera <c>Accept-Language</c> del
    /// visitante. Sin ella se usa el idioma de la aplicación.
    /// </summary>
    public static bool PrefiereIngles(string? acceptLanguage)
    {
        string primero = (acceptLanguage ?? string.Empty).Split(',', ';')[0].Trim();
        if (primero.Length < 2 || primero == "*")
        {
            return Ingles;
        }

        return !IdiomasEnEspanol.Contains(primero[..2].ToLowerInvariant());
    }
}
