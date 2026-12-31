using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace HttpServer.UI;

// Controles estándar de Windows Forms dibujados con los colores del tema. Conservan el
// comportamiento original: teclado, lectores de pantalla y eventos.

/// <summary>Medidas y dibujo comunes.</summary>
internal static class Dibujo
{
    public const int Radio = 6;

    public static void Caja(Graphics g, Control control, Rectangle area, Color relleno, Color borde, int radio = Radio)
    {
        SmoothingMode anterior = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        area.Width--;
        area.Height--;
        int diametro = control.LogicalToDeviceUnits(radio * 2);
        using SolidBrush brocha = new(relleno);
        using Pen lapiz = new(borde);
        g.FillRoundedRectangle(brocha, area, new Size(diametro, diametro));
        g.DrawRoundedRectangle(lapiz, area, new Size(diametro, diametro));
        g.SmoothingMode = anterior;
    }

    /// <summary>Marca de la opción elegida.</summary>
    public static void Marca(Graphics g, Control control, Rectangle area, Color color)
    {
        SmoothingMode anterior = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using Pen lapiz = new(color, control.LogicalToDeviceUnits(1) * 1.6f);
        g.DrawLines(lapiz,
        [
            new PointF(area.X + area.Width * 0.08f, area.Y + area.Height * 0.52f),
            new PointF(area.X + area.Width * 0.38f, area.Y + area.Height * 0.80f),
            new PointF(area.X + area.Width * 0.92f, area.Y + area.Height * 0.20f)
        ]);
        g.SmoothingMode = anterior;
    }

    /// <summary>Flecha de las listas desplegables.</summary>
    public static void Flecha(Graphics g, Control control, Rectangle area, Color color)
    {
        int ancho = control.LogicalToDeviceUnits(4);
        int x = area.X + area.Width / 2;
        int y = area.Y + area.Height / 2 - ancho / 2;
        SmoothingMode anterior = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using Pen lapiz = new(color, control.LogicalToDeviceUnits(1) * 1.4f);
        g.DrawLines(lapiz, [new Point(x - ancho, y), new Point(x, y + ancho), new Point(x + ancho, y)]);
        g.SmoothingMode = anterior;
    }

    /// <summary>Flecha de las opciones de menú que abren un submenú.</summary>
    public static void FlechaSubmenu(Graphics g, Control control, Rectangle area, Color color)
    {
        int alto = control.LogicalToDeviceUnits(4);
        int x = area.X + (area.Width - alto) / 2;
        int y = area.Y + area.Height / 2;
        SmoothingMode anterior = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using Pen lapiz = new(color, control.LogicalToDeviceUnits(1) * 1.4f);
        g.DrawLines(lapiz, [new Point(x, y - alto), new Point(x + alto, y), new Point(x, y + alto)]);
        g.SmoothingMode = anterior;
    }
}

internal enum EstiloBoton
{
    Normal,
    Principal,
    Peligro,

    /// <summary>Sin borde, con un glifo de la fuente de iconos de Windows.</summary>
    Icono
}

[DesignerCategory("Code")]
internal sealed class Boton : Button
{
    private bool encima;
    private bool pulsado;

    [DefaultValue(EstiloBoton.Normal)]
    public EstiloBoton Estilo { get; set; }

