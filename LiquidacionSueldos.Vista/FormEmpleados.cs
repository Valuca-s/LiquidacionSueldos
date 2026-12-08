using LiquidacionSueldos.Controladora;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Vista
{
    public partial class FormEmpleados : Form
    {
        private readonly EmpleadoControladora _empleadoCtrl = new();
        private readonly AreaControladora _areaCtrl = new();
        private readonly RolControladora _rolCtrl = new();

        // Id del empleado elegido en la grilla (0 = ninguno)
        private int _idSeleccionado = 0;

        public FormEmpleados()
        {
            InitializeComponent();

            EstiloPixel.AplicarFormulario(this);
            EstiloPixel.AplicarTitulo(lblTitulo, Color.White);
            lblSueldo.ForeColor = EstiloPixel.TextoHover;

            ConfigurarGrilla();
        }

        private void FormEmpleados_Load(object sender, EventArgs e)
        {
            CargarAreas();
            CargarGrilla();
        }

        // Columnas: las que tienen Name se completan en CellFormatting
        private void ConfigurarGrilla()
        {
            dgvEmpleados.AutoGenerateColumns = false;
            dgvEmpleados.Columns.Clear();

            dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Legajo", HeaderText = "Legajo", Width = 70 });
            dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colEmpleado", DataPropertyName = "Apellido", HeaderText = "Empleado", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Dni", HeaderText = "DNI", Width = 95 });
            dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colArea", DataPropertyName = "AreaId", HeaderText = "Área", Width = 110 });
            dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colRol", DataPropertyName = "RolId", HeaderText = "Rol", Width = 105 });
            dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaIngreso",
                HeaderText = "Ingreso",
                Width = 100,
                DefaultCellStyle = { Format = "dd/MM/yyyy" }
            });
        }

        // Combo de areas. ValueMember va ANTES de DataSource para que SelectedValue sea el Id
        private void CargarAreas()
        {
            try
            {
                cboArea.DisplayMember = "Nombre";
                cboArea.ValueMember = "AreaId";
                cboArea.DataSource = _areaCtrl.Listar();

                if (cboArea.Items.Count == 0)
                    MostrarError("No hay áreas cargadas. Cargue áreas y roles antes de dar de alta empleados.");
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar las áreas.\n\n" + ex.Message);
            }
        }

        // Al cambiar el area, el combo de roles muestra solo los roles de esa area
        private void cboArea_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboArea.SelectedValue is not int areaId)
                return;

            try
            {
                cboRol.DisplayMember = "Nombre";
                cboRol.ValueMember = "RolId";
                cboRol.DataSource = _rolCtrl.ListarPorArea(areaId);
                MostrarSueldo();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        // Al cambiar el rol se actualiza el sueldo base que se muestra
        private void cboRol_SelectedIndexChanged(object sender, EventArgs e) => MostrarSueldo();

        // El sueldo NO se ingresa: sale del rol elegido
        private void MostrarSueldo()
        {
            lblSueldo.Text = cboRol.SelectedItem is Rol rol
                ? $"$ {rol.SueldoBase:N2}"
                : "-";
        }

        private void CargarGrilla()
        {
            try
            {
                dgvEmpleados.DataSource = _empleadoCtrl.Listar();
                Limpiar();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los empleados.\n\n" + ex.Message);
            }
        }

        // Al elegir una fila copia los datos a los controles de la derecha
        private void dgvEmpleados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmpleados.SelectedRows.Count == 0 ||
                dgvEmpleados.SelectedRows[0].DataBoundItem is not Empleado emp)
                return;

            _idSeleccionado = emp.EmpleadoId;
            nudLegajo.Value = emp.Legajo;
            txtDni.Text = emp.Dni;
            txtApellido.Text = emp.Apellido;
            txtNombre.Text = emp.Nombre;
            dtpIngreso.Value = emp.FechaIngreso;

            // Primero el area (recarga los roles) y despues el rol
            cboArea.SelectedValue = emp.AreaId;
            cboRol.SelectedValue = emp.RolId;
        }

        // Muestra "Apellido, Nombre" y los nombres de area y rol en vez de sus Id
        private void dgvEmpleados_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvEmpleados.Rows[e.RowIndex].DataBoundItem is not Empleado emp)
                return;

            switch (dgvEmpleados.Columns[e.ColumnIndex].Name)
            {
                case "colEmpleado":
                    e.Value = $"{emp.Apellido}, {emp.Nombre}";
                    e.FormattingApplied = true;
                    break;
                case "colArea":
                    e.Value = emp.Rol?.Area?.Nombre ?? "";
                    e.FormattingApplied = true;
                    break;
                case "colRol":
                    e.Value = emp.Rol?.Nombre ?? "";
                    e.FormattingApplied = true;
                    break;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                _empleadoCtrl.Agregar((int)nudLegajo.Value, txtDni.Text, txtNombre.Text, txtApellido.Text,
                                      dtpIngreso.Value, AreaElegida(), RolElegido());
                MostrarInfo("Empleado agregado correctamente.");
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
                _empleadoCtrl.Modificar(_idSeleccionado, (int)nudLegajo.Value, txtDni.Text, txtNombre.Text,
                                        txtApellido.Text, dtpIngreso.Value, AreaElegida(), RolElegido());
                MostrarInfo("Empleado modificado correctamente.");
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
                $"¿Seguro que querés dar de baja a {txtApellido.Text}, {txtNombre.Text} (legajo {nudLegajo.Value})?\n\n" +
                "No se incluirá en las próximas liquidaciones. Sus liquidaciones anteriores se conservan.",
                "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                _empleadoCtrl.DarDeBaja(_idSeleccionado);
                MostrarInfo("Empleado dado de baja.");
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => Limpiar();

        private void btnCerrar_Click(object sender, EventArgs e) => Close();

        // Id elegido en cada combo (0 si no hay nada elegido; la controladora lo rechaza)
        private int AreaElegida() => cboArea.SelectedValue is int id ? id : 0;
        private int RolElegido() => cboRol.SelectedValue is int id ? id : 0;

        // Deja el formulario listo para un empleado nuevo, con el siguiente legajo libre
        private void Limpiar()
        {
            dgvEmpleados.CurrentCell = null;
            dgvEmpleados.ClearSelection();
            _idSeleccionado = 0;

            var lista = dgvEmpleados.DataSource as List<Empleado>;
            int siguiente = (lista == null || lista.Count == 0) ? 1 : lista.Max(x => x.Legajo) + 1;
            nudLegajo.Value = Math.Min(siguiente, (int)nudLegajo.Maximum);

            txtDni.Clear();
            txtApellido.Clear();
            txtNombre.Clear();
            dtpIngreso.Value = DateTime.Today;

            if (cboArea.Items.Count > 0)
                cboArea.SelectedIndex = 0;

            txtDni.Focus();
        }

        private bool HaySeleccion()
        {
            if (_idSeleccionado > 0) return true;

            MostrarError("Primero seleccioná un empleado de la lista.");
            return false;
        }

        private static void MostrarInfo(string mensaje) =>
            MessageBox.Show(mensaje, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void MostrarError(string mensaje) =>
            MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}