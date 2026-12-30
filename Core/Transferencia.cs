using System.Diagnostics;

namespace HttpServer.Core;

/// <summary>
/// Descarga o subida en curso.
/// </summary>
public sealed class Transferencia(string equipo, string nombre, long? total, bool esSubida)
{
    private readonly Stopwatch cronometro = Stopwatch.StartNew();
    private long bytes;

    public string Equipo { get; } = equipo;

    public string Nombre { get; } = nombre;

    /// <summary>Tamaño total, o null si no se conoce (ZIP generado al vuelo).</summary>
    public long? Total { get; } = total;

    public bool EsSubida { get; } = esSubida;

    public long Bytes => Interlocked.Read(ref bytes);

    public TimeSpan Duracion => cronometro.Elapsed;

    /// <summary>Velocidad media en bytes por segundo.</summary>
    public long Velocidad => (long)(Bytes / Math.Max(cronometro.Elapsed.TotalSeconds, 0.001));

    public string Progreso => Total is long total and > 0
        ? $"{Bytes * 100.0 / total:0} % ({UtilidadesRed.FormatearTamano(Bytes)} / {UtilidadesRed.FormatearTamano(total)})"
        : UtilidadesRed.FormatearTamano(Bytes);

    internal void Sumar(long cantidad) => Interlocked.Add(ref bytes, cantidad);
}
