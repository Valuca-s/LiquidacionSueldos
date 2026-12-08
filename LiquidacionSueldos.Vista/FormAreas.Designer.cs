namespace LiquidacionSueldos.Vista
{
    partial class FormAreas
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
            dgvAreas = new DataGridView();
            lblNombre = new Label();
            txtNombre = new TextBox();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnBaja = new Button();
            btnLimpiar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAreas).BeginInit();
            SuspendLayout();
            //
            // lblTitulo
            //
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Consolas", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(700, 45);
            lblTitulo.Text = "ÁREAS";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // dgvAreas
            //
            dgvAreas.AllowUserToAddRows = false;
            dgvAreas.AllowUserToDeleteRows = false;
            dgvAreas.AllowUserToResizeRows = false;
            dgvAreas.Location = new Point(20, 75);
            dgvAreas.MultiSelect = false;
            dgvAreas.Name = "dgvAreas";
            dgvAreas.ReadOnly = true;
            dgvAreas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAreas.Size = new Size(400, 330);
            dgvAreas.TabIndex = 0;
            dgvAreas.SelectionChanged += dgvAreas_SelectionChanged;
            //
            // lblNombre
            //
            lblNombre.BackColor = Color.Transparent;
            lblNombre.ForeColor = Color.White;
            lblNombre.Location = new Point(445, 75);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(235, 22);
            lblNombre.Text = "Nombre del área:";
            //
            // txtNombre
            //
            txtNombre.BackColor = Color.Black;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.ForeColor = Color.White;
            txtNombre.Location = new Point(445, 100);
            txtNombre.MaxLength = 100;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(235, 25);
            txtNombre.TabIndex = 1;
            //
            // btnAgregar
            //
            btnAgregar.BackColor = Color.FromArgb(112, 112, 112);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.ForeColor = Color.FromArgb(224, 224, 224);
            btnAgregar.Location = new Point(445, 145);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(235, 40);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            //
            // btnModificar
            //
            btnModificar.BackColor = Color.FromArgb(112, 112, 112);
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.ForeColor = Color.FromArgb(224, 224, 224);
            btnModificar.Location = new Point(445, 193);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(235, 40);
            btnModificar.TabIndex = 3;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            //
            // btnBaja
            //
            btnBaja.BackColor = Color.FromArgb(112, 112, 112);
            btnBaja.FlatStyle = FlatStyle.Flat;
            btnBaja.ForeColor = Color.FromArgb(224, 224, 224);
            btnBaja.Location = new Point(445, 241);
            btnBaja.Name = "btnBaja";
            btnBaja.Size = new Size(235, 40);
            btnBaja.TabIndex = 4;
            btnBaja.Text = "Dar de baja";
            btnBaja.UseVisualStyleBackColor = false;
            btnBaja.Click += btnBaja_Click;
            //
            // btnLimpiar
            //
            btnLimpiar.BackColor = Color.FromArgb(112, 112, 112);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.FromArgb(224, 224, 224);
            btnLimpiar.Location = new Point(445, 289);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(235, 40);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            //
            // btnCerrar
            //
            btnCerrar.BackColor = Color.FromArgb(112, 112, 112);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.ForeColor = Color.FromArgb(224, 224, 224);
            btnCerrar.Location = new Point(445, 365);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(235, 40);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Volver";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            //
            // FormAreas
            //
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(121, 85, 58);
            CancelButton = btnCerrar;
            ClientSize = new Size(700, 425);
            Controls.Add(lblTitulo);
            Controls.Add(dgvAreas);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnBaja);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCerrar);
            Font = new Font("Consolas", 11F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAreas";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Áreas";
            Load += FormAreas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAreas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvAreas;
        private Label lblNombre;
        private TextBox txtNombre;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnBaja;
        private Button btnLimpiar;
        private Button btnCerrar;
    }
}