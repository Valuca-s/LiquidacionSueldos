using LiquidacionSueldos.Controladora;

namespace LiquidacionSueldos.Vista
{
    public partial class FormImportar : Form
    {
        private readonly ImportacionControladora _controladora = new();

        public FormImportar()
        {
            InitializeComponent();

            EstiloPixel.AplicarFormulario(this);
            EstiloPixel.AplicarTitulo(lblTitulo, Color.White);
        }

        // Abre la ventana de Windows para elegir el archivo
        private void btnExaminar_Click(object sender, EventArgs e)
        {
            using var dialogo = new OpenFileDialog
            {
                Title = "Elegir el archivo de asistencia",
                Filter = "Libro de Excel (*.xlsx)|*.xlsx",
                CheckFileExists = true
            };

            if (dialogo.ShowDialog(this) == DialogResult.OK)
            {
                txtRuta.Text = dialogo.FileName;
                txtResultado.Clear();
            }
        }

        private void btnImportarAsistencia_Click(object sender, EventArgs e)
        {
            Importar("asistencia", () => _controladora.ImportarAsistencias(txtRuta.Text));
        }

        private void btnImportarEmpleados_Click(object sender, EventArgs e)
        {
            Importar("empleados", () => _controladora.ImportarEmpleados(txtRuta.Text));
        }

        // Ejecuta la importacion que se le pase y muestra el resultado o los errores.
        // Recibe la accion como parametro para no repetir el mismo try/catch dos veces.
        private void Importar(string que, Func<ResultadoImportacion> accion)
        {
            txtResultado.Clear();
            Ocupado(true);

            try
            {
                var r = accion();

                txtResultado.Text =
                    $"Importación de {que} terminada.{Environment.NewLine}{Environment.NewLine}" +
                    $"  Registros nuevos:      {r.Importados}{Environment.NewLine}" +
                    $"  Ya existían (omitidos): {r.Omitidos}";

                MessageBox.Show($"Se importaron {r.Importados} registro(s) de {que}.",
                                "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // El mensaje de la controladora puede traer varias lineas (un error por fila)
                txtResultado.Text = ex.Message.Replace("\n", Environment.NewLine);

                MessageBox.Show($"No se importó la {que}. Revisá el detalle en el cuadro de resultado.",
                                "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Ocupado(false);
            }
        }

        // Mientras importa: cursor de espera y botones deshabilitados (evita doble clic)
        private void Ocupado(bool ocupado)
        {
            Cursor = ocupado ? Cursors.WaitCursor : Cursors.Default;
            btnImportarAsistencia.Enabled = !ocupado;
            btnImportarEmpleados.Enabled = !ocupado;
            btnExaminar.Enabled = !ocupado;
        }

        private void btnCerrar_Click(object sender, EventArgs e) => Close();
    }
}