using HttpServer.Core;
using static HttpServer.Core.Textos;

namespace HttpServer.UI
{
    // Textos de la ventana, menú de opciones y aviso de versiones nuevas.
    public partial class MainForm
    {
        /// <summary>Pone todos los textos en el idioma elegido. Puede llamarse con la ventana ya abierta.</summary>
        private void AplicarIdioma()
        {
            grupoConfiguracion.Text = T("Servidor", "Server");
            labelArchivo.Text = T("Archivos", "Files");
            textBoxArchivo.Ayuda = T("Elige archivos o carpetas, o arrástralos a la ventana", "Choose files or folders, or drag them here");
            btnExaminar.Text = T("Examinar ▾", "Browse ▾");
            menuElegirArchivos.Text = T("Elegir archivos…", "Choose files…");
            menuElegirCarpeta.Text = T("Elegir carpeta…", "Choose folder…");
            menuAgregarArchivos.Text = T("Añadir archivos a la selección…", "Add files to the selection…");
            menuAgregarCarpeta.Text = T("Añadir carpeta a la selección…", "Add folder to the selection…");
            labelPuerto.Text = T("Puerto", "Port");
            checkPuertoAutomatico.Text = T("Automático", "Automatic");
            labelOpciones.Text = T("Opciones", "Options");
            checkClave.Text = T("Clave en el enlace", "Key in the link");
            checkDetenerTrasDescarga.Text = T("Detener al descargarlo todo", "Stop once downloaded");
            labelRecepcion.Text = T("Recibir", "Receive");
            checkRecibir.Text = T("Guardar archivos en", "Save files to");
            btnCarpetaRecepcion.Text = T("Cambiar…", "Change…");
            btnIniciar.Text = T("Iniciar servidor", "Start server");
            btnDetener.Text = T("Detener servidor", "Stop server");
            grupoComando.Text = T("Comando de descarga", "Download command");
            labelDireccion.Text = T("Dirección", "Address");
            labelHerramienta.Text = T("Herramienta", "Tool");
            btnCopiar.Text = T("Copiar", "Copy");
            btnAbrir.Text = T("Abrir", "Open");
            btnQr.Text = "QR";
            pestanaRegistro.Text = T("Registro", "Log");
            menuCopiarRegistro.Text = T("Copiar", "Copy");
            menuGuardarRegistro.Text = T("Guardar registro…", "Save log…");
            menuLimpiarRegistro.Text = T("Limpiar registro", "Clear log");
            listaTransferencias.AplicarIdioma();

            toolTip.SetToolTip(btnExaminar, T("Elegir lo que se va a compartir", "Choose what to share"));
            toolTip.SetToolTip(campoPuerto, T("Puerto TCP en el que escuchará el servidor (1-65535)", "TCP port the server will listen on (1-65535)"));
            toolTip.SetToolTip(checkPuertoAutomatico, T($"Buscar un puerto libre a partir del {Configuracion.PuertoBase}", $"Find a free port from {Configuracion.PuertoBase}"));
            toolTip.SetToolTip(checkClave, T(
                "Añade una clave aleatoria a la dirección: sin el enlace completo no se puede descargar nada. No cifra la conexión.",
                "Adds a random key to the address: nothing can be downloaded without the full link. It does not encrypt the connection."));
            toolTip.SetToolTip(checkDetenerTrasDescarga, T(
                "Detener el servidor cuando se descargue el ZIP o todos los archivos",
                "Stop the server once the ZIP or every file has been downloaded"));
            toolTip.SetToolTip(comboLimite, T(
                "Dejar de compartir pasado este tiempo. Las descargas en curso terminan.",
                "Stop sharing after this time. Downloads in progress will finish."));
            toolTip.SetToolTip(checkRecibir, T(
                "Permitir que otros equipos envíen archivos desde la página. Nunca se sobrescriben los que ya existen.",
                "Let other computers send files from the page. Existing files are never overwritten."));
            toolTip.SetToolTip(btnIniciar, T("Empezar a compartir en el puerto indicado", "Start sharing on the chosen port"));
            toolTip.SetToolTip(btnDetener, T("Dejar de compartir y cerrar las conexiones", "Stop sharing and close the connections"));
            toolTip.SetToolTip(comboDireccion, T("IP de este equipo que usará el otro para conectarse", "IP address the other computer will use to connect"));
            toolTip.SetToolTip(comboHerramienta, T("Formato del comando según el sistema del otro equipo", "Command format for the other computer's system"));
            toolTip.SetToolTip(btnCopiar, T("Copiar el comando al portapapeles", "Copy the command to the clipboard"));
            toolTip.SetToolTip(btnAbrir, T("Abrir la página en el navegador", "Open the page in the browser"));
            toolTip.SetToolTip(btnQr, T("Mostrar un código QR para abrir la página con el móvil", "Show a QR code to open the page on your phone"));

            statusOpciones.Text = T("Opciones", "Options");
            menuTema.Text = T("Tema", "Theme");
            menuTemaSistema.Text = T("El de Windows", "Same as Windows");
            menuTemaClaro.Text = T("Claro", "Light");
            menuTemaOscuro.Text = T("Oscuro", "Dark");
            MostrarBotonTema();
            menuIdioma.Text = T("Idioma", "Language");
            menuIdiomaSistema.Text = T("El de Windows", "Same as Windows");
            menuActualizaciones.Text = T("Avisar si hay una versión nueva", "Tell me about new versions");
            menuLicencias.Text = T("Licencias…", "Licenses…");
            foreach (ToolStripMenuItem opcion in menuIdioma.DropDownItems)
            {
                opcion.Checked = (opcion.Tag as string) == configuracion.Idioma;
            }

            // Vuelve a dar formato a los elementos de las listas.
            comboHerramienta.FormattingEnabled = false;
            comboHerramienta.FormattingEnabled = true;
            comboLimite.FormattingEnabled = false;
            comboLimite.FormattingEnabled = true;

            MostrarSeleccion();
            MostrarVersion();
            ActualizarComando();
            ActualizarInterfaz();
            ActualizarEstadisticas();
        }

