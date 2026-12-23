namespace HttpServer.UI;

/// <summary>
/// Acceso a los recursos gráficos incrustados en el ensamblado.
/// </summary>
internal static class Recursos
{
    private const string NombreIcono = "HttpServer.logo.ico";

    /// <summary>
    /// Carga el icono de la aplicación.
    /// </summary>
    public static Icon? CargarIcono()
    {
        using Stream? flujo = typeof(Recursos).Assembly.GetManifestResourceStream(NombreIcono);
        return flujo == null ? null : new Icon(flujo);
    }
}
