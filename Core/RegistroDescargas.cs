namespace HttpServer.Core;

/// <summary>
/// Sabe cuándo un equipo ha recibido un archivo entero, aunque lo haya descargado por partes.
/// </summary>
internal sealed class RegistroDescargas
{
    private const int MaximoEntradas = 10_000;

    private readonly Lock candado = new();
    private readonly Dictionary<(string Equipo, string Archivo, string Version), List<(long Inicio, long Fin)>> tramos = [];

    /// <summary>Anota los bytes enviados, de <paramref name="inicio"/> a <paramref name="fin"/> sin incluir este último.</summary>
    /// <returns>true si con ellos el equipo ya tiene el archivo completo.</returns>
    public bool Anotar(string equipo, string archivo, string version, long inicio, long fin, long longitud)
    {
        if (inicio <= 0 && fin >= longitud)
        {
            return true;
        }

        lock (candado)
        {
            if (tramos.Count >= MaximoEntradas)
            {
                tramos.Clear();
            }

            var clave = (equipo, archivo, version);
            if (!tramos.TryGetValue(clave, out List<(long Inicio, long Fin)>? lista))
            {
                tramos[clave] = lista = [];
            }

            // Se une con los tramos que toca, así la lista se mantiene corta.
            foreach ((long otroInicio, long otroFin) in lista.Where(t => t.Inicio <= fin && t.Fin >= inicio).ToList())
            {
                lista.Remove((otroInicio, otroFin));
                (inicio, fin) = (Math.Min(inicio, otroInicio), Math.Max(fin, otroFin));
            }
            lista.Add((inicio, fin));

            if (inicio > 0 || fin < longitud)
            {
                return false;
            }

            tramos.Remove(clave);
            return true;
        }
    }
}
