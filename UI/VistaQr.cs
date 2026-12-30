using System.Collections;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using QRCoder;

namespace HttpServer.UI;

/// <summary>
/// Dibuja un código QR ajustado al tamaño del control. Siempre es negro sobre blanco y con
/// módulos de tamaño entero, para que cualquier cámara lo lea bien.
/// </summary>
[DesignerCategory("Code")]
internal sealed class VistaQr : Control
{
    // La matriz de QRCoder ya incluye el margen blanco de 4 módulos que exige el estándar.
    private readonly List<BitArray> modulos;

    public VistaQr(string contenido)
    {
        using QRCodeGenerator generador = new();
        using QRCodeData datos = generador.CreateQrCode(contenido, QRCodeGenerator.ECCLevel.M);
        modulos = [.. datos.ModuleMatrix];

        DoubleBuffered = true;
        ResizeRedraw = true;
        TabStop = false;
        BackColor = Color.White;
        AccessibleRole = AccessibleRole.Graphic;
        AccessibleName = Core.Textos.T($"Código QR de {contenido}", $"QR code for {contenido}");
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        int lado = modulos.Count;
        int escala = Math.Max(1, Math.Min(ClientSize.Width, ClientSize.Height) / lado);
        int origenX = (ClientSize.Width - lado * escala) / 2;
        int origenY = (ClientSize.Height - lado * escala) / 2;

        e.Graphics.SmoothingMode = SmoothingMode.None;
        for (int fila = 0; fila < lado; fila++)
        {
            for (int columna = 0; columna < lado; columna++)
            {
                if (modulos[fila][columna])
                {
                    e.Graphics.FillRectangle(Brushes.Black, origenX + columna * escala, origenY + fila * escala, escala, escala);
                }
            }
        }
    }
}
