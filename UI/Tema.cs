using System.Runtime.InteropServices;

namespace HttpServer.UI;

/// <summary>Colores de la ventana en uno de los temas.</summary>
internal sealed record Paleta
{
    public required bool Oscura { get; init; }

    // Superficies
    public required Color Fondo { get; init; }
    public required Color Tarjeta { get; init; }
    public required Color Campo { get; init; }
    public required Color Resaltado { get; init; }
    public required Color Borde { get; init; }
    public required Color BordeControl { get; init; }

    // Textos
    public required Color Texto { get; init; }
    public required Color TextoSecundario { get; init; }
    public required Color TextoDesactivado { get; init; }

    // Botón principal, casillas y selección
    public required Color Acento { get; init; }
    public required Color AcentoResaltado { get; init; }
    public required Color SobreAcento { get; init; }

    // Estado y registro
    public required Color Info { get; init; }
    public required Color Peticion { get; init; }
    public required Color Exito { get; init; }
    public required Color Advertencia { get; init; }
    public required Color Error { get; init; }

    /// <summary>Colores con los que se escribe el registro, siempre en el mismo orden.</summary>
    public Color[] Registro => [Texto, TextoSecundario, Info, Peticion, Exito, Advertencia, Error];
}

/// <summary>
/// Tema claro u oscuro de la aplicación. Con el contraste alto de Windows se usan los colores del sistema.
/// </summary>
internal static class Tema
{
    public const string Claro = "claro";
    public const string Oscuro = "oscuro";

    private const int AtributoModoOscuro = 20;
    private const int AtributoColorTitulo = 35;
    private const int ColorPorDefecto = -1;

    private static readonly Paleta PaletaClara = new()
    {
        Oscura = false,
        Fondo = Hex(0xF3F5F8),
        Tarjeta = Hex(0xFFFFFF),
        Campo = Hex(0xF8FAFC),
        Resaltado = Hex(0xEAEEF4),
        Borde = Hex(0xD9DFE7),
        BordeControl = Hex(0x7F8B9C),
        Texto = Hex(0x1A2230),
        TextoSecundario = Hex(0x5B6678),
        TextoDesactivado = Hex(0x98A2B1),
        Acento = Hex(0x2563EB),
        AcentoResaltado = Hex(0x1D4ED8),
        SobreAcento = Color.White,
        Info = Hex(0x1D5FD1),
        Peticion = Hex(0x744DA9),
        Exito = Hex(0x107C10),
        Advertencia = Hex(0x9D5D00),
        Error = Hex(0xC42B1C)
    };

    private static readonly Paleta PaletaOscura = new()
    {
        Oscura = true,
        Fondo = Hex(0x0F1420),
        Tarjeta = Hex(0x171E2C),
        Campo = Hex(0x101623),
        Resaltado = Hex(0x232D3F),
        Borde = Hex(0x2B3546),
        BordeControl = Hex(0x718097),
        Texto = Hex(0xE5E9F0),
        TextoSecundario = Hex(0x9AA6B8),
        TextoDesactivado = Hex(0x647086),
        Acento = Hex(0x2563EB),
        AcentoResaltado = Hex(0x3B74F0),
        SobreAcento = Color.White,
        Info = Hex(0x6CB0FF),
        Peticion = Hex(0xC4A1F5),
        Exito = Hex(0x5CCB7A),
        Advertencia = Hex(0xF0B252),
        Error = Hex(0xFF8A80)
    };

    public static Paleta Actual { get; private set; } = PaletaClara;

    /// <summary>Elige el tema: «claro», «oscuro» o cualquier otro valor para usar el de Windows.</summary>
    public static void Elegir(string? tema)
    {
        Actual = SystemInformation.HighContrast ? CrearContrasteAlto()
            : tema == Oscuro || (tema != Claro && Application.SystemColorMode == SystemColorMode.Dark) ? PaletaOscura
            : PaletaClara;
        ToolStripManager.Renderer = new DibujanteMenus();
    }

    /// <summary>Pone los colores del tema en la ventana y en todo lo que contiene.</summary>
    public static void Aplicar(Form ventana)
    {
        ventana.BackColor = Actual.Fondo;
        ventana.ForeColor = Actual.Texto;

        int oscuro = Actual.Oscura ? 1 : 0;
        int titulo = SystemInformation.HighContrast ? ColorPorDefecto : ColorTranslator.ToWin32(Actual.Fondo);
        // Las versiones de Windows que no conocen estos atributos los ignoran.
        _ = DwmSetWindowAttribute(ventana.Handle, AtributoModoOscuro, ref oscuro, sizeof(int));
        _ = DwmSetWindowAttribute(ventana.Handle, AtributoColorTitulo, ref titulo, sizeof(int));

        AplicarHijos(ventana);
        ventana.Invalidate(invalidateChildren: true);
    }

    /// <summary>Barras de desplazamiento claras u oscuras en un control de Windows.</summary>
    public static void AplicarBarras(IntPtr identificador) =>
        _ = SetWindowTheme(identificador, Actual.Oscura ? "DarkMode_Explorer" : "Explorer", null);

    /// <summary>Mezcla dos colores; con <paramref name="parte"/> 0 queda el fondo y con 1 el color.</summary>
    public static Color Mezclar(Color fondo, Color color, float parte) => Color.FromArgb(
        (int)(fondo.R + (color.R - fondo.R) * parte),
        (int)(fondo.G + (color.G - fondo.G) * parte),
        (int)(fondo.B + (color.B - fondo.B) * parte));

    private static void AplicarHijos(Control padre)
    {
        foreach (Control control in padre.Controls)
        {
            switch (control)
            {
                case Tarjeta or TabPage:
                    control.BackColor = Actual.Tarjeta;
                    break;
                case MarcoCampo:
                    control.BackColor = Actual.Campo;
                    break;
                case TextBoxBase or ListView or ComboBox:
                    control.BackColor = Actual.Campo;
                    if (control is not RichTextBox)
                    {
                        // En un RichTextBox cambiaría el color de todo lo ya escrito.
                        control.ForeColor = Actual.Texto;
                    }
                    if (control is not ComboBox)
                    {
                        AplicarBarras(control.Handle);
                    }
                    break;
            }

            AplicarHijos(control);
        }
    }

    private static Paleta CrearContrasteAlto() => new()
    {
        Oscura = SystemColors.Window.GetBrightness() < 0.5f,
        Fondo = SystemColors.Window,
        Tarjeta = SystemColors.Window,
        Campo = SystemColors.Window,
        Resaltado = SystemColors.Window,
        Borde = SystemColors.WindowText,
        BordeControl = SystemColors.WindowText,
        Texto = SystemColors.WindowText,
        TextoSecundario = SystemColors.WindowText,
        TextoDesactivado = SystemColors.GrayText,
        Acento = SystemColors.Highlight,
        AcentoResaltado = SystemColors.Highlight,
        SobreAcento = SystemColors.HighlightText,
        Info = SystemColors.WindowText,
        Peticion = SystemColors.WindowText,
        Exito = SystemColors.WindowText,
        Advertencia = SystemColors.WindowText,
        Error = SystemColors.WindowText
    };

    private static Color Hex(int rgb) => Color.FromArgb(255, Color.FromArgb(rgb));

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr ventana, int atributo, ref int valor, int tamano);

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr ventana, string? aplicacion, string? clases);
}
