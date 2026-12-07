using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidacionSueldos.Modelo.Entidades
{
    public class Rol
    {
        public int RolId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal SueldoBase { get; set; }
        public bool Activo { get; set; } = true;

        public int AreaId { get; set; }
        public Area? Area { get; set; }

        public ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();



    }
}
