namespace HttpServer.UI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            labelEstado = new IndicadorEstado();
            panelCabecera = new TableLayoutPanel();
            btnTema = new Boton();
            tablaPrincipal = new TableLayoutPanel();
            grupoConfiguracion = new Tarjeta();
            tablaConfiguracion = new TableLayoutPanel();
            labelArchivo = new Label();
            textBoxArchivo = new CampoTexto();
            marcoArchivo = new MarcoCampo();
            btnExaminar = new Boton();
            labelPuerto = new Label();
            panelPuerto = new FlowLayoutPanel();
            campoPuerto = new CampoPuerto();
            marcoPuerto = new MarcoCampo();
            checkPuertoAutomatico = new Casilla();
            menuExaminar = new ContextMenuStrip(components);
            menuElegirArchivos = new ToolStripMenuItem();
            menuElegirCarpeta = new ToolStripMenuItem();
            menuSeparadorExaminar = new ToolStripSeparator();
            menuAgregarArchivos = new ToolStripMenuItem();
            menuAgregarCarpeta = new ToolStripMenuItem();
            labelOpciones = new Label();
            panelOpciones = new FlowLayoutPanel();
            checkClave = new Casilla();
            checkDetenerTrasDescarga = new Casilla();
            comboLimite = new Desplegable();
            labelRecepcion = new Label();
            panelRecepcion = new TableLayoutPanel();
            checkRecibir = new Casilla();
            textBoxRecepcion = new TextBox();
            marcoRecepcion = new MarcoCampo();
            btnCarpetaRecepcion = new Boton();
            panelBotonesServidor = new TableLayoutPanel();
            btnIniciar = new Boton();
            btnDetener = new Boton();
            grupoComando = new Tarjeta();
            tablaComando = new TableLayoutPanel();
            labelDireccion = new Label();
            comboDireccion = new Desplegable();
            labelHerramienta = new Label();
            comboHerramienta = new Desplegable();
            textBoxComando = new TextBox();
            marcoComando = new MarcoCampo();
            btnCopiar = new Boton();
            btnAbrir = new Boton();
            btnQr = new Boton();
            pestanas = new Pestanas();
            pestanaRegistro = new TabPage();
            pestanaTransferencias = new TabPage();
            listaTransferencias = new ListaTransferencias();
            panelRegistro = new PanelRedondeado();
            panelTransferencias = new PanelRedondeado();
            richTextBoxRegistro = new RichTextBox();
            menuRegistro = new ContextMenuStrip(components);
            menuCopiarRegistro = new ToolStripMenuItem();
            menuGuardarRegistro = new ToolStripMenuItem();
            menuSeparadorRegistro = new ToolStripSeparator();
            menuLimpiarRegistro = new ToolStripMenuItem();
            barraEstado = new StatusStrip();
            statusDescargas = new ToolStripStatusLabel();
            statusEnviado = new ToolStripStatusLabel();
            statusConexiones = new ToolStripStatusLabel();
            statusVersion = new ToolStripStatusLabel();
            statusOpciones = new ToolStripDropDownButton();
            menuTema = new ToolStripMenuItem();
            menuTemaSistema = new ToolStripMenuItem();
            menuTemaClaro = new ToolStripMenuItem();
            menuTemaOscuro = new ToolStripMenuItem();
            menuIdioma = new ToolStripMenuItem();
            menuIdiomaSistema = new ToolStripMenuItem();
            menuIdiomaEspanol = new ToolStripMenuItem();
            menuIdiomaIngles = new ToolStripMenuItem();
            menuActualizaciones = new ToolStripMenuItem();
            menuLicencias = new ToolStripMenuItem();
            timerEstadisticas = new System.Windows.Forms.Timer(components);
            toolTip = new ToolTip(components);
            tablaPrincipal.SuspendLayout();
            panelCabecera.SuspendLayout();
            grupoConfiguracion.SuspendLayout();
            tablaConfiguracion.SuspendLayout();
            panelPuerto.SuspendLayout();
            menuExaminar.SuspendLayout();
            panelOpciones.SuspendLayout();
            panelRecepcion.SuspendLayout();
            panelBotonesServidor.SuspendLayout();
            grupoComando.SuspendLayout();
            tablaComando.SuspendLayout();
            pestanas.SuspendLayout();
            pestanaRegistro.SuspendLayout();
            pestanaTransferencias.SuspendLayout();
            panelRegistro.SuspendLayout();
            panelTransferencias.SuspendLayout();
            menuRegistro.SuspendLayout();
            barraEstado.SuspendLayout();
            SuspendLayout();
            //
            // labelEstado
            //
            labelEstado.Anchor = AnchorStyles.Left;
            labelEstado.AutoSize = true;
            labelEstado.Margin = new Padding(0);
            labelEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelEstado.Location = new Point(560, 42);
            labelEstado.Name = "labelEstado";
            labelEstado.Size = new Size(66, 15);
            labelEstado.TabIndex = 0;
            //
            // panelCabecera
            //
            panelCabecera.AutoSize = true;
            panelCabecera.ColumnCount = 2;
            panelCabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelCabecera.ColumnStyles.Add(new ColumnStyle());
            panelCabecera.Controls.Add(labelEstado, 0, 0);
            panelCabecera.Controls.Add(btnTema, 1, 0);
            panelCabecera.Dock = DockStyle.Fill;
            panelCabecera.Margin = new Padding(0, 0, 0, 8);
            panelCabecera.Name = "panelCabecera";
            panelCabecera.RowCount = 1;
            panelCabecera.RowStyles.Add(new RowStyle());
            panelCabecera.TabIndex = 3;
            //
            // btnTema
            //
            btnTema.Estilo = EstiloBoton.Icono;
            btnTema.Font = new Font("Segoe MDL2 Assets", 12F);
            btnTema.Margin = new Padding(0);
            btnTema.Name = "btnTema";
            btnTema.Size = new Size(34, 32);
            btnTema.TabIndex = 1;
            btnTema.Click += btnTema_Click;
            //
            // tablaPrincipal
            //
            tablaPrincipal.ColumnCount = 1;
            tablaPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablaPrincipal.Controls.Add(panelCabecera, 0, 0);
            tablaPrincipal.Controls.Add(grupoConfiguracion, 0, 1);
            tablaPrincipal.Controls.Add(grupoComando, 0, 2);
            tablaPrincipal.Controls.Add(pestanas, 0, 3);
            tablaPrincipal.Dock = DockStyle.Fill;
            tablaPrincipal.Location = new Point(0, 0);
            tablaPrincipal.Name = "tablaPrincipal";
            tablaPrincipal.Padding = new Padding(12, 10, 12, 10);
            tablaPrincipal.RowCount = 4;
            tablaPrincipal.RowStyles.Add(new RowStyle());
            tablaPrincipal.RowStyles.Add(new RowStyle());
            tablaPrincipal.RowStyles.Add(new RowStyle());
            tablaPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tablaPrincipal.Size = new Size(684, 543);
            tablaPrincipal.TabIndex = 1;
            //
            // grupoConfiguracion
            //
            grupoConfiguracion.AutoSize = true;
            grupoConfiguracion.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grupoConfiguracion.Controls.Add(tablaConfiguracion);
            grupoConfiguracion.Dock = DockStyle.Fill;
            grupoConfiguracion.Margin = new Padding(0, 0, 0, 10);
            grupoConfiguracion.Location = new Point(12, 12);
            grupoConfiguracion.Name = "grupoConfiguracion";
            grupoConfiguracion.Padding = new Padding(11, 16, 11, 11);
            grupoConfiguracion.Size = new Size(660, 145);
            grupoConfiguracion.TabIndex = 0;
            grupoConfiguracion.TabStop = false;
            //
            // tablaConfiguracion
            //
            tablaConfiguracion.AutoSize = true;
            tablaConfiguracion.ColumnCount = 4;
            tablaConfiguracion.ColumnStyles.Add(new ColumnStyle());
            tablaConfiguracion.ColumnStyles.Add(new ColumnStyle());
            tablaConfiguracion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablaConfiguracion.ColumnStyles.Add(new ColumnStyle());
            tablaConfiguracion.Controls.Add(labelArchivo, 0, 0);
            tablaConfiguracion.Controls.Add(marcoArchivo, 1, 0);
            tablaConfiguracion.Controls.Add(btnExaminar, 3, 0);
            tablaConfiguracion.SetColumnSpan(marcoArchivo, 2);
            tablaConfiguracion.Controls.Add(labelPuerto, 0, 1);
            tablaConfiguracion.Controls.Add(panelPuerto, 1, 1);
            tablaConfiguracion.SetColumnSpan(panelPuerto, 3);
            tablaConfiguracion.Controls.Add(labelOpciones, 0, 2);
            tablaConfiguracion.Controls.Add(panelOpciones, 1, 2);
            tablaConfiguracion.SetColumnSpan(panelOpciones, 3);
            tablaConfiguracion.Controls.Add(labelRecepcion, 0, 3);
            tablaConfiguracion.Controls.Add(panelRecepcion, 1, 3);
            tablaConfiguracion.SetColumnSpan(panelRecepcion, 2);
            tablaConfiguracion.Controls.Add(btnCarpetaRecepcion, 3, 3);
            tablaConfiguracion.Controls.Add(panelBotonesServidor, 0, 4);
            tablaConfiguracion.Dock = DockStyle.Fill;
            tablaConfiguracion.Location = new Point(9, 24);
            tablaConfiguracion.Name = "tablaConfiguracion";
            tablaConfiguracion.RowCount = 5;
            tablaConfiguracion.RowStyles.Add(new RowStyle());
            tablaConfiguracion.RowStyles.Add(new RowStyle());
            tablaConfiguracion.RowStyles.Add(new RowStyle());
            tablaConfiguracion.RowStyles.Add(new RowStyle());
            tablaConfiguracion.RowStyles.Add(new RowStyle());
            tablaConfiguracion.Size = new Size(642, 112);
            tablaConfiguracion.TabIndex = 0;
            //
            // labelArchivo
            //
            labelArchivo.Anchor = AnchorStyles.Left;
            labelArchivo.AutoSize = true;
            labelArchivo.Location = new Point(3, 9);
            labelArchivo.Name = "labelArchivo";
            labelArchivo.Size = new Size(56, 17);
            labelArchivo.TabIndex = 0;
            //
            // textBoxArchivo
            //
            textBoxArchivo.Location = new Point(65, 5);
            textBoxArchivo.Name = "textBoxArchivo";
            textBoxArchivo.BorderStyle = BorderStyle.None;
            textBoxArchivo.ReadOnly = true;
            textBoxArchivo.Size = new Size(458, 25);
            textBoxArchivo.TabIndex = 1;
            textBoxArchivo.TabStop = false;
            //
            // marcoArchivo
            //
            marcoArchivo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            marcoArchivo.Controls.Add(textBoxArchivo);
            marcoArchivo.Name = "marcoArchivo";
            marcoArchivo.Size = new Size(458, 30);
            marcoArchivo.TabIndex = 1;
            //
            // btnExaminar
            //
            btnExaminar.Location = new Point(529, 3);
            btnExaminar.Name = "btnExaminar";
            btnExaminar.Size = new Size(100, 30);
            btnExaminar.TabIndex = 2;
            btnExaminar.Click += btnExaminar_Click;
            //
            // labelPuerto
            //
            labelPuerto.Anchor = AnchorStyles.Left;
            labelPuerto.AutoSize = true;
            labelPuerto.Location = new Point(3, 42);
            labelPuerto.Name = "labelPuerto";
            labelPuerto.Size = new Size(47, 17);
            labelPuerto.TabIndex = 3;
            //
            // panelPuerto
            //
            panelPuerto.Anchor = AnchorStyles.Left;
            panelPuerto.AutoSize = true;
            panelPuerto.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelPuerto.Controls.Add(marcoPuerto);
            panelPuerto.Controls.Add(checkPuertoAutomatico);
            panelPuerto.Location = new Point(62, 36);
            panelPuerto.Margin = new Padding(0);
            panelPuerto.Name = "panelPuerto";
            panelPuerto.Size = new Size(178, 29);
            panelPuerto.TabIndex = 4;
            panelPuerto.WrapContents = false;
            //
            // campoPuerto
            //
            campoPuerto.Location = new Point(3, 3);
            campoPuerto.Name = "campoPuerto";
            campoPuerto.BorderStyle = BorderStyle.None;
            campoPuerto.Size = new Size(70, 23);
            campoPuerto.TabIndex = 0;
            campoPuerto.TextChanged += Opciones_Changed;
            //
            // marcoPuerto
            //
            marcoPuerto.Anchor = AnchorStyles.Left;
            marcoPuerto.Controls.Add(campoPuerto);
            marcoPuerto.Name = "marcoPuerto";
            marcoPuerto.Size = new Size(74, 30);
            marcoPuerto.TabIndex = 0;
            //
            // checkPuertoAutomatico
            //
            checkPuertoAutomatico.Anchor = AnchorStyles.Left;
            checkPuertoAutomatico.AutoSize = true;
            checkPuertoAutomatico.Location = new Point(82, 5);
            checkPuertoAutomatico.Margin = new Padding(6, 3, 3, 3);
            checkPuertoAutomatico.Name = "checkPuertoAutomatico";
            checkPuertoAutomatico.Size = new Size(88, 19);
            checkPuertoAutomatico.TabIndex = 1;
            checkPuertoAutomatico.CheckedChanged += checkPuertoAutomatico_CheckedChanged;
            //
            // menuExaminar
            //
            menuExaminar.Items.AddRange(new ToolStripItem[] { menuElegirArchivos, menuElegirCarpeta, menuSeparadorExaminar, menuAgregarArchivos, menuAgregarCarpeta });
            menuExaminar.Name = "menuExaminar";
            menuElegirArchivos.Name = "menuElegirArchivos";
            menuElegirArchivos.Click += menuElegirArchivos_Click;
            menuElegirCarpeta.Name = "menuElegirCarpeta";
            menuElegirCarpeta.Click += menuElegirCarpeta_Click;
            menuSeparadorExaminar.Name = "menuSeparadorExaminar";
            menuAgregarArchivos.Name = "menuAgregarArchivos";
            menuAgregarArchivos.Click += menuAgregarArchivos_Click;
            menuAgregarCarpeta.Name = "menuAgregarCarpeta";
            menuAgregarCarpeta.Click += menuAgregarCarpeta_Click;
            //
            // labelOpciones
            //
            labelOpciones.Anchor = AnchorStyles.Left;
            labelOpciones.AutoSize = true;
            labelOpciones.Name = "labelOpciones";
            labelOpciones.TabIndex = 6;
            //
            // panelOpciones
            //
            panelOpciones.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panelOpciones.AutoSize = true;
            panelOpciones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelOpciones.Controls.Add(checkClave);
            panelOpciones.Controls.Add(checkDetenerTrasDescarga);
            panelOpciones.Controls.Add(comboLimite);
            panelOpciones.Margin = new Padding(0);
            panelOpciones.Name = "panelOpciones";
            panelOpciones.TabIndex = 7;
            //
            // checkClave
            //
            checkClave.Anchor = AnchorStyles.Left;
            checkClave.AutoSize = true;
            checkClave.Name = "checkClave";
            checkClave.TabIndex = 0;
            checkClave.CheckedChanged += Opciones_Changed;
            //
            // checkDetenerTrasDescarga
            //
            checkDetenerTrasDescarga.Anchor = AnchorStyles.Left;
            checkDetenerTrasDescarga.AutoSize = true;
            checkDetenerTrasDescarga.Name = "checkDetenerTrasDescarga";
            checkDetenerTrasDescarga.TabIndex = 1;
            //
            // comboLimite
            //
            comboLimite.Anchor = AnchorStyles.Left;
            comboLimite.Name = "comboLimite";
            comboLimite.Size = new Size(170, 30);
            comboLimite.TabIndex = 2;
            comboLimite.Format += comboLimite_Format;
            //
            // labelRecepcion
            //
            labelRecepcion.Anchor = AnchorStyles.Left;
            labelRecepcion.AutoSize = true;
            labelRecepcion.Name = "labelRecepcion";
            labelRecepcion.TabIndex = 8;
            //
            // panelRecepcion
            //
            panelRecepcion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panelRecepcion.AutoSize = true;
            panelRecepcion.ColumnCount = 2;
            panelRecepcion.ColumnStyles.Add(new ColumnStyle());
            panelRecepcion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelRecepcion.Controls.Add(checkRecibir, 0, 0);
            panelRecepcion.Controls.Add(marcoRecepcion, 1, 0);
            panelRecepcion.Margin = new Padding(0);
            panelRecepcion.Name = "panelRecepcion";
            panelRecepcion.RowCount = 1;
            panelRecepcion.RowStyles.Add(new RowStyle());
            panelRecepcion.TabIndex = 9;
            //
            // checkRecibir
            //
            checkRecibir.Anchor = AnchorStyles.Left;
            checkRecibir.AutoSize = true;
            checkRecibir.Name = "checkRecibir";
            checkRecibir.TabIndex = 0;
            checkRecibir.CheckedChanged += checkRecibir_CheckedChanged;
            //
            // textBoxRecepcion
            //
            textBoxRecepcion.Name = "textBoxRecepcion";
            textBoxRecepcion.BorderStyle = BorderStyle.None;
            textBoxRecepcion.ReadOnly = true;
            textBoxRecepcion.TabIndex = 1;
            textBoxRecepcion.TabStop = false;
            //
            // marcoRecepcion
            //
            marcoRecepcion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            marcoRecepcion.Controls.Add(textBoxRecepcion);
            marcoRecepcion.Name = "marcoRecepcion";
            marcoRecepcion.Size = new Size(300, 30);
            marcoRecepcion.TabIndex = 1;
            //
            // btnCarpetaRecepcion
            //
            btnCarpetaRecepcion.Name = "btnCarpetaRecepcion";
            btnCarpetaRecepcion.Size = new Size(100, 30);
            btnCarpetaRecepcion.TabIndex = 10;
            btnCarpetaRecepcion.Click += btnCarpetaRecepcion_Click;
            //
            // panelBotonesServidor
            //
            panelBotonesServidor.AutoSize = true;
            tablaConfiguracion.SetColumnSpan(panelBotonesServidor, 4);
            panelBotonesServidor.ColumnCount = 2;
            panelBotonesServidor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelBotonesServidor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelBotonesServidor.Controls.Add(btnIniciar, 0, 0);
            panelBotonesServidor.Controls.Add(btnDetener, 1, 0);
            panelBotonesServidor.Dock = DockStyle.Fill;
            panelBotonesServidor.Location = new Point(0, 70);
            panelBotonesServidor.Margin = new Padding(0, 3, 0, 0);
            panelBotonesServidor.Name = "panelBotonesServidor";
            panelBotonesServidor.RowCount = 1;
            panelBotonesServidor.RowStyles.Add(new RowStyle());
            panelBotonesServidor.Size = new Size(344, 42);
            panelBotonesServidor.TabIndex = 11;
            //
            // btnIniciar
            //
            btnIniciar.Dock = DockStyle.Fill;
            btnIniciar.Location = new Point(3, 3);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Estilo = EstiloBoton.Principal;
            btnIniciar.Size = new Size(306, 34);
            btnIniciar.TabIndex = 0;
            btnIniciar.Click += btnIniciar_Click;
            //
            // btnDetener
            //
            btnDetener.Dock = DockStyle.Fill;
            btnDetener.Location = new Point(175, 3);
            btnDetener.Name = "btnDetener";
            btnDetener.Estilo = EstiloBoton.Peligro;
            btnDetener.Size = new Size(306, 34);
            btnDetener.TabIndex = 1;
            btnDetener.Click += btnDetener_Click;
            //
            // grupoComando
            //
            grupoComando.AutoSize = true;
            grupoComando.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grupoComando.Controls.Add(tablaComando);
            grupoComando.Dock = DockStyle.Fill;
            grupoComando.Margin = new Padding(0, 0, 0, 10);
            grupoComando.Location = new Point(12, 163);
            grupoComando.Name = "grupoComando";
            grupoComando.Padding = new Padding(11, 16, 11, 11);
            grupoComando.Size = new Size(660, 107);
            grupoComando.TabIndex = 1;
            grupoComando.TabStop = false;
            //
            // tablaComando
            //
            tablaComando.AutoSize = true;
            tablaComando.ColumnCount = 7;
            tablaComando.ColumnStyles.Add(new ColumnStyle());
            tablaComando.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 90F));
            tablaComando.ColumnStyles.Add(new ColumnStyle());
            tablaComando.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tablaComando.ColumnStyles.Add(new ColumnStyle());
            tablaComando.ColumnStyles.Add(new ColumnStyle());
            tablaComando.ColumnStyles.Add(new ColumnStyle());
            tablaComando.Controls.Add(labelDireccion, 0, 0);
            tablaComando.Controls.Add(comboDireccion, 1, 0);
            tablaComando.Controls.Add(labelHerramienta, 2, 0);
            tablaComando.Controls.Add(comboHerramienta, 3, 0);
            tablaComando.Controls.Add(marcoComando, 0, 1);
            tablaComando.Controls.Add(btnCopiar, 4, 1);
            tablaComando.Controls.Add(btnAbrir, 5, 1);
            tablaComando.Controls.Add(btnQr, 6, 1);
            tablaComando.Dock = DockStyle.Fill;
            tablaComando.Location = new Point(9, 24);
            tablaComando.Name = "tablaComando";
            tablaComando.RowCount = 2;
            tablaComando.RowStyles.Add(new RowStyle());
            tablaComando.RowStyles.Add(new RowStyle());
            tablaComando.Size = new Size(642, 74);
            tablaComando.TabIndex = 0;
            //
            // labelDireccion
            //
            labelDireccion.Anchor = AnchorStyles.Left;
            labelDireccion.AutoSize = true;
            labelDireccion.Location = new Point(3, 7);
            labelDireccion.Name = "labelDireccion";
            labelDireccion.Size = new Size(63, 17);
            labelDireccion.TabIndex = 0;
            //
            // comboDireccion
            //
            comboDireccion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboDireccion.DropDownWidth = 320;
            comboDireccion.FormattingEnabled = true;
            comboDireccion.Location = new Point(72, 3);
            comboDireccion.Name = "comboDireccion";
            comboDireccion.Size = new Size(255, 25);
            comboDireccion.TabIndex = 1;
            comboDireccion.DropDown += comboDireccion_DropDown;
            comboDireccion.SelectedIndexChanged += Opciones_Changed;
            //
            // labelHerramienta
            //
            labelHerramienta.Anchor = AnchorStyles.Left;
            labelHerramienta.AutoSize = true;
            labelHerramienta.Location = new Point(333, 7);
            labelHerramienta.Name = "labelHerramienta";
            labelHerramienta.Size = new Size(80, 17);
            labelHerramienta.TabIndex = 2;
            //
            // comboHerramienta
            //
            comboHerramienta.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tablaComando.SetColumnSpan(comboHerramienta, 4);
            comboHerramienta.FormattingEnabled = true;
            comboHerramienta.Location = new Point(419, 3);
            comboHerramienta.Name = "comboHerramienta";
            comboHerramienta.Size = new Size(220, 25);
            comboHerramienta.TabIndex = 3;
            comboHerramienta.Format += comboHerramienta_Format;
            comboHerramienta.SelectedIndexChanged += Opciones_Changed;
            //
            // textBoxComando
            //
            tablaComando.SetColumnSpan(marcoComando, 4);
            textBoxComando.Font = new Font("Consolas", 9.75F);
            textBoxComando.Location = new Point(3, 40);
            textBoxComando.Name = "textBoxComando";
            textBoxComando.BorderStyle = BorderStyle.None;
            textBoxComando.ReadOnly = true;
            textBoxComando.Size = new Size(458, 24);
            textBoxComando.TabIndex = 4;
            //
            // marcoComando
            //
            marcoComando.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            marcoComando.Controls.Add(textBoxComando);
            marcoComando.Name = "marcoComando";
            marcoComando.Size = new Size(458, 30);
            marcoComando.TabIndex = 4;
            //
            // btnCopiar
            //
            btnCopiar.Location = new Point(467, 37);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(80, 30);
            btnCopiar.TabIndex = 5;
            btnCopiar.Click += btnCopiar_Click;
            //
            // btnAbrir
            //
            btnAbrir.Location = new Point(557, 37);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(80, 30);
            btnAbrir.TabIndex = 6;
            btnAbrir.Click += btnAbrir_Click;
            //
            // btnQr
            //
            btnQr.Location = new Point(579, 37);
            btnQr.Name = "btnQr";
            btnQr.Size = new Size(60, 30);
            btnQr.TabIndex = 7;
            btnQr.Click += btnQr_Click;
            //
            // pestanas
            //
            pestanas.Controls.Add(pestanaRegistro);
            pestanas.Controls.Add(pestanaTransferencias);
            pestanas.Dock = DockStyle.Fill;
            pestanas.Margin = new Padding(0);
            pestanas.Name = "pestanas";
            pestanas.Padding = new Point(14, 7);
            pestanas.TabIndex = 2;
            //
            // pestanaRegistro
            //
            pestanaRegistro.Controls.Add(panelRegistro);
            pestanaRegistro.Name = "pestanaRegistro";
            pestanaRegistro.Padding = new Padding(6);
            //
            // pestanaTransferencias
            //
            pestanaTransferencias.Controls.Add(panelTransferencias);
            pestanaTransferencias.Name = "pestanaTransferencias";
            pestanaTransferencias.Padding = new Padding(6);
            //
            // panelTransferencias
            //
            panelTransferencias.Controls.Add(listaTransferencias);
            panelTransferencias.Dock = DockStyle.Fill;
            panelTransferencias.Name = "panelTransferencias";
            panelTransferencias.Padding = new Padding(6);
            panelTransferencias.TabIndex = 0;
            //
            // listaTransferencias
            //
            listaTransferencias.Dock = DockStyle.Fill;
            listaTransferencias.Name = "listaTransferencias";
            listaTransferencias.TabIndex = 0;
            //
            // panelRegistro
            //
            panelRegistro.Controls.Add(richTextBoxRegistro);
            panelRegistro.Dock = DockStyle.Fill;
            panelRegistro.Name = "panelRegistro";
            panelRegistro.Padding = new Padding(8, 6, 2, 6);
            panelRegistro.TabIndex = 0;
            //
            // richTextBoxRegistro
            //
            richTextBoxRegistro.BorderStyle = BorderStyle.None;
            richTextBoxRegistro.ContextMenuStrip = menuRegistro;
            richTextBoxRegistro.DetectUrls = false;
            richTextBoxRegistro.Dock = DockStyle.Fill;
            richTextBoxRegistro.Font = new Font("Consolas", 9.75F);
            richTextBoxRegistro.HideSelection = false;
            richTextBoxRegistro.Location = new Point(9, 24);
            richTextBoxRegistro.Name = "richTextBoxRegistro";
            richTextBoxRegistro.ReadOnly = true;
            richTextBoxRegistro.Size = new Size(642, 222);
            richTextBoxRegistro.TabIndex = 0;
            richTextBoxRegistro.Text = "";
            //
            // menuRegistro
            //
            menuRegistro.Items.AddRange(new ToolStripItem[] { menuCopiarRegistro, menuGuardarRegistro, menuSeparadorRegistro, menuLimpiarRegistro });
            menuRegistro.Name = "menuRegistro";
            menuRegistro.Size = new Size(181, 76);
            //
            // menuCopiarRegistro
            //
            menuCopiarRegistro.Name = "menuCopiarRegistro";
            menuCopiarRegistro.ShortcutKeyDisplayString = "Ctrl+C";
            menuCopiarRegistro.Size = new Size(180, 22);
            menuCopiarRegistro.Click += menuCopiarRegistro_Click;
            //
            // menuGuardarRegistro
            //
            menuGuardarRegistro.Name = "menuGuardarRegistro";
            menuGuardarRegistro.Size = new Size(180, 22);
            menuGuardarRegistro.Click += menuGuardarRegistro_Click;
            //
            // menuSeparadorRegistro
            //
            menuSeparadorRegistro.Name = "menuSeparadorRegistro";
            menuSeparadorRegistro.Size = new Size(177, 6);
            //
            // menuLimpiarRegistro
            //
            menuLimpiarRegistro.Name = "menuLimpiarRegistro";
            menuLimpiarRegistro.Size = new Size(180, 22);
            menuLimpiarRegistro.Click += menuLimpiarRegistro_Click;
            //
            // barraEstado
            //
            barraEstado.RenderMode = ToolStripRenderMode.ManagerRenderMode;
            barraEstado.SizingGrip = false;
            barraEstado.Items.AddRange(new ToolStripItem[] { statusDescargas, statusEnviado, statusConexiones, statusVersion, statusOpciones });
            barraEstado.ShowItemToolTips = true;
            barraEstado.Location = new Point(0, 619);
            barraEstado.Name = "barraEstado";
            barraEstado.Size = new Size(684, 22);
            barraEstado.TabIndex = 2;
            //
            // statusDescargas
            //
            statusDescargas.Name = "statusDescargas";
            statusDescargas.Size = new Size(80, 17);
            //
            // statusEnviado
            //
            statusEnviado.Margin = new Padding(16, 3, 0, 2);
            statusEnviado.Name = "statusEnviado";
            statusEnviado.Size = new Size(80, 17);
            //
            // statusConexiones
            //
            statusConexiones.Margin = new Padding(16, 3, 0, 2);
            statusConexiones.Name = "statusConexiones";
            statusConexiones.Size = new Size(124, 17);
            //
            // statusVersion
            //
            statusVersion.Name = "statusVersion";
            statusVersion.Size = new Size(385, 17);
            statusVersion.Spring = true;
            statusVersion.Click += statusVersion_Click;
            statusVersion.TextAlign = ContentAlignment.MiddleRight;
            //
            // statusOpciones
            //
            statusOpciones.DisplayStyle = ToolStripItemDisplayStyle.Text;
            statusOpciones.DropDownItems.AddRange(new ToolStripItem[] { menuTema, menuIdioma, menuActualizaciones, menuLicencias });
            statusOpciones.Name = "statusOpciones";
            menuTema.DropDownItems.AddRange(new ToolStripItem[] { menuTemaSistema, menuTemaClaro, menuTemaOscuro });
            menuTema.Name = "menuTema";
            menuTemaSistema.Name = "menuTemaSistema";
            menuTemaSistema.Click += menuTema_Click;
            menuTemaClaro.Name = "menuTemaClaro";
            menuTemaClaro.Tag = Tema.Claro;
            menuTemaClaro.Click += menuTema_Click;
            menuTemaOscuro.Name = "menuTemaOscuro";
            menuTemaOscuro.Tag = Tema.Oscuro;
            menuTemaOscuro.Click += menuTema_Click;
            menuIdioma.DropDownItems.AddRange(new ToolStripItem[] { menuIdiomaSistema, menuIdiomaEspanol, menuIdiomaIngles });
            menuIdioma.Name = "menuIdioma";
            menuIdiomaSistema.Name = "menuIdiomaSistema";
            menuIdiomaSistema.Click += menuIdioma_Click;
            menuIdiomaEspanol.Name = "menuIdiomaEspanol";
            menuIdiomaEspanol.Tag = "es";
            menuIdiomaEspanol.Text = "Español";
            menuIdiomaEspanol.Click += menuIdioma_Click;
            menuIdiomaIngles.Name = "menuIdiomaIngles";
            menuIdiomaIngles.Tag = "en";
            menuIdiomaIngles.Text = "English";
            menuIdiomaIngles.Click += menuIdioma_Click;
            menuActualizaciones.CheckOnClick = true;
            menuActualizaciones.Name = "menuActualizaciones";
            menuActualizaciones.CheckedChanged += menuActualizaciones_CheckedChanged;
            menuLicencias.Name = "menuLicencias";
            menuLicencias.Click += menuLicencias_Click;
            //
            // timerEstadisticas
            //
            toolTip.OwnerDraw = true;
            toolTip.Draw += toolTip_Draw;
            timerEstadisticas.Interval = 500;
            timerEstadisticas.Tick += timerEstadisticas_Tick;
            //
            // MainForm
            //
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 680);
            Controls.Add(tablaPrincipal);
            Controls.Add(barraEstado);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(640, 620);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HttpServer";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            DragDrop += MainForm_DragDrop;
            DragEnter += MainForm_DragEnter;
            panelCabecera.ResumeLayout(false);
            panelCabecera.PerformLayout();
            tablaPrincipal.ResumeLayout(false);
            tablaPrincipal.PerformLayout();
            grupoConfiguracion.ResumeLayout(false);
            grupoConfiguracion.PerformLayout();
            tablaConfiguracion.ResumeLayout(false);
            tablaConfiguracion.PerformLayout();
            panelPuerto.ResumeLayout(false);
            panelPuerto.PerformLayout();
            menuExaminar.ResumeLayout(false);
            panelOpciones.ResumeLayout(false);
            panelOpciones.PerformLayout();
            panelRecepcion.ResumeLayout(false);
            panelRecepcion.PerformLayout();
            panelBotonesServidor.ResumeLayout(false);
            grupoComando.ResumeLayout(false);
            grupoComando.PerformLayout();
            tablaComando.ResumeLayout(false);
            tablaComando.PerformLayout();
            pestanaRegistro.ResumeLayout(false);
            pestanaTransferencias.ResumeLayout(false);
            pestanas.ResumeLayout(false);
            panelRegistro.ResumeLayout(false);
            panelTransferencias.ResumeLayout(false);
            menuRegistro.ResumeLayout(false);
            barraEstado.ResumeLayout(false);
            barraEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private IndicadorEstado labelEstado;
        private TableLayoutPanel panelCabecera;
        private Boton btnTema;
        private TableLayoutPanel tablaPrincipal;
        private Tarjeta grupoConfiguracion;
        private TableLayoutPanel tablaConfiguracion;
        private Label labelArchivo;
        private CampoTexto textBoxArchivo;
        private MarcoCampo marcoArchivo;
        private Boton btnExaminar;
        private Label labelPuerto;
        private FlowLayoutPanel panelPuerto;
        private CampoPuerto campoPuerto;
        private MarcoCampo marcoPuerto;
        private Casilla checkPuertoAutomatico;
        private ContextMenuStrip menuExaminar;
        private ToolStripMenuItem menuElegirArchivos;
        private ToolStripMenuItem menuElegirCarpeta;
        private ToolStripSeparator menuSeparadorExaminar;
        private ToolStripMenuItem menuAgregarArchivos;
        private ToolStripMenuItem menuAgregarCarpeta;
        private Label labelOpciones;
        private FlowLayoutPanel panelOpciones;
        private Casilla checkClave;
        private Casilla checkDetenerTrasDescarga;
        private Desplegable comboLimite;
        private Label labelRecepcion;
        private TableLayoutPanel panelRecepcion;
        private Casilla checkRecibir;
        private TextBox textBoxRecepcion;
        private MarcoCampo marcoRecepcion;
        private Boton btnCarpetaRecepcion;
        private TableLayoutPanel panelBotonesServidor;
        private Boton btnIniciar;
        private Boton btnDetener;
        private Tarjeta grupoComando;
        private TableLayoutPanel tablaComando;
        private Label labelDireccion;
        private Desplegable comboDireccion;
        private Label labelHerramienta;
        private Desplegable comboHerramienta;
        private TextBox textBoxComando;
        private MarcoCampo marcoComando;
        private Boton btnCopiar;
        private Boton btnAbrir;
        private Boton btnQr;
        private Pestanas pestanas;
        private TabPage pestanaRegistro;
        private TabPage pestanaTransferencias;
        private ListaTransferencias listaTransferencias;
        private PanelRedondeado panelRegistro;
        private PanelRedondeado panelTransferencias;
        private RichTextBox richTextBoxRegistro;
        private ContextMenuStrip menuRegistro;
        private ToolStripMenuItem menuCopiarRegistro;
        private ToolStripMenuItem menuGuardarRegistro;
        private ToolStripSeparator menuSeparadorRegistro;
        private ToolStripMenuItem menuLimpiarRegistro;
        private StatusStrip barraEstado;
        private ToolStripStatusLabel statusDescargas;
        private ToolStripStatusLabel statusEnviado;
        private ToolStripStatusLabel statusConexiones;
        private ToolStripStatusLabel statusVersion;
        private ToolStripDropDownButton statusOpciones;
        private ToolStripMenuItem menuTema;
        private ToolStripMenuItem menuTemaSistema;
        private ToolStripMenuItem menuTemaClaro;
        private ToolStripMenuItem menuTemaOscuro;
        private ToolStripMenuItem menuIdioma;
        private ToolStripMenuItem menuIdiomaSistema;
        private ToolStripMenuItem menuIdiomaEspanol;
        private ToolStripMenuItem menuIdiomaIngles;
        private ToolStripMenuItem menuActualizaciones;
        private ToolStripMenuItem menuLicencias;
        private System.Windows.Forms.Timer timerEstadisticas;
        private ToolTip toolTip;
    }
}
