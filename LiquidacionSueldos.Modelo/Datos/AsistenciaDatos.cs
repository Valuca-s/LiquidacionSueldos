using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Modelo.Datos
{
    public class AsistenciaDatos
    {
        // Devuelve las asistencias de un mes, con el empleado, ordenadas por fecha y legajo.
        public List<Asistencia> ListarPorPeriodo(int anio, int mes)
        {
            using var db = new LiquidacionDbContext();
            return db.Asistencias
                     .Include(a => a.Empleado)
                     .Where(a => a.Fecha.Year == anio && a.Fecha.Month == mes)
                     .OrderBy(a => a.Fecha).ThenBy(a => a.Empleado.Legajo)
                     .ToList();
        }

        // Devuelve las asistencias de un empleado en un mes (las usa la liquidación).
        public List<Asistencia> ListarPorEmpleadoYPeriodo(int empleadoId, int anio, int mes)
        {
            using var db = new LiquidacionDbContext();
            return db.Asistencias
                     .Where(a => a.EmpleadoId == empleadoId
                              && a.Fecha.Year == anio && a.Fecha.Month == mes)
                     .OrderBy(a => a.Fecha)
                     .ToList();
        }

        // Indica si ya hay un registro de ese empleado en esa fecha.
        public bool Existe(int empleadoId, DateTime fecha)
        {
            using var db = new LiquidacionDbContext();
            return db.Asistencias.Any(a => a.EmpleadoId == empleadoId && a.Fecha == fecha.Date);
        }

        // Graba todas las asistencias importadas en un solo SaveChanges.
        // Un SaveChanges es una transacción: o entran todas, o no entra ninguna.
        public void AgregarVarias(List<Asistencia> asistencias)
        {
            using var db = new LiquidacionDbContext();
            db.Asistencias.AddRange(asistencias);
            db.SaveChanges();
        }
    }
}