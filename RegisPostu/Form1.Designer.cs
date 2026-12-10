namespace RegisPostu
{
    partial class Form1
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            splitContainer1 = new SplitContainer();
            btnEliminar = new Button();
            btnBorrarSitioWeb = new Button();
            btnBorrarEmpresa = new Button();
            btnAddEmpresa = new Button();
            btnAddSitioWeb = new Button();
            cbEmpresa = new ComboBox();
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            cbEstado = new ComboBox();
            dtpFechaPostu = new DateTimePicker();
            cbSitioWeb = new ComboBox();
            lbEstado = new Label();
            lbFechaPostu = new Label();
            lbSitioWeb = new Label();
            lbEmpresa = new Label();
            txtCargo = new TextBox();
            lbCargo = new Label();
            lbRegistrarPostulacion = new Label();
            txtFiltro = new TextBox();
            lbFiltro = new Label();
            dgvHistorial = new DataGridView();
            lbHistorialDePostulacion = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.BackColor = Color.SeaGreen;
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.DarkSlateGray;
            splitContainer1.Panel1.Controls.Add(btnEliminar);
            splitContainer1.Panel1.Controls.Add(btnBorrarSitioWeb);
            splitContainer1.Panel1.Controls.Add(btnBorrarEmpresa);
            splitContainer1.Panel1.Controls.Add(btnAddEmpresa);
            splitContainer1.Panel1.Controls.Add(btnAddSitioWeb);
            splitContainer1.Panel1.Controls.Add(cbEmpresa);
            splitContainer1.Panel1.Controls.Add(btnLimpiar);
            splitContainer1.Panel1.Controls.Add(btnRegistrar);
            splitContainer1.Panel1.Controls.Add(cbEstado);
            splitContainer1.Panel1.Controls.Add(dtpFechaPostu);
            splitContainer1.Panel1.Controls.Add(cbSitioWeb);
            splitContainer1.Panel1.Controls.Add(lbEstado);
            splitContainer1.Panel1.Controls.Add(lbFechaPostu);
            splitContainer1.Panel1.Controls.Add(lbSitioWeb);
            splitContainer1.Panel1.Controls.Add(lbEmpresa);
            splitContainer1.Panel1.Controls.Add(txtCargo);
            splitContainer1.Panel1.Controls.Add(lbCargo);
            splitContainer1.Panel1.Controls.Add(lbRegistrarPostulacion);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.DarkSlateGray;
            splitContainer1.Panel2.Controls.Add(txtFiltro);
            splitContainer1.Panel2.Controls.Add(lbFiltro);
            splitContainer1.Panel2.Controls.Add(dgvHistorial);
            splitContainer1.Panel2.Controls.Add(lbHistorialDePostulacion);
            splitContainer1.Size = new Size(1039, 483);
            splitContainer1.SplitterDistance = 263;
            splitContainer1.TabIndex = 0;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(12, 445);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(198, 23);
            btnEliminar.TabIndex = 19;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnBorrarSitioWeb
            // 
            btnBorrarSitioWeb.BackColor = Color.Teal;
            btnBorrarSitioWeb.FlatStyle = FlatStyle.Flat;
            btnBorrarSitioWeb.Location = new Point(216, 235);
            btnBorrarSitioWeb.Name = "btnBorrarSitioWeb";
            btnBorrarSitioWeb.Size = new Size(31, 23);
            btnBorrarSitioWeb.TabIndex = 18;
            btnBorrarSitioWeb.Text = "-";
            btnBorrarSitioWeb.UseVisualStyleBackColor = false;
            btnBorrarSitioWeb.Click += btnBorrarSitioWeb_Click;
            // 
            // btnBorrarEmpresa
            // 
            btnBorrarEmpresa.BackColor = Color.Teal;
            btnBorrarEmpresa.FlatStyle = FlatStyle.Flat;
            btnBorrarEmpresa.Location = new Point(216, 158);
            btnBorrarEmpresa.Name = "btnBorrarEmpresa";
            btnBorrarEmpresa.Size = new Size(31, 23);
            btnBorrarEmpresa.TabIndex = 17;
            btnBorrarEmpresa.Text = "-";
            btnBorrarEmpresa.UseVisualStyleBackColor = false;
            btnBorrarEmpresa.Click += btnBorrarEmpresa_Click;
            // 
            // btnAddEmpresa
            // 
            btnAddEmpresa.BackColor = Color.Teal;
            btnAddEmpresa.FlatStyle = FlatStyle.Flat;
            btnAddEmpresa.Font = new Font("Segoe UI", 9F);
            btnAddEmpresa.Location = new Point(216, 129);
            btnAddEmpresa.Name = "btnAddEmpresa";
            btnAddEmpresa.Size = new Size(31, 23);
            btnAddEmpresa.TabIndex = 16;
            btnAddEmpresa.Text = "+";
            btnAddEmpresa.UseVisualStyleBackColor = false;
            btnAddEmpresa.Click += btnAddEmpresa_Click;
            // 
            // btnAddSitioWeb
            // 
            btnAddSitioWeb.BackColor = Color.Teal;
            btnAddSitioWeb.FlatStyle = FlatStyle.Flat;
            btnAddSitioWeb.Location = new Point(216, 206);
            btnAddSitioWeb.Name = "btnAddSitioWeb";
            btnAddSitioWeb.Size = new Size(31, 23);
            btnAddSitioWeb.TabIndex = 15;
            btnAddSitioWeb.Text = "+";
            btnAddSitioWeb.UseVisualStyleBackColor = false;
            btnAddSitioWeb.Click += btnAddSitioWeb_Click;
            // 
            // cbEmpresa
            // 
            cbEmpresa.BackColor = Color.SlateGray;
            cbEmpresa.FlatStyle = FlatStyle.Flat;
            cbEmpresa.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cbEmpresa.ForeColor = Color.WhiteSmoke;
            cbEmpresa.FormattingEnabled = true;
            cbEmpresa.Location = new Point(12, 141);
            cbEmpresa.Name = "cbEmpresa";
            cbEmpresa.Size = new Size(198, 28);
            cbEmpresa.TabIndex = 14;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.CadetBlue;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(12, 416);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(198, 23);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.Teal;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(12, 387);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(198, 23);
            btnRegistrar.TabIndex = 12;
            btnRegistrar.Text = "REGISTRAR";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // cbEstado
            // 
            cbEstado.BackColor = Color.SlateGray;
            cbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cbEstado.FlatStyle = FlatStyle.Flat;
            cbEstado.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cbEstado.ForeColor = Color.WhiteSmoke;
            cbEstado.FormattingEnabled = true;
            cbEstado.Location = new Point(12, 331);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(198, 28);
            cbEstado.TabIndex = 11;
            // 
            // dtpFechaPostu
            // 
            dtpFechaPostu.CalendarFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            dtpFechaPostu.CalendarMonthBackground = Color.SlateGray;
            dtpFechaPostu.Font = new Font("Segoe UI", 11F);
            dtpFechaPostu.Location = new Point(12, 274);
            dtpFechaPostu.Name = "dtpFechaPostu";
            dtpFechaPostu.Size = new Size(198, 27);
            dtpFechaPostu.TabIndex = 10;
            // 
            // cbSitioWeb
            // 
            cbSitioWeb.BackColor = Color.SlateGray;
            cbSitioWeb.FlatStyle = FlatStyle.Flat;
            cbSitioWeb.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cbSitioWeb.ForeColor = Color.WhiteSmoke;
            cbSitioWeb.FormattingEnabled = true;
            cbSitioWeb.Location = new Point(12, 215);
            cbSitioWeb.Name = "cbSitioWeb";
            cbSitioWeb.Size = new Size(198, 28);
            cbSitioWeb.TabIndex = 9;
            // 
            // lbEstado
            // 
            lbEstado.AutoSize = true;
            lbEstado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbEstado.ForeColor = Color.WhiteSmoke;
            lbEstado.Location = new Point(12, 309);
            lbEstado.Name = "lbEstado";
            lbEstado.Size = new Size(53, 19);
            lbEstado.TabIndex = 8;
            lbEstado.Text = "Estado";
            // 
            // lbFechaPostu
            // 
            lbFechaPostu.AutoSize = true;
            lbFechaPostu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbFechaPostu.ForeColor = Color.WhiteSmoke;
            lbFechaPostu.Location = new Point(12, 252);
            lbFechaPostu.Name = "lbFechaPostu";
            lbFechaPostu.Size = new Size(128, 19);
            lbFechaPostu.TabIndex = 7;
            lbFechaPostu.Text = "Fecha Postulación";
            // 
            // lbSitioWeb
            // 
            lbSitioWeb.AutoSize = true;
            lbSitioWeb.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbSitioWeb.ForeColor = Color.WhiteSmoke;
            lbSitioWeb.Location = new Point(12, 193);
            lbSitioWeb.Name = "lbSitioWeb";
            lbSitioWeb.Size = new Size(74, 19);
            lbSitioWeb.TabIndex = 5;
            lbSitioWeb.Text = "Sitio Web";
            // 
            // lbEmpresa
            // 
            lbEmpresa.AutoSize = true;
            lbEmpresa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbEmpresa.ForeColor = Color.WhiteSmoke;
            lbEmpresa.Location = new Point(12, 119);
            lbEmpresa.Name = "lbEmpresa";
            lbEmpresa.Size = new Size(66, 19);
            lbEmpresa.TabIndex = 3;
            lbEmpresa.Text = "Empresa";
            // 
            // txtCargo
            // 
            txtCargo.BackColor = Color.SlateGray;
            txtCargo.BorderStyle = BorderStyle.FixedSingle;
            txtCargo.Font = new Font("Segoe UI", 11F);
            txtCargo.ForeColor = Color.WhiteSmoke;
            txtCargo.Location = new Point(12, 74);
            txtCargo.Name = "txtCargo";
            txtCargo.Size = new Size(198, 27);
            txtCargo.TabIndex = 2;
            // 
            // lbCargo
            // 
            lbCargo.AutoSize = true;
            lbCargo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbCargo.ForeColor = Color.WhiteSmoke;
            lbCargo.Location = new Point(12, 56);
            lbCargo.Name = "lbCargo";
            lbCargo.Size = new Size(109, 19);
            lbCargo.TabIndex = 1;
            lbCargo.Text = "Cargo / Puesto";
            // 
            // lbRegistrarPostulacion
            // 
            lbRegistrarPostulacion.AutoSize = true;
            lbRegistrarPostulacion.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lbRegistrarPostulacion.ForeColor = Color.WhiteSmoke;
            lbRegistrarPostulacion.Location = new Point(12, 9);
            lbRegistrarPostulacion.Name = "lbRegistrarPostulacion";
            lbRegistrarPostulacion.Size = new Size(250, 25);
            lbRegistrarPostulacion.TabIndex = 0;
            lbRegistrarPostulacion.Text = "REGISTRAR POSTULACIÓN";
            // 
            // txtFiltro
            // 
            txtFiltro.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFiltro.BackColor = Color.SlateGray;
            txtFiltro.BorderStyle = BorderStyle.FixedSingle;
            txtFiltro.Font = new Font("Segoe UI", 11F);
            txtFiltro.ForeColor = Color.WhiteSmoke;
            txtFiltro.Location = new Point(151, 68);
            txtFiltro.Name = "txtFiltro";
            txtFiltro.Size = new Size(600, 27);
            txtFiltro.TabIndex = 2;
            txtFiltro.TextChanged += txtFiltro_TextChanged;
            // 
            // lbFiltro
            // 
            lbFiltro.AutoSize = true;
            lbFiltro.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbFiltro.ForeColor = Color.WhiteSmoke;
            lbFiltro.Location = new Point(11, 72);
            lbFiltro.Name = "lbFiltro";
            lbFiltro.Size = new Size(134, 19);
            lbFiltro.TabIndex = 1;
            lbFiltro.Text = "Filtrar Postulación:";
            // 
            // dgvHistorial
            // 
            dgvHistorial.AllowUserToResizeRows = false;
            dgvHistorial.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorial.BackgroundColor = Color.DarkSlateGray;
            dgvHistorial.BorderStyle = BorderStyle.None;
            dgvHistorial.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Teal;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.Teal;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvHistorial.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.SeaGreen;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.SlateGray;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvHistorial.DefaultCellStyle = dataGridViewCellStyle2;
            dgvHistorial.EnableHeadersVisualStyles = false;
            dgvHistorial.GridColor = Color.CadetBlue;
            dgvHistorial.Location = new Point(11, 100);
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.RowHeadersVisible = false;
            dgvHistorial.RowTemplate.Height = 27;
            dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorial.Size = new Size(740, 371);
            dgvHistorial.TabIndex = 0;
            dgvHistorial.CellClick += dgvHistorial_CellClick;
            dgvHistorial.ColumnHeaderMouseClick += dgvHistorial_ColumnHeaderMouseClick;
            // 
            // lbHistorialDePostulacion
            // 
            lbHistorialDePostulacion.AutoSize = true;
            lbHistorialDePostulacion.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lbHistorialDePostulacion.ForeColor = Color.WhiteSmoke;
            lbHistorialDePostulacion.Location = new Point(266, 9);
            lbHistorialDePostulacion.Name = "lbHistorialDePostulacion";
            lbHistorialDePostulacion.Size = new Size(296, 25);
            lbHistorialDePostulacion.TabIndex = 0;
            lbHistorialDePostulacion.Text = "HISTORIAL DE POSTULACIONES";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1039, 483);
            Controls.Add(splitContainer1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisPostu";
            Load += Form1_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Label lbCargo;
        private Label lbRegistrarPostulacion;
        private Label lbHistorialDePostulacion;
        private Label lbEmpresa;
        private TextBox txtCargo;
        private ListBox listBox1;
        private Label lbEstado;
        private Label lbFechaPostu;
        private Label lbSitioWeb;
        private Button btnLimpiar;
        private Button btnRegistrar;
        private ComboBox cbEstado;
        private DateTimePicker dtpFechaPostu;
        private ComboBox cbSitioWeb;
        private DataGridView dgvHistorial;
        private ComboBox cbEmpresa;
        private Button btnAddEmpresa;
        private Button btnAddSitioWeb;
        private Button btnBorrarEmpresa;
        private Button btnBorrarSitioWeb;
        private Button btnEliminar;
        private Label lbFiltro;
        private TextBox txtFiltro;
    }
}
