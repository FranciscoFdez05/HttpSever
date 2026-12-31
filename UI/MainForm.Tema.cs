using System.Text.RegularExpressions;
using HttpServer.Core;
using Microsoft.Win32;
using static HttpServer.Core.Textos;

namespace HttpServer.UI
{
    // Tema claro u oscuro: botón de la cabecera, menú de opciones y cambios en Windows.
    public partial class MainForm
    {
        private const string IconoSol = "\uE706";
        private const string IconoLuna = "\uE708";

        private void btnTema_Click(object? sender, EventArgs e) => CambiarTema(Tema.Actual.Oscura ? Tema.Claro : Tema.Oscuro);

        private void menuTema_Click(object? sender, EventArgs e) => CambiarTema((sender as ToolStripMenuItem)?.Tag as string);

        private void Sistema_PreferenciasCambiadas(object? sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category is UserPreferenceCategory.General or UserPreferenceCategory.Color or UserPreferenceCategory.Accessibility)
            {
                Paleta anterior = Tema.Actual;
                Tema.Elegir(configuracion.Tema);
                if (Tema.Actual != anterior)
                {
                    RecolorearRegistro(anterior.Registro, Tema.Actual.Registro);
                    AplicarTema();
                }
            }
        }

        private void CambiarTema(string? tema)
        {
            Paleta anterior = Tema.Actual;
            configuracion.Tema = tema;
            Tema.Elegir(tema);
            RecolorearRegistro(anterior.Registro, Tema.Actual.Registro);
            AplicarTema();
        }

        private void AplicarTema()
        {
            Tema.Aplicar(this);
            statusVersion.LinkColor = Tema.Actual.Info;
            MostrarBotonTema();
            ActualizarInterfaz();
            ActualizarEstadisticas();
        }

        private void MostrarBotonTema()
        {
            bool oscuro = Tema.Actual.Oscura;
            string accion = oscuro ? T("Cambiar al tema claro", "Switch to light theme") : T("Cambiar al tema oscuro", "Switch to dark theme");
            btnTema.Text = oscuro ? IconoLuna : IconoSol;
            btnTema.AccessibleName = accion;
            toolTip.SetToolTip(btnTema, accion);
            foreach (ToolStripMenuItem opcion in menuTema.DropDownItems)
            {
                opcion.Checked = (opcion.Tag as string) == configuracion.Tema;
            }
        }

        /// <summary>Cambia los colores de lo ya escrito en el registro, en la tabla de colores del RTF.</summary>
        private void RecolorearRegistro(Color[] antes, Color[] despues)
        {
            if (richTextBoxRegistro.TextLength == 0 || richTextBoxRegistro.Rtf is not string rtf)
            {
                return;
            }

            richTextBoxRegistro.Rtf = Regex.Replace(rtf, @"\\red(\d+)\\green(\d+)\\blue(\d+);", color =>
            {
                Color actual = Color.FromArgb(int.Parse(color.Groups[1].Value), int.Parse(color.Groups[2].Value), int.Parse(color.Groups[3].Value));
                int indice = Array.FindIndex(antes, c => c.ToArgb() == actual.ToArgb());
                return indice < 0 ? color.Value : $@"\red{despues[indice].R}\green{despues[indice].G}\blue{despues[indice].B};";
            });
            richTextBoxRegistro.SelectionStart = richTextBoxRegistro.TextLength;
            richTextBoxRegistro.ScrollToCaret();
        }

        private void toolTip_Draw(object? sender, DrawToolTipEventArgs e)
        {
            using SolidBrush fondo = new(Tema.Actual.Tarjeta);
            using Pen borde = new(Tema.Actual.Borde);
            e.Graphics.FillRectangle(fondo, e.Bounds);
            e.Graphics.DrawRectangle(borde, e.Bounds.X, e.Bounds.Y, e.Bounds.Width - 1, e.Bounds.Height - 1);
            TextRenderer.DrawText(e.Graphics, e.ToolTipText, e.Font, e.Bounds, Tema.Actual.Texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
