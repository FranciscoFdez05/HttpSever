using System.Reflection;

namespace HttpServer.Core;

/// <summary>
/// Licencia de HttpServer y avisos de las dependencias, incrustados en el ejecutable.
/// </summary>
public static class Licencias
{
    public static string Texto => string.Join(
        Environment.NewLine + Environment.NewLine,
        Leer("HttpServer.LICENSE.txt"),
        Leer("HttpServer.THIRD-PARTY-NOTICES.txt"));

    private static string Leer(string recurso)
    {
        using Stream flujo = Assembly.GetExecutingAssembly().GetManifestResourceStream(recurso)
            ?? throw new InvalidOperationException($"Falta el recurso {recurso}.");
        using StreamReader lector = new(flujo);
        return lector.ReadToEnd().ReplaceLineEndings().Trim();
    }
}
