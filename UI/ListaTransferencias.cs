using System.ComponentModel;
using HttpServer.Core;
using static HttpServer.Core.Textos;

namespace HttpServer.UI;

/// <summary>
/// Tabla con las descargas y subidas en curso.
/// </summary>
[DesignerCategory("Code")]
internal sealed class ListaTransferencias : ListView
{
    public ListaTransferencias()
    {
        View = View.Details;
        FullRowSelect = true;
        HeaderStyle = ColumnHeaderStyle.Nonclickable;
        DoubleBuffered = true;
        Columns.Add(string.Empty, 120);
        Columns.Add(string.Empty, 210);
        Columns.Add(string.Empty, 190);
        Columns.Add(string.Empty, 90);
    }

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