        private void comboLimite_Format(object? sender, ListControlConvertEventArgs e)
        {
            e.Value = e.ListItem switch
            {
                0 => T("Sin límite de tiempo", "No time limit"),
                int minutos and < 60 => T($"Detener en {minutos} min", $"Stop after {minutos} min"),
                int minutos => T($"Detener en {minutos / 60} h", $"Stop after {minutos / 60} h"),
                _ => e.Value
            };
        }

        private void menuIdioma_Click(object? sender, EventArgs e)
        {
            configuracion.Idioma = (sender as ToolStripMenuItem)?.Tag as string;
            Elegir(configuracion.Idioma);
            AplicarIdioma();
        }

        private void menuLicencias_Click(object? sender, EventArgs e)
        {
            using LicenciasForm ventanaLicencias = new();
            ventanaLicencias.ShowDialog(this);
        }

        private void menuActualizaciones_CheckedChanged(object? sender, EventArgs e)
        {
            if (configuracion.BuscarActualizaciones == menuActualizaciones.Checked)
            {
                return;
            }

            configuracion.BuscarActualizaciones = menuActualizaciones.Checked;
            versionNueva = null;
            MostrarVersion();
            if (menuActualizaciones.Checked)
            {
                _ = BuscarVersionNuevaAsync();
            }
        }

        private async Task BuscarVersionNuevaAsync()
        {
            VersionPublicada? encontrada = await Actualizaciones.BuscarAsync(VersionActual);
            if (encontrada != null && configuracion.BuscarActualizaciones && !IsDisposed)
            {
                versionNueva = encontrada;
                MostrarVersion();
                AgregarRegistro(NivelRegistro.Info, T(
                    $"Hay una versión nueva, la {encontrada.Numero}. Para actualizar, pulsa el enlace de la barra de estado.",
                    $"A new version is available: {encontrada.Numero}. To update, click the link in the status bar."));
            }
        }

        private void MostrarVersion()
        {
            statusVersion.IsLink = versionNueva != null;
            statusVersion.Text = versionNueva != null ? T($"Actualizar a la {versionNueva.Numero}", $"Update to {versionNueva.Numero}") : Version;
        }

