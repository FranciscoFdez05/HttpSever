using System.ComponentModel;

namespace HttpServer.UI;

/// <summary>
/// Ventana con el código QR de la página de descarga, para abrirla desde el móvil.
/// </summary>
[DesignerCategory("Code")]
internal sealed class QrForm : Form
{
    public QrForm(string url, string nombreArchivo, bool soloEsteEquipo)
    {
        SuspendLayout();

        VistaQr vistaQr = new(url)
        {
            Location = new Point(20, 16),
            Size = new Size(300, 300)
        };

        Label labelArchivo = new()
        {
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Location = new Point(20, 326),
            Size = new Size(300, 18),
            Text = nombreArchivo,
            TextAlign = ContentAlignment.MiddleCenter,
            UseMnemonic = false
        };

        TextBox textBoxUrl = new()
        {
            BorderStyle = BorderStyle.None,
            Location = new Point(20, 348),
            ReadOnly = true,
            Size = new Size(300, 16),
            TabIndex = 1,
            Text = url,
            TextAlign = HorizontalAlignment.Center
        };

        Label labelAyuda = new()
        {
            ForeColor = soloEsteEquipo ? Tema.RegistroAdvertencia : SystemColors.GrayText,
            Location = new Point(20, 372),
            Size = new Size(300, 34),
            Text = soloEsteEquipo
                ? "127.0.0.1 solo funciona en este equipo. Elige otra dirección para usar el móvil."
                : "Escanéalo con la cámara del móvil, conectado a la misma red, y pulsa «Descargar archivo».",
            TextAlign = ContentAlignment.MiddleCenter
        };

        Button btnCerrar = new()
        {
            DialogResult = DialogResult.Cancel,
            Location = new Point(120, 416),
            Size = new Size(100, 27),
            TabIndex = 0,
            Text = "Cerrar",
            UseVisualStyleBackColor = true
        };

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(340, 456);
        Controls.AddRange([vistaQr, labelArchivo, textBoxUrl, labelAyuda, btnCerrar]);
        Font = new Font("Segoe UI", 9F);
        AcceptButton = btnCerrar;
        CancelButton = btnCerrar;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Descargar con el móvil";

        ResumeLayout(false);
        PerformLayout();
    }
}
