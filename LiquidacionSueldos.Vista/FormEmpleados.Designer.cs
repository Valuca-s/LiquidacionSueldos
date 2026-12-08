namespace LiquidacionSueldos.Vista
{
    partial class FormEmpleados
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
            dgvEmpleados = new DataGridView();
            lblLegajo = new Label();
            nudLegajo = new NumericUpDown();
            lblDni = new Label();
            txtDni = new TextBox();
            lblApellido = new Label();
            txtApellido = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblIngreso = new Label();
            dtpIngreso = new DateTimePicker();
            lblArea = new Label();
            cboArea = new ComboBox();
            lblRol = new Label();
            cboRol = new ComboBox();
            lblSueldoTitulo = new Label();
            lblSueldo = new Label();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnBaja = new Button();
            btnLimpiar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLegajo).BeginInit();
            SuspendLayout();
            //
            // lblTitulo
            //
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Consolas", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(1100, 45);
            lblTitulo.Text = "EMPLEADOS";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // dgvEmpleados
            //
            dgvEmpleados.AllowUserToAddRows = false;
            dgvEmpleados.AllowUserToDeleteRows = false;
            dgvEmpleados.AllowUserToResizeRows = false;
            dgvEmpleados.Location = new Point(20, 70);
            dgvEmpleados.MultiSelect = false;
            dgvEmpleados.Name = "dgvEmpleados";
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.Size = new Size(640, 470);
            dgvEmpleados.TabIndex = 0;
            dgvEmpleados.CellFormatting += dgvEmpleados_CellFormatting;
            dgvEmpleados.SelectionChanged += dgvEmpleados_SelectionChanged;
            //
            // lblLegajo
            //
            lblLegajo.BackColor = Color.Transparent;
            lblLegajo.ForeColor = Color.White;
            lblLegajo.Location = new Point(680, 70);
            lblLegajo.Name = "lblLegajo";
            lblLegajo.Size = new Size(190, 22);
            lblLegajo.Text = "Legajo:";
            //
            // nudLegajo
            //
            nudLegajo.BackColor = Color.Black;
            nudLegajo.BorderStyle = BorderStyle.FixedSingle;
            nudLegajo.ForeColor = Color.White;
            nudLegajo.Location = new Point(680, 93);
            nudLegajo.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudLegajo.Name = "nudLegajo";
            nudLegajo.Size = new Size(190, 25);
            nudLegajo.TabIndex = 1;
            //
            // lblDni
            //
            lblDni.BackColor = Color.Transparent;
            lblDni.ForeColor = Color.White;
            lblDni.Location = new Point(890, 70);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(190, 22);
            lblDni.Text = "DNI:";
            //
            // txtDni
            //
            txtDni.BackColor = Color.Black;
            txtDni.BorderStyle = BorderStyle.FixedSingle;
            txtDni.ForeColor = Color.White;
            txtDni.Location = new Point(890, 93);
            txtDni.MaxLength = 15;
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(190, 25);
            txtDni.TabIndex = 2;
            //
            // lblApellido
            //
            lblApellido.BackColor = Color.Transparent;
            lblApellido.ForeColor = Color.White;
            lblApellido.Location = new Point(680, 128);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(190, 22);
            lblApellido.Text = "Apellido:";
            //
            // txtApellido
            //
            txtApellido.BackColor = Color.Black;
            txtApellido.BorderStyle = BorderStyle.FixedSingle;
            txtApellido.ForeColor = Color.White;
            txtApellido.Location = new Point(680, 151);
            txtApellido.MaxLength = 100;
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(190, 25);
            txtApellido.TabIndex = 3;
            //
            // lblNombre
            //
            lblNombre.BackColor = Color.Transparent;
            lblNombre.ForeColor = Color.White;
            lblNombre.Location = new Point(890, 128);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(190, 22);
            lblNombre.Text = "Nombre:";
            //
            // txtNombre
            //
            txtNombre.BackColor = Color.Black;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.ForeColor = Color.White;
            txtNombre.Location = new Point(890, 151);
            txtNombre.MaxLength = 100;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(190, 25);
            txtNombre.TabIndex = 4;
            //
            // lblIngreso
            //
            lblIngreso.BackColor = Color.Transparent;
            lblIngreso.ForeColor = Color.White;
            lblIngreso.Location = new Point(680, 186);
            lblIngreso.Name = "lblIngreso";
            lblIngreso.Size = new Size(190, 22);
            lblIngreso.Text = "Fecha de ingreso:";
            //
            // dtpIngreso
            //
            dtpIngreso.Format = DateTimePickerFormat.Short;
            dtpIngreso.Location = new Point(680, 209);
            dtpIngreso.Name = "dtpIngreso";
            dtpIngreso.Size = new Size(190, 25);
            dtpIngreso.TabIndex = 5;
            //
            // lblArea
            //
            lblArea.BackColor = Color.Transparent;
            lblArea.ForeColor = Color.White;
            lblArea.Location = new Point(680, 244);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(190, 22);
            lblArea.Text = "Área:";
            //
            // cboArea
            //
            cboArea.BackColor = Color.Black;
            cboArea.DropDownStyle = ComboBoxStyle.DropDownList;
            cboArea.FlatStyle = FlatStyle.Flat;
            cboArea.ForeColor = Color.White;
            cboArea.Location = new Point(680, 267);
            cboArea.Name = "cboArea";
            cboArea.Size = new Size(190, 26);
            cboArea.TabIndex = 6;
            cboArea.SelectedIndexChanged += cboArea_SelectedIndexChanged;
            //
            // lblRol
            //
            lblRol.BackColor = Color.Transparent;
            lblRol.ForeColor = Color.White;
            lblRol.Location = new Point(890, 244);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(190, 22);
            lblRol.Text = "Rol:";
            //
            // cboRol
            //
            cboRol.BackColor = Color.Black;
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.FlatStyle = FlatStyle.Flat;
            cboRol.ForeColor = Color.White;
            cboRol.Location = new Point(890, 267);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(190, 26);
            cboRol.TabIndex = 7;
            cboRol.SelectedIndexChanged += cboRol_SelectedIndexChanged;
            //
            // lblSueldoTitulo
            //
            lblSueldoTitulo.BackColor = Color.Transparent;
            lblSueldoTitulo.ForeColor = Color.White;
            lblSueldoTitulo.Location = new Point(680, 305);
            lblSueldoTitulo.Name = "lblSueldoTitulo";
            lblSueldoTitulo.Size = new Size(400, 22);
            lblSueldoTitulo.Text = "Sueldo base (según el rol):";
            //
            // lblSueldo
            //
            lblSueldo.BackColor = Color.FromArgb(40, 40, 40);
            lblSueldo.BorderStyle = BorderStyle.FixedSingle;
            lblSueldo.Font = new Font("Consolas", 13F, FontStyle.Bold);
            lblSueldo.ForeColor = Color.FromArgb(255, 255, 160);
            lblSueldo.Location = new Point(680, 328);
            lblSueldo.Name = "lblSueldo";
            lblSueldo.Size = new Size(400, 32);
            lblSueldo.Text = "-";
            lblSueldo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnAgregar
            //
            btnAgregar.BackColor = Color.FromArgb(112, 112, 112);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.ForeColor = Color.FromArgb(224, 224, 224);
            btnAgregar.Location = new Point(680, 380);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(195, 40);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            //
            // btnModificar
            //
            btnModificar.BackColor = Color.FromArgb(112, 112, 112);
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.ForeColor = Color.FromArgb(224, 224, 224);
            btnModificar.Location = new Point(885, 380);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(195, 40);
            btnModificar.TabIndex = 9;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            //
            // btnBaja
            //
            btnBaja.BackColor = Color.FromArgb(112, 112, 112);
            btnBaja.FlatStyle = FlatStyle.Flat;
            btnBaja.ForeColor = Color.FromArgb(224, 224, 224);
            btnBaja.Location = new Point(680, 428);
            btnBaja.Name = "btnBaja";
            btnBaja.Size = new Size(195, 40);
            btnBaja.TabIndex = 10;
            btnBaja.Text = "Dar de baja";
            btnBaja.UseVisualStyleBackColor = false;
            btnBaja.Click += btnBaja_Click;
            //
            // btnLimpiar
            //
            btnLimpiar.BackColor = Color.FromArgb(112, 112, 112);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.FromArgb(224, 224, 224);
            btnLimpiar.Location = new Point(885, 428);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(195, 40);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            //
            // btnCerrar
            //
            btnCerrar.BackColor = Color.FromArgb(112, 112, 112);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.ForeColor = Color.FromArgb(224, 224, 224);
            btnCerrar.Location = new Point(680, 500);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(400, 40);
            btnCerrar.TabIndex = 12;
            btnCerrar.Text = "Volver";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            //
            // FormEmpleados
            //
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(121, 85, 58);
            CancelButton = btnCerrar;
            ClientSize = new Size(1100, 560);
            Controls.Add(lblTitulo);
            Controls.Add(dgvEmpleados);
            Controls.Add(lblLegajo);
            Controls.Add(nudLegajo);
            Controls.Add(lblDni);
            Controls.Add(txtDni);
            Controls.Add(lblApellido);
            Controls.Add(txtApellido);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblIngreso);
            Controls.Add(dtpIngreso);
            Controls.Add(lblArea);
            Controls.Add(cboArea);
            Controls.Add(lblRol);
            Controls.Add(cboRol);
            Controls.Add(lblSueldoTitulo);
            Controls.Add(lblSueldo);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnBaja);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCerrar);
            Font = new Font("Consolas", 11F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormEmpleados";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Empleados";
            Load += FormEmpleados_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLegajo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvEmpleados;
        private Label lblLegajo;
        private NumericUpDown nudLegajo;
        private Label lblDni;
        private TextBox txtDni;
        private Label lblApellido;
        private TextBox txtApellido;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblIngreso;
        private DateTimePicker dtpIngreso;
        private Label lblArea;
        private ComboBox cboArea;
        private Label lblRol;
        private ComboBox cboRol;
        private Label lblSueldoTitulo;
        private Label lblSueldo;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnBaja;
        private Button btnLimpiar;
        private Button btnCerrar;
    }
}