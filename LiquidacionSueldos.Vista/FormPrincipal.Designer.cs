namespace LiquidacionSueldos.Vista
{
    partial class FormPrincipal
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
            lblSubtitulo = new Label();
            btnAreas = new Button();
            btnRoles = new Button();
            btnEmpleados = new Button();
            btnConceptos = new Button();
            btnEmpleadoConceptos = new Button();
            btnFeriados = new Button();
            btnImportar = new Button();
            btnProcesar = new Button();
            btnConsultar = new Button();
            btnSalir = new Button();
            lblPie = new Label();
            SuspendLayout();
            //
            // lblTitulo
            //
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Consolas", 28F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(700, 60);
            lblTitulo.Text = "LIQUIDACIÓN DE SUELDOS";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblSubtitulo
            //
            lblSubtitulo.BackColor = Color.Transparent;
            lblSubtitulo.Font = new Font("Consolas", 13F, FontStyle.Bold);
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.Location = new Point(0, 80);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(700, 30);
            lblSubtitulo.Text = "Infusiones del Litoral S.A.";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnAreas
            //
            btnAreas.BackColor = Color.FromArgb(112, 112, 112);
            btnAreas.FlatStyle = FlatStyle.Flat;
            btnAreas.ForeColor = Color.FromArgb(224, 224, 224);
            btnAreas.Location = new Point(40, 135);
            btnAreas.Name = "btnAreas";
            btnAreas.Size = new Size(300, 42);
            btnAreas.TabIndex = 0;
            btnAreas.Text = "Áreas";
            btnAreas.UseVisualStyleBackColor = false;
            btnAreas.Click += btnAreas_Click;
            //
            // btnRoles
            //
            btnRoles.BackColor = Color.FromArgb(112, 112, 112);
            btnRoles.FlatStyle = FlatStyle.Flat;
            btnRoles.ForeColor = Color.FromArgb(224, 224, 224);
            btnRoles.Location = new Point(40, 187);
            btnRoles.Name = "btnRoles";
            btnRoles.Size = new Size(300, 42);
            btnRoles.TabIndex = 1;
            btnRoles.Text = "Roles";
            btnRoles.UseVisualStyleBackColor = false;
            btnRoles.Click += btnRoles_Click;
            //
            // btnEmpleados
            //
            btnEmpleados.BackColor = Color.FromArgb(112, 112, 112);
            btnEmpleados.FlatStyle = FlatStyle.Flat;
            btnEmpleados.ForeColor = Color.FromArgb(224, 224, 224);
            btnEmpleados.Location = new Point(40, 239);
            btnEmpleados.Name = "btnEmpleados";
            btnEmpleados.Size = new Size(300, 42);
            btnEmpleados.TabIndex = 2;
            btnEmpleados.Text = "Empleados";
            btnEmpleados.UseVisualStyleBackColor = false;
            btnEmpleados.Click += btnEmpleados_Click;
            //
            // btnConceptos
            //
            btnConceptos.BackColor = Color.FromArgb(112, 112, 112);
            btnConceptos.FlatStyle = FlatStyle.Flat;
            btnConceptos.ForeColor = Color.FromArgb(224, 224, 224);
            btnConceptos.Location = new Point(40, 291);
            btnConceptos.Name = "btnConceptos";
            btnConceptos.Size = new Size(300, 42);
            btnConceptos.TabIndex = 3;
            btnConceptos.Text = "Adicionales y deducciones";
            btnConceptos.UseVisualStyleBackColor = false;
            btnConceptos.Click += btnConceptos_Click;
            //
            // btnEmpleadoConceptos
            //
            btnEmpleadoConceptos.BackColor = Color.FromArgb(112, 112, 112);
            btnEmpleadoConceptos.FlatStyle = FlatStyle.Flat;
            btnEmpleadoConceptos.ForeColor = Color.FromArgb(224, 224, 224);
            btnEmpleadoConceptos.Location = new Point(40, 343);
            btnEmpleadoConceptos.Name = "btnEmpleadoConceptos";
            btnEmpleadoConceptos.Size = new Size(300, 42);
            btnEmpleadoConceptos.TabIndex = 4;
            btnEmpleadoConceptos.Text = "Asignar conceptos";
            btnEmpleadoConceptos.UseVisualStyleBackColor = false;
            btnEmpleadoConceptos.Click += btnEmpleadoConceptos_Click;
            //
            // btnFeriados
            //
            btnFeriados.BackColor = Color.FromArgb(112, 112, 112);
            btnFeriados.FlatStyle = FlatStyle.Flat;
            btnFeriados.ForeColor = Color.FromArgb(224, 224, 224);
            btnFeriados.Location = new Point(360, 135);
            btnFeriados.Name = "btnFeriados";
            btnFeriados.Size = new Size(300, 42);
            btnFeriados.TabIndex = 5;
            btnFeriados.Text = "Feriados";
            btnFeriados.UseVisualStyleBackColor = false;
            btnFeriados.Click += btnFeriados_Click;
            //
            // btnImportar
            //
            btnImportar.BackColor = Color.FromArgb(112, 112, 112);
            btnImportar.FlatStyle = FlatStyle.Flat;
            btnImportar.ForeColor = Color.FromArgb(224, 224, 224);
            btnImportar.Location = new Point(360, 187);
            btnImportar.Name = "btnImportar";
            btnImportar.Size = new Size(300, 42);
            btnImportar.TabIndex = 6;
            btnImportar.Text = "Importar asistencia";
            btnImportar.UseVisualStyleBackColor = false;
            btnImportar.Click += btnImportar_Click;
            //
            // btnProcesar
            //
            btnProcesar.BackColor = Color.FromArgb(112, 112, 112);
            btnProcesar.FlatStyle = FlatStyle.Flat;
            btnProcesar.ForeColor = Color.FromArgb(224, 224, 224);
            btnProcesar.Location = new Point(360, 239);
            btnProcesar.Name = "btnProcesar";
            btnProcesar.Size = new Size(300, 42);
            btnProcesar.TabIndex = 7;
            btnProcesar.Text = "Procesar liquidación";
            btnProcesar.UseVisualStyleBackColor = false;
            btnProcesar.Click += btnProcesar_Click;
            //
            // btnConsultar
            //
            btnConsultar.BackColor = Color.FromArgb(112, 112, 112);
            btnConsultar.FlatStyle = FlatStyle.Flat;
            btnConsultar.ForeColor = Color.FromArgb(224, 224, 224);
            btnConsultar.Location = new Point(360, 291);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(300, 42);
            btnConsultar.TabIndex = 8;
            btnConsultar.Text = "Consultar liquidaciones";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            //
            // btnSalir
            //
            btnSalir.BackColor = Color.FromArgb(112, 112, 112);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.ForeColor = Color.FromArgb(224, 224, 224);
            btnSalir.Location = new Point(360, 343);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(300, 42);
            btnSalir.TabIndex = 9;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            //
            // lblPie
            //
            lblPie.BackColor = Color.Transparent;
            lblPie.Font = new Font("Consolas", 9F, FontStyle.Bold);
            lblPie.ForeColor = Color.White;
            lblPie.Location = new Point(10, 445);
            lblPie.Name = "lblPie";
            lblPie.Size = new Size(680, 20);
            lblPie.Text = "Desarrollo y Arquitectura de Software - Trabajo final 2026";
            //
            // FormPrincipal
            //
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(121, 85, 58);
            ClientSize = new Size(700, 475);
            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(btnAreas);
            Controls.Add(btnRoles);
            Controls.Add(btnEmpleados);
            Controls.Add(btnConceptos);
            Controls.Add(btnEmpleadoConceptos);
            Controls.Add(btnFeriados);
            Controls.Add(btnImportar);
            Controls.Add(btnProcesar);
            Controls.Add(btnConsultar);
            Controls.Add(btnSalir);
            Controls.Add(lblPie);
            Font = new Font("Consolas", 11F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Liquidación de sueldos - Infusiones del Litoral S.A.";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Button btnAreas;
        private Button btnRoles;
        private Button btnEmpleados;
        private Button btnConceptos;
        private Button btnEmpleadoConceptos;
        private Button btnFeriados;
        private Button btnImportar;
        private Button btnProcesar;
        private Button btnConsultar;
        private Button btnSalir;
        private Label lblPie;
    }
}