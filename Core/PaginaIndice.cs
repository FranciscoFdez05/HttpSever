using System.Globalization;
using System.Net;
using System.Text;

namespace HttpServer.Core;

/// <summary>
/// Página HTML que se muestra al abrir la raíz del servidor desde un navegador.
/// </summary>
internal static class PaginaIndice
{
    private const int MaximoArchivos = 1000;

    /// <summary>Impiden que la página cargue nada de fuera y que el enlace, con su clave, llegue a otros sitios.</summary>
    public static readonly string[] Cabeceras =
    [
        "Content-Security-Policy: default-src 'none'; style-src 'unsafe-inline'; script-src 'unsafe-inline'; img-src data:; connect-src 'self'; base-uri 'none'; form-action 'none'; frame-ancestors 'none'",
        "Referrer-Policy: no-referrer"
    ];

    private const string Logo = """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 256 256"><defs><linearGradient id="f" x1="128" y1="8" x2="128" y2="248" gradientUnits="userSpaceOnUse"><stop offset="0" stop-color="#1E293B"/><stop offset="1" stop-color="#0B1220"/></linearGradient></defs><rect x="8" y="8" width="240" height="240" rx="56" fill="url(#f)"/><rect x="10" y="10" width="236" height="236" rx="54" fill="none" stroke="#3B4A60" stroke-width="4"/><path d="M80 128h96" fill="none" stroke="#2DD4BF" stroke-width="23"/><path d="M80 194V62M52 90l28-28 28 28M176 62v132M148 166l28 28 28-28" fill="none" stroke="#fff" stroke-width="23" stroke-linecap="round" stroke-linejoin="round"/></svg>""";

    private const string Plantilla = """
<!DOCTYPE html>
<html lang="{{IDIOMA}}">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{{TITULO}} · HttpServer</title>
<link rel="icon" href="data:image/svg+xml,{{FAVICON}}">
<style>
  :root { --bg:#f1f5f9; --card:#fff; --text:#0f172a; --muted:#64748b; --accent:#2563eb; --accent-hover:#1d4ed8; --border:#e2e8f0; --error:#b91c1c; }
  @media (prefers-color-scheme: dark) {
    :root { --bg:#0b1120; --card:#111827; --text:#e5e7eb; --muted:#94a3b8; --accent:#3b82f6; --accent-hover:#60a5fa; --border:#1f2937; --error:#f87171; }
  }
  * { box-sizing:border-box; }
  body { margin:0; min-height:100vh; display:grid; place-items:center; padding:16px;
         font-family:"Segoe UI",system-ui,-apple-system,sans-serif; background:var(--bg); color:var(--text); }
  main { width:100%; max-width:560px; background:var(--card); border:1px solid var(--border);
         border-radius:16px; padding:32px; text-align:center; box-shadow:0 10px 30px rgba(0,0,0,.08); }
  .logo svg { width:72px; height:72px; }
  h1 { font-size:1.15rem; margin:16px 0 4px; overflow-wrap:anywhere; }
  h2 { font-size:1rem; margin:0 0 4px; }
  p { margin:0; color:var(--muted); font-size:.9rem; }
  a { color:var(--accent); }
  .boton { display:inline-block; margin-top:24px; padding:12px 28px; border:0; border-radius:10px; cursor:pointer;
           background:var(--accent); color:#fff; text-decoration:none; font:inherit; font-weight:600; }
  .boton:hover { background:var(--accent-hover); }
  ul { list-style:none; margin:24px 0 0; padding:0; text-align:left; }
  li { display:flex; gap:12px; justify-content:space-between; padding:10px 0; border-top:1px solid var(--border); font-size:.95rem; }
  li > :first-child { overflow-wrap:anywhere; min-width:0; }
  li > :last-child { color:var(--muted); white-space:nowrap; }
  li.error > :last-child { color:var(--error); white-space:normal; }
  .hash { margin-top:16px; font-size:.75rem; overflow-wrap:anywhere; }
  section { margin-top:32px; padding-top:24px; border-top:1px solid var(--border); }
  section .boton { margin-top:16px; }
  input[type=file] { position:absolute; opacity:0; width:1px; height:1px; }
  input[type=file]:focus-visible + .boton { outline:3px solid var(--text); outline-offset:2px; }
  footer { margin-top:24px; font-size:.75rem; color:var(--muted); }
</style>
</head>
<body>
<main>
  <div class="logo">{{LOGO}}</div>
{{CUERPO}}
  <footer>{{PIE}}</footer>
</main>
</body>
</html>
""";

