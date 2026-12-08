namespace LiquidacionSueldos.Vista
{
    partial class FormImportar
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
            lblArchivo = new Label();
            txtRuta = new TextBox();
            btnExaminar = new Button();
            lblAyuda = new Label();
            btnImportarEmpleados = new Button();
            btnImportarAsistencia = new Button();
            lblResultado = new Label();
            txtResultado = new TextBox();
            btnCerrar = new Button();
            SuspendLayout();
            //
            // lblTitulo
            //
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Consolas", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(760, 45);
            lblTitulo.Text = "IMPORTAR DESDE EXCEL";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblArchivo
            //
            lblArchivo.BackColor = Color.Transparent;
            lblArchivo.ForeColor = Color.White;
            lblArchivo.Location = new Point(20, 75);
            lblArchivo.Name = "lblArchivo";
            lblArchivo.Size = new Size(560, 22);
            lblArchivo.Text = "Archivo Excel (.xlsx):";
            //
            // txtRuta
            //
            txtRuta.BackColor = Color.Black;
            txtRuta.BorderStyle = BorderStyle.FixedSingle;
            txtRuta.ForeColor = Color.White;
            txtRuta.Location = new Point(20, 98);
            txtRuta.Name = "txtRuta";
            txtRuta.ReadOnly = true;
            txtRuta.Size = new Size(560, 25);
            txtRuta.TabIndex = 0;
            //
            // btnExaminar
            //
            btnExaminar.BackColor = Color.FromArgb(112, 112, 112);
            btnExaminar.FlatStyle = FlatStyle.Flat;
            btnExaminar.ForeColor = Color.FromArgb(224, 224, 224);
            btnExaminar.Location = new Point(590, 93);
            btnExaminar.Name = "btnExaminar";
            btnExaminar.Size = new Size(150, 36);
            btnExaminar.TabIndex = 1;
            btnExaminar.Text = "Examinar...";
            btnExaminar.UseVisualStyleBackColor = false;
            btnExaminar.Click += btnExaminar_Click;
            //
            // lblAyuda
            //
            lblAyuda.BackColor = Color.Transparent;
            lblAyuda.Font = new Font("Consolas", 9F, FontStyle.Bold);
            lblAyuda.ForeColor = Color.White;
            lblAyuda.Location = new Point(20, 140);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(720, 55);
            lblAyuda.Text = "Asistencia: lee la hoja \"Ingreso\" (fecha, legajo, entrada y salida).\r\n" +
                            "Empleados (opcional): lee la hoja \"Empleados\". Antes deben existir\r\n" +
                            "las áreas y los roles con su sueldo base.";
            //
            // btnImportarEmpleados
            //
            btnImportarEmpleados.BackColor = Color.FromArgb(112, 112, 112);
            btnImportarEmpleados.FlatStyle = FlatStyle.Flat;
            btnImportarEmpleados.ForeColor = Color.FromArgb(224, 224, 224);
            btnImportarEmpleados.Location = new Point(20, 205);
            btnImportarEmpleados.Name = "btnImportarEmpleados";
            btnImportarEmpleados.Size = new Size(355, 40);
            btnImportarEmpleados.TabIndex = 2;
            btnImportarEmpleados.Text = "Importar empleados";
            btnImportarEmpleados.UseVisualStyleBackColor = false;
            btnImportarEmpleados.Click += btnImportarEmpleados_Click;
            //
            // btnImportarAsistencia
            //
            btnImportarAsistencia.BackColor = Color.FromArgb(112, 112, 112);
            btnImportarAsistencia.FlatStyle = FlatStyle.Flat;
            btnImportarAsistencia.ForeColor = Color.FromArgb(224, 224, 224);
            btnImportarAsistencia.Location = new Point(385, 205);
            btnImportarAsistencia.Name = "btnImportarAsistencia";
            btnImportarAsistencia.Size = new Size(355, 40);
            btnImportarAsistencia.TabIndex = 3;
            btnImportarAsistencia.Text = "Importar asistencia";
            btnImportarAsistencia.UseVisualStyleBackColor = false;
            btnImportarAsistencia.Click += btnImportarAsistencia_Click;
            //
            // lblResultado
            //
            lblResultado.BackColor = Color.Transparent;
            lblResultado.ForeColor = Color.White;
            lblResultado.Location = new Point(20, 258);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(720, 22);
            lblResultado.Text = "Resultado:";
            //
            // txtResultado
            //
            txtResultado.BackColor = Color.Black;
            txtResultado.BorderStyle = BorderStyle.FixedSingle;
            txtResultado.Font = new Font("Consolas", 10F, FontStyle.Regular);
            txtResultado.ForeColor = Color.White;
            txtResultado.Location = new Point(20, 281);
            txtResultado.Multiline = true;
            txtResultado.Name = "txtResultado";
            txtResultado.ReadOnly = true;
            txtResultado.ScrollBars = ScrollBars.Vertical;
            txtResultado.Size = new Size(720, 130);
            txtResultado.TabIndex = 4;
            //
            // btnCerrar
            //
            btnCerrar.BackColor = Color.FromArgb(112, 112, 112);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.ForeColor = Color.FromArgb(224, 224, 224);
            btnCerrar.Location = new Point(500, 422);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(240, 40);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "Volver";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            //
            // FormImportar
            //
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(121, 85, 58);
            CancelButton = btnCerrar;
            ClientSize = new Size(760, 475);
            Controls.Add(lblTitulo);
            Controls.Add(lblArchivo);
            Controls.Add(txtRuta);
            Controls.Add(btnExaminar);
            Controls.Add(lblAyuda);
            Controls.Add(btnImportarEmpleados);
            Controls.Add(btnImportarAsistencia);
            Controls.Add(lblResultado);
            Controls.Add(txtResultado);
            Controls.Add(btnCerrar);
            Font = new Font("Consolas", 11F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormImportar";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Importar desde Excel";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblArchivo;
        private TextBox txtRuta;
        private Button btnExaminar;
        private Label lblAyuda;
        private Button btnImportarEmpleados;
        private Button btnImportarAsistencia;
        private Label lblResultado;
        private TextBox txtResultado;
        private Button btnCerrar;
    }
}