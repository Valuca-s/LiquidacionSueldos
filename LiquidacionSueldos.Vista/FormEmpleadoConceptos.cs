using LiquidacionSueldos.Controladora;
using LiquidacionSueldos.Modelo.Entidades;
using LiquidacionSueldos.Modelo.Enums;

namespace LiquidacionSueldos.Vista
{
    public partial class FormEmpleadoConceptos : Form
    {
        private readonly EmpleadoControladora _empleadoCtrl = new();
        private readonly ConceptoControladora _conceptoCtrl = new();

        public FormEmpleadoConceptos()
        {
            InitializeComponent();

            EstiloPixel.AplicarFormulario(this);
            EstiloPixel.AplicarTitulo(lblTitulo, Color.White);

            ConfigurarGrillaEmpleados();
            ConfigurarGrillaConceptos(dgvAsignados);
            ConfigurarGrillaConceptos(dgvDisponibles);
        }

        private void FormEmpleadoConceptos_Load(object sender, EventArgs e)
        {
            CargarEmpleados();
        }

        // Grilla de empleados: legajo, apellido y nombre, rol
        private void ConfigurarGrillaEmpleados()
        {
            dgvEmpleados.AutoGenerateColumns = false;
            dgvEmpleados.Columns.Clear();

            dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Legajo", HeaderText = "Legajo", Width = 75 });
            dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colNombre", DataPropertyName = "Apellido", HeaderText = "Empleado", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colRol", DataPropertyName = "RolId", HeaderText = "Rol", Width = 120 });
        }

        // Las dos grillas de conceptos tienen las mismas columnas
        private static void ConfigurarGrillaConceptos(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Nombre", HeaderText = "Concepto", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colTipo", DataPropertyName = "Tipo", HeaderText = "Tipo", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colValor",
                DataPropertyName = "Valor",
                HeaderText = "Valor",
                Width = 140,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        // Trae los empleados activos; al quedar elegida la primera fila se cargan sus conceptos
        private void CargarEmpleados()
        {
            try
            {
                dgvEmpleados.DataSource = _empleadoCtrl.Listar();

                if (dgvEmpleados.Rows.Count == 0)
                    MostrarError("No hay empleados cargados. Cargue empleados primero.");
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los empleados.\n\n" + ex.Message);
            }
        }

        private void dgvEmpleados_SelectionChanged(object sender, EventArgs e)
        {
            var emp = EmpleadoElegido();
            if (emp != null)
                CargarConceptos(emp);
        }

        // Llena "asignados" con los del empleado y "disponibles" con el resto de los activos
        private void CargarConceptos(Empleado emp)
        {
            try
            {
                var asignados = _empleadoCtrl.ListarConceptos(emp.EmpleadoId)
                                             .Select(ec => ec.Concepto)
                                             .OrderBy(c => c.Tipo).ThenBy(c => c.Nombre)
                                             .ToList();

                var idsAsignados = asignados.Select(c => c.Id).ToHashSet();

                var disponibles = _conceptoCtrl.Listar()
                                               .Where(c => !idsAsignados.Contains(c.Id))
                                               .ToList();

                dgvAsignados.DataSource = asignados;
                dgvDisponibles.DataSource = disponibles;

                lblAsignados.Text = $"Conceptos asignados a {emp.Apellido}, {emp.Nombre}:";
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnAsignar_Click(object sender, EventArgs e) => Asignar();
        private void btnQuitar_Click(object sender, EventArgs e) => Quitar();

        // Doble clic: asigna o quita sin tener que ir al boton
        private void dgvDisponibles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Asignar();
        }

        private void dgvAsignados_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Quitar();
        }

        // Pasa el concepto elegido de "disponibles" a "asignados"
        private void Asignar()
        {
            var emp = EmpleadoElegido();
            var concepto = ConceptoElegido(dgvDisponibles);

            if (emp == null || concepto == null)
            {
                MostrarError("Elegí un empleado y un concepto de la lista de disponibles.");
                return;
            }

            try
            {
                _empleadoCtrl.AsignarConcepto(emp.EmpleadoId, concepto.Id);
                CargarConceptos(emp);
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        // Pasa el concepto elegido de "asignados" a "disponibles"
        private void Quitar()
        {
            var emp = EmpleadoElegido();
            var concepto = ConceptoElegido(dgvAsignados);

            if (emp == null || concepto == null)
            {
                MostrarError("Elegí un empleado y un concepto de la lista de asignados.");
                return;
            }

            try
            {
                _empleadoCtrl.QuitarConcepto(emp.EmpleadoId, concepto.Id);
                CargarConceptos(emp);
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        // Empleado de la fila elegida (o null)
        private Empleado? EmpleadoElegido()
        {
            return dgvEmpleados.SelectedRows.Count > 0
                ? dgvEmpleados.SelectedRows[0].DataBoundItem as Empleado
                : null;
        }

        // Concepto de la fila elegida en la grilla que se pase (o null)
        private static Concepto? ConceptoElegido(DataGridView dgv)
        {
            return dgv.SelectedRows.Count > 0
                ? dgv.SelectedRows[0].DataBoundItem as Concepto
                : null;
        }

        // Muestra "Apellido, Nombre" y el nombre del rol en vez de su Id
        private void dgvEmpleados_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvEmpleados.Rows[e.RowIndex].DataBoundItem is not Empleado emp)
                return;

            switch (dgvEmpleados.Columns[e.ColumnIndex].Name)
            {
                case "colNombre":
                    e.Value = $"{emp.Apellido}, {emp.Nombre}";
                    e.FormattingApplied = true;
                    break;
                case "colRol":
                    e.Value = emp.Rol?.Nombre ?? "";
                    e.FormattingApplied = true;
                    break;
            }
        }

        // Formato compartido por las dos grillas de conceptos
        private void dgvConceptos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var dgv = (DataGridView)sender;
            if (e.RowIndex < 0 || dgv.Rows[e.RowIndex].DataBoundItem is not Concepto c)
                return;

            switch (dgv.Columns[e.ColumnIndex].Name)
            {
                case "colTipo":
                    e.Value = c.Tipo == TipoConcepto.Adicional ? "Adicional" : "Deducción";
                    e.FormattingApplied = true;
                    break;
                case "colValor":
                    e.Value = c.ModoCalculo == ModoCalculo.Porcentaje
                        ? $"{c.Valor:N2} %"
                        : $"$ {c.Valor:N2}";
                    e.FormattingApplied = true;
                    break;
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e) => Close();

        private static void MostrarError(string mensaje) =>
            MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}