namespace LiquidacionSueldos.Vista
{
    partial class FormEmpleadoConceptos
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
            lblEmpleados = new Label();
            dgvEmpleados = new DataGridView();
            lblAsignados = new Label();
            dgvAsignados = new DataGridView();
            btnQuitar = new Button();
            btnAsignar = new Button();
            lblDisponibles = new Label();
            dgvDisponibles = new DataGridView();
            lblAyuda = new Label();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsignados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDisponibles).BeginInit();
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
            lblTitulo.Text = "CONCEPTOS POR EMPLEADO";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblEmpleados
            //
            lblEmpleados.BackColor = Color.Transparent;
            lblEmpleados.ForeColor = Color.White;
            lblEmpleados.Location = new Point(20, 65);
            lblEmpleados.Name = "lblEmpleados";
            lblEmpleados.Size = new Size(380, 22);
            lblEmpleados.Text = "Empleados:";
            //
            // dgvEmpleados
            //
            dgvEmpleados.AllowUserToAddRows = false;
            dgvEmpleados.AllowUserToDeleteRows = false;
            dgvEmpleados.AllowUserToResizeRows = false;
            dgvEmpleados.Location = new Point(20, 90);
            dgvEmpleados.MultiSelect = false;
            dgvEmpleados.Name = "dgvEmpleados";
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.Size = new Size(380, 430);
            dgvEmpleados.TabIndex = 0;
            dgvEmpleados.CellFormatting += dgvEmpleados_CellFormatting;
            dgvEmpleados.SelectionChanged += dgvEmpleados_SelectionChanged;
            //
            // lblAsignados
            //
            lblAsignados.BackColor = Color.Transparent;
            lblAsignados.ForeColor = Color.White;
            lblAsignados.Location = new Point(420, 65);
            lblAsignados.Name = "lblAsignados";
            lblAsignados.Size = new Size(560, 22);
            lblAsignados.Text = "Conceptos asignados:";
            //
            // dgvAsignados
            //
            dgvAsignados.AllowUserToAddRows = false;
            dgvAsignados.AllowUserToDeleteRows = false;
            dgvAsignados.AllowUserToResizeRows = false;
            dgvAsignados.Location = new Point(420, 90);
            dgvAsignados.MultiSelect = false;
            dgvAsignados.Name = "dgvAsignados";
            dgvAsignados.ReadOnly = true;
            dgvAsignados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAsignados.Size = new Size(560, 170);
            dgvAsignados.TabIndex = 1;
            dgvAsignados.CellDoubleClick += dgvAsignados_CellDoubleClick;
            dgvAsignados.CellFormatting += dgvConceptos_CellFormatting;
            //
            // btnQuitar
            //
            btnQuitar.BackColor = Color.FromArgb(112, 112, 112);
            btnQuitar.FlatStyle = FlatStyle.Flat;
            btnQuitar.ForeColor = Color.FromArgb(224, 224, 224);
            btnQuitar.Location = new Point(420, 272);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(270, 40);
            btnQuitar.TabIndex = 2;
            btnQuitar.Text = "Quitar  (v)";
            btnQuitar.UseVisualStyleBackColor = false;
            btnQuitar.Click += btnQuitar_Click;
            //
            // btnAsignar
            //
            btnAsignar.BackColor = Color.FromArgb(112, 112, 112);
            btnAsignar.FlatStyle = FlatStyle.Flat;
            btnAsignar.ForeColor = Color.FromArgb(224, 224, 224);
            btnAsignar.Location = new Point(710, 272);
            btnAsignar.Name = "btnAsignar";
            btnAsignar.Size = new Size(270, 40);
            btnAsignar.TabIndex = 3;
            btnAsignar.Text = "Asignar  (^)";
            btnAsignar.UseVisualStyleBackColor = false;
            btnAsignar.Click += btnAsignar_Click;
            //
            // lblDisponibles
            //
            lblDisponibles.BackColor = Color.Transparent;
            lblDisponibles.ForeColor = Color.White;
            lblDisponibles.Location = new Point(420, 322);
            lblDisponibles.Name = "lblDisponibles";
            lblDisponibles.Size = new Size(560, 22);
            lblDisponibles.Text = "Conceptos disponibles:";
            //
            // dgvDisponibles
            //
            dgvDisponibles.AllowUserToAddRows = false;
            dgvDisponibles.AllowUserToDeleteRows = false;
            dgvDisponibles.AllowUserToResizeRows = false;
            dgvDisponibles.Location = new Point(420, 347);
            dgvDisponibles.MultiSelect = false;
            dgvDisponibles.Name = "dgvDisponibles";
            dgvDisponibles.ReadOnly = true;
            dgvDisponibles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDisponibles.Size = new Size(560, 173);
            dgvDisponibles.TabIndex = 4;
            dgvDisponibles.CellDoubleClick += dgvDisponibles_CellDoubleClick;
            dgvDisponibles.CellFormatting += dgvConceptos_CellFormatting;
            //
            // lblAyuda
            //
            lblAyuda.BackColor = Color.Transparent;
            lblAyuda.Font = new Font("Consolas", 9F, FontStyle.Bold);
            lblAyuda.ForeColor = Color.White;
            lblAyuda.Location = new Point(20, 540);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(700, 40);
            lblAyuda.Text = "Elegí un empleado y un concepto. También podés hacer doble clic\r\nsobre un concepto para asignarlo o quitarlo.";
            //
            // btnCerrar
            //
            btnCerrar.BackColor = Color.FromArgb(112, 112, 112);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.ForeColor = Color.FromArgb(224, 224, 224);
            btnCerrar.Location = new Point(740, 535);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(240, 40);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "Volver";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            //
            // FormEmpleadoConceptos
            //
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(121, 85, 58);
            CancelButton = btnCerrar;
            ClientSize = new Size(1000, 590);
            Controls.Add(lblTitulo);
            Controls.Add(lblEmpleados);
            Controls.Add(dgvEmpleados);
            Controls.Add(lblAsignados);
            Controls.Add(dgvAsignados);
            Controls.Add(btnQuitar);
            Controls.Add(btnAsignar);
            Controls.Add(lblDisponibles);
            Controls.Add(dgvDisponibles);
            Controls.Add(lblAyuda);
            Controls.Add(btnCerrar);
            Font = new Font("Consolas", 11F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormEmpleadoConceptos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Conceptos por empleado";
            Load += FormEmpleadoConceptos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsignados).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDisponibles).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private Label lblEmpleados;
        private DataGridView dgvEmpleados;
        private Label lblAsignados;
        private DataGridView dgvAsignados;
        private Button btnQuitar;
        private Button btnAsignar;
        private Label lblDisponibles;
        private DataGridView dgvDisponibles;
        private Label lblAyuda;
        private Button btnCerrar;
    }
}