    private const string Subida = """
  <section>
    <h2>{{TITULO}}</h2>
    <p>{{DETALLE}}</p>
    <input type="file" id="archivos" multiple>
    <label class="boton" for="archivos">{{BOTON}}</label>
    <ul id="envios" aria-live="polite" data-maximo="{{MAXIMO}}" data-grande="{{GRANDE}}" data-ok="{{OK}}" data-error="{{ERROR}}"></ul>
  </section>
  <script>
    const entrada = document.getElementById('archivos'), lista = document.getElementById('envios'), textos = lista.dataset;
    const cola = []; let ocupado = false;
    entrada.addEventListener('change', () => {
      for (const archivo of entrada.files) {
        const fila = document.createElement('li'), nombre = document.createElement('span'), estado = document.createElement('span');
        nombre.textContent = archivo.name; estado.textContent = '…';
        fila.append(nombre, estado); lista.append(fila);
        cola.push({ archivo, fila, estado });
      }
      entrada.value = ''; siguiente();
    });
    function siguiente() {
      if (ocupado || !cola.length) return;
      const { archivo, fila, estado } = cola.shift();
      const fallo = texto => { fila.className = 'error'; estado.textContent = texto; ocupado = false; siguiente(); };
      ocupado = true;
      if (archivo.size > Number(textos.maximo)) return fallo(textos.grande);
      const peticion = new XMLHttpRequest();
      peticion.open('PUT', encodeURIComponent(archivo.name));
      peticion.upload.onprogress = e => { if (e.lengthComputable && e.total) estado.textContent = Math.floor(e.loaded * 100 / e.total) + ' %'; };
      peticion.onload = () => {
        if (peticion.status !== 201) return fallo(peticion.responseText || textos.error);
        estado.textContent = textos.ok; ocupado = false; siguiente();
      };
      peticion.onerror = () => fallo(textos.error);
      peticion.send(archivo);
    }
    window.addEventListener('beforeunload', e => { if (ocupado) e.preventDefault(); });
  </script>
""";

    /// <param name="maximoSubida">Tamaño máximo por archivo, o null si no se aceptan envíos.</param>
    public static string Generar(ContenidoCompartido contenido, Func<FileInfo, string?> hash, long? maximoSubida, bool ingles)
    {
        string T(string es, string en) => ingles ? en : es;

        StringBuilder cuerpo = new();
        string titulo = contenido.Vacio ? T("Enviar archivos", "Send files") : contenido.Nombre;

        if (contenido.EsArchivoUnico)
        {
            AgregarArchivoUnico(cuerpo, contenido, hash, T);
        }
        else if (!contenido.Vacio)
        {
            AgregarLista(cuerpo, contenido, T);
        }

        if (maximoSubida is long maximo)
        {
            string limite = UtilidadesRed.FormatearTamano(maximo);
            cuerpo.Append(Subida
                .Replace("{{TITULO}}", T("Enviar archivos a este equipo", "Send files to this computer"))
                .Replace("{{DETALLE}}", T($"Hasta {limite} por archivo.", $"Up to {limite} per file."))
                .Replace("{{BOTON}}", T("Elegir archivos", "Choose files"))
                .Replace("{{MAXIMO}}", maximo.ToString(CultureInfo.InvariantCulture))
                .Replace("{{GRANDE}}", T("Demasiado grande", "Too large"))
                .Replace("{{OK}}", T("Enviado", "Sent"))
                .Replace("{{ERROR}}", T("No se pudo enviar", "Could not be sent")));
        }

        // El cuerpo va el último: puede contener nombres de archivo con cualquier texto.
        return Plantilla
            .Replace("{{IDIOMA}}", T("es", "en"))
            .Replace("{{LOGO}}", Logo)
            .Replace("{{FAVICON}}", Uri.EscapeDataString(Logo))
            .Replace("{{PIE}}", T("Servido por HttpServer", "Served by HttpServer"))
            .Replace("{{TITULO}}", WebUtility.HtmlEncode(titulo).Replace("{{", "{&#123;"))
            .Replace("{{CUERPO}}", cuerpo.ToString());
    }