    protected override void OnMouseEnter(EventArgs e)
    {
        encima = true;
        base.OnMouseEnter(e);
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        encima = false;
        base.OnMouseLeave(e);
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        pulsado = e.Button == MouseButtons.Left;
        base.OnMouseDown(e);
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        pulsado = false;
        base.OnMouseUp(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Paleta p = Tema.Actual;
        Color exterior = Parent?.BackColor ?? p.Fondo;
        e.Graphics.Clear(exterior);

        // En oscuro, tonos apagados sobre la tarjeta. El contraste alto conserva los colores del sistema.
        bool apagado = p.Oscura && !SystemInformation.HighContrast;

        (Color fondo, Color borde, Color texto) = (Estilo, Enabled) switch
        {
            (EstiloBoton.Icono, _) => (encima ? p.Resaltado : exterior, encima ? p.Borde : exterior, p.Texto),
            (_, false) => (Tema.Mezclar(p.Tarjeta, p.Resaltado, 0.5f), p.Borde, p.TextoDesactivado),
            (EstiloBoton.Principal, _) when apagado =>
                (Tema.Mezclar(p.Tarjeta, p.Acento, encima ? 0.60f : 0.45f), Tema.Mezclar(p.Tarjeta, p.Acento, encima ? 0.95f : 0.75f), p.Texto),
            (EstiloBoton.Peligro, _) when apagado =>
                (Tema.Mezclar(p.Tarjeta, p.Error, encima ? 0.20f : 0.12f), Tema.Mezclar(p.Tarjeta, p.Error, encima ? 0.60f : 0.40f), p.Error),
            (EstiloBoton.Normal, _) when apagado =>
                (encima ? Tema.Mezclar(p.Resaltado, p.BordeControl, 0.20f) : p.Resaltado, Tema.Mezclar(p.Borde, p.BordeControl, encima ? 0.60f : 0.25f), p.Texto),
            (EstiloBoton.Principal, _) => encima ? (p.AcentoResaltado, p.AcentoResaltado, p.SobreAcento) : (p.Acento, p.Acento, p.SobreAcento),
            (EstiloBoton.Peligro, _) => (Tema.Mezclar(p.Tarjeta, p.Error, encima ? 0.16f : 0.06f), p.Error, p.Error),
            _ => (encima ? p.Resaltado : p.Tarjeta, encima ? p.BordeControl : p.Borde, p.Texto)
        };

        if (pulsado && encima && Enabled)
        {
            fondo = Tema.Mezclar(fondo, p.Oscura ? Color.White : Color.Black, 0.08f);
        }

        Dibujo.Caja(e.Graphics, this, ClientRectangle, fondo, borde);
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, texto,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

        if (Focused && ShowFocusCues)
        {
            Rectangle foco = Rectangle.Inflate(ClientRectangle, -LogicalToDeviceUnits(2), -LogicalToDeviceUnits(2));
            Dibujo.Caja(e.Graphics, this, foco, Color.Transparent, texto, Dibujo.Radio - 2);
        }
    }
}

[DesignerCategory("Code")]
internal sealed class Casilla : CheckBox
{
    private const int Lado = 16;
    private const int Separacion = 7;

    private bool encima;

    public override Size GetPreferredSize(Size proposedSize)
    {
        Size texto = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding);
        return new Size(
            texto.Width + LogicalToDeviceUnits(Lado + Separacion + 3),
            Math.Max(texto.Height, LogicalToDeviceUnits(Lado)) + LogicalToDeviceUnits(4));
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        encima = true;
        base.OnMouseEnter(e);
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        encima = false;
        base.OnMouseLeave(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Paleta p = Tema.Actual;
        Graphics g = e.Graphics;
        g.Clear(Parent?.BackColor ?? p.Tarjeta);

        int lado = LogicalToDeviceUnits(Lado);
        Rectangle caja = new(0, (Height - lado) / 2, lado, lado);
        Color relleno = !Checked ? encima && Enabled ? p.Resaltado : p.Campo : Enabled ? p.Acento : p.TextoDesactivado;
        Color borde = Checked ? relleno : Enabled ? p.BordeControl : p.Borde;
        Dibujo.Caja(g, this, caja, relleno, borde, 3);

        if (Checked)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using Pen marca = new(Enabled ? p.SobreAcento : p.Tarjeta, lado / 9f);
            g.DrawLines(marca,
            [
                new PointF(caja.X + lado * 0.24f, caja.Y + lado * 0.50f),
                new PointF(caja.X + lado * 0.42f, caja.Y + lado * 0.67f),
                new PointF(caja.X + lado * 0.74f, caja.Y + lado * 0.31f)
            ]);
            g.SmoothingMode = SmoothingMode.Default;
        }

