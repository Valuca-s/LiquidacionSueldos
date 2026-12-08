using LiquidacionSueldos.Controladora;
using LiquidacionSueldos.Modelo.Entidades;
using LiquidacionSueldos.Modelo.Enums;

namespace LiquidacionSueldos.Vista
{
    public partial class FormConsultaLiquidacion : Form
    {
        // Una fila "plana" de la grilla de arriba: junta datos de la liquidacion y del empleado
        public record FilaLiquidacion(int LiquidacionId, int Legajo, string Empleado,
                                      decimal SueldoBase, decimal Adicionales, decimal HorasExtras,
                                      decimal Deducciones, decimal Demoras, decimal Neto);

        private static readonly string[] Meses =
        {
            "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
            "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
        };

        private static readonly Color ColorSuma = Color.FromArgb(140, 230, 140);
        private static readonly Color ColorResta = Color.FromArgb(255, 130, 130);

        private readonly LiquidacionControladora _controladora = new();

        public FormConsultaLiquidacion()
        {
            InitializeComponent();

            EstiloPixel.AplicarFormulario(this);
            EstiloPixel.AplicarTitulo(lblTitulo, Color.White);
            lblNeto.ForeColor = EstiloPixel.TextoHover;

            ConfigurarPeriodo();
            ConfigurarGrillaLiquidaciones();
            ConfigurarGrillaDetalle();
        }

        private void FormConsultaLiquidacion_Load(object sender, EventArgs e)
        {
            Buscar();
        }

        // Arranca en el mes anterior (el que normalmente se liquida)
        private void ConfigurarPeriodo()
        {
            cboMes.Items.AddRange(Meses);
            var anterior = DateTime.Today.AddMonths(-1);
            cboMes.SelectedIndex = anterior.Month - 1;
            nudAnio.Value = anterior.Year;
        }

        // Grilla de arriba: una fila por empleado liquidado
        private void ConfigurarGrillaLiquidaciones()
        {
            dgvLiquidaciones.AutoGenerateColumns = false;
            dgvLiquidaciones.Columns.Clear();

            dgvLiquidaciones.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Legajo", HeaderText = "Legajo", Width = 75 });
            dgvLiquidaciones.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Empleado", HeaderText = "Empleado", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            AgregarColumnaPlata("SueldoBase", "Básico");
            AgregarColumnaPlata("Adicionales", "Adicionales");
            AgregarColumnaPlata("HorasExtras", "Hs. extras");
            AgregarColumnaPlata("Deducciones", "Deducciones");
            AgregarColumnaPlata("Demoras", "Demoras");
            var neto = AgregarColumnaPlata("Neto", "NETO");
            neto.DefaultCellStyle.ForeColor = EstiloPixel.TextoHover;
        }

        // Columna de dinero: 2 decimales y alineada a la derecha
        private DataGridViewTextBoxColumn AgregarColumnaPlata(string propiedad, string titulo)
        {
            var col = new DataGridViewTextBoxColumn
            {
                DataPropertyName = propiedad,
                HeaderText = titulo,
                Width = 115,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            };
            dgvLiquidaciones.Columns.Add(col);
            return col;
        }

