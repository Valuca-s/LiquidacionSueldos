using LiquidacionSueldos.Modelo.Enums;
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
        public TipoDetalle Tipo { get; set; }                   
        public decimal Cantidad { get; set; }                   
        public decimal Monto { get; set; }                      
    }
}