        int x = lado + LogicalToDeviceUnits(Separacion);
        Rectangle texto = new(x, 0, Width - x, Height);
        TextRenderer.DrawText(g, Text, Font, texto, Enabled ? p.Texto : p.TextoDesactivado,
            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

        if (Focused && ShowFocusCues)
        {
            ControlPaint.DrawFocusRectangle(g, new Rectangle(x - 2, 1, Width - x + 2, Height - 2), p.Texto, p.Tarjeta);
        }
    }
}

[DesignerCategory("Code")]
internal sealed class Desplegable : ComboBox
{
    private const int AsignarAltoOpcion = 0x0153;

    private readonly ListaDesplegable lista;
    private bool encima;

    // Con la lista abierta, SelectedIndex devuelve la opción que está bajo el cursor, no la elegida.
    private int elegida = -1;

    public Desplegable()
    {
        lista = new ListaDesplegable(this);
        MaxDropDownItems = 12;
        DropDownStyle = ComboBoxStyle.DropDownList;
        DrawMode = DrawMode.OwnerDrawFixed;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        // La altura tiene que conocerse antes de repartir el espacio de la ventana.
        AjustarAltura();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AjustarAltura();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        AjustarAltura();
    }

    protected override void OnDropDown(EventArgs e)
    {
        InfoCombo info = new() { Tamano = Marshal.SizeOf<InfoCombo>() };
        if (GetComboBoxInfo(Handle, ref info))
        {
            SendMessage(Handle, AsignarAltoOpcion, 0, lista.AltoOpcion);
            lista.Preparar(info.Lista);
        }

        base.OnDropDown(e);
        elegida = SelectedIndex;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        encima = true;
        base.OnMouseEnter(e);
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        encima = false;
        base.OnMouseLeave(e);
        Invalidate();
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }

    protected override void OnSelectedIndexChanged(EventArgs e)
    {
        elegida = SelectedIndex;
        base.OnSelectedIndexChanged(e);
        Invalidate();
        lista.Redibujar();
    }

    protected override void OnDropDownClosed(EventArgs e)
    {
        base.OnDropDownClosed(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Paleta p = Tema.Actual;
        e.Graphics.Clear(Parent?.BackColor ?? p.Tarjeta);
        Color borde = !Enabled ? p.Borde : Focused ? p.Acento : encima ? p.BordeControl : p.Borde;
        Dibujo.Caja(e.Graphics, this, ClientRectangle, encima && Enabled ? p.Resaltado : p.Campo, borde);

        int margen = LogicalToDeviceUnits(8);
        int flecha = LogicalToDeviceUnits(26);
        int indice = DroppedDown ? elegida : SelectedIndex;
        object? opcion = indice >= 0 && indice < Items.Count ? Items[indice] : null;
        Rectangle texto = new(margen, 0, Width - margen - flecha, Height);
        TextRenderer.DrawText(e.Graphics, GetItemText(opcion), Font, texto, Enabled ? p.Texto : p.TextoDesactivado,
            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        Dibujo.Flecha(e.Graphics, this, new Rectangle(Width - flecha, 0, flecha, Height), Enabled ? p.TextoSecundario : p.TextoDesactivado);
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0)
        {
            return;
        }

        Paleta p = Tema.Actual;
        bool resaltada = (e.State & DrawItemState.Selected) != 0;
        bool marcada = e.Index == elegida;

        using SolidBrush fondo = new(p.Tarjeta);
        e.Graphics.FillRectangle(fondo, e.Bounds);
        Color texto = marcada ? p.Info : p.Texto;
        if (resaltada)
        {
            // Con contraste alto el resaltado suave no se distinguiría del fondo.
            Color relleno = SystemInformation.HighContrast ? p.Acento : p.Resaltado;
            texto = SystemInformation.HighContrast ? p.SobreAcento : texto;
            Rectangle area = Rectangle.Inflate(e.Bounds, 0, -LogicalToDeviceUnits(1));
            Dibujo.Caja(e.Graphics, this, area, relleno, relleno, 4);
        }

        int margen = LogicalToDeviceUnits(8);
        int marca = LogicalToDeviceUnits(12);
        Rectangle zona = new(e.Bounds.X + margen, e.Bounds.Y, e.Bounds.Width - margen * 3 - marca, e.Bounds.Height);
        TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, zona, texto,
            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        if (marcada)
        {
            Dibujo.Marca(e.Graphics, this, new Rectangle(e.Bounds.Right - margen - marca, e.Bounds.Y + (e.Bounds.Height - marca) / 2, marca, marca), texto);
        }
    }

    // Con el borde que añade Windows queda a la misma altura que los botones.
    private void AjustarAltura() => ItemHeight = LogicalToDeviceUnits(24);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr ventana, int mensaje, IntPtr parametro, IntPtr valor);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetComboBoxInfo(IntPtr combo, ref InfoCombo info);

