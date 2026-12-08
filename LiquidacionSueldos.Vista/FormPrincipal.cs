namespace LiquidacionSueldos.Vista
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();

            // Estilo pixel: botones de piedra, paisaje de fondo y titulos con sombra
            EstiloPixel.AplicarFormulario(this);
            EstiloPixel.AplicarFondoPaisaje(this);
            EstiloPixel.AplicarTitulo(lblTitulo, Color.White);
            EstiloPixel.AplicarTitulo(lblSubtitulo, EstiloPixel.TextoHover);
        }

        // Abre cualquier formulario como ventana modal (bloquea el menu hasta cerrarla)
        private static void Abrir<T>() where T : Form, new()
        {
            using var form = new T();
            form.ShowDialog();
        }

        private void btnAreas_Click(object sender, EventArgs e) => Abrir<FormAreas>();
        private void btnRoles_Click(object sender, EventArgs e) => Abrir<FormRoles>();
        private void btnEmpleados_Click(object sender, EventArgs e) => Abrir<FormEmpleados>();
        private void btnConceptos_Click(object sender, EventArgs e) => Abrir<FormConceptos>();
        private void btnEmpleadoConceptos_Click(object sender, EventArgs e) => Abrir<FormEmpleadoConceptos>();
        private void btnFeriados_Click(object sender, EventArgs e) => Abrir<FormFeriados>();
        private void btnImportar_Click(object sender, EventArgs e) => Abrir<FormImportar>();
        private void btnProcesar_Click(object sender, EventArgs e) => Abrir<FormLiquidacion>();
        private void btnConsultar_Click(object sender, EventArgs e) => Abrir<FormConsultaLiquidacion>();

        // Cierra la aplicacion
        private void btnSalir_Click(object sender, EventArgs e) => Close();
    }
}