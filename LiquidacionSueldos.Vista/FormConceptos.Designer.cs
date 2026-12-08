namespace LiquidacionSueldos.Vista
{
    partial class FormConceptos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            dgvConceptos = new DataGridView();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblTipo = new Label();
            cboTipo = new ComboBox();
            lblModo = new Label();
            cboModo = new ComboBox();
            lblValor = new Label();
            nudValor = new NumericUpDown();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnBaja = new Button();
            btnLimpiar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvConceptos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudValor).BeginInit();
            SuspendLayout();
            //
            // lblTitulo
            //
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Consolas", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(900, 45);
            lblTitulo.Text = "ADICIONALES Y DEDUCCIONES";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // dgvConceptos
            //
            dgvConceptos.AllowUserToAddRows = false;
            dgvConceptos.AllowUserToDeleteRows = false;
            dgvConceptos.AllowUserToResizeRows = false;
            dgvConceptos.Location = new Point(20, 75);
            dgvConceptos.MultiSelect = false;
            dgvConceptos.Name = "dgvConceptos";
            dgvConceptos.ReadOnly = true;
            dgvConceptos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConceptos.Size = new Size(520, 370);
            dgvConceptos.TabIndex = 0;
            dgvConceptos.CellFormatting += dgvConceptos_CellFormatting;
            dgvConceptos.SelectionChanged += dgvConceptos_SelectionChanged;
            //
            // lblNombre
            //
            lblNombre.BackColor = Color.Transparent;
            lblNombre.ForeColor = Color.White;
            lblNombre.Location = new Point(560, 75);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(320, 22);
            lblNombre.Text = "Nombre:";
            //
            // txtNombre
            //
            txtNombre.BackColor = Color.Black;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.ForeColor = Color.White;
            txtNombre.Location = new Point(560, 98);
            txtNombre.MaxLength = 100;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(320, 25);
            txtNombre.TabIndex = 1;
            //
            // lblDescripcion
            //
            lblDescripcion.BackColor = Color.Transparent;
            lblDescripcion.ForeColor = Color.White;
            lblDescripcion.Location = new Point(560, 130);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(320, 22);
            lblDescripcion.Text = "Descripción (opcional):";
            //
            // txtDescripcion
            //
            txtDescripcion.BackColor = Color.Black;
            txtDescripcion.BorderStyle = BorderStyle.FixedSingle;
            txtDescripcion.ForeColor = Color.White;
            txtDescripcion.Location = new Point(560, 153);
            txtDescripcion.MaxLength = 250;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(320, 25);
            txtDescripcion.TabIndex = 2;
            //
            // lblTipo
            //
            lblTipo.BackColor = Color.Transparent;
            lblTipo.ForeColor = Color.White;
            lblTipo.Location = new Point(560, 185);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(150, 22);
            lblTipo.Text = "Tipo:";
            //
            // cboTipo
            //
            cboTipo.BackColor = Color.Black;
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FlatStyle = FlatStyle.Flat;
            cboTipo.ForeColor = Color.White;
            cboTipo.Location = new Point(560, 208);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(150, 26);
            cboTipo.TabIndex = 3;
            //
            // lblModo
            //
            lblModo.BackColor = Color.Transparent;
            lblModo.ForeColor = Color.White;
            lblModo.Location = new Point(730, 185);
            lblModo.Name = "lblModo";
            lblModo.Size = new Size(150, 22);
            lblModo.Text = "Modo:";
            //
            // cboModo
            //
            cboModo.BackColor = Color.Black;
            cboModo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboModo.FlatStyle = FlatStyle.Flat;
            cboModo.ForeColor = Color.White;
            cboModo.Location = new Point(730, 208);
            cboModo.Name = "cboModo";
            cboModo.Size = new Size(150, 26);
            cboModo.TabIndex = 4;
            cboModo.SelectedIndexChanged += cboModo_SelectedIndexChanged;
            //
            // lblValor
            //
            lblValor.BackColor = Color.Transparent;
            lblValor.ForeColor = Color.White;
            lblValor.Location = new Point(560, 243);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(320, 22);
            lblValor.Text = "Monto ($):";
            //
            // nudValor
            //
            nudValor.BackColor = Color.Black;
            nudValor.BorderStyle = BorderStyle.FixedSingle;
            nudValor.DecimalPlaces = 2;
            nudValor.ForeColor = Color.White;
            nudValor.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudValor.Location = new Point(560, 266);
            nudValor.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nudValor.Name = "nudValor";
            nudValor.Size = new Size(320, 25);
            nudValor.TabIndex = 5;
            nudValor.ThousandsSeparator = true;
            //
            // btnAgregar
            //
            btnAgregar.BackColor = Color.FromArgb(112, 112, 112);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.ForeColor = Color.FromArgb(224, 224, 224);
            btnAgregar.Location = new Point(560, 305);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(155, 40);
            btnAgregar.TabIndex = 6;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            //
            // btnModificar
            //
            btnModificar.BackColor = Color.FromArgb(112, 112, 112);
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.ForeColor = Color.FromArgb(224, 224, 224);
            btnModificar.Location = new Point(725, 305);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(155, 40);
            btnModificar.TabIndex = 7;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            //
            // btnBaja
            //
            btnBaja.BackColor = Color.FromArgb(112, 112, 112);
            btnBaja.FlatStyle = FlatStyle.Flat;
            btnBaja.ForeColor = Color.FromArgb(224, 224, 224);
            btnBaja.Location = new Point(560, 353);
            btnBaja.Name = "btnBaja";
            btnBaja.Size = new Size(155, 40);
            btnBaja.TabIndex = 8;
            btnBaja.Text = "Dar de baja";
            btnBaja.UseVisualStyleBackColor = false;
            btnBaja.Click += btnBaja_Click;
            //
            // btnLimpiar
            //
            btnLimpiar.BackColor = Color.FromArgb(112, 112, 112);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.FromArgb(224, 224, 224);
            btnLimpiar.Location = new Point(725, 353);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(155, 40);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            //
            // btnCerrar
            //
            btnCerrar.BackColor = Color.FromArgb(112, 112, 112);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.ForeColor = Color.FromArgb(224, 224, 224);
            btnCerrar.Location = new Point(560, 405);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(320, 40);
            btnCerrar.TabIndex = 10;
            btnCerrar.Text = "Volver";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            //
            // FormConceptos
            //
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(121, 85, 58);
            CancelButton = btnCerrar;
            ClientSize = new Size(900, 465);
            Controls.Add(lblTitulo);
            Controls.Add(dgvConceptos);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblDescripcion);
            Controls.Add(txtDescripcion);
            Controls.Add(lblTipo);
            Controls.Add(cboTipo);
            Controls.Add(lblModo);
            Controls.Add(cboModo);
            Controls.Add(lblValor);
            Controls.Add(nudValor);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnBaja);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCerrar);
            Font = new Font("Consolas", 11F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormConceptos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Adicionales y deducciones";
            Load += FormConceptos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvConceptos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudValor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvConceptos;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblModo;
        private ComboBox cboModo;
        private Label lblValor;
        private NumericUpDown nudValor;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnBaja;
        private Button btnLimpiar;
        private Button btnCerrar;
    }
}