using LiquidacionSueldos.Controladora;
using LiquidacionSueldos.Modelo.Entidades;
using LiquidacionSueldos.Modelo.Enums;

namespace LiquidacionSueldos.Vista
{
    public partial class FormConceptos : Form
    {
        private readonly ConceptoControladora _controladora = new();

        // Id del concepto elegido en la grilla (0 = ninguno)
        private int _idSeleccionado = 0;

        public FormConceptos()
        {
            InitializeComponent();

            EstiloPixel.AplicarFormulario(this);
            EstiloPixel.AplicarTitulo(lblTitulo, Color.White);
            ConfigurarCombos();
            ConfigurarGrilla();
        }

        private void FormConceptos_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        // Llena los combos con el texto que ve el usuario (Value) y el enum real (Key)
        private void ConfigurarCombos()
        {
            cboTipo.DisplayMember = "Value";
            cboTipo.ValueMember = "Key";
            cboTipo.DataSource = new List<KeyValuePair<TipoConcepto, string>>
            {
                new(TipoConcepto.Adicional, "Adicional"),
                new(TipoConcepto.Deduccion, "Deducción")
            };

            cboModo.DisplayMember = "Value";
            cboModo.ValueMember = "Key";
            cboModo.DataSource = new List<KeyValuePair<ModoCalculo, string>>
            {
                new(ModoCalculo.MontoFijo, "Monto fijo"),
                new(ModoCalculo.Porcentaje, "Porcentaje")
            };
        }

        // Columnas de la grilla. Las que tienen Name se formatean en CellFormatting
        private void ConfigurarGrilla()
        {
            dgvConceptos.AutoGenerateColumns = false;
            dgvConceptos.Columns.Clear();

            dgvConceptos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "Id",
                Width = 50
            });
            dgvConceptos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvConceptos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTipo",
                DataPropertyName = "Tipo",
                HeaderText = "Tipo",
                Width = 105
            });
            dgvConceptos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colModo",
                DataPropertyName = "ModoCalculo",
                HeaderText = "Modo",
                Width = 105
            });
            dgvConceptos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colValor",
                DataPropertyName = "Valor",
                HeaderText = "Valor",
                Width = 120,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private void CargarGrilla()
        {
            try
            {
                dgvConceptos.DataSource = _controladora.Listar();
                Limpiar();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los conceptos.\n\n" + ex.Message);
            }
        }

        // Cambia como se ve cada celda sin tocar el dato real
        // (el enum "Deduccion" se muestra "Deducción", el valor con $ o %)
        private void dgvConceptos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvConceptos.Rows[e.RowIndex].DataBoundItem is not Concepto c)
                return;

            switch (dgvConceptos.Columns[e.ColumnIndex].Name)
            {
                case "colTipo":
                    e.Value = c.Tipo == TipoConcepto.Adicional ? "Adicional" : "Deducción";
                    e.FormattingApplied = true;
                    break;
                case "colModo":
                    e.Value = c.ModoCalculo == ModoCalculo.Porcentaje ? "Porcentaje" : "Monto fijo";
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

        // Al elegir una fila, pasa sus datos a los controles de la derecha
        private void dgvConceptos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvConceptos.SelectedRows.Count > 0 &&
                dgvConceptos.SelectedRows[0].DataBoundItem is Concepto c)
            {
                _idSeleccionado = c.Id;
                txtNombre.Text = c.Nombre;
                txtDescripcion.Text = c.Descripcion;
                cboTipo.SelectedValue = c.Tipo;
                cboModo.SelectedValue = c.ModoCalculo;
                nudValor.Value = Math.Min(c.Valor, nudValor.Maximum);
            }
        }

        // Cambia la etiqueta del valor segun el modo elegido
        private void cboModo_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblValor.Text = cboModo.SelectedValue is ModoCalculo.Porcentaje
                ? "Porcentaje (%):"
                : "Monto ($):";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                _controladora.Agregar(txtNombre.Text, txtDescripcion.Text,
                                      TipoElegido(), ModoElegido(), nudValor.Value);
                MostrarInfo("Concepto agregado correctamente.");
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
                _controladora.Modificar(_idSeleccionado, txtNombre.Text, txtDescripcion.Text,
                                        TipoElegido(), ModoElegido(), nudValor.Value);
                MostrarInfo("Concepto modificado correctamente.");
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
                $"¿Seguro que querés dar de baja el concepto \"{txtNombre.Text}\"?\n\n" +
                "Dejará de aplicarse en las próximas liquidaciones.",
                "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                _controladora.DarDeBaja(_idSeleccionado);
                MostrarInfo("Concepto dado de baja.");
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => Limpiar();

        private void btnCerrar_Click(object sender, EventArgs e) => Close();

        // Lee el enum elegido en cada combo
        private TipoConcepto TipoElegido() => (TipoConcepto)cboTipo.SelectedValue!;
        private ModoCalculo ModoElegido() => (ModoCalculo)cboModo.SelectedValue!;

        // Deja el formulario listo para un concepto nuevo
        private void Limpiar()
        {
            dgvConceptos.CurrentCell = null;
            dgvConceptos.ClearSelection();
            _idSeleccionado = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
            cboTipo.SelectedIndex = 0;
            cboModo.SelectedIndex = 0;
            nudValor.Value = 0;
            txtNombre.Focus();
        }

        private bool HaySeleccion()
        {
            if (_idSeleccionado > 0) return true;

            MostrarError("Primero seleccioná un concepto de la lista.");
            return false;
        }

        private static void MostrarInfo(string mensaje) =>
            MessageBox.Show(mensaje, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void MostrarError(string mensaje) =>
            MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}