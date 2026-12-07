using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidacionSueldos.Modelo.Entidades
{
    public class Empleado
    {
        public int EmpleadoId { get; set; }
        public int Legajo { get; set; }
        public string Dni { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public bool Activo { get; set; } = true;

        public int AreaId { get; set; }
        public Area? Area { get; set; }

        public int RolId { get; set; }
        public Rol? Rol { get; set; }

        public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
        public ICollection<EmpleadoConcepto> EmpleadoConceptos { get; set; } = new List<EmpleadoConcepto>();
        public ICollection<Liquidacion> Liquidaciones { get; set; } = new List<Liquidacion>();

    }
}
