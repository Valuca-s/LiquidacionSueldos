namespace LiquidacionSueldos.Vista
{
    partial class FormLiquidacion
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
            lblMes = new Label();
            cboMes = new ComboBox();
            lblAnio = new Label();
            nudAnio = new NumericUpDown();
            rbTodos = new RadioButton();
            rbUno = new RadioButton();
            cboEmpleado = new ComboBox();
            btnProcesar = new Button();
            lblResultado = new Label();
            dgvResultado = new DataGridView();
            lblTotal = new Label();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvResultado).BeginInit();
            SuspendLayout();
            //
            // lblTitulo
            //
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Consolas", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(1000, 45);
            lblTitulo.Text = "PROCESAR LIQUIDACIÓN";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblMes
            //
            lblMes.BackColor = Color.Transparent;
            lblMes.ForeColor = Color.White;
            lblMes.Location = new Point(20, 70);
            lblMes.Name = "lblMes";
            lblMes.Size = new Size(50, 22);
            lblMes.Text = "Mes:";
            //
            // cboMes
            //
            cboMes.BackColor = Color.Black;
            cboMes.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMes.FlatStyle = FlatStyle.Flat;
            cboMes.ForeColor = Color.White;
            cboMes.Location = new Point(75, 67);
            cboMes.Name = "cboMes";
            cboMes.Size = new Size(150, 26);
            cboMes.TabIndex = 0;
            //
            // lblAnio
            //
            lblAnio.BackColor = Color.Transparent;
            lblAnio.ForeColor = Color.White;
            lblAnio.Location = new Point(245, 70);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(50, 22);
            lblAnio.Text = "Año:";
            //
            // nudAnio
            //
            nudAnio.BackColor = Color.Black;
            nudAnio.BorderStyle = BorderStyle.FixedSingle;
            nudAnio.ForeColor = Color.White;
            nudAnio.Location = new Point(300, 67);
            nudAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudAnio.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            nudAnio.Name = "nudAnio";
            nudAnio.Size = new Size(90, 25);
            nudAnio.TabIndex = 1;
            nudAnio.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            //
            // rbTodos
            //
            rbTodos.BackColor = Color.Transparent;
            rbTodos.Checked = true;
            rbTodos.ForeColor = Color.White;
            rbTodos.Location = new Point(420, 68);
            rbTodos.Name = "rbTodos";
            rbTodos.Size = new Size(200, 24);
            rbTodos.TabIndex = 2;
            rbTodos.TabStop = true;
            rbTodos.Text = "Todos los empleados";
            rbTodos.UseVisualStyleBackColor = false;
            rbTodos.CheckedChanged += rbAlcance_CheckedChanged;
            //
            // rbUno
            //
            rbUno.BackColor = Color.Transparent;
            rbUno.ForeColor = Color.White;
            rbUno.Location = new Point(630, 68);
            rbUno.Name = "rbUno";
            rbUno.Size = new Size(125, 24);
            rbUno.TabIndex = 3;
            rbUno.Text = "Uno solo:";
            rbUno.UseVisualStyleBackColor = false;
            rbUno.CheckedChanged += rbAlcance_CheckedChanged;
            //
            // cboEmpleado
            //
            cboEmpleado.BackColor = Color.Black;
            cboEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmpleado.Enabled = false;
            cboEmpleado.FlatStyle = FlatStyle.Flat;
            cboEmpleado.ForeColor = Color.White;
            cboEmpleado.Location = new Point(760, 66);
            cboEmpleado.Name = "cboEmpleado";
            cboEmpleado.Size = new Size(220, 26);
            cboEmpleado.TabIndex = 4;
            //
            // btnProcesar
            //
            btnProcesar.BackColor = Color.FromArgb(112, 112, 112);
            btnProcesar.FlatStyle = FlatStyle.Flat;
            btnProcesar.ForeColor = Color.FromArgb(224, 224, 224);
            btnProcesar.Location = new Point(20, 110);
            btnProcesar.Name = "btnProcesar";
            btnProcesar.Size = new Size(960, 44);
            btnProcesar.TabIndex = 5;
            btnProcesar.Text = "Procesar liquidación";
            btnProcesar.UseVisualStyleBackColor = false;
            btnProcesar.Click += btnProcesar_Click;
            //
            // lblResultado
            //
            lblResultado.BackColor = Color.Transparent;
            lblResultado.ForeColor = Color.White;
            lblResultado.Location = new Point(20, 168);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(960, 22);
            lblResultado.Text = "Liquidaciones generadas:";
            //
            // dgvResultado
            //
            dgvResultado.AllowUserToAddRows = false;
            dgvResultado.AllowUserToDeleteRows = false;
            dgvResultado.AllowUserToResizeRows = false;
            dgvResultado.Location = new Point(20, 193);
            dgvResultado.MultiSelect = false;
            dgvResultado.Name = "dgvResultado";
            dgvResultado.ReadOnly = true;
            dgvResultado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultado.Size = new Size(960, 290);
            dgvResultado.TabIndex = 6;
            //
            // lblTotal
            //
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Consolas", 13F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(255, 255, 160);
            lblTotal.Location = new Point(20, 498);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(700, 32);
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnCerrar
            //
            btnCerrar.BackColor = Color.FromArgb(112, 112, 112);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.ForeColor = Color.FromArgb(224, 224, 224);
            btnCerrar.Location = new Point(740, 495);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(240, 40);
            btnCerrar.TabIndex = 7;
            btnCerrar.Text = "Volver";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            //
            // FormLiquidacion
            //
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(121, 85, 58);
            CancelButton = btnCerrar;
            ClientSize = new Size(1000, 550);
            Controls.Add(lblTitulo);
            Controls.Add(lblMes);
            Controls.Add(cboMes);
            Controls.Add(lblAnio);
            Controls.Add(nudAnio);
            Controls.Add(rbTodos);
            Controls.Add(rbUno);
            Controls.Add(cboEmpleado);
            Controls.Add(btnProcesar);
            Controls.Add(lblResultado);
            Controls.Add(dgvResultado);
            Controls.Add(lblTotal);
            Controls.Add(btnCerrar);
            Font = new Font("Consolas", 11F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLiquidacion";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Procesar liquidación";
            Load += FormLiquidacion_Load;
            ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvResultado).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private Label lblMes;
        private ComboBox cboMes;
        private Label lblAnio;
        private NumericUpDown nudAnio;
        private RadioButton rbTodos;
        private RadioButton rbUno;
        private ComboBox cboEmpleado;
        private Button btnProcesar;
        private Label lblResultado;
        private DataGridView dgvResultado;
        private Label lblTotal;
        private Button btnCerrar;
    }
}