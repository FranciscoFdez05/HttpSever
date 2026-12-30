namespace HttpServer.Core;

/// <summary>Archivo accesible desde el servidor. <c>RutaPublica</c> usa <c>/</c> como separador.</summary>
public sealed record ArchivoCompartido(string RutaPublica, FileInfo Archivo);

/// <summary>
/// Archivos y carpetas que se comparten. Las carpetas se leen en cada consulta, de modo que
/// siempre reflejan lo que hay en disco. Se omiten los elementos ocultos o de sistema y los
/// enlaces simbólicos, que podrían llevar fuera de la carpeta elegida.
/// </summary>
public sealed class ContenidoCompartido
{
    private readonly List<(string Nombre, string Ruta, bool EsCarpeta)> raices = [];

    /// <exception cref="FileNotFoundException">Alguna de las rutas no existe.</exception>
    public ContenidoCompartido(IEnumerable<string> rutas)
    {
        foreach (string ruta in rutas.Select(r => Path.TrimEndingDirectorySeparator(Path.GetFullPath(r))).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            bool esCarpeta = Directory.Exists(ruta);
            if (!esCarpeta && !File.Exists(ruta))
            {
                throw new FileNotFoundException(Textos.T($"No existe: {ruta}", $"Not found: {ruta}"), ruta);
            }

            raices.Add((NombreUnico(ruta), ruta, esCarpeta));
        }
    }

    public bool Vacio => raices.Count == 0;

    public int Elementos => raices.Count;

    /// <summary>Se comparte un único archivo, sin carpetas.</summary>
    public bool EsArchivoUnico => raices is [{ EsCarpeta: false }];

    /// <summary>Nombre que describe el conjunto: el del único elemento o uno genérico.</summary>
    public string Nombre => raices.Count == 1 ? raices[0].Nombre : "HttpServer";

    /// <summary>Nombre con el que se descarga todo: el propio archivo o un ZIP.</summary>
    public string NombreDescarga => EsArchivoUnico ? Nombre : Nombre + ".zip";

    public IEnumerable<ArchivoCompartido> Listar()
    {
        foreach ((string nombre, string ruta, bool esCarpeta) in raices)
        {
            if (!esCarpeta)
            {
                FileInfo archivo = new(ruta);
                if (archivo.Exists)
                {
                    yield return new ArchivoCompartido(nombre, archivo);
                }
                continue;
            }

            foreach (ArchivoCompartido archivo in ListarCarpeta(new DirectoryInfo(ruta), nombre))
            {
                yield return archivo;
            }
        }
    }

    /// <summary>
    /// Localiza un archivo por su ruta pública, o devuelve null si no existe o no se comparte.
    /// </summary>
    public FileInfo? Resolver(string rutaPublica)
    {
        string[] partes = rutaPublica.Split('/');
        (string nombre, string raiz, bool esCarpeta) = raices.Find(r => r.Nombre == partes[0]);
        if (nombre == null || esCarpeta == (partes.Length == 1))
        {
            return null;
        }

        string actual = raiz;
        for (int i = 1; i < partes.Length; i++)
        {
            string parte = partes[i];
            if (parte.Length == 0 || parte.AsSpan().ContainsAny(Path.GetInvalidFileNameChars()))
            {
                return null;
            }

            // Descarta «.», «..», los puntos o espacios finales y los nombres de dispositivo:
            // en todos ellos Windows abriría algo distinto de lo que se ha escrito.
            string siguiente = Path.Combine(actual, parte);
            if (Path.GetFullPath(siguiente) != siguiente)
            {
                return null;
            }

            FileSystemInfo elemento = i == partes.Length - 1 ? new FileInfo(siguiente) : new DirectoryInfo(siguiente);
            if (!elemento.Exists || !EsVisible(elemento))
            {
                return null;
            }

            actual = siguiente;
        }

        FileInfo archivo = new(actual);
        return archivo.Exists ? archivo : null;
    }

    private static IEnumerable<ArchivoCompartido> ListarCarpeta(DirectoryInfo carpeta, string prefijo)
    {
        FileSystemInfo[] elementos;
        try
        {
            elementos = carpeta.GetFileSystemInfos();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Sin permiso o borrada mientras se leía: se omite.
            yield break;
        }

        foreach (FileSystemInfo elemento in elementos.Where(EsVisible).OrderBy(e => e is DirectoryInfo).ThenBy(e => e.Name, StringComparer.CurrentCultureIgnoreCase))
        {
            string ruta = $"{prefijo}/{elemento.Name}";
            if (elemento is FileInfo archivo)
            {
                yield return new ArchivoCompartido(ruta, archivo);
            }
            else
            {
                foreach (ArchivoCompartido hijo in ListarCarpeta((DirectoryInfo)elemento, ruta))
                {
                    yield return hijo;
                }
            }
        }
    }

    // LinkTarget distingue los enlaces de otros puntos de reanálisis inofensivos, como los de OneDrive.
    private static bool EsVisible(FileSystemInfo elemento) =>
        (elemento.Attributes & (FileAttributes.Hidden | FileAttributes.System)) == 0 &&
        ((elemento.Attributes & FileAttributes.ReparsePoint) == 0 || elemento.LinkTarget == null);

    private string NombreUnico(string ruta)
    {
        string nombre = Path.GetFileName(ruta);
        if (nombre.Length == 0)
        {
            // Raíz de una unidad (D:\).
            nombre = ruta.Replace(":", string.Empty).Trim('\\', '/');
        }

        string unico = nombre;
        for (int i = 2; raices.Exists(r => string.Equals(r.Nombre, unico, StringComparison.OrdinalIgnoreCase)); i++)
        {
            unico = $"{Path.GetFileNameWithoutExtension(nombre)} ({i}){Path.GetExtension(nombre)}";
        }

        return unico;
    }
}
