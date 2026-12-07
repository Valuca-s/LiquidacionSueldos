using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidacionSueldos.Modelo.Entidades
{
    public class Liquidacion
    {
        public int LiquidacionId { get; set; }
        public int EmpleadoId { get; set; }
        public Empleado? Empleado { get; set; }

        public int Anio { get; set; }
        public int Mes { get; set; }
        public DateTime FechaGeneracion { get; set; }

        public decimal SueldoBase { get; set; }
        public decimal TotalAdicionales { get; set; }
        public decimal TotalHorasExtras { get; set; }
        public decimal TotalDeducciones { get; set; }
        public decimal TotalDescuentosDemora { get; set; }
        public decimal SueldoNeto { get; set; }

        public ICollection<LiquidacionDetalle> Detalles { get; set; } = new List<LiquidacionDetalle>();


    }
}
