using System.Security.Cryptography;

namespace HttpServer.Core;

/// <summary>
/// Qué comparte el servidor y cómo.
/// </summary>
public sealed record OpcionesServidor
{
    public const long TamanoMaximoSubidaPredeterminado = 4L * 1024 * 1024 * 1024;

    // Sin caracteres que se confundan al escribirlos a mano (0/o, 1/l/i).
    private const string AlfabetoClave = "abcdefghjkmnpqrstuvwxyz23456789";
    private const int LongitudClave = 12;

    /// <summary>Archivos y carpetas que se comparten. Puede ir vacío si solo se reciben archivos.</summary>
    public IReadOnlyList<string> Rutas { get; init; } = [];

    public required int Puerto { get; init; }

    /// <summary>Primer tramo obligatorio de todas las direcciones; null para no exigirlo.</summary>
    public string? Clave { get; init; }

    /// <summary>Carpeta donde se guardan los archivos recibidos; null para no aceptarlos.</summary>
    public string? CarpetaRecepcion { get; init; }

    public long TamanoMaximoSubida { get; init; } = TamanoMaximoSubidaPredeterminado;

    /// <summary>Detiene el servidor cuando se ha descargado todo (el ZIP o cada uno de los archivos).</summary>
    public bool DetenerTrasDescarga { get; init; }

    public TimeSpan? LimiteTiempo { get; init; }

    public static string GenerarClave() => RandomNumberGenerator.GetString(AlfabetoClave, LongitudClave);
}