    [StructLayout(LayoutKind.Sequential)]
    private struct InfoCombo
    {
        public int Tamano;
        public Rectangle Texto;
        public Rectangle Boton;
        public int EstadoBoton;
        public IntPtr Combo;
        public IntPtr Elemento;
        public IntPtr Lista;
    }
}

/// <summary>Borde redondeado para un campo de texto, que queda centrado dentro.</summary>
[DesignerCategory("Code")]
internal sealed class MarcoCampo : Panel
{
    public MarcoCampo()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        if (e.Control is Control campo)
        {
            campo.GotFocus += (_, _) => Invalidate();
            campo.LostFocus += (_, _) => Invalidate();
        }
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        if (Controls.Count > 0)
        {
            Control campo = Controls[0];
            int margen = LogicalToDeviceUnits(8);
            campo.SetBounds(margen, (Height - campo.Height) / 2, Math.Max(0, Width - margen * 2), campo.Height);
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (Controls.Count > 0)
        {
            Controls[0].Focus();
        }
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Paleta p = Tema.Actual;
        bool activo = Controls.Count > 0 && Controls[0].Focused;
        e.Graphics.Clear(Parent?.BackColor ?? p.Tarjeta);
        Dibujo.Caja(e.Graphics, this, ClientRectangle, p.Campo, activo ? p.Acento : p.Borde);
    }
}

/// <summary>Panel con el fondo de los campos y las esquinas redondeadas. El relleno deja libres las esquinas.</summary>
[DesignerCategory("Code")]
internal sealed class PanelRedondeado : Panel
{
    public PanelRedondeado()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Paleta p = Tema.Actual;
        e.Graphics.Clear(Parent?.BackColor ?? p.Tarjeta);
        Dibujo.Caja(e.Graphics, this, ClientRectangle, p.Campo, p.Borde);
    }
}

/// <summary>
/// Campo con un texto de ayuda mientras está vacío. El de Windows usa un gris fijo que no se lee en el tema oscuro.
/// </summary>
[DesignerCategory("Code")]
internal sealed class CampoTexto : TextBox
{
    private const int MensajePintar = 0x000F;

    private string ayuda = string.Empty;

    [DefaultValue("")]
    public string Ayuda
    {
        get => ayuda;
        set
        {
            ayuda = value;
            AccessibleDescription = value;
            Invalidate();
        }
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg == MensajePintar && TextLength == 0 && ayuda.Length > 0)
        {
            using Graphics g = CreateGraphics();
            TextRenderer.DrawText(g, ayuda, Font, ClientRectangle, Tema.Actual.TextoSecundario, BackColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
    }
}

/// <summary>Grupo de controles sobre una superficie redondeada, con el título dentro.</summary>
[DesignerCategory("Code")]
internal sealed class Tarjeta : GroupBox
{
    private Font? fuenteTitulo;

