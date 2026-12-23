namespace HttpServer.UI;

/// <summary>
/// Colores de estado y del registro. El resto de la ventana usa los colores nativos de Windows.
/// </summary>
internal static class Tema
{
    private static readonly Color Exito = Color.FromArgb(16, 124, 16);
    private static readonly Color Advertencia = Color.FromArgb(157, 93, 0);
    private static readonly Color Error = Color.FromArgb(196, 43, 28);

    // Indicador de estado
    public static readonly Color EstadoActivo = Exito;
    public static readonly Color EstadoDetenido = SystemColors.GrayText;
    public static readonly Color EstadoTransicion = Advertencia;

    // Registro (sobre fondo claro)
    public static readonly Color RegistroTexto = SystemColors.WindowText;
    public static readonly Color RegistroFecha = SystemColors.GrayText;
    public static readonly Color RegistroInfo = Color.FromArgb(0, 95, 184);
    public static readonly Color RegistroPeticion = Color.FromArgb(116, 77, 169);
    public static readonly Color RegistroExito = Exito;
    public static readonly Color RegistroAdvertencia = Advertencia;
    public static readonly Color RegistroError = Error;
}