        // Grilla de abajo: los renglones del recibo
        private void ConfigurarGrillaDetalle()
        {
            dgvDetalle.AutoGenerateColumns = false;
            dgvDetalle.Columns.Clear();

            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colTipo", DataPropertyName = "Tipo", HeaderText = "Tipo", Width = 145 });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Concepto", HeaderText = "Concepto", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCantidad",
                DataPropertyName = "Cantidad",
                HeaderText = "Cant.",
                Width = 95,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMonto",
                DataPropertyName = "Monto",
                HeaderText = "Importe",
                Width = 150,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private void btnBuscar_Click(object sender, EventArgs e) => Buscar();

        // Trae las liquidaciones del periodo elegido y calcula el total
        private void Buscar()
        {
            try
            {
                int mes = cboMes.SelectedIndex + 1;
                int anio = (int)nudAnio.Value;

                var filas = _controladora.ListarPorPeriodo(mes, anio)
                    .Select(l => new FilaLiquidacion(
                        l.LiquidacionId,
                        l.Empleado?.Legajo ?? 0,
                        l.Empleado == null ? "" : $"{l.Empleado.Apellido}, {l.Empleado.Nombre}",
                        l.SueldoBase, l.TotalAdicionales, l.TotalHorasExtras,
                        l.TotalDeducciones, l.TotalDescuentosDemora, l.SueldoNeto))
                    .ToList();

                dgvLiquidaciones.DataSource = filas;

                lblTotalPeriodo.Text = filas.Count == 0
                    ? $"Sin liquidaciones en {Meses[mes - 1]} {anio}"
                    : $"{filas.Count} empleado(s) - Total neto: $ {filas.Sum(f => f.Neto):N2}";

                if (filas.Count == 0)
                    LimpiarDetalle();
            }
            catch (Exception ex)
            {
                LimpiarDetalle();
                dgvLiquidaciones.DataSource = null;
                lblTotalPeriodo.Text = string.Empty;
                MostrarError(ex.Message);
            }
        }

        // Al elegir un empleado muestra su recibo abajo
        private void dgvLiquidaciones_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLiquidaciones.SelectedRows.Count > 0 &&
                dgvLiquidaciones.SelectedRows[0].DataBoundItem is FilaLiquidacion fila)
            {
                MostrarDetalle(fila.LiquidacionId);
            }
        }

        // Pide la liquidacion completa y llena la grilla de abajo y el neto
        private void MostrarDetalle(int liquidacionId)
        {
            try
            {
                var liq = _controladora.ObtenerDetalleLiquidacion(liquidacionId);
                if (liq == null)
                {
                    LimpiarDetalle();
                    return;
                }

                // Ordena por tipo: base, adicionales, extras, deducciones, demoras (como un recibo)
                dgvDetalle.DataSource = liq.Detalles.OrderBy(d => d.Tipo).ToList();

                string empleado = liq.Empleado == null ? "" : $"{liq.Empleado.Apellido}, {liq.Empleado.Nombre}";
                lblDetalle.Text = $"Detalle: Legajo {liq.Empleado?.Legajo} - {empleado} - {Meses[liq.Mes - 1]} {liq.Anio}";
                lblNeto.Text = $"$ {liq.SueldoNeto:N2}";
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        // Da formato a cada renglon del recibo: nombre del tipo, cantidad con unidad, importe con signo y color
        private void dgvDetalle_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDetalle.Rows[e.RowIndex].DataBoundItem is not LiquidacionDetalle d)
                return;

            bool resta = d.Tipo is TipoDetalle.Deduccion or TipoDetalle.DescuentoDemora;

            switch (dgvDetalle.Columns[e.ColumnIndex].Name)
            {
                case "colTipo":
                    e.Value = d.Tipo switch
                    {
                        TipoDetalle.SueldoBase => "Sueldo base",
                        TipoDetalle.Adicional => "Adicional",
                        TipoDetalle.HoraExtra50 => "Hs. extra 50%",
                        TipoDetalle.HoraExtra100 => "Hs. extra 100%",
                        TipoDetalle.Deduccion => "Deducción",
                        TipoDetalle.DescuentoDemora => "Demora",
                        _ => d.Tipo.ToString()
                    };
                    e.FormattingApplied = true;
                    break;

                case "colCantidad":
                    e.Value = d.Tipo switch
                    {
                        TipoDetalle.HoraExtra50 or TipoDetalle.HoraExtra100 => $"{d.Cantidad:0.##} hs",
                        TipoDetalle.DescuentoDemora => $"{d.Cantidad:0} día(s)",
                        _ => ""
                    };
                    e.FormattingApplied = true;
                    break;

                case "colMonto":
                    e.Value = (resta ? "- " : "") + $"$ {d.Monto:N2}";
                    e.CellStyle!.ForeColor = resta ? ColorResta : ColorSuma;
                    e.FormattingApplied = true;
                    break;
            }
        }

        private void LimpiarDetalle()
        {
            dgvDetalle.DataSource = null;
            lblDetalle.Text = "Detalle:";
            lblNeto.Text = "-";
        }

        private void btnCerrar_Click(object sender, EventArgs e) => Close();

        private static void MostrarError(string mensaje) =>
            MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}