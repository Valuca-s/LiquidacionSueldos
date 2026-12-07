using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidacionSueldos.Modelo.Entidades
{
    public class LiquidacionDetalle
    {
        public int DetalleLiquidacionId { get; set; }
        public int LiquidacionId { get; set; }
        public Liquidacion? Liquidacion { get; set; }

        public string Concepto { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public decimal Monto { get; set; }
    }
}
