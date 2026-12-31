using System.ComponentModel;
using System.Drawing.Drawing2D;
using HttpServer.Core;
using static HttpServer.Core.Textos;

namespace HttpServer.UI;

/// <summary>
/// Tabla con las descargas y subidas en curso.
/// </summary>
[DesignerCategory("Code")]
internal sealed class ListaTransferencias : ListView
{
    // Windows pone una línea de este ancho al final de la última columna, que asomaría bajo la esquina redondeada.
    private const int LineaFinal = 2;

    public ListaTransferencias()
    {
        View = View.Details;
        FullRowSelect = true;
        HeaderStyle = ColumnHeaderStyle.Nonclickable;
        DoubleBuffered = true;
        BorderStyle = BorderStyle.None;
        OwnerDraw = true;
        Columns.Add(string.Empty, 120);
        Columns.Add(string.Empty, 210);
        Columns.Add(string.Empty, 190);
        Columns.Add(string.Empty, 90);
    }

    protected override void OnClientSizeChanged(EventArgs e)
    {
        base.OnClientSizeChanged(e);
        if (Columns.Count == 4)
        {
            // La columna del archivo ocupa el espacio que dejan las demás.
            int ancho = ClientSize.Width - Columns[0].Width - Columns[2].Width - Columns[3].Width;
            Columns[1].Width = Math.Max(LogicalToDeviceUnits(120), ancho);
        }
    }

    protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
    {
        Paleta p = Tema.Actual;
        using SolidBrush fondo = new(p.Campo);
        e.Graphics.FillRectangle(fondo, e.Bounds);

        // Cada columna dibuja su trozo de una única caja redondeada que ocupa toda la cabecera.
        GraphicsState estado = e.Graphics.Save();
        e.Graphics.SetClip(e.Bounds, CombineMode.Intersect);
        Dibujo.Caja(e.Graphics, this, new Rectangle(0, e.Bounds.Top, AnchoColumnas() - LineaFinal, e.Bounds.Height), p.Resaltado, p.Borde);
        e.Graphics.Restore(estado);

        if (e.ColumnIndex < Columns.Count - 1)
        {
            // Alineada con las líneas de las filas, que en el tema oscuro de Windows van un píxel antes.
            int x = e.Bounds.Right - (p.Oscura ? 2 : 1);
            int margen = LogicalToDeviceUnits(5);
            using Pen linea = new(Tema.Mezclar(p.Borde, p.BordeControl, 0.25f));
            e.Graphics.DrawLine(linea, x, e.Bounds.Top + margen, x, e.Bounds.Bottom - 1 - margen);
        }
        TextRenderer.DrawText(e.Graphics, e.Header?.Text, Font, Rectangle.Inflate(e.Bounds, -LogicalToDeviceUnits(4), 0), p.TextoSecundario,
            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        Region? anterior = Region;
        Region = new Region(new Rectangle(0, 0, Math.Max(0, Width - LineaFinal), Height));
        anterior?.Dispose();
    }

    private int AnchoColumnas()
    {
        int total = 0;
        foreach (ColumnHeader columna in Columns)
        {
            total += columna.Width;
        }
        return total;
    }

    protected override void OnDrawItem(DrawListViewItemEventArgs e) => e.DrawDefault = true;

    protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e) => e.DrawDefault = true;

    public void AplicarIdioma()
    {
        Columns[0].Text = T("Equipo", "Computer");
        Columns[1].Text = T("Archivo", "File");
        Columns[2].Text = T("Progreso", "Progress");
        Columns[3].Text = T("Velocidad", "Speed");
    }

    /// <summary>Actualiza las filas en su sitio, sin parpadeos ni perder la posición.</summary>
    public void Mostrar(IReadOnlyList<Transferencia> transferencias)
    {
        if (Items.Count == 0 && transferencias.Count == 0)
        {
            return;
        }

        BeginUpdate();
        for (int i = 0; i < transferencias.Count; i++)
        {
            Transferencia t = transferencias[i];
            if (i == Items.Count)
            {
                Items.Add(new ListViewItem([string.Empty, string.Empty, string.Empty, string.Empty]));
            }

            string[] textos = [$"{(t.EsSubida ? "↓" : "↑")} {t.Equipo}", t.Nombre, t.Progreso, $"{UtilidadesRed.FormatearTamano(t.Velocidad)}/s"];
            for (int c = 0; c < textos.Length; c++)
            {
                if (Items[i].SubItems[c].Text != textos[c])
                {
                    Items[i].SubItems[c].Text = textos[c];
                }
            }
        }

        while (Items.Count > transferencias.Count)
        {
            Items.RemoveAt(Items.Count - 1);
        }
        EndUpdate();
    }
}