    public Tarjeta()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnFontChanged(EventArgs e)
    {
        fuenteTitulo?.Dispose();
        fuenteTitulo = null;
        base.OnFontChanged(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Paleta p = Tema.Actual;
        e.Graphics.Clear(Parent?.BackColor ?? p.Fondo);
        Dibujo.Caja(e.Graphics, this, ClientRectangle, p.Tarjeta, p.Borde, 8);
        fuenteTitulo ??= new Font(Font, FontStyle.Bold);
        TextRenderer.DrawText(e.Graphics, Text, fuenteTitulo, new Point(Padding.Left + LogicalToDeviceUnits(3), LogicalToDeviceUnits(9)),
            p.Texto, TextFormatFlags.NoPadding);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            fuenteTitulo?.Dispose();
        }
        base.Dispose(disposing);
    }
}

/// <summary>Estado del servidor: un punto y un texto del color de <see cref="Control.ForeColor"/>.</summary>
[DesignerCategory("Code")]
internal sealed class IndicadorEstado : Label
{
    public override Size GetPreferredSize(Size proposedSize)
    {
        Size texto = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding);
        return new Size(texto.Width + LogicalToDeviceUnits(36), texto.Height + LogicalToDeviceUnits(10));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Color exterior = Parent?.BackColor ?? Tema.Actual.Fondo;
        e.Graphics.Clear(exterior);
        Dibujo.Caja(e.Graphics, this, ClientRectangle, Tema.Mezclar(exterior, ForeColor, 0.10f), Tema.Mezclar(exterior, ForeColor, 0.35f), 12);

        int punto = LogicalToDeviceUnits(8);
        int margen = LogicalToDeviceUnits(11);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using SolidBrush brocha = new(ForeColor);
        e.Graphics.FillEllipse(brocha, margen, (Height - punto) / 2f, punto, punto);

        int x = margen + punto + LogicalToDeviceUnits(6);
        TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(x, 0, Width - x, Height), ForeColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
    }
}

/// <summary>Pestañas planas, con una línea bajo la elegida.</summary>
[DesignerCategory("Code")]
internal sealed class Pestanas : TabControl
{
    private const int MensajeFuente = 0x0030;

    private IntPtr fuente;

    public Pestanas()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        PasarFuente();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        PasarFuente();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Paleta p = Tema.Actual;
        e.Graphics.Clear(Parent?.BackColor ?? p.Fondo);
        if (TabCount == 0)
        {
            return;
        }

        int arriba = GetTabRect(0).Bottom;
        Dibujo.Caja(e.Graphics, this, new Rectangle(0, arriba, Width, Height - arriba), p.Tarjeta, p.Borde, 8);

        for (int i = 0; i < TabCount; i++)
        {
            Rectangle area = GetTabRect(i);
            bool elegida = i == SelectedIndex;
            TextRenderer.DrawText(e.Graphics, TabPages[i].Text, Font, area, elegida ? p.Texto : p.TextoSecundario,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            if (elegida)
            {
                int grosor = LogicalToDeviceUnits(2);
                int margen = LogicalToDeviceUnits(8);
                using SolidBrush linea = new(p.Acento);
                e.Graphics.FillRectangle(linea, area.X + margen, area.Bottom - grosor, area.Width - margen * 2, grosor);
                if (Focused && ShowFocusCues)
                {
                    ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(area, -3, -3), p.Texto, p.Fondo);
                }
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        LiberarFuente();
    }

    // Al dibujarse aquí, Windows Forms no le pasa la fuente al control, que mide con ella las pestañas.
    private void PasarFuente()
    {
        if (IsHandleCreated)
        {
            IntPtr nueva = Font.ToHfont();
            SendMessage(Handle, MensajeFuente, nueva, 1);
            LiberarFuente();
            fuente = nueva;
        }
    }

    private void LiberarFuente()
    {
        if (fuente != IntPtr.Zero)
        {
            DeleteObject(fuente);
            fuente = IntPtr.Zero;
        }
    }

    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr objeto);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr ventana, int mensaje, IntPtr parametro, IntPtr valor);
}
