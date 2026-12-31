using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using HttpServer.Core;
using Microsoft.Win32;
using static HttpServer.Core.Textos;

namespace HttpServer.UI
{
    public partial class MainForm : Form
    {
        private const int MaximoLineasRegistro = 5000;
        private const int LineasARecortar = 1000;
        private const int IntentosPuertoAutomatico = 5;

        private static readonly Version VersionActual = Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 0);
        private static readonly string Version = VersionActual.ToString(3);
        private static readonly int[] LimitesMinutos = [0, 5, 15, 30, 60, 240];

        private readonly Configuracion configuracion;
        private ServidorArchivos? servidor;
        private readonly SeleccionMultiple? receptor;
        private readonly string[] rutasIniciales;
        private readonly List<string> rutas = [];
        private ContenidoCompartido? contenido;
        private string claveSiguiente = OpcionesServidor.GenerarClave();
        private VersionPublicada? versionNueva;
        private bool actualizando;
        private int puertoManual;
        private bool deteniendo;
        private bool cerrando;
        private bool avisoFirewallMostrado;

        /// <summary>Actualización descargada que hay que instalar al cerrar la ventana.</summary>
        internal FileStream? Actualizacion { get; private set; }

        public MainForm() : this([], null)
        {
        }

        internal MainForm(string[] rutasIniciales, SeleccionMultiple? receptor)
        {
            this.rutasIniciales = rutasIniciales;
            this.receptor = receptor;
            configuracion = Configuracion.Cargar();
            Elegir(configuracion.Idioma);
            Tema.Elegir(configuracion.Tema);

            InitializeComponent();
            DibujanteMenus.Preparar(menuExaminar);
            DibujanteMenus.Preparar(menuRegistro);
            DibujanteMenus.Preparar((ToolStripDropDownMenu)statusOpciones.DropDown);
            Icon = Recursos.CargarIcono();
            Text = $"HttpServer {Version}";

            comboHerramienta.Items.AddRange(Enum.GetValues<TipoComando>().Cast<object>().ToArray());
            comboHerramienta.SelectedItem = configuracion.TipoComando;
            if (comboHerramienta.SelectedIndex < 0)
            {
                comboHerramienta.SelectedIndex = 0;
            }

            comboLimite.Items.AddRange(LimitesMinutos.Cast<object>().ToArray());
            comboLimite.SelectedIndex = Math.Max(0, Array.IndexOf(LimitesMinutos, configuracion.LimiteMinutos));
            checkClave.Checked = configuracion.UsarClave;
            checkDetenerTrasDescarga.Checked = configuracion.DetenerTrasDescarga;
            textBoxRecepcion.Text = configuracion.CarpetaRecepcion
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "HttpServer");

            campoPuerto.Puerto = configuracion.Puerto;
            puertoManual = campoPuerto.Puerto;
            checkPuertoAutomatico.Checked = configuracion.PuertoAutomatico;
            CargarDirecciones(configuracion.UltimaDireccion);

