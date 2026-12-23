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
            labelEstado = new Label();
            tablaPrincipal = new TableLayoutPanel();
            grupoConfiguracion = new GroupBox();
            tablaConfiguracion = new TableLayoutPanel();
            labelArchivo = new Label();
            textBoxArchivo = new TextBox();
            btnExaminar = new Button();
            labelPuerto = new Label();
            panelPuerto = new FlowLayoutPanel();
            campoPuerto = new CampoPuerto();
            checkPuertoAutomatico = new CheckBox();
            panelBotonesServidor = new TableLayoutPanel();
            btnIniciar = new Button();
            btnDetener = new Button();
            grupoComando = new GroupBox();
            tablaComando = new TableLayoutPanel();
            labelDireccion = new Label();
            comboDireccion = new ComboBox();
            labelHerramienta = new Label();
            comboHerramienta = new ComboBox();
            textBoxComando = new TextBox();
            btnCopiar = new Button();
            btnAbrir = new Button();
            btnQr = new Button();
            grupoRegistro = new GroupBox();
            panelBordeRegistro = new Panel();
            panelRegistro = new Panel();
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
            statusLicencias = new ToolStripStatusLabel();
            timerEstadisticas = new System.Windows.Forms.Timer(components);
            toolTip = new ToolTip(components);
            tablaPrincipal.SuspendLayout();
            grupoConfiguracion.SuspendLayout();
            tablaConfiguracion.SuspendLayout();
            panelPuerto.SuspendLayout();
            panelBotonesServidor.SuspendLayout();
            grupoComando.SuspendLayout();
            tablaComando.SuspendLayout();
            grupoRegistro.SuspendLayout();
            panelBordeRegistro.SuspendLayout();
            panelRegistro.SuspendLayout();
            menuRegistro.SuspendLayout();
            barraEstado.SuspendLayout();
            SuspendLayout();
            //
            // labelEstado
            //
            labelEstado.Anchor = AnchorStyles.Right;
            labelEstado.AutoSize = true;
            tablaConfiguracion.SetColumnSpan(labelEstado, 2);
            labelEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelEstado.Location = new Point(560, 42);
            labelEstado.Name = "labelEstado";
            labelEstado.Size = new Size(66, 15);
            labelEstado.TabIndex = 5;
            labelEstado.Text = "Detenido";
            //
            // tablaPrincipal
            //
            tablaPrincipal.ColumnCount = 1;
            tablaPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablaPrincipal.Controls.Add(grupoConfiguracion, 0, 0);
            tablaPrincipal.Controls.Add(grupoComando, 0, 1);
            tablaPrincipal.Controls.Add(grupoRegistro, 0, 2);
            tablaPrincipal.Dock = DockStyle.Fill;
            tablaPrincipal.Location = new Point(0, 0);
            tablaPrincipal.Name = "tablaPrincipal";
            tablaPrincipal.Padding = new Padding(12, 10, 12, 10);
            tablaPrincipal.RowCount = 3;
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
            grupoConfiguracion.Padding = new Padding(9, 6, 9, 9);
            grupoConfiguracion.Size = new Size(660, 145);
            grupoConfiguracion.TabIndex = 0;
            grupoConfiguracion.TabStop = false;
            grupoConfiguracion.Text = "Servidor";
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
            tablaConfiguracion.Controls.Add(textBoxArchivo, 1, 0);
            tablaConfiguracion.Controls.Add(btnExaminar, 3, 0);
            tablaConfiguracion.SetColumnSpan(textBoxArchivo, 2);
            tablaConfiguracion.Controls.Add(labelPuerto, 0, 1);
            tablaConfiguracion.Controls.Add(panelPuerto, 1, 1);
            tablaConfiguracion.Controls.Add(labelEstado, 2, 1);
            tablaConfiguracion.Controls.Add(panelBotonesServidor, 0, 2);
            tablaConfiguracion.Dock = DockStyle.Fill;
            tablaConfiguracion.Location = new Point(9, 24);
            tablaConfiguracion.Name = "tablaConfiguracion";
            tablaConfiguracion.RowCount = 3;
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
            labelArchivo.Text = "Archivo";
            //
            // textBoxArchivo
            //
            textBoxArchivo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBoxArchivo.Location = new Point(65, 5);
            textBoxArchivo.Name = "textBoxArchivo";
            textBoxArchivo.PlaceholderText = "Selecciona un archivo o arrástralo a la ventana";
            textBoxArchivo.ReadOnly = true;
            textBoxArchivo.Size = new Size(458, 25);
            textBoxArchivo.TabIndex = 1;
            textBoxArchivo.TabStop = false;
            //
            // btnExaminar
            //
            btnExaminar.Location = new Point(529, 3);
            btnExaminar.Name = "btnExaminar";
            btnExaminar.Size = new Size(100, 27);
            btnExaminar.TabIndex = 2;
            btnExaminar.Text = "Examinar…";
            toolTip.SetToolTip(btnExaminar, "Elegir el archivo que se va a compartir");
            btnExaminar.UseVisualStyleBackColor = true;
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
            labelPuerto.Text = "Puerto";
            //
            // panelPuerto
            //
            panelPuerto.Anchor = AnchorStyles.Left;
            panelPuerto.AutoSize = true;
            panelPuerto.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelPuerto.Controls.Add(campoPuerto);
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
            campoPuerto.Anchor = AnchorStyles.Left;
            campoPuerto.Location = new Point(3, 3);
            campoPuerto.Name = "campoPuerto";
            campoPuerto.Size = new Size(70, 23);
            campoPuerto.TabIndex = 0;
            toolTip.SetToolTip(campoPuerto, "Puerto TCP en el que escuchará el servidor (1-65535)");
            campoPuerto.TextChanged += Opciones_Changed;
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
            checkPuertoAutomatico.Text = "Automático";
            toolTip.SetToolTip(checkPuertoAutomatico, $"Buscar un puerto libre a partir del {Core.Configuracion.PuertoBase}");
            checkPuertoAutomatico.UseVisualStyleBackColor = true;
            checkPuertoAutomatico.CheckedChanged += checkPuertoAutomatico_CheckedChanged;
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
            panelBotonesServidor.TabIndex = 6;
            //
            // btnIniciar
            //
            btnIniciar.Dock = DockStyle.Fill;
            btnIniciar.Location = new Point(3, 3);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(306, 30);
            btnIniciar.TabIndex = 0;
            btnIniciar.Text = "Iniciar servidor";
            toolTip.SetToolTip(btnIniciar, "Publicar el archivo en el puerto indicado");
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            //
            // btnDetener
            //
            btnDetener.Dock = DockStyle.Fill;
            btnDetener.Location = new Point(175, 3);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(306, 30);
            btnDetener.TabIndex = 1;
            btnDetener.Text = "Detener servidor";
            toolTip.SetToolTip(btnDetener, "Dejar de publicar el archivo y cerrar las conexiones");
            btnDetener.UseVisualStyleBackColor = true;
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
            grupoComando.Padding = new Padding(9, 6, 9, 9);
            grupoComando.Size = new Size(660, 107);
            grupoComando.TabIndex = 1;
            grupoComando.TabStop = false;
            grupoComando.Text = "Comando de descarga";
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
            tablaComando.Controls.Add(textBoxComando, 0, 1);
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
            labelDireccion.Text = "Dirección";
            //
            // comboDireccion
            //
            comboDireccion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboDireccion.DropDownWidth = 320;
            comboDireccion.DropDownStyle = ComboBoxStyle.DropDownList;
            comboDireccion.FormattingEnabled = true;
            comboDireccion.Location = new Point(72, 3);
            comboDireccion.Name = "comboDireccion";
            comboDireccion.Size = new Size(255, 25);
            comboDireccion.TabIndex = 1;
            toolTip.SetToolTip(comboDireccion, "IP de este equipo que usará el cliente para conectarse");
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
            labelHerramienta.Text = "Herramienta";
            //
            // comboHerramienta
            //
            comboHerramienta.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tablaComando.SetColumnSpan(comboHerramienta, 4);
            comboHerramienta.DropDownStyle = ComboBoxStyle.DropDownList;
            comboHerramienta.FormattingEnabled = true;
            comboHerramienta.Location = new Point(419, 3);
            comboHerramienta.Name = "comboHerramienta";
            comboHerramienta.Size = new Size(220, 25);
            comboHerramienta.TabIndex = 3;
            toolTip.SetToolTip(comboHerramienta, "Formato del comando según el sistema del equipo cliente");
            comboHerramienta.Format += comboHerramienta_Format;
            comboHerramienta.SelectedIndexChanged += Opciones_Changed;
            //
            // textBoxComando
            //
            textBoxComando.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tablaComando.SetColumnSpan(textBoxComando, 4);
            textBoxComando.Font = new Font("Consolas", 9.75F);
            textBoxComando.Location = new Point(3, 40);
            textBoxComando.Name = "textBoxComando";
            textBoxComando.ReadOnly = true;
            textBoxComando.Size = new Size(458, 24);
            textBoxComando.TabIndex = 4;
            //
            // btnCopiar
            //
            btnCopiar.Location = new Point(467, 37);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(80, 27);
            btnCopiar.TabIndex = 5;
            btnCopiar.Text = "Copiar";
            toolTip.SetToolTip(btnCopiar, "Copiar el comando al portapapeles");
            btnCopiar.UseVisualStyleBackColor = true;
            btnCopiar.Click += btnCopiar_Click;
            //
            // btnAbrir
            //
            btnAbrir.Location = new Point(557, 37);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(80, 27);
            btnAbrir.TabIndex = 6;
            btnAbrir.Text = "Abrir";
            toolTip.SetToolTip(btnAbrir, "Abrir la página de descarga en el navegador");
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            //
            // btnQr
            //
            btnQr.Location = new Point(579, 37);
            btnQr.Name = "btnQr";
            btnQr.Size = new Size(60, 27);
            btnQr.TabIndex = 7;
            btnQr.Text = "QR";
            toolTip.SetToolTip(btnQr, "Mostrar un código QR para descargar el archivo con el móvil");
            btnQr.UseVisualStyleBackColor = true;
            btnQr.Click += btnQr_Click;
            //
            // grupoRegistro
            //
            grupoRegistro.Controls.Add(panelBordeRegistro);
            grupoRegistro.Dock = DockStyle.Fill;
            grupoRegistro.Margin = new Padding(0);
            grupoRegistro.Location = new Point(12, 276);
            grupoRegistro.Name = "grupoRegistro";
            grupoRegistro.Padding = new Padding(9, 6, 9, 9);
            grupoRegistro.Size = new Size(660, 255);
            grupoRegistro.TabIndex = 2;
            grupoRegistro.TabStop = false;
            grupoRegistro.Text = "Registro";
            //
            // panelBordeRegistro
            //
            panelBordeRegistro.BackColor = SystemColors.ActiveBorder;
            panelBordeRegistro.Controls.Add(panelRegistro);
            panelBordeRegistro.Dock = DockStyle.Fill;
            panelBordeRegistro.Name = "panelBordeRegistro";
            panelBordeRegistro.Padding = new Padding(1);
            panelBordeRegistro.TabIndex = 0;
            //
            // panelRegistro
            //
            panelRegistro.BackColor = SystemColors.Window;
            panelRegistro.Controls.Add(richTextBoxRegistro);
            panelRegistro.Dock = DockStyle.Fill;
            panelRegistro.Name = "panelRegistro";
            panelRegistro.Padding = new Padding(6, 4, 0, 4);
            panelRegistro.TabIndex = 0;
            //
            // richTextBoxRegistro
            //
            richTextBoxRegistro.BackColor = SystemColors.Window;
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
            menuCopiarRegistro.Text = "Copiar";
            menuCopiarRegistro.Click += menuCopiarRegistro_Click;
            //
            // menuGuardarRegistro
            //
            menuGuardarRegistro.Name = "menuGuardarRegistro";
            menuGuardarRegistro.Size = new Size(180, 22);
            menuGuardarRegistro.Text = "Guardar registro…";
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
            menuLimpiarRegistro.Text = "Limpiar registro";
            menuLimpiarRegistro.Click += menuLimpiarRegistro_Click;
            //
            // barraEstado
            //
            barraEstado.SizingGrip = false;
            barraEstado.Items.AddRange(new ToolStripItem[] { statusDescargas, statusEnviado, statusConexiones, statusVersion, statusLicencias });
            barraEstado.Location = new Point(0, 619);
            barraEstado.Name = "barraEstado";
            barraEstado.Size = new Size(684, 22);
            barraEstado.TabIndex = 2;
            //
            // statusDescargas
            //
            statusDescargas.Name = "statusDescargas";
            statusDescargas.Size = new Size(80, 17);
            statusDescargas.Text = "Descargas: 0";
            //
            // statusEnviado
            //
            statusEnviado.Margin = new Padding(16, 3, 0, 2);
            statusEnviado.Name = "statusEnviado";
            statusEnviado.Size = new Size(80, 17);
            statusEnviado.Text = "Enviado: 0 B";
            //
            // statusConexiones
            //
            statusConexiones.Margin = new Padding(16, 3, 0, 2);
            statusConexiones.Name = "statusConexiones";
            statusConexiones.Size = new Size(124, 17);
            statusConexiones.Text = "Conexiones activas: 0";
            //
            // statusVersion
            //
            statusVersion.ForeColor = SystemColors.GrayText;
            statusVersion.Name = "statusVersion";
            statusVersion.Size = new Size(385, 17);
            statusVersion.Spring = true;
            statusVersion.Text = "v2.0.0";
            statusVersion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // statusLicencias
            // 
            statusLicencias.IsLink = true;
            statusLicencias.Name = "statusLicencias";
            statusLicencias.Size = new Size(55, 17);
            statusLicencias.Text = "Licencias";
            statusLicencias.Click += statusLicencias_Click;
            //
            // timerEstadisticas
            //
            timerEstadisticas.Interval = 500;
            timerEstadisticas.Tick += timerEstadisticas_Tick;
            //
            // MainForm
            //
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(680, 520);
            Controls.Add(tablaPrincipal);
            Controls.Add(barraEstado);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(560, 460);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HttpServer";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            DragDrop += MainForm_DragDrop;
            DragEnter += MainForm_DragEnter;
            tablaPrincipal.ResumeLayout(false);
            tablaPrincipal.PerformLayout();
            grupoConfiguracion.ResumeLayout(false);
            grupoConfiguracion.PerformLayout();
            tablaConfiguracion.ResumeLayout(false);
            tablaConfiguracion.PerformLayout();
            panelPuerto.ResumeLayout(false);
            panelPuerto.PerformLayout();
            panelBotonesServidor.ResumeLayout(false);
            grupoComando.ResumeLayout(false);
            grupoComando.PerformLayout();
            tablaComando.ResumeLayout(false);
            tablaComando.PerformLayout();
            grupoRegistro.ResumeLayout(false);
            panelBordeRegistro.ResumeLayout(false);
            panelRegistro.ResumeLayout(false);
            menuRegistro.ResumeLayout(false);
            barraEstado.ResumeLayout(false);
            barraEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelEstado;
        private TableLayoutPanel tablaPrincipal;
        private GroupBox grupoConfiguracion;
        private TableLayoutPanel tablaConfiguracion;
        private Label labelArchivo;
        private TextBox textBoxArchivo;
        private Button btnExaminar;
        private Label labelPuerto;
        private FlowLayoutPanel panelPuerto;
        private CampoPuerto campoPuerto;
        private CheckBox checkPuertoAutomatico;
        private TableLayoutPanel panelBotonesServidor;
        private Button btnIniciar;
        private Button btnDetener;
        private GroupBox grupoComando;
        private TableLayoutPanel tablaComando;
        private Label labelDireccion;
        private ComboBox comboDireccion;
        private Label labelHerramienta;
        private ComboBox comboHerramienta;
        private TextBox textBoxComando;
        private Button btnCopiar;
        private Button btnAbrir;
        private Button btnQr;
        private GroupBox grupoRegistro;
        private Panel panelBordeRegistro;
        private Panel panelRegistro;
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
        private ToolStripStatusLabel statusLicencias;
        private System.Windows.Forms.Timer timerEstadisticas;
        private ToolTip toolTip;
    }
}
