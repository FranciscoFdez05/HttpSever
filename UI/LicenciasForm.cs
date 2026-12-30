using System.ComponentModel;
using HttpServer.Core;
using static HttpServer.Core.Textos;

namespace HttpServer.UI;

/// <summary>
/// Ventana con la licencia de HttpServer y las de los componentes que incluye.
/// </summary>
[DesignerCategory("Code")]
internal sealed class LicenciasForm : Form
{
    public LicenciasForm()
    {
        SuspendLayout();

        TextBox textBoxLicencias = new()
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = SystemColors.Window,
            Font = new Font("Consolas", 9F),
            Location = new Point(12, 12),
            // El límite por defecto (32 767 caracteres) cortaría el texto.
            MaxLength = 0,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Size = new Size(616, 380),
            TabIndex = 1,
            Text = Licencias.Texto
        };

        Button btnCerrar = new()
        {
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            DialogResult = DialogResult.Cancel,
            Location = new Point(528, 402),
            Size = new Size(100, 27),
            TabIndex = 0,
            Text = T("Cerrar", "Close"),
            UseVisualStyleBackColor = true
        };

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(640, 441);
        Controls.AddRange([btnCerrar, textBoxLicencias]);
        Font = new Font("Segoe UI", 9F);
        AcceptButton = btnCerrar;
        CancelButton = btnCerrar;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(400, 300);
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = T("Licencias", "Licenses");

        ResumeLayout(false);
        PerformLayout();
    }
}
