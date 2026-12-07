using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Modelo.Datos
{
    public class LiquidacionDatos
    {
        // Indica si el empleado ya tiene liquidación en ese período.
        public bool Existe(int empleadoId, int anio, int mes)
        {
            using var db = new LiquidacionDbContext();
            return db.Liquidaciones.Any(l => l.EmpleadoId == empleadoId
                                          && l.Anio == anio && l.Mes == mes);
        }

        // Devuelve los empleados activos que todavía NO tienen liquidación en el período,
        // con todo lo necesario para calcular: rol (sueldo base) y conceptos asignados.
        public List<Empleado> ListarEmpleadosSinLiquidar(int anio, int mes)
        {
            using var db = new LiquidacionDbContext();
            return db.Empleados
                     .Include(e => e.Rol)
                     .Include(e => e.EmpleadoConceptos.Where(ec => ec.Activo))
                         .ThenInclude(ec => ec.Concepto)
                     .Where(e => e.Activo
                              && !e.Liquidaciones.Any(l => l.Anio == anio && l.Mes == mes))
                     .OrderBy(e => e.Legajo)
                     .ToList();
        }

        // Graba todas las liquidaciones del período (cabeceras + detalles) en UNA transacción.
        // Si falla una sola, se deshace todo: no quedan liquidaciones a medias.
        public void RegistrarVarias(List<Liquidacion> liquidaciones)
        {
            using var db = new LiquidacionDbContext();
            using var transaccion = db.Database.BeginTransaction();
            try
            {
                foreach (var liq in liquidaciones)
                {
                    // Red de seguridad: si otro usuario la liquidó recién, se corta todo.
                    if (db.Liquidaciones.Any(l => l.EmpleadoId == liq.EmpleadoId
                                               && l.Anio == liq.Anio && l.Mes == liq.Mes))
                        throw new InvalidOperationException(
                            $"El empleado {liq.EmpleadoId} ya tiene liquidación de {liq.Mes}/{liq.Anio}.");

                    db.Liquidaciones.Add(liq);      // agrega la cabecera y sus Detalles juntos
                }

                db.SaveChanges();
                transaccion.Commit();               // confirma todo
            }
            catch
            {
                transaccion.Rollback();             // deshace todo
                throw;                              // y le pasa el error a la Controladora
            }
        }

        // Devuelve las liquidaciones de un período, con el empleado, para la grilla de consulta.
        public List<Liquidacion> ListarPorPeriodo(int anio, int mes)
        {
            using var db = new LiquidacionDbContext();
            return db.Liquidaciones
                     .Include(l => l.Empleado)
                     .Where(l => l.Anio == anio && l.Mes == mes)
                     .OrderBy(l => l.Empleado!.Legajo)
                     .ToList();
        }

        // Devuelve una liquidación con todos sus renglones y los datos del empleado.
        public Liquidacion? ObtenerConDetalle(int liquidacionId)
        {
            using var db = new LiquidacionDbContext();
            return db.Liquidaciones
                     .Include(l => l.Detalles)
                     .Include(l => l.Empleado).ThenInclude(e => e!.Rol).ThenInclude(r => r!.Area)
                     .FirstOrDefault(l => l.LiquidacionId == liquidacionId);
        }
    }
}