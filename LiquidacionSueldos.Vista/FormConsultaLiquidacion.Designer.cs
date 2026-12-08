namespace LiquidacionSueldos.Vista
{
    partial class FormConsultaLiquidacion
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
            btnBuscar = new Button();
            lblTotalPeriodo = new Label();
            dgvLiquidaciones = new DataGridView();
            lblDetalle = new Label();
            dgvDetalle = new DataGridView();
            lblNetoTitulo = new Label();
            lblNeto = new Label();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLiquidaciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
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
            lblTitulo.Text = "CONSULTA DE LIQUIDACIONES";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblMes
            //
            lblMes.BackColor = Color.Transparent;
            lblMes.ForeColor = Color.White;
            lblMes.Location = new Point(20, 66);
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
            cboMes.Location = new Point(75, 63);
            cboMes.Name = "cboMes";
            cboMes.Size = new Size(150, 26);
            cboMes.TabIndex = 0;
            //
            // lblAnio
            //
            lblAnio.BackColor = Color.Transparent;
            lblAnio.ForeColor = Color.White;
            lblAnio.Location = new Point(245, 66);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(50, 22);
            lblAnio.Text = "Año:";
            //
            // nudAnio
            //
            nudAnio.BackColor = Color.Black;
            nudAnio.BorderStyle = BorderStyle.FixedSingle;
            nudAnio.ForeColor = Color.White;
            nudAnio.Location = new Point(300, 63);
            nudAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudAnio.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            nudAnio.Name = "nudAnio";
            nudAnio.Size = new Size(90, 25);
            nudAnio.TabIndex = 1;
            nudAnio.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            //
            // btnBuscar
            //
            btnBuscar.BackColor = Color.FromArgb(112, 112, 112);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.ForeColor = Color.FromArgb(224, 224, 224);
            btnBuscar.Location = new Point(410, 58);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(160, 36);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            //
            // lblTotalPeriodo
            //
            lblTotalPeriodo.BackColor = Color.Transparent;
            lblTotalPeriodo.ForeColor = Color.White;
            lblTotalPeriodo.Location = new Point(590, 66);
            lblTotalPeriodo.Name = "lblTotalPeriodo";
            lblTotalPeriodo.Size = new Size(390, 22);
            lblTotalPeriodo.TextAlign = ContentAlignment.MiddleRight;
            //
            // dgvLiquidaciones
            //
            dgvLiquidaciones.AllowUserToAddRows = false;
            dgvLiquidaciones.AllowUserToDeleteRows = false;
            dgvLiquidaciones.AllowUserToResizeRows = false;
            dgvLiquidaciones.Location = new Point(20, 105);
            dgvLiquidaciones.MultiSelect = false;
            dgvLiquidaciones.Name = "dgvLiquidaciones";
            dgvLiquidaciones.ReadOnly = true;
            dgvLiquidaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLiquidaciones.Size = new Size(960, 230);
            dgvLiquidaciones.TabIndex = 3;
            dgvLiquidaciones.SelectionChanged += dgvLiquidaciones_SelectionChanged;
            //
            // lblDetalle
            //
            lblDetalle.BackColor = Color.Transparent;
            lblDetalle.ForeColor = Color.White;
            lblDetalle.Location = new Point(20, 345);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(960, 22);
            lblDetalle.Text = "Detalle:";
            //
            // dgvDetalle
            //
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.AllowUserToResizeRows = false;
            dgvDetalle.Location = new Point(20, 372);
            dgvDetalle.MultiSelect = false;
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.ReadOnly = true;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.Size = new Size(700, 200);
            dgvDetalle.TabIndex = 4;
            dgvDetalle.CellFormatting += dgvDetalle_CellFormatting;
            //
            // lblNetoTitulo
            //
            lblNetoTitulo.BackColor = Color.Transparent;
            lblNetoTitulo.ForeColor = Color.White;
            lblNetoTitulo.Location = new Point(740, 380);
            lblNetoTitulo.Name = "lblNetoTitulo";
            lblNetoTitulo.Size = new Size(240, 25);
            lblNetoTitulo.Text = "NETO A PAGAR";
            lblNetoTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblNeto
            //
            lblNeto.BackColor = Color.FromArgb(40, 40, 40);
            lblNeto.BorderStyle = BorderStyle.FixedSingle;
            lblNeto.Font = new Font("Consolas", 18F, FontStyle.Bold);
            lblNeto.ForeColor = Color.FromArgb(255, 255, 160);
            lblNeto.Location = new Point(740, 410);
            lblNeto.Name = "lblNeto";
            lblNeto.Size = new Size(240, 50);
            lblNeto.Text = "-";
            lblNeto.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnCerrar
            //
            btnCerrar.BackColor = Color.FromArgb(112, 112, 112);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.ForeColor = Color.FromArgb(224, 224, 224);
            btnCerrar.Location = new Point(740, 532);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(240, 40);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "Volver";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            //
            // FormConsultaLiquidacion
            //
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(121, 85, 58);
            CancelButton = btnCerrar;
            ClientSize = new Size(1000, 590);
            Controls.Add(lblTitulo);
            Controls.Add(lblMes);
            Controls.Add(cboMes);
            Controls.Add(lblAnio);
            Controls.Add(nudAnio);
            Controls.Add(btnBuscar);
            Controls.Add(lblTotalPeriodo);
            Controls.Add(dgvLiquidaciones);
            Controls.Add(lblDetalle);
            Controls.Add(dgvDetalle);
            Controls.Add(lblNetoTitulo);
            Controls.Add(lblNeto);
            Controls.Add(btnCerrar);
            Font = new Font("Consolas", 11F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormConsultaLiquidacion";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Consulta de liquidaciones";
            Load += FormConsultaLiquidacion_Load;
            ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLiquidaciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private Label lblMes;
        private ComboBox cboMes;
        private Label lblAnio;
        private NumericUpDown nudAnio;
        private Button btnBuscar;
        private Label lblTotalPeriodo;
        private DataGridView dgvLiquidaciones;
        private Label lblDetalle;
        private DataGridView dgvDetalle;
        private Label lblNetoTitulo;
        private Label lblNeto;
        private Button btnCerrar;
    }
}