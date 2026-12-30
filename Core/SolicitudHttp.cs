using System.Text;

namespace HttpServer.Core;

/// <summary>
/// Línea de petición y cabeceras de una solicitud HTTP/1.x.
/// </summary>
public sealed class SolicitudHttp
{
    private static readonly byte[] FinCabeceras = "\r\n\r\n"u8.ToArray();

    private SolicitudHttp(string metodo, string objetivo, string ruta, string consulta, string version, Dictionary<string, string> cabeceras, byte[] sobrante)
    {
        Metodo = metodo;
        Objetivo = objetivo;
        Ruta = ruta;
        Consulta = consulta;
        Version = version;
        Cabeceras = cabeceras;
        Sobrante = sobrante;
    }

    public string Metodo { get; }

    /// <summary>Objetivo tal como llega en la línea de petición (puede incluir query string).</summary>
    public string Objetivo { get; }

    /// <summary>Ruta decodificada y sin query string.</summary>
    public string Ruta { get; }

    /// <summary>Texto tras el <c>?</c>, sin decodificar; vacío si no hay.</summary>
    public string Consulta { get; }

    public string Version { get; }

    /// <summary>Primeros bytes del cuerpo, si llegaron junto con las cabeceras.</summary>
    public byte[] Sobrante { get; }

    public IReadOnlyDictionary<string, string> Cabeceras { get; }

    public string? Cabecera(string nombre) => Cabeceras.TryGetValue(nombre, out string? valor) ? valor : null;

    /// <summary>
    /// Lee la cabecera de una solicitud desde el flujo. Devuelve <c>null</c> si el cliente cierra la
    /// conexión antes de enviar nada y lanza <see cref="FormatException"/> si la solicitud no es válida.
    /// </summary>
    public static async Task<SolicitudHttp?> LeerAsync(Stream flujo, int longitudMaxima, CancellationToken cancelacion)
    {
        byte[] buffer = new byte[longitudMaxima];
        int leidos = 0;
        int fin;

        while ((fin = buffer.AsSpan(0, leidos).IndexOf(FinCabeceras)) < 0)
        {
            if (leidos == buffer.Length)
            {
                throw new FormatException(Textos.T("cabeceras demasiado grandes", "headers too large"));
            }

            int n = await flujo.ReadAsync(buffer.AsMemory(leidos), cancelacion).ConfigureAwait(false);
            if (n == 0)
            {
                return leidos == 0 ? null : throw new FormatException(Textos.T("solicitud incompleta", "incomplete request"));
            }

            leidos += n;
        }

        string texto = Encoding.Latin1.GetString(buffer, 0, fin);
        string[] lineas = texto.Split("\r\n");

        string[] partes = lineas[0].Split(' ');
        if (partes.Length != 3 || !partes[2].StartsWith("HTTP/1.", StringComparison.Ordinal))
        {
            throw new FormatException(Textos.T("línea de petición no válida", "malformed request line"));
        }

        Dictionary<string, string> cabeceras = new(StringComparer.OrdinalIgnoreCase);
        for (int i = 1; i < lineas.Length; i++)
        {
            int separador = lineas[i].IndexOf(':');
            if (separador <= 0)
            {
                continue;
            }

            cabeceras[lineas[i][..separador].Trim()] = lineas[i][(separador + 1)..].Trim();
        }

        string objetivo = partes[1];
        string ruta = objetivo;
        string consulta = string.Empty;
        int query = ruta.IndexOfAny(['?', '#']);
        if (query >= 0)
        {
            consulta = ruta[query] == '?' ? ruta[(query + 1)..].Split('#')[0] : string.Empty;
            ruta = ruta[..query];
        }

        if (!ruta.StartsWith('/'))
        {
            // Forma absoluta (http://host/ruta): nos quedamos solo con la ruta.
            ruta = Uri.TryCreate(ruta, UriKind.Absolute, out Uri? uri) ? uri.AbsolutePath : "/";
        }

        return new SolicitudHttp(partes[0].ToUpperInvariant(), objetivo, Uri.UnescapeDataString(ruta), consulta, partes[2], cabeceras,
            buffer[(fin + FinCabeceras.Length)..leidos]);
    }
}