        private async void statusVersion_Click(object? sender, EventArgs e)
        {
            if (versionNueva is not VersionPublicada version || actualizando || cerrando)
            {
                return;
            }

            if (Actualizador.ArchivoPara(version) is not ArchivoPublicado archivo)
            {
                // Esta copia no se puede actualizar sola: se descarga desde la página.
                AbrirEnNavegador(Actualizaciones.UrlVersion(version.Numero));
                return;
            }

            if (!ConfirmarActualizacion(version, archivo))
            {
                return;
            }

            actualizando = true;
            try
            {
                Actualizacion = await DescargarActualizacionAsync(version, archivo);
            }
            catch (Exception ex) when (ex is HttpRequestException or IOException or InvalidDataException or TimeoutException or UnauthorizedAccessException)
            {
                AgregarRegistro(NivelRegistro.Error, T($"No se pudo descargar la actualización: {ex.Message}", $"Could not download the update: {ex.Message}"));
                pestanas.SelectedTab = pestanaRegistro;
            }
            finally
            {
                actualizando = false;
            }

            if (Actualizacion != null)
            {
                // Program la pone en marcha cuando la ventana se ha cerrado del todo.
                Close();
            }
        }

        private bool ConfirmarActualizacion(VersionPublicada version, ArchivoPublicado archivo)
        {
            TaskDialogCommandLinkButton actualizar = new(
                T("Actualizar ahora", "Update now"),
                T($"Descarga {UtilidadesRed.FormatearTamano(archivo.Tamano)} y vuelve a abrir HttpServer.", $"Downloads {UtilidadesRed.FormatearTamano(archivo.Tamano)} and reopens HttpServer."));
            TaskDialogCommandLinkButton novedades = new(T("Ver las novedades", "See what's new"), T("Abre la página de la versión en el navegador.", "Opens the release page in the browser."));
            TaskDialogPage pagina = new()
            {
                Caption = "HttpServer",
                Heading = T($"HttpServer {version.Numero} está disponible", $"HttpServer {version.Numero} is available"),
                Text = T($"Tienes la versión {Version}.", $"You have version {Version}.") + (servidor == null ? string.Empty : T(
                    " Al terminar la descarga, el servidor se detendrá y se cortarán las transferencias en curso.",
                    " Once downloaded, the server will stop and transfers in progress will be cut off.")),
                AllowCancel = true,
                Buttons = { actualizar, novedades, TaskDialogButton.Cancel },
                // Un Intro accidental no debe detener el servidor.
                DefaultButton = TaskDialogButton.Cancel
            };

            TaskDialogButton elegido = TaskDialog.ShowDialog(this, pagina);
            if (elegido == novedades)
            {
                AbrirEnNavegador(Actualizaciones.UrlVersion(version.Numero));
            }
            return elegido == actualizar;
        }

        /// <returns>El archivo descargado y verificado, o null si se ha cancelado.</returns>
        private async Task<FileStream?> DescargarActualizacionAsync(VersionPublicada version, ArchivoPublicado archivo)
        {
            using CancellationTokenSource cancelacion = new();
            TaskDialogProgressBar barra = new() { Maximum = 100 };
            TaskDialogPage pagina = new()
            {
                Caption = "HttpServer",
                Heading = T($"Descargando HttpServer {version.Numero}…", $"Downloading HttpServer {version.Numero}…"),
                AllowCancel = true,
                ProgressBar = barra,
                Buttons = { new TaskDialogButton(T("Cancelar", "Cancel")) }
            };

            Progress<int> progreso = new(porcentaje =>
            {
                if (pagina.BoundDialog != null)
                {
                    barra.Value = porcentaje;
                }
            });
            Task<FileStream>? descarga = null;
            pagina.Created += async (_, _) =>
            {
                descarga = Actualizador.DescargarAsync(archivo, progreso, cancelacion.Token);
                await Task.WhenAny(descarga);
                pagina.BoundDialog?.Close();
            };

            TaskDialog.ShowDialog(this, pagina);
            cancelacion.Cancel();
            try
            {
                return descarga == null ? null : await descarga;
            }
            catch (OperationCanceledException)
            {
                return null;
            }
        }
    }
}
