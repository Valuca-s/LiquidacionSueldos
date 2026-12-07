using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidacionSueldos.Modelo.Entidades
{
    public class EmpleadoConcepto
    {
        public int Id { get; set; }
        public bool Activo { get; set; } = true;

        // Claves foráneas y navegación
        public int EmpleadoId { get; set; }
        public Empleado Empleado { get; set; } = null!;

        public int ConceptoId { get; set; }
        public Concepto Concepto { get; set; } = null!;
    }
}
