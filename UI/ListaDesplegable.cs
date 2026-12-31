using System.Runtime.InteropServices;

namespace HttpServer.UI;

/// <summary>
/// Ventana de Windows con las opciones de un <see cref="Desplegable"/>. Le añade margen interior,
/// borde del tema, esquinas redondeadas y algo de separación con el campo.
/// </summary>
internal sealed class ListaDesplegable(ComboBox combo) : NativeWindow
{
    private const int CalcularArea = 0x0083;
    private const int PintarMarco = 0x0085;
    private const int CambiarPosicion = 0x0046;
    private const int Imprimir = 0x0317;
    private const int ImprimirMarco = 0x0002;
    private const int SinTamano = 0x0001;
    private const int SinMover = 0x0002;
    private const int SinOrden = 0x0004;
    private const int SinActivar = 0x0010;
    private const int MarcoCambiado = 0x0020;
    private const int AtributoEsquinas = 33;
    private const int AtributoColorBorde = 34;
    private const int EsquinasRedondeadas = 2;
    private const int IndiceEstilo = -16;
    private const int EstiloBarraVertical = 0x00200000;

    // Borde que ya reserva Windows alrededor de la lista.
    private const int Borde = 1;

    public int AltoOpcion => combo.LogicalToDeviceUnits(30);

    // Con barra de desplazamiento no se añade margen: Windows la dibuja pegada al borde.
    private int Margen => combo.Items.Count > combo.MaxDropDownItems ? 0 : combo.LogicalToDeviceUnits(4);

    /// <summary>Prepara la lista justo antes de que se muestre.</summary>
    public void Preparar(IntPtr lista)
    {
        if (Handle != lista)
        {
            ReleaseHandle();
            AssignHandle(lista);
        }

        Tema.AplicarBarras(lista);
        int esquinas = EsquinasRedondeadas;
        int color = ColorTranslator.ToWin32(Tema.Actual.Borde);
        // Antes de Windows 11 no existen estos atributos y las esquinas quedan rectas.
        _ = DwmSetWindowAttribute(lista, AtributoEsquinas, ref esquinas, sizeof(int));
        _ = DwmSetWindowAttribute(lista, AtributoColorBorde, ref color, sizeof(int));
        SetWindowPos(lista, IntPtr.Zero, 0, 0, 0, 0, SinTamano | SinMover | SinOrden | SinActivar | MarcoCambiado);
    }

    /// <summary>Actualiza la marca cuando la opción cambia con la lista abierta.</summary>
    public void Redibujar()
    {
        if (Handle != IntPtr.Zero)
        {
            InvalidateRect(Handle, IntPtr.Zero, false);
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == CambiarPosicion)
        {
            Colocar(m.LParam);
        }
        else if (m.Msg == CalcularArea && Margen > 0)
        {
            // Caben todas las opciones, pero la primera vez Windows reserva sitio para la barra.
            int estilo = GetWindowLong(Handle, IndiceEstilo);
            if ((estilo & EstiloBarraVertical) != 0)
            {
                _ = SetWindowLong(Handle, IndiceEstilo, estilo & ~EstiloBarraVertical);
            }
        }

        base.WndProc(ref m);

        switch (m.Msg)
        {
            case CalcularArea:
                // El rectángulo es el primer dato tanto si WParam es 0 como si no.
                Area area = Marshal.PtrToStructure<Area>(m.LParam);
                area.Izquierda += Margen;
                area.Arriba += Margen;
                area.Derecha -= Margen;
                area.Abajo -= Margen;
                Marshal.StructureToPtr(area, m.LParam, false);
                break;
            case PintarMarco:
                IntPtr dc = GetWindowDC(Handle);
                DibujarMarco(dc);
                _ = ReleaseDC(Handle, dc);
                break;
            case Imprimir when (m.LParam.ToInt64() & ImprimirMarco) != 0:
                // Así se dibuja durante la animación de apertura.
                DibujarMarco(m.WParam);
                break;
        }
    }

    private void Colocar(IntPtr datos)
    {
        Posicion posicion = Marshal.PtrToStructure<Posicion>(datos);
        if ((posicion.Opciones & SinTamano) == 0)
        {
            posicion.Alto = Math.Clamp(combo.Items.Count, 1, combo.MaxDropDownItems) * AltoOpcion + (Borde + Margen) * 2;
        }

        if ((posicion.Opciones & SinMover) == 0)
        {
            int alto = posicion.Alto;
            if ((posicion.Opciones & SinTamano) != 0 && GetWindowRect(Handle, out Area actual))
            {
                alto = actual.Abajo - actual.Arriba;
            }

            // Debajo del campo o, si no cabe, encima.
            Rectangle campo = combo.RectangleToScreen(combo.ClientRectangle);
            Rectangle pantalla = Screen.FromControl(combo).WorkingArea;
            int separacion = combo.LogicalToDeviceUnits(4);
            int debajo = campo.Bottom + separacion;
            int encima = campo.Top - separacion - alto;
            posicion.Y = debajo + alto > pantalla.Bottom && encima >= pantalla.Top ? encima : debajo;
        }

        Marshal.StructureToPtr(posicion, datos, false);
    }

    private void DibujarMarco(IntPtr dc)
    {
        if (dc == IntPtr.Zero || !GetWindowRect(Handle, out Area ventana))
        {
            return;
        }

        using Graphics g = Graphics.FromHdc(dc);
        Rectangle total = new(0, 0, ventana.Derecha - ventana.Izquierda, ventana.Abajo - ventana.Arriba);
        if (Margen > 0)
        {
            using SolidBrush relleno = new(Tema.Actual.Tarjeta);
            using Region marco = new(total);
            marco.Exclude(Rectangle.Inflate(total, -Borde - Margen, -Borde - Margen));
            g.FillRegion(relleno, marco);
        }

        using Pen borde = new(Tema.Actual.Borde);
        g.DrawRectangle(borde, 0, 0, total.Width - 1, total.Height - 1);
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr ventana, int atributo, ref int valor, int tamano);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(IntPtr ventana, IntPtr detras, int x, int y, int ancho, int alto, int opciones);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowRect(IntPtr ventana, out Area area);

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr ventana, int indice);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr ventana, int indice, int valor);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool InvalidateRect(IntPtr ventana, IntPtr area, [MarshalAs(UnmanagedType.Bool)] bool borrar);

    [DllImport("user32.dll")]
    private static extern IntPtr GetWindowDC(IntPtr ventana);

    [DllImport("user32.dll")]
    private static extern int ReleaseDC(IntPtr ventana, IntPtr dc);

    [StructLayout(LayoutKind.Sequential)]
    private struct Area
    {
        public int Izquierda;
        public int Arriba;
        public int Derecha;
        public int Abajo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Posicion
    {
        public IntPtr Ventana;
        public IntPtr Detras;
        public int X;
        public int Y;
        public int Ancho;
        public int Alto;
        public int Opciones;
    }
}
