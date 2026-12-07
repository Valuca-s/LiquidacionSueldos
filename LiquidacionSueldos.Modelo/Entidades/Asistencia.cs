using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidacionSueldos.Modelo.Entidades
{
    public class Asistencia
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraEntrada { get; set; }
        public TimeSpan HoraSalida { get; set; }

        // Clave foránea y navegación
        public int EmpleadoId { get; set; }
        public Empleado Empleado { get; set; } = null!;
    }
}