            AplicarIdioma();
            menuActualizaciones.Checked = configuracion.BuscarActualizaciones;
            AplicarTema();
            SystemEvents.UserPreferenceChanged += Sistema_PreferenciasCambiadas;
            Disposed += (_, _) => SystemEvents.UserPreferenceChanged -= Sistema_PreferenciasCambiadas;
        }

        private async void MainForm_Load(object? sender, EventArgs e)
        {
            AgregarRegistro(NivelRegistro.Info, T(
                "Aplicación iniciada. Elige qué compartir y pulsa «Iniciar servidor».",
                "Application started. Choose what to share and click \"Start server\"."));

            if (rutasIniciales.Length > 0)
            {
                SeleccionarRutas(rutasIniciales, agregar: false);
            }

            _ = Task.Run(Actualizador.Limpiar);
            if (configuracion.BuscarActualizaciones)
            {
                _ = BuscarVersionNuevaAsync();
            }

            if (receptor != null)
            {
                await receptor.RecibirAsync(recibidas =>
                {
                    if (servidor == null && !IsDisposed)
                    {
                        SeleccionarRutas([.. recibidas.Where(Path.Exists)], agregar: true);
                    }
                });
            }
        }

        #region Selección de archivos

        private void btnExaminar_Click(object? sender, EventArgs e)
        {
            menuAgregarArchivos.Enabled = menuAgregarCarpeta.Enabled = rutas.Count > 0;
            menuExaminar.Show(btnExaminar, new Point(0, btnExaminar.Height + LogicalToDeviceUnits(4)));
        }

        private void menuElegirArchivos_Click(object? sender, EventArgs e) => ElegirArchivos(agregar: false);

        private void menuAgregarArchivos_Click(object? sender, EventArgs e) => ElegirArchivos(agregar: true);

        private void menuElegirCarpeta_Click(object? sender, EventArgs e) => ElegirCarpeta(agregar: false);

        private void menuAgregarCarpeta_Click(object? sender, EventArgs e) => ElegirCarpeta(agregar: true);

        private void ElegirArchivos(bool agregar)
        {
            using OpenFileDialog dialogo = new()
            {
                Title = T("Selecciona los archivos que quieres compartir", "Select the files you want to share"),
                Multiselect = true,
                CheckFileExists = true
            };

            if (!string.IsNullOrEmpty(configuracion.UltimaCarpeta) && Directory.Exists(configuracion.UltimaCarpeta))
            {
                dialogo.InitialDirectory = configuracion.UltimaCarpeta;
            }

            if (dialogo.ShowDialog(this) == DialogResult.OK)
            {
                SeleccionarRutas(dialogo.FileNames, agregar);
            }
        }

        private void ElegirCarpeta(bool agregar)
        {
            string? carpeta = PedirCarpeta(T("Selecciona la carpeta que quieres compartir", "Select the folder you want to share"), configuracion.UltimaCarpeta);
            if (carpeta != null)
            {
                SeleccionarRutas([carpeta], agregar);
            }
        }

        private string? PedirCarpeta(string titulo, string? inicial)
        {
            using FolderBrowserDialog dialogo = new() { Description = titulo, UseDescriptionForTitle = true };
            if (!string.IsNullOrEmpty(inicial) && Directory.Exists(inicial))
            {
                dialogo.InitialDirectory = inicial;
            }

            return dialogo.ShowDialog(this) == DialogResult.OK ? dialogo.SelectedPath : null;
        }

        private void MainForm_DragEnter(object? sender, DragEventArgs e)
        {
            e.Effect = servidor == null && ObtenerRutasArrastradas(e).Length > 0 ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void MainForm_DragDrop(object? sender, DragEventArgs e)
        {
            string[] arrastradas = ObtenerRutasArrastradas(e);
            if (servidor == null && arrastradas.Length > 0)
            {
                SeleccionarRutas(arrastradas, agregar: false);
            }
        }

        private static string[] ObtenerRutasArrastradas(DragEventArgs e) =>
            e.Data?.GetData(DataFormats.FileDrop) is string[] arrastradas ? [.. arrastradas.Where(Path.Exists)] : [];

        private void SeleccionarRutas(string[] nuevas, bool agregar)
        {
            if (nuevas.Length == 0)
            {
                return;
            }

            string[] todas = agregar ? [.. rutas, .. nuevas] : nuevas;
            try
            {
                contenido = new ContenidoCompartido(todas);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
                AgregarRegistro(NivelRegistro.Error, T($"No se puede acceder a la selección: {ex.Message}", $"The selection cannot be accessed: {ex.Message}"));
                return;
            }

            rutas.Clear();
            rutas.AddRange(todas);
            configuracion.UltimaCarpeta = Path.GetDirectoryName(rutas[^1]) ?? rutas[^1];
            MostrarSeleccion();
            AgregarRegistro(NivelRegistro.Info, T("Seleccionado: ", "Selected: ") + textBoxArchivo.Text);
            ActualizarComando();
            ActualizarInterfaz();
        }

        private void MostrarSeleccion()
        {
            textBoxArchivo.Text = contenido switch
            {
                null => string.Empty,
                { Elementos: 1 } => rutas[0],
                _ => T($"{contenido.Elementos} elementos: ", $"{contenido.Elementos} items: ") + string.Join(", ", rutas.Select(Path.GetFileName))
            };
        }

        private void checkRecibir_CheckedChanged(object? sender, EventArgs e)
        {
            if (checkRecibir.Checked)
            {
                // Recibir archivos de cualquiera es más arriesgado que compartirlos: se propone usar clave.
                checkClave.Checked = true;
            }

            ActualizarInterfaz();
        }

        private void btnCarpetaRecepcion_Click(object? sender, EventArgs e)
        {
            string? carpeta = PedirCarpeta(T("Selecciona dónde guardar los archivos recibidos", "Select where to save received files"), textBoxRecepcion.Text);
            if (carpeta != null)
            {
                textBoxRecepcion.Text = carpeta;
            }
        }

        #endregion

        #region Servidor

        private void btnIniciar_Click(object? sender, EventArgs e)
        {
            if (servidor != null || deteniendo || cerrando)
            {
                return;
            }

            if (contenido == null && !checkRecibir.Checked)
            {
                AgregarRegistro(NivelRegistro.Error, T("Elige qué compartir antes de iniciar el servidor.", "Choose what to share before starting the server."));
                return;
            }

            ServidorArchivos? nuevo = null;

            for (int intento = 1; nuevo == null; intento++)
            {
                if (checkPuertoAutomatico.Checked)
                {
                    // El puerto mostrado pudo ocuparse después de elegirlo.
                    AsignarPuertoAutomatico();
                }

                int puerto = campoPuerto.Puerto;
                try
                {
                    nuevo = IniciarServidor(puerto);
                }
                catch (SocketException) when (checkPuertoAutomatico.Checked && intento < IntentosPuertoAutomatico)
                {
                    // Otra aplicación lo ocupó justo tras la comprobación: se busca otro.
                }
                catch (Exception ex)
                {
                    AgregarRegistro(NivelRegistro.Error, DescribirErrorInicio(ex, puerto));
                    return;
                }
            }

            servidor = nuevo;
            timerEstadisticas.Start();
            ActualizarEstadisticas();
            ActualizarComando();
            ActualizarInterfaz();

            if (!avisoFirewallMostrado)
            {
                avisoFirewallMostrado = true;
                AgregarRegistro(NivelRegistro.Info, T(
                    "Si otro equipo no puede conectar, permite HttpServer en el Firewall de Windows (redes privadas).",
                    "If another computer cannot connect, allow HttpServer in Windows Firewall (private networks)."));
            }
        }

        private ServidorArchivos IniciarServidor(int puerto)
        {
            int minutos = comboLimite.SelectedItem is int valor ? valor : 0;
            ServidorArchivos nuevo = new(new OpcionesServidor
            {
                Rutas = [.. rutas],
                Puerto = puerto,
                Clave = checkClave.Checked ? claveSiguiente : null,
                CarpetaRecepcion = checkRecibir.Checked ? textBoxRecepcion.Text : null,
                DetenerTrasDescarga = checkDetenerTrasDescarga.Checked && rutas.Count > 0,
                LimiteTiempo = minutos > 0 ? TimeSpan.FromMinutes(minutos) : null
            });
            nuevo.Registro += Servidor_Registro;
            nuevo.Fallo += Servidor_Fin;
            nuevo.ParadaAutomatica += Servidor_Fin;
            try
            {
                nuevo.Iniciar();
                return nuevo;
            }
            catch
            {
                // Pase lo que pase, un inicio fallido no deja el puerto abierto.
                nuevo.CerrarPuerto();
                throw;
            }
        }

        private void checkPuertoAutomatico_CheckedChanged(object? sender, EventArgs e)
        {
            if (checkPuertoAutomatico.Checked)
            {
                puertoManual = campoPuerto.Puerto;
                AsignarPuertoAutomatico();
            }
            else
            {
                campoPuerto.Puerto = puertoManual;
            }

            ActualizarInterfaz();
        }

        /// <summary>Muestra en el campo un puerto que se ha comprobado que está libre.</summary>
        private void AsignarPuertoAutomatico()
        {
            try
            {
                campoPuerto.Puerto = UtilidadesRed.BuscarPuertoLibre();
            }
            catch (SocketException ex)
            {
                // Se mantiene el puerto actual; si no sirve, el inicio mostrará el error.
                AgregarRegistro(NivelRegistro.Advertencia, T($"No se encontró un puerto libre: {ex.Message}", $"No free port was found: {ex.Message}"));
            }
        }

        private static string DescribirErrorInicio(Exception ex, int puerto) => ex switch
        {
            SocketException { SocketErrorCode: SocketError.AddressAlreadyInUse } =>
                T($"El puerto {puerto} ya está en uso por otra aplicación. Elige otro o marca «Automático».", $"Port {puerto} is already in use by another application. Choose another one or check \"Automatic\"."),
            SocketException { SocketErrorCode: SocketError.AccessDenied } =>
                T($"No hay permiso para usar el puerto {puerto} (puede estar reservado por Windows). Elige otro o marca «Automático».", $"Port {puerto} is not allowed (Windows may have reserved it). Choose another one or check \"Automatic\"."),
            FileNotFoundException => ex.Message,
            _ => T($"No se pudo iniciar el servidor: {ex.Message}", $"The server could not be started: {ex.Message}")
        };

        private async void btnDetener_Click(object? sender, EventArgs e)
        {
            await DetenerServidorAsync();
        }

        private async Task DetenerServidorAsync()
        {
            if (servidor == null || deteniendo)
            {
                return;
            }

            deteniendo = true;
            ActualizarInterfaz();

            try
            {
                await servidor.DetenerAsync();
            }
            catch (Exception ex)
            {
                AgregarRegistro(NivelRegistro.Error, T($"Error al detener el servidor: {ex.Message}", $"Error stopping the server: {ex.Message}"));
            }
            finally
            {
                servidor.Registro -= Servidor_Registro;
                servidor.Fallo -= Servidor_Fin;
                servidor.ParadaAutomatica -= Servidor_Fin;
                timerEstadisticas.Stop();
                ActualizarEstadisticas();
                servidor = null;
                deteniendo = false;
                // Un enlace antiguo no debe servir la próxima vez.
                claveSiguiente = OpcionesServidor.GenerarClave();

                if (cerrando)
                {
                    BeginInvoke(Close);
                }
                else
                {
                    ActualizarComando();
                    ActualizarInterfaz();
                }
            }
        }

        /// <summary>
        /// Cierra el puerto de inmediato, sin tocar la interfaz. Para salidas de emergencia.
        /// </summary>
        internal void CerrarPuerto() => servidor?.CerrarPuerto();

        private void Servidor_Fin(object? sender, EventArgs e)
        {
            try
            {
                BeginInvoke(async () =>
                {
                    if (ReferenceEquals(sender, servidor))
                    {
                        await DetenerServidorAsync();
                    }
                });
            }
            catch (InvalidOperationException)
            {
                // El formulario se está cerrando.
            }
        }

        private void Servidor_Registro(object? sender, RegistroEventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            try
            {
                BeginInvoke(() => AgregarRegistro(e.Nivel, e.Mensaje, e.Fecha));
            }
            catch (InvalidOperationException)
            {
                // El formulario se está cerrando.
            }
        }

        private void timerEstadisticas_Tick(object? sender, EventArgs e) => ActualizarEstadisticas();

        private void ActualizarEstadisticas()
        {
            IReadOnlyList<Transferencia> transferencias = servidor?.Transferencias ?? [];
            listaTransferencias.Mostrar(transferencias);
            pestanaTransferencias.Text = T("Transferencias", "Transfers") + (transferencias.Count > 0 ? $" ({transferencias.Count})" : string.Empty);

            statusDescargas.Text = $"{T("Descargas", "Downloads")}: {servidor?.DescargasCompletadas ?? 0}";
            statusEnviado.Text = $"{T("Enviado", "Sent")}: {UtilidadesRed.FormatearTamano(servidor?.BytesEnviados ?? 0)}";
            statusConexiones.Text = $"{T("Conexiones activas", "Active connections")}: {servidor?.ConexionesActivas ?? 0}";

            if (servidor is { Activo: false } && !deteniendo)
            {
                (labelEstado.Text, labelEstado.ForeColor) = (T("Terminando descargas…", "Finishing downloads…"), Tema.Actual.Advertencia);
            }
        }

        #endregion

        #region Comando de descarga

        private void Opciones_Changed(object? sender, EventArgs e) => ActualizarComando();

        private void comboHerramienta_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is TipoComando tipo)
            {
                e.Value = GeneradorComandos.Descripcion(tipo);
            }
        }

        private void comboDireccion_DropDown(object? sender, EventArgs e)
        {
            // Las interfaces pueden cambiar (VPN, Wi-Fi...): se refresca la lista al desplegarla.
            CargarDirecciones((comboDireccion.SelectedItem as DireccionLocal)?.Direccion.ToString());
        }

        private void CargarDirecciones(string? preferida)
        {
            IReadOnlyList<DireccionLocal> direcciones = UtilidadesRed.ObtenerDireccionesLocales();

            comboDireccion.BeginUpdate();
            comboDireccion.Items.Clear();
            comboDireccion.Items.AddRange(direcciones.Cast<object>().ToArray());
            int indice = direcciones.ToList().FindIndex(d => d.Direccion.ToString() == preferida);
            comboDireccion.SelectedIndex = indice >= 0 ? indice : 0;
            comboDireccion.EndUpdate();
        }

        private string HostSeleccionado => (comboDireccion.SelectedItem as DireccionLocal)?.Direccion.ToString() ?? "127.0.0.1";

        private int PuertoActual => servidor?.Puerto ?? campoPuerto.Puerto;

        private string? ClaveActual => servidor != null ? servidor.Clave : checkClave.Checked ? claveSiguiente : null;

        /// <summary>Dirección de la página de descarga.</summary>
        private string UrlPagina => GeneradorComandos.UrlPagina(HostSeleccionado, PuertoActual, ClaveActual);

        private void ActualizarComando()
        {
            if (contenido == null || comboHerramienta.SelectedItem is not TipoComando tipo)
            {
                textBoxComando.Text = string.Empty;
            }
            else
            {
                string url = GeneradorComandos.UrlDescarga(HostSeleccionado, PuertoActual, ClaveActual, contenido);
                textBoxComando.Text = GeneradorComandos.Generar(tipo, url, contenido.NombreDescarga);
            }

            btnCopiar.Enabled = textBoxComando.TextLength > 0;
        }

        private async void btnCopiar_Click(object? sender, EventArgs e)
        {
            if (textBoxComando.TextLength == 0)
            {
                return;
            }

            try
            {
                Clipboard.SetText(textBoxComando.Text);
            }
            catch (ExternalException ex)
            {
                AgregarRegistro(NivelRegistro.Error, T($"No se pudo copiar al portapapeles: {ex.Message}", $"Could not copy to the clipboard: {ex.Message}"));
                return;
            }

            btnCopiar.Text = T("¡Copiado!", "Copied!");
            await Task.Delay(1500);
            if (!IsDisposed)
            {
                btnCopiar.Text = T("Copiar", "Copy");
            }
        }

        private void btnAbrir_Click(object? sender, EventArgs e) => AbrirEnNavegador(UrlPagina);

        private void AbrirEnNavegador(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                AgregarRegistro(NivelRegistro.Error, T($"No se pudo abrir el navegador: {ex.Message}", $"Could not open the browser: {ex.Message}"));
            }
        }

        private void btnQr_Click(object? sender, EventArgs e)
        {
            if (servidor == null)
            {
                return;
            }

            bool soloEsteEquipo = comboDireccion.SelectedItem is not DireccionLocal local || IPAddress.IsLoopback(local.Direccion);
            using QrForm ventanaQr = new(UrlPagina, servidor.Contenido.Vacio ? T("Enviar archivos", "Send files") : servidor.Contenido.Nombre, soloEsteEquipo);
            ventanaQr.ShowDialog(this);
        }

        #endregion

        #region Registro

        private void AgregarRegistro(NivelRegistro nivel, string mensaje, DateTime? fecha = null)
        {
            RichTextBox rtb = richTextBoxRegistro;
            RecortarRegistroSiEsNecesario(rtb);

            (string etiqueta, Color color) = nivel switch
            {
                NivelRegistro.Peticion => ("HTTP ", Tema.Actual.Peticion),
                NivelRegistro.Exito => ("OK   ", Tema.Actual.Exito),
                NivelRegistro.Advertencia => ("WARN ", Tema.Actual.Advertencia),
                NivelRegistro.Error => ("ERROR", Tema.Actual.Error),
                _ => ("INFO ", Tema.Actual.Info)
            };

            // Solo la etiqueta va en color; el mensaje se tiñe únicamente en avisos y errores.
            Color colorMensaje = nivel is NivelRegistro.Advertencia or NivelRegistro.Error ? color : Tema.Actual.Texto;

            AnexarTexto(rtb, $"{fecha ?? DateTime.Now:HH:mm:ss}  ", Tema.Actual.TextoSecundario);
            AnexarTexto(rtb, $"{etiqueta}  ", color);
            AnexarTexto(rtb, mensaje + Environment.NewLine, colorMensaje);
            rtb.ScrollToCaret();
        }

        private static void AnexarTexto(RichTextBox rtb, string texto, Color color)
        {
            rtb.SelectionStart = rtb.TextLength;
            rtb.SelectionLength = 0;
            rtb.SelectionColor = color;
            rtb.AppendText(texto);
        }

        private static void RecortarRegistroSiEsNecesario(RichTextBox rtb)
        {
            int lineas = rtb.GetLineFromCharIndex(rtb.TextLength);
            if (lineas < MaximoLineasRegistro)
            {
                return;
            }

            int corte = rtb.GetFirstCharIndexFromLine(LineasARecortar);
            rtb.ReadOnly = false;
            rtb.Select(0, corte);
            rtb.SelectedText = string.Empty;
            rtb.ReadOnly = true;
        }

        private void menuCopiarRegistro_Click(object? sender, EventArgs e)
        {
            string texto = richTextBoxRegistro.SelectionLength > 0 ? richTextBoxRegistro.SelectedText : richTextBoxRegistro.Text;
            if (texto.Length == 0)
            {
                return;
            }

            try
            {
                Clipboard.SetText(texto);
            }
            catch (ExternalException ex)
            {
                AgregarRegistro(NivelRegistro.Error, T($"No se pudo copiar al portapapeles: {ex.Message}", $"Could not copy to the clipboard: {ex.Message}"));
            }
        }

        private void menuGuardarRegistro_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialogo = new()
            {
                Title = T("Guardar registro", "Save log"),
                Filter = T("Archivo de registro (*.log)|*.log|Texto (*.txt)|*.txt", "Log file (*.log)|*.log|Text (*.txt)|*.txt"),
                FileName = $"HttpServer_{DateTime.Now:yyyyMMdd_HHmmss}.log"
            };

            if (dialogo.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                File.WriteAllText(dialogo.FileName, richTextBoxRegistro.Text);
                AgregarRegistro(NivelRegistro.Info, T($"Registro guardado en {dialogo.FileName}", $"Log saved to {dialogo.FileName}"));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                AgregarRegistro(NivelRegistro.Error, T($"No se pudo guardar el registro: {ex.Message}", $"Could not save the log: {ex.Message}"));
            }
        }

        private void menuLimpiarRegistro_Click(object? sender, EventArgs e) => richTextBoxRegistro.Clear();

        #endregion

        #region Estado de la interfaz

        private void ActualizarInterfaz()
        {
            bool activo = servidor != null;

            btnIniciar.Enabled = !activo && !deteniendo && (contenido != null || checkRecibir.Checked);
            btnDetener.Enabled = activo && !deteniendo;
            btnExaminar.Enabled = !activo;
            campoPuerto.Enabled = !activo && !checkPuertoAutomatico.Checked;
            checkPuertoAutomatico.Enabled = !activo;
            AllowDrop = !activo;
            checkClave.Enabled = !activo;
            checkDetenerTrasDescarga.Enabled = !activo;
            comboLimite.Enabled = !activo;
            checkRecibir.Enabled = !activo;
            btnCarpetaRecepcion.Enabled = !activo && checkRecibir.Checked;
            textBoxRecepcion.ForeColor = checkRecibir.Checked ? Tema.Actual.Texto : Tema.Actual.TextoDesactivado;
            btnAbrir.Enabled = activo && !deteniendo;
            btnQr.Enabled = activo && !deteniendo;
            btnCopiar.Enabled = textBoxComando.TextLength > 0;

            (labelEstado.Text, labelEstado.ForeColor) = (activo, deteniendo) switch
            {
                (_, true) => (T("Deteniendo…", "Stopping…"), Tema.Actual.Advertencia),
                (true, _) => (T($"Activo · puerto {servidor!.Puerto}", $"Running · port {servidor.Puerto}"), Tema.Actual.Exito),
                _ => (T("Detenido", "Stopped"), Tema.Actual.TextoSecundario)
            };
        }

        #endregion

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            configuracion.Puerto = checkPuertoAutomatico.Checked ? puertoManual : campoPuerto.Puerto;
            configuracion.PuertoAutomatico = checkPuertoAutomatico.Checked;
            configuracion.TipoComando = comboHerramienta.SelectedItem is TipoComando tipo ? tipo : TipoComando.Wget;
            configuracion.UltimaDireccion = (comboDireccion.SelectedItem as DireccionLocal)?.Direccion.ToString();
            configuracion.UsarClave = checkClave.Checked;
            configuracion.DetenerTrasDescarga = checkDetenerTrasDescarga.Checked;
            configuracion.LimiteMinutos = comboLimite.SelectedItem is int minutos ? minutos : 0;
            configuracion.CarpetaRecepcion = textBoxRecepcion.Text;
            configuracion.Guardar();

            if (servidor == null)
            {
                return;
            }

            // El puerto se cierra ya; lo que queda es esperar a que terminen las conexiones.
            servidor.CerrarPuerto();

            if (e.CloseReason is CloseReason.WindowsShutDown or CloseReason.TaskManagerClosing)
            {
                // No se retrasa el apagado de Windows.
                return;
            }

            // Se cancela este cierre; DetenerServidorAsync vuelve a cerrar la ventana al acabar
            // (también si la parada ya estaba en marcha).
            e.Cancel = true;
            cerrando = true;
            Enabled = false;
            _ = DetenerServidorAsync();
        }
    }
}