    private static void AgregarArchivoUnico(StringBuilder cuerpo, ContenidoCompartido contenido, Func<FileInfo, string?> hash, Func<string, string, string> t)
    {
        cuerpo.Append($"  <h1>{WebUtility.HtmlEncode(contenido.Nombre)}</h1>\n");
        if (contenido.Listar().FirstOrDefault() is not { Archivo: FileInfo archivo })
        {
            cuerpo.Append($"  <p>{t("El archivo ya no está disponible.", "The file is no longer available.")}</p>\n");
            return;
        }

        string fecha = archivo.LastWriteTime.ToString(t("dd/MM/yyyy HH:mm", "yyyy-MM-dd HH:mm"), CultureInfo.InvariantCulture);
        cuerpo.Append($"  <p>{UtilidadesRed.FormatearTamano(archivo.Length)} · {t("modificado el", "modified on")} {fecha}</p>\n");
        cuerpo.Append($"  <a class=\"boton\" href=\"{Enlace(contenido.Nombre)}\" download>{t("Descargar archivo", "Download file")}</a>\n");
        cuerpo.Append(hash(archivo) is string valor
            ? $"  <p class=\"hash\">SHA-256: {valor}</p>\n"
            : $"  <p class=\"hash\"><a href=\"?sha256\">{t("Calcular SHA-256", "Compute SHA-256")}</a></p>\n");
    }

    private static void AgregarLista(StringBuilder cuerpo, ContenidoCompartido contenido, Func<string, string, string> t)
    {
        int cantidad = 0;
        long total = 0;
        StringBuilder filas = new();
        foreach ((string ruta, FileInfo archivo) in contenido.Listar())
        {
            total += archivo.Length;
            if (++cantidad <= MaximoArchivos)
            {
                filas.Append($"    <li><a href=\"{Enlace(ruta)}\" download>{WebUtility.HtmlEncode(ruta)}</a><span>{UtilidadesRed.FormatearTamano(archivo.Length)}</span></li>\n");
            }
        }

        cuerpo.Append($"  <h1>{WebUtility.HtmlEncode(contenido.Nombre)}</h1>\n");
        cuerpo.Append($"  <p>{cantidad} {(cantidad == 1 ? t("archivo", "file") : t("archivos", "files"))} · {UtilidadesRed.FormatearTamano(total)}</p>\n");
        cuerpo.Append($"  <a class=\"boton\" href=\"?zip\" download>{t("Descargar todo (ZIP)", "Download all (ZIP)")}</a>\n");
        cuerpo.Append("  <ul>\n").Append(filas).Append("  </ul>\n");
        if (cantidad > MaximoArchivos)
        {
            cuerpo.Append($"  <p>{t($"Se muestran los primeros {MaximoArchivos}. El ZIP los incluye todos.", $"Showing the first {MaximoArchivos}. The ZIP includes all of them.")}</p>\n");
        }
        cuerpo.Append("  <p class=\"hash\"><a href=\"?sha256\">SHA-256</a></p>\n");
    }

    // «./» evita que un nombre como «a:b» se interprete como otro protocolo.
    private static string Enlace(string rutaPublica) => "./" + string.Join('/', rutaPublica.Split('/').Select(Uri.EscapeDataString));
}
