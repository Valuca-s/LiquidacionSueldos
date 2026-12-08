namespace LiquidacionSueldos.Vista
{
    partial class FormRoles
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
            dgvRoles = new DataGridView();
            lblArea = new Label();
            cboArea = new ComboBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblSueldo = new Label();
            nudSueldo = new NumericUpDown();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnBaja = new Button();
            btnLimpiar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRoles).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSueldo).BeginInit();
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
            lblTitulo.Text = "ROLES";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // dgvRoles
            //
            dgvRoles.AllowUserToAddRows = false;
            dgvRoles.AllowUserToDeleteRows = false;
            dgvRoles.AllowUserToResizeRows = false;
            dgvRoles.Location = new Point(20, 75);
            dgvRoles.MultiSelect = false;
            dgvRoles.Name = "dgvRoles";
            dgvRoles.ReadOnly = true;
            dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoles.Size = new Size(520, 355);
            dgvRoles.TabIndex = 0;
            dgvRoles.CellFormatting += dgvRoles_CellFormatting;
            dgvRoles.SelectionChanged += dgvRoles_SelectionChanged;
            //
            // lblArea
            //
            lblArea.BackColor = Color.Transparent;
            lblArea.ForeColor = Color.White;
            lblArea.Location = new Point(560, 75);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(320, 22);
            lblArea.Text = "Área:";
            //
            // cboArea
            //
            cboArea.BackColor = Color.Black;
            cboArea.DropDownStyle = ComboBoxStyle.DropDownList;
            cboArea.FlatStyle = FlatStyle.Flat;
            cboArea.ForeColor = Color.White;
            cboArea.Location = new Point(560, 98);
            cboArea.Name = "cboArea";
            cboArea.Size = new Size(320, 26);
            cboArea.TabIndex = 1;
            //
            // lblNombre
            //
            lblNombre.BackColor = Color.Transparent;
            lblNombre.ForeColor = Color.White;
            lblNombre.Location = new Point(560, 133);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(320, 22);
            lblNombre.Text = "Nombre del rol:";
            //
            // txtNombre
            //
            txtNombre.BackColor = Color.Black;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.ForeColor = Color.White;
            txtNombre.Location = new Point(560, 156);
            txtNombre.MaxLength = 100;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(320, 25);
            txtNombre.TabIndex = 2;
            //
            // lblSueldo
            //
            lblSueldo.BackColor = Color.Transparent;
            lblSueldo.ForeColor = Color.White;
            lblSueldo.Location = new Point(560, 191);
            lblSueldo.Name = "lblSueldo";
            lblSueldo.Size = new Size(320, 22);
            lblSueldo.Text = "Sueldo base mensual ($):";
            //
            // nudSueldo
            //
            nudSueldo.BackColor = Color.Black;
            nudSueldo.BorderStyle = BorderStyle.FixedSingle;
            nudSueldo.DecimalPlaces = 2;
            nudSueldo.ForeColor = Color.White;
            nudSueldo.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudSueldo.Location = new Point(560, 214);
            nudSueldo.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nudSueldo.Name = "nudSueldo";
            nudSueldo.Size = new Size(320, 25);
            nudSueldo.TabIndex = 3;
            nudSueldo.ThousandsSeparator = true;
            //
            // btnAgregar
            //
            btnAgregar.BackColor = Color.FromArgb(112, 112, 112);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.ForeColor = Color.FromArgb(224, 224, 224);
            btnAgregar.Location = new Point(560, 260);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(155, 40);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            //
            // btnModificar
            //
            btnModificar.BackColor = Color.FromArgb(112, 112, 112);
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.ForeColor = Color.FromArgb(224, 224, 224);
            btnModificar.Location = new Point(725, 260);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(155, 40);
            btnModificar.TabIndex = 5;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            //
            // btnBaja
            //
            btnBaja.BackColor = Color.FromArgb(112, 112, 112);
            btnBaja.FlatStyle = FlatStyle.Flat;
            btnBaja.ForeColor = Color.FromArgb(224, 224, 224);
            btnBaja.Location = new Point(560, 308);
            btnBaja.Name = "btnBaja";
            btnBaja.Size = new Size(155, 40);
            btnBaja.TabIndex = 6;
            btnBaja.Text = "Dar de baja";
            btnBaja.UseVisualStyleBackColor = false;
            btnBaja.Click += btnBaja_Click;
            //
            // btnLimpiar
            //
            btnLimpiar.BackColor = Color.FromArgb(112, 112, 112);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.FromArgb(224, 224, 224);
            btnLimpiar.Location = new Point(725, 308);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(155, 40);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            //
            // btnCerrar
            //
            btnCerrar.BackColor = Color.FromArgb(112, 112, 112);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.ForeColor = Color.FromArgb(224, 224, 224);
            btnCerrar.Location = new Point(560, 390);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(320, 40);
            btnCerrar.TabIndex = 8;
            btnCerrar.Text = "Volver";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            //
            // FormRoles
            //
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(121, 85, 58);
            CancelButton = btnCerrar;
            ClientSize = new Size(900, 450);
            Controls.Add(lblTitulo);
            Controls.Add(dgvRoles);
            Controls.Add(lblArea);
            Controls.Add(cboArea);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblSueldo);
            Controls.Add(nudSueldo);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnBaja);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCerrar);
            Font = new Font("Consolas", 11F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormRoles";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Roles";
            Load += FormRoles_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRoles).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSueldo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvRoles;
        private Label lblArea;
        private ComboBox cboArea;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblSueldo;
        private NumericUpDown nudSueldo;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnBaja;
        private Button btnLimpiar;
        private Button btnCerrar;
    }
}