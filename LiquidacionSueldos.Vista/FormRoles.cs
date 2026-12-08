using LiquidacionSueldos.Controladora;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Vista
{
    public partial class FormRoles : Form
    {
        private readonly RolControladora _rolCtrl = new();
        private readonly AreaControladora _areaCtrl = new();

        // Id del rol elegido en la grilla (0 = ninguno)
        private int _idSeleccionado = 0;

        public FormRoles()
        {
            InitializeComponent();

            EstiloPixel.AplicarFormulario(this);
            EstiloPixel.AplicarTitulo(lblTitulo, Color.White);
            ConfigurarGrilla();
        }

        private void FormRoles_Load(object sender, EventArgs e)
        {
            CargarAreas();
            CargarGrilla();
        }

        // Columnas: area (por nombre), rol y sueldo base
        private void ConfigurarGrilla()
        {
            dgvRoles.AutoGenerateColumns = false;
            dgvRoles.Columns.Clear();

            dgvRoles.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colArea", DataPropertyName = "AreaId", HeaderText = "Área", Width = 170 });
            dgvRoles.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Nombre", HeaderText = "Rol", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvRoles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SueldoBase",
                HeaderText = "Sueldo base",
                Width = 150,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        // Combo de areas activas (ValueMember antes que DataSource)
        private void CargarAreas()
        {
            try
            {
                cboArea.DisplayMember = "Nombre";
                cboArea.ValueMember = "AreaId";
                cboArea.DataSource = _areaCtrl.Listar();

                if (cboArea.Items.Count == 0)
                    MostrarError("No hay áreas cargadas. Cargue las áreas antes de crear roles.");
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar las áreas.\n\n" + ex.Message);
            }
        }

        private void CargarGrilla()
        {
            try
            {
                dgvRoles.DataSource = _rolCtrl.ListarTodos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los roles.\n\n" + ex.Message);
            }
        }

        // Muestra el nombre del area en vez de su Id
        private void dgvRoles_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvRoles.Columns[e.ColumnIndex].Name != "colArea")
                return;

            if (dgvRoles.Rows[e.RowIndex].DataBoundItem is Rol r)
            {
                e.Value = r.Area?.Nombre ?? "";
                e.FormattingApplied = true;
            }
        }

        // Al elegir una fila copia sus datos a los controles
        private void dgvRoles_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRoles.SelectedRows.Count > 0 &&
                dgvRoles.SelectedRows[0].DataBoundItem is Rol r)
            {
                _idSeleccionado = r.RolId;
                cboArea.SelectedValue = r.AreaId;
                txtNombre.Text = r.Nombre;
                nudSueldo.Value = Math.Min(r.SueldoBase, nudSueldo.Maximum);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                _rolCtrl.Agregar(ArmarRol(0));
                MostrarInfo("Rol agregado correctamente.");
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
                _rolCtrl.Modificar(ArmarRol(_idSeleccionado));
                MostrarInfo("Rol modificado correctamente.\n\n" +
                            "El nuevo sueldo se aplicará en las próximas liquidaciones.");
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
                $"¿Seguro que querés dar de baja el rol \"{txtNombre.Text}\" ({cboArea.Text})?",
                "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                _rolCtrl.Eliminar(_idSeleccionado);
                MostrarInfo("Rol dado de baja.");
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => Limpiar();

        private void btnCerrar_Click(object sender, EventArgs e) => Close();

        // Arma el objeto Rol con lo que hay en pantalla (sin la navegacion Area)
        private Rol ArmarRol(int id)
        {
            return new Rol
            {
                RolId = id,
                AreaId = cboArea.SelectedValue is int areaId ? areaId : 0,
                Nombre = txtNombre.Text,
                SueldoBase = nudSueldo.Value
            };
        }

        // Deja el formulario listo para un rol nuevo
        private void Limpiar()
        {
            dgvRoles.CurrentCell = null;
            dgvRoles.ClearSelection();
            _idSeleccionado = 0;
            txtNombre.Clear();
            nudSueldo.Value = 0;

            if (cboArea.Items.Count > 0)
                cboArea.SelectedIndex = 0;

            txtNombre.Focus();
        }

        private bool HaySeleccion()
        {
            if (_idSeleccionado > 0) return true;

            MostrarError("Primero seleccioná un rol de la lista.");
            return false;
        }

        private static void MostrarInfo(string mensaje) =>
            MessageBox.Show(mensaje, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void MostrarError(string mensaje) =>
            MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}