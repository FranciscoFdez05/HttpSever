using System.Text.Json;

namespace HttpServer.Core;

/// <summary>
/// Preferencias del usuario que se conservan entre ejecuciones
/// (%AppData%\HttpServer\configuracion.json).
/// </summary>
public sealed class Configuracion
{
    private static readonly JsonSerializerOptions OpcionesJson = new() { WriteIndented = true };

    private static readonly string Ruta = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HttpServer", "configuracion.json");

    /// <summary>Puerto por defecto y primero que se prueba al elegirlo automáticamente.</summary>
    public const int PuertoBase = 8888;

    private const int PuertoBaseAnterior = 8080;
    private const int FormatoActual = 1;

    /// <summary>Versión del archivo de preferencias; 0 en los que no la incluyen.</summary>
    public int Formato { get; set; }

    /// <summary>Puerto escrito a mano; se conserva aunque se use el automático.</summary>
    public int Puerto { get; set; } = PuertoBase;

    public bool PuertoAutomatico { get; set; }

    public TipoComando TipoComando { get; set; } = TipoComando.Wget;

    public string? UltimaDireccion { get; set; }

    public string? UltimaCarpeta { get; set; }

    public bool UsarClave { get; set; }

    public bool DetenerTrasDescarga { get; set; }

    /// <summary>Minutos tras los que se detiene el servidor; 0 para no limitarlo.</summary>
    public int LimiteMinutos { get; set; }

    public string? CarpetaRecepcion { get; set; }

    /// <summary>"es", "en" o null para usar el idioma del sistema.</summary>
    public string? Idioma { get; set; }

    /// <summary>"claro", "oscuro" o null para usar el tema de Windows.</summary>
    public string? Tema { get; set; }

    public bool BuscarActualizaciones { get; set; } = true;

    public static Configuracion Cargar()
    {
        try
        {
            if (File.Exists(Ruta))
            {
                Configuracion guardada = JsonSerializer.Deserialize<Configuracion>(File.ReadAllText(Ruta), OpcionesJson) ?? new Configuracion();

                // Las versiones anteriores guardaban su puerto por defecto aunque no se hubiera cambiado.
                if (guardada.Formato < FormatoActual && guardada.Puerto == PuertoBaseAnterior)
                {
                    guardada.Puerto = PuertoBase;
                }

                return guardada;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Configuración ilegible: se usan los valores por defecto.
        }

        return new Configuracion();
    }

    public void Guardar()
    {
        Formato = FormatoActual;

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Ruta)!);

            // Se escribe aparte y se reemplaza, para no dejar el archivo a medias si algo falla.
            string temporal = Ruta + ".tmp";
            File.WriteAllText(temporal, JsonSerializer.Serialize(this, OpcionesJson));
            File.Move(temporal, Ruta, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // No poder guardar preferencias no debe impedir cerrar la aplicación.
        }
    }
}
