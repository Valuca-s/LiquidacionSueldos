using LiquidacionSueldos.Controladora;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Vista
{
    public partial class FormAreas : Form
    {
        private readonly AreaControladora _controladora = new();

        // Id del area elegida en la grilla (0 = ninguna)
        private int _idSeleccionado = 0;

        public FormAreas()
        {
            InitializeComponent();

            EstiloPixel.AplicarFormulario(this);
            EstiloPixel.AplicarTitulo(lblTitulo, Color.White);
            ConfigurarGrilla();
        }

        // Al abrir el formulario carga la lista
        private void FormAreas_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        // Define las columnas a mano (sin esto la grilla mostraria tambien Roles, Empleados, Activa...)
        private void ConfigurarGrilla()
        {
            dgvAreas.AutoGenerateColumns = false;
            dgvAreas.Columns.Clear();

            dgvAreas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AreaId",
                HeaderText = "Id",
                Width = 60
            });

            dgvAreas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        // Pide la lista a la controladora y la muestra
        private void CargarGrilla()
        {
            try
            {
                dgvAreas.DataSource = _controladora.Listar();
                Limpiar();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar las áreas.\n\n" + ex.Message);
            }
        }

        // Cuando se elige una fila, copia sus datos al cuadro de texto
        private void dgvAreas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAreas.SelectedRows.Count > 0 && dgvAreas.SelectedRows[0].DataBoundItem is Area area)
            {
                _idSeleccionado = area.AreaId;
                txtNombre.Text = area.Nombre;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                _controladora.Agregar(txtNombre.Text);
                MostrarInfo("Área agregada correctamente.");
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!HaySeleccion()) return;

            try
            {
                _controladora.Modificar(_idSeleccionado, txtNombre.Text);
                MostrarInfo("Área modificada correctamente.");
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            if (!HaySeleccion()) return;

            var respuesta = MessageBox.Show(
                $"¿Seguro que querés dar de baja el área \"{txtNombre.Text}\"?",
                "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                _controladora.DarDeBaja(_idSeleccionado);
                MostrarInfo("Área dada de baja.");
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => Limpiar();

        private void btnCerrar_Click(object sender, EventArgs e) => Close();

        // Deja el formulario listo para cargar un area nueva
        private void Limpiar()
        {
            dgvAreas.CurrentCell = null;   // saca la fila actual (sin esto vuelve a cargar la primera)
            dgvAreas.ClearSelection();
            _idSeleccionado = 0;
            txtNombre.Clear();
            txtNombre.Focus();
        }

        // Avisa si no hay ninguna fila elegida
        private bool HaySeleccion()
        {
            if (_idSeleccionado > 0) return true;

            MostrarError("Primero seleccioná un área de la lista.");
            return false;
        }

        private static void MostrarInfo(string mensaje) =>
            MessageBox.Show(mensaje, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void MostrarError(string mensaje) =>
            MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}