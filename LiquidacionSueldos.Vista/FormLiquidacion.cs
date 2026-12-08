using LiquidacionSueldos.Controladora;
using LiquidacionSueldos.Modelo.Entidades;
using Fila = LiquidacionSueldos.Vista.FormConsultaLiquidacion.FilaLiquidacion;

namespace LiquidacionSueldos.Vista
{
    public partial class FormLiquidacion : Form
    {
        private static readonly string[] Meses =
        {
            "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
            "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
        };

        private readonly LiquidacionControladora _liquidacionCtrl = new();
        private readonly EmpleadoControladora _empleadoCtrl = new();

        // Empleados activos, para el combo y para mostrar nombres en el resultado
        private List<Empleado> _empleados = new();

        public FormLiquidacion()
        {
            InitializeComponent();

            EstiloPixel.AplicarFormulario(this);
            EstiloPixel.AplicarTitulo(lblTitulo, Color.White);
            lblTotal.ForeColor = EstiloPixel.TextoHover;

            ConfigurarPeriodo();
            ConfigurarGrilla();
        }

        private void FormLiquidacion_Load(object sender, EventArgs e)
        {
            CargarEmpleados();
        }

        // Arranca en el mes anterior (el que normalmente se liquida)
        private void ConfigurarPeriodo()
        {
            cboMes.Items.AddRange(Meses);
            var anterior = DateTime.Today.AddMonths(-1);
            cboMes.SelectedIndex = anterior.Month - 1;
            nudAnio.Value = anterior.Year;
        }

        // Mismas columnas que la consulta: legajo, empleado y los totales
        private void ConfigurarGrilla()
        {
            dgvResultado.AutoGenerateColumns = false;
            dgvResultado.Columns.Clear();

            dgvResultado.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Legajo", HeaderText = "Legajo", Width = 75 });
            dgvResultado.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Empleado", HeaderText = "Empleado", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            AgregarColumnaPlata("SueldoBase", "Básico");
            AgregarColumnaPlata("Adicionales", "Adicionales");
            AgregarColumnaPlata("HorasExtras", "Hs. extras");
            AgregarColumnaPlata("Deducciones", "Deducciones");
            AgregarColumnaPlata("Demoras", "Demoras");
            var neto = AgregarColumnaPlata("Neto", "NETO");
            neto.DefaultCellStyle.ForeColor = EstiloPixel.TextoHover;
        }

        private DataGridViewTextBoxColumn AgregarColumnaPlata(string propiedad, string titulo)
        {
            var col = new DataGridViewTextBoxColumn
            {
                DataPropertyName = propiedad,
                HeaderText = titulo,
                Width = 115,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            };
            dgvResultado.Columns.Add(col);
            return col;
        }

        // Llena el combo con "legajo - Apellido, Nombre" (Key = EmpleadoId)
        private void CargarEmpleados()
        {
            try
            {
                _empleados = _empleadoCtrl.Listar();

                cboEmpleado.DisplayMember = "Value";
                cboEmpleado.ValueMember = "Key";
                cboEmpleado.DataSource = _empleados
                    .Select(e => new KeyValuePair<int, string>(e.EmpleadoId, $"{e.Legajo} - {e.Apellido}, {e.Nombre}"))
                    .ToList();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los empleados.\n\n" + ex.Message);
            }
        }

        // El combo de empleado solo se habilita con la opcion "Uno solo"
        private void rbAlcance_CheckedChanged(object sender, EventArgs e)
        {
            cboEmpleado.Enabled = rbUno.Checked;
        }

        private void btnProcesar_Click(object sender, EventArgs e)
        {
            int mes = cboMes.SelectedIndex + 1;
            int anio = (int)nudAnio.Value;
            int empleadoId = cboEmpleado.SelectedValue is int id ? id : 0;

            if (rbUno.Checked && empleadoId == 0)
            {
                MostrarError("Elegí el empleado a liquidar.");
                return;
            }

            string alcance = rbTodos.Checked
                ? "TODOS los empleados pendientes"
                : $"el empleado {cboEmpleado.Text}";

            var respuesta = MessageBox.Show(
                $"Se va a liquidar {Meses[mes - 1]} {anio} para {alcance}.\n\n" +
                "Una vez generada, la liquidación no se puede modificar. ¿Continuar?",
                "Confirmar liquidación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            Ocupado(true);
            try
            {
                List<Liquidacion> nuevas = rbTodos.Checked
                    ? _liquidacionCtrl.LiquidarMesCompleto(mes, anio)
                    : new List<Liquidacion> { _liquidacionCtrl.LiquidarEmpleado(empleadoId, mes, anio) };

                MostrarResultado(nuevas, mes, anio);

                MessageBox.Show($"Se generaron {nuevas.Count} liquidación(es) de {Meses[mes - 1]} {anio}.",
                                "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
            finally
            {
                Ocupado(false);
            }
        }

        // Arma las filas del resultado buscando el nombre de cada empleado por su Id
        private void MostrarResultado(List<Liquidacion> nuevas, int mes, int anio)
        {
            var porId = _empleados.ToDictionary(e => e.EmpleadoId);

            var filas = nuevas
                .Select(l =>
                {
                    porId.TryGetValue(l.EmpleadoId, out var emp);
                    return new Fila(
                        l.LiquidacionId,
                        emp?.Legajo ?? 0,
                        emp == null ? "(sin datos)" : $"{emp.Apellido}, {emp.Nombre}",
                        l.SueldoBase, l.TotalAdicionales, l.TotalHorasExtras,
                        l.TotalDeducciones, l.TotalDescuentosDemora, l.SueldoNeto);
                })
                .OrderBy(f => f.Legajo)
                .ToList();

            dgvResultado.DataSource = filas;
            lblResultado.Text = $"Liquidaciones generadas - {Meses[mes - 1]} {anio}:";
            lblTotal.Text = $"{filas.Count} liquidación(es) - Total neto: $ {filas.Sum(f => f.Neto):N2}";
        }

        // Mientras procesa: cursor de espera y boton deshabilitado (evita liquidar dos veces por doble clic)
        private void Ocupado(bool ocupado)
        {
            Cursor = ocupado ? Cursors.WaitCursor : Cursors.Default;
            btnProcesar.Enabled = !ocupado;
        }

        private void btnCerrar_Click(object sender, EventArgs e) => Close();

        private static void MostrarError(string mensaje) =>
            MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}