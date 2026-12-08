namespace LiquidacionSueldos.Vista
{
    partial class FormFeriados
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
            dgvFeriados = new DataGridView();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFeriados).BeginInit();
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
            lblTitulo.Text = "FERIADOS";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // dgvFeriados
            //
            dgvFeriados.AllowUserToAddRows = false;
            dgvFeriados.AllowUserToDeleteRows = false;
            dgvFeriados.AllowUserToResizeRows = false;
            dgvFeriados.Location = new Point(20, 75);
            dgvFeriados.MultiSelect = false;
            dgvFeriados.Name = "dgvFeriados";
            dgvFeriados.ReadOnly = true;
            dgvFeriados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFeriados.Size = new Size(460, 355);
            dgvFeriados.TabIndex = 0;
            dgvFeriados.CellFormatting += dgvFeriados_CellFormatting;
            dgvFeriados.SelectionChanged += dgvFeriados_SelectionChanged;
            //
            // lblFecha
            //
            lblFecha.BackColor = Color.Transparent;
            lblFecha.ForeColor = Color.White;
            lblFecha.Location = new Point(500, 75);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(240, 22);
            lblFecha.Text = "Fecha:";
            //
            // dtpFecha
            //
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(500, 98);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(240, 25);
            dtpFecha.TabIndex = 1;
            //
            // lblDescripcion
            //
            lblDescripcion.BackColor = Color.Transparent;
            lblDescripcion.ForeColor = Color.White;
            lblDescripcion.Location = new Point(500, 133);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(240, 22);
            lblDescripcion.Text = "Descripción:";
            //
            // txtDescripcion
            //
            txtDescripcion.BackColor = Color.Black;
            txtDescripcion.BorderStyle = BorderStyle.FixedSingle;
            txtDescripcion.ForeColor = Color.White;
            txtDescripcion.Location = new Point(500, 156);
            txtDescripcion.MaxLength = 100;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(240, 25);
            txtDescripcion.TabIndex = 2;
            //
            // btnAgregar
            //
            btnAgregar.BackColor = Color.FromArgb(112, 112, 112);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.ForeColor = Color.FromArgb(224, 224, 224);
            btnAgregar.Location = new Point(500, 200);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(240, 40);
            btnAgregar.TabIndex = 3;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            //
            // btnModificar
            //
            btnModificar.BackColor = Color.FromArgb(112, 112, 112);
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.ForeColor = Color.FromArgb(224, 224, 224);
            btnModificar.Location = new Point(500, 248);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(240, 40);
            btnModificar.TabIndex = 4;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            //
            // btnEliminar
            //
            btnEliminar.BackColor = Color.FromArgb(112, 112, 112);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.FromArgb(224, 224, 224);
            btnEliminar.Location = new Point(500, 296);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(240, 40);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            //
            // btnLimpiar
            //
            btnLimpiar.BackColor = Color.FromArgb(112, 112, 112);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.FromArgb(224, 224, 224);
            btnLimpiar.Location = new Point(500, 344);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(240, 40);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            //
            // btnCerrar
            //
            btnCerrar.BackColor = Color.FromArgb(112, 112, 112);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.ForeColor = Color.FromArgb(224, 224, 224);
            btnCerrar.Location = new Point(500, 392);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(240, 40);
            btnCerrar.TabIndex = 7;
            btnCerrar.Text = "Volver";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            //
            // FormFeriados
            //
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(121, 85, 58);
            CancelButton = btnCerrar;
            ClientSize = new Size(760, 450);
            Controls.Add(lblTitulo);
            Controls.Add(dgvFeriados);
            Controls.Add(lblFecha);
            Controls.Add(dtpFecha);
            Controls.Add(lblDescripcion);
            Controls.Add(txtDescripcion);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCerrar);
            Font = new Font("Consolas", 11F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormFeriados";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Feriados";
            Load += FormFeriados_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFeriados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvFeriados;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Button btnCerrar;
    }
}