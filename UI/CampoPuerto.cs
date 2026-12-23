using System.ComponentModel;
using System.Globalization;
using HttpServer.Core;

namespace HttpServer.UI;

/// <summary>
/// Campo de texto para un puerto TCP (1-65535). Solo admite dígitos y, al perder el foco,
/// corrige los valores vacíos o fuera de rango. Las flechas arriba y abajo cambian el valor.
/// </summary>
[DesignerCategory("Code")]
internal sealed class CampoPuerto : TextBox
{
    private const int Minimo = 1;
    private const int Maximo = 65535;
    private const int EsNumber = 0x2000;

    private int puerto = Configuracion.PuertoBase;

    public CampoPuerto()
    {
        MaxLength = 5;
        Text = puerto.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Último puerto válido escrito.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Puerto
    {
        get => puerto;
        set
        {
            puerto = Math.Clamp(value, Minimo, Maximo);
            Text = puerto.ToString(CultureInfo.InvariantCulture);
        }
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams parametros = base.CreateParams;
            parametros.Style |= EsNumber;
            return parametros;
        }
    }

    protected override void OnTextChanged(EventArgs e)
    {
        if (int.TryParse(Text, NumberStyles.None, CultureInfo.InvariantCulture, out int valor) &&
            valor is >= Minimo and <= Maximo)
        {
            puerto = valor;
        }

        base.OnTextChanged(e);
    }

    protected override void OnLeave(EventArgs e)
    {
        // Un número demasiado alto pasa al máximo; lo demás recupera el último puerto válido.
        Puerto = int.TryParse(Text, NumberStyles.None, CultureInfo.InvariantCulture, out int valor) && valor > Maximo
            ? Maximo
            : puerto;
        base.OnLeave(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Up or Keys.Down)
        {
            Puerto += e.KeyCode == Keys.Up ? 1 : -1;
            SelectionStart = TextLength;
            e.Handled = true;
        }

        base.OnKeyDown(e);
    }
}
