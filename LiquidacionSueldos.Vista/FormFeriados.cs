using System.Globalization;
using LiquidacionSueldos.Controladora;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Vista
{
    public partial class FormFeriados : Form
    {
        private static readonly CultureInfo Argentina = CultureInfo.GetCultureInfo("es-AR");

        private readonly FeriadoControladora _controladora = new();

        // Id del feriado elegido en la grilla (0 = ninguno)
        private int _idSeleccionado = 0;

        public FormFeriados()
        {
            InitializeComponent();

            EstiloPixel.AplicarFormulario(this);
            EstiloPixel.AplicarTitulo(lblTitulo, Color.White);
            ConfigurarGrilla();
        }

        private void FormFeriados_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        // Columnas: fecha, dia de la semana (calculado) y descripcion
        private void ConfigurarGrilla()
        {
            dgvFeriados.AutoGenerateColumns = false;
            dgvFeriados.Columns.Clear();

            dgvFeriados.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Fecha",
                HeaderText = "Fecha",
                Width = 110,
                DefaultCellStyle = { Format = "dd/MM/yyyy" }
            });
            dgvFeriados.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colDia", DataPropertyName = "Fecha", HeaderText = "Día", Width = 105 });
            dgvFeriados.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Descripcion", HeaderText = "Descripción", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        }

        private void CargarGrilla()
        {
            try
            {
                dgvFeriados.DataSource = _controladora.Listar();
                Limpiar();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los feriados.\n\n" + ex.Message);
            }
        }

        // Muestra el nombre del dia en castellano (Lunes, Martes...)
        private void dgvFeriados_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvFeriados.Columns[e.ColumnIndex].Name != "colDia")
                return;

            if (dgvFeriados.Rows[e.RowIndex].DataBoundItem is Feriado f)
            {
                string dia = Argentina.DateTimeFormat.GetDayName(f.Fecha.DayOfWeek);
                e.Value = char.ToUpper(dia[0]) + dia.Substring(1);
                e.FormattingApplied = true;
            }
        }

        // Al elegir una fila copia sus datos a los controles
        private void dgvFeriados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFeriados.SelectedRows.Count > 0 &&
                dgvFeriados.SelectedRows[0].DataBoundItem is Feriado f)
            {
                _idSeleccionado = f.Id;
                dtpFecha.Value = f.Fecha;
                txtDescripcion.Text = f.Descripcion;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                _controladora.Agregar(dtpFecha.Value, txtDescripcion.Text);
                MostrarInfo("Feriado agregado correctamente.");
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
                _controladora.Modificar(_idSeleccionado, dtpFecha.Value, txtDescripcion.Text);
                MostrarInfo("Feriado modificado correctamente.");
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!HaySeleccion()) return;

            var respuesta = MessageBox.Show(
                $"¿Seguro que querés eliminar el feriado del {dtpFecha.Value:dd/MM/yyyy} ({txtDescripcion.Text})?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                _controladora.Eliminar(_idSeleccionado);
                MostrarInfo("Feriado eliminado.");
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => Limpiar();

        private void btnCerrar_Click(object sender, EventArgs e) => Close();

        // Deja el formulario listo para un feriado nuevo
        private void Limpiar()
        {
            dgvFeriados.CurrentCell = null;
            dgvFeriados.ClearSelection();
            _idSeleccionado = 0;
            dtpFecha.Value = DateTime.Today;
            txtDescripcion.Clear();
            txtDescripcion.Focus();
        }

        private bool HaySeleccion()
        {
            if (_idSeleccionado > 0) return true;

            MostrarError("Primero seleccioná un feriado de la lista.");
            return false;
        }

        private static void MostrarInfo(string mensaje) =>
            MessageBox.Show(mensaje, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void MostrarError(string mensaje) =>
            MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}