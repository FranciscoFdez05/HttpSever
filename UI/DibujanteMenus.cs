using System.Runtime.InteropServices;

namespace HttpServer.UI;

/// <summary>
/// Dibuja los menús y la barra de estado con los colores del tema. Los menús tienen el mismo
/// aspecto que las listas de <see cref="Desplegable"/>.
/// </summary>
internal sealed class DibujanteMenus : ToolStripProfessionalRenderer
{
    private const int AtributoEsquinas = 33;
    private const int AtributoColorBorde = 34;
    private const int EsquinasRedondeadas = 2;

    public DibujanteMenus() : base(new Colores())
    {
        RoundedEdges = false;
    }

    /// <summary>Da a un menú y a sus submenús el espaciado y las esquinas de las listas desplegables.</summary>
    public static void Preparar(ToolStripDropDownMenu menu)
    {
        ToolStripMenuItem[] opciones = [.. menu.Items.OfType<ToolStripMenuItem>()];
        // Sin opciones que marcar no se reserva la columna de la izquierda.
        menu.ShowImageMargin = false;
        menu.ShowCheckMargin = opciones.Any(o => o.CheckOnClick || o.Tag is string);
        menu.Opening += (_, _) => Redondear(menu);

        foreach (ToolStripMenuItem opcion in opciones)
        {
            int vertical = menu.LogicalToDeviceUnits(5);
            opcion.Padding = new Padding(0, vertical, 0, vertical);
            if (opcion.HasDropDownItems && opcion.DropDown is ToolStripDropDownMenu submenu)
            {
                Preparar(submenu);
            }
        }

        // Con los 2 píxeles que ya deja el menú, el resaltado queda a la misma distancia de todos los bordes.
        int extremo = menu.LogicalToDeviceUnits(2);
        menu.Items[0].Margin = new Padding(0, extremo, 0, 0);
        menu.Items[^1].Margin = new Padding(0, 0, 0, extremo);
    }

    private static void Redondear(ToolStripDropDownMenu menu)
    {
        int esquinas = EsquinasRedondeadas;
        int color = ColorTranslator.ToWin32(Tema.Actual.Borde);
        // Antes de Windows 11 no existen estos atributos y las esquinas quedan rectas.
        _ = DwmSetWindowAttribute(menu.Handle, AtributoEsquinas, ref esquinas, sizeof(int));
        _ = DwmSetWindowAttribute(menu.Handle, AtributoColorBorde, ref color, sizeof(int));
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        if (e.ToolStrip is not ToolStripDropDown menu)
        {
            base.OnRenderMenuItemBackground(e);
            return;
        }

        if (Resaltada(e.Item))
        {
            Color relleno = SystemInformation.HighContrast ? Tema.Actual.Acento : Tema.Actual.Resaltado;
            int margen = menu.LogicalToDeviceUnits(4);
            Rectangle area = new(margen - e.Item.Bounds.X, 0, menu.Width - margen * 2, e.Item.Height);
            Dibujo.Caja(e.Graphics, menu, area, relleno, relleno, 4);
        }
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        // La versión de la barra de estado y los atajos son datos secundarios; los enlaces los colorea su etiqueta.
        bool atajo = e.Item is ToolStripMenuItem opcion && e.Text != opcion.Text;
        e.TextColor = !e.Item.Enabled ? Tema.Actual.TextoDesactivado
            : SobreAcento(e.Item) ? Tema.Actual.SobreAcento
            : atajo || e.Item is ToolStripStatusLabel ? Tema.Actual.TextoSecundario
            : e.Item is ToolStripMenuItem { Checked: true } ? Tema.Actual.Info
            : Tema.Actual.Texto;
        if (!e.Item.IsOnDropDown)
        {
            base.OnRenderItemText(e);
            return;
        }

        // Windows Forms deja el texto algo alto y no usa el color del tema en las opciones desactivadas.
        Rectangle zona = new(e.TextRectangle.X, 0, e.TextRectangle.Width, e.Item.Height);
        TextFormatFlags formato = (e.TextFormat & ~TextFormatFlags.Bottom) | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
        TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, zona, e.TextColor, formato);
    }

    protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
    {
        if (e.Item is ToolStripMenuItem && e.Item.Owner is ToolStrip menu)
        {
            Color color = SobreAcento(e.Item) ? Tema.Actual.SobreAcento : Tema.Actual.TextoSecundario;
            Dibujo.FlechaSubmenu(e.Graphics, menu, e.ArrowRectangle, color);
            return;
        }

        e.ArrowColor = Tema.Actual.TextoSecundario;
        base.OnRenderArrow(e);
    }

    protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
    {
        if (e.ToolStrip is not ToolStrip menu)
        {
            return;
        }

        int lado = menu.LogicalToDeviceUnits(12);
        Rectangle zona = e.ImageRectangle;
        Rectangle marca = new(zona.X + (zona.Width - lado) / 2, (e.Item.Height - lado) / 2, lado, lado);
        Dibujo.Marca(e.Graphics, menu, marca, SobreAcento(e.Item) ? Tema.Actual.SobreAcento : Tema.Actual.Info);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        if (e.Vertical || e.ToolStrip is not ToolStripDropDown menu)
        {
            base.OnRenderSeparator(e);
            return;
        }

        int margen = menu.LogicalToDeviceUnits(12);
        int y = e.Item.Height / 2;
        using Pen linea = new(Tema.Actual.Borde);
        e.Graphics.DrawLine(linea, margen - e.Item.Bounds.X, y, menu.Width - margen - e.Item.Bounds.X - 1, y);
    }

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        if (e.ToolStrip is StatusStrip)
        {
            using Pen linea = new(Tema.Actual.Borde);
            e.Graphics.DrawLine(linea, 0, 0, e.ToolStrip.Width, 0);
            return;
        }

        base.OnRenderToolStripBorder(e);
    }

    // Una opción con el submenú abierto sigue resaltada.
    private static bool Resaltada(ToolStripItem opcion) => opcion.Enabled && (opcion.Selected || opcion.Pressed);

    // Con contraste alto el resaltado suave no se distinguiría del fondo.
    private static bool SobreAcento(ToolStripItem opcion) =>
        SystemInformation.HighContrast && opcion.IsOnDropDown && Resaltada(opcion);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr ventana, int atributo, ref int valor, int tamano);

    private sealed class Colores : ProfessionalColorTable
    {
        private readonly Paleta paleta = Tema.Actual;

        public Colores()
        {
            UseSystemColors = false;
        }

        // Con contraste alto el resaltado coincide con el fondo: ahí lo distingue el borde.
        public override Color MenuItemSelected => paleta.Resaltado;
        public override Color MenuItemSelectedGradientBegin => paleta.Resaltado;
        public override Color MenuItemSelectedGradientEnd => paleta.Resaltado;
        public override Color MenuItemPressedGradientBegin => paleta.Resaltado;
        public override Color MenuItemPressedGradientMiddle => paleta.Resaltado;
        public override Color MenuItemPressedGradientEnd => paleta.Resaltado;
        public override Color MenuItemBorder => SystemInformation.HighContrast ? paleta.Borde : paleta.Resaltado;
        public override Color ButtonSelectedGradientBegin => paleta.Resaltado;
        public override Color ButtonSelectedGradientMiddle => paleta.Resaltado;
        public override Color ButtonSelectedGradientEnd => paleta.Resaltado;
        public override Color ButtonSelectedBorder => MenuItemBorder;
        public override Color ButtonPressedGradientBegin => paleta.Resaltado;
        public override Color ButtonPressedGradientMiddle => paleta.Resaltado;
        public override Color ButtonPressedGradientEnd => paleta.Resaltado;
        public override Color ToolStripDropDownBackground => paleta.Tarjeta;
        public override Color ImageMarginGradientBegin => paleta.Tarjeta;
        public override Color ImageMarginGradientMiddle => paleta.Tarjeta;
        public override Color ImageMarginGradientEnd => paleta.Tarjeta;
        public override Color MenuBorder => paleta.Borde;
        public override Color SeparatorDark => paleta.Borde;
        public override Color SeparatorLight => paleta.Tarjeta;
        public override Color StatusStripGradientBegin => paleta.Fondo;
        public override Color StatusStripGradientEnd => paleta.Fondo;
    }
}
