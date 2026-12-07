using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidacionSueldos.Modelo.Entidades
{
    public class Area
    {
        public int AreaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activa { get; set; } = true;

        public ICollection<Rol> Roles { get; set; } = new List<Rol>();
        public ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
    }
}
