using LiquidacionSueldos.Modelo.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidacionSueldos.Modelo.Entidades
{
    public class Concepto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public TipoConcepto Tipo { get; set; }
        public ModoCalculo ModoCalculo { get; set; }
        public decimal Valor { get; set; }
        public bool Activo { get; set; } = true;

        // Navegación
        public ICollection<EmpleadoConcepto> EmpleadosConceptos { get; set; } = new List<EmpleadoConcepto>();
    }
}
