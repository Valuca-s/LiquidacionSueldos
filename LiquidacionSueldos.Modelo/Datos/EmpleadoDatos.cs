using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Modelo.Datos
{
    public class EmpleadoDatos
    {
        // Devuelve los empleados activos con su rol y área, ordenados por legajo.
        public List<Empleado> Listar()
        {
            using var db = new LiquidacionDbContext();
            return db.Empleados
                     .Include(e => e.Rol).ThenInclude(r => r!.Area)
                     .Where(e => e.Activo)
                     .OrderBy(e => e.Legajo)
                     .ToList();
        }

        // Busca un empleado por Id, con su rol y área.
        public Empleado? ObtenerPorId(int id)
        {
            using var db = new LiquidacionDbContext();
            return db.Empleados
                     .Include(e => e.Rol).ThenInclude(r => r!.Area)
                     .FirstOrDefault(e => e.EmpleadoId == id);
        }

        // Busca un empleado activo por legajo (lo usa la importación del Excel).
        public Empleado? ObtenerPorLegajo(int legajo)
        {
            using var db = new LiquidacionDbContext();
            return db.Empleados.FirstOrDefault(e => e.Legajo == legajo && e.Activo);
        }

        // Indica si el legajo ya está usado por otro empleado.
        public bool ExisteLegajo(int legajo, int excluirId = 0)
        {
            using var db = new LiquidacionDbContext();
            return db.Empleados.Any(e => e.Legajo == legajo && e.EmpleadoId != excluirId);
        }

        // Indica si el DNI ya está usado por otro empleado.
        public bool ExisteDni(string dni, int excluirId = 0)
        {
            using var db = new LiquidacionDbContext();
            return db.Empleados.Any(e => e.Dni == dni && e.EmpleadoId != excluirId);
        }

        // Inserta un empleado nuevo.
        public void Agregar(Empleado empleado)
        {
            using var db = new LiquidacionDbContext();
            db.Empleados.Add(empleado);
            db.SaveChanges();
        }

        // Actualiza los datos de un empleado.
        public void Modificar(Empleado empleado)
        {
            using var db = new LiquidacionDbContext();
            var existente = db.Empleados.Find(empleado.EmpleadoId)
                ?? throw new InvalidOperationException("El empleado no existe.");

            existente.Legajo = empleado.Legajo;
            existente.Dni = empleado.Dni;
            existente.Nombre = empleado.Nombre;
            existente.Apellido = empleado.Apellido;
            existente.FechaIngreso = empleado.FechaIngreso;
            existente.AreaId = empleado.AreaId;
            existente.RolId = empleado.RolId;
            db.SaveChanges();
        }

        // Baja lógica del empleado.
        public void DarDeBaja(int id)
        {
            using var db = new LiquidacionDbContext();
            var empleado = db.Empleados.Find(id)
                ?? throw new InvalidOperationException("El empleado no existe.");

            empleado.Activo = false;
            db.SaveChanges();
        }

        // ===== CONCEPTOS DEL EMPLEADO =====

        // Devuelve los conceptos activos asignados a un empleado.
        public List<EmpleadoConcepto> ListarConceptos(int empleadoId)
        {
            using var db = new LiquidacionDbContext();
            return db.EmpleadosConceptos
                     .Include(ec => ec.Concepto)
                     .Where(ec => ec.EmpleadoId == empleadoId && ec.Activo && ec.Concepto.Activo)
                     .ToList();
        }

        // Asigna un concepto al empleado. Si ya estuvo asignado y se quitó, lo reactiva.
        public void AsignarConcepto(int empleadoId, int conceptoId)
        {
            using var db = new LiquidacionDbContext();
            var existente = db.EmpleadosConceptos
                .FirstOrDefault(ec => ec.EmpleadoId == empleadoId && ec.ConceptoId == conceptoId);

            if (existente != null)
                existente.Activo = true;
            else
                db.EmpleadosConceptos.Add(new EmpleadoConcepto
                {
                    EmpleadoId = empleadoId,
                    ConceptoId = conceptoId,
                    Activo = true
                });

            db.SaveChanges();
        }

        // Quita un concepto del empleado (baja lógica de la asignación).
        public void QuitarConcepto(int empleadoId, int conceptoId)
        {
            using var db = new LiquidacionDbContext();
            var existente = db.EmpleadosConceptos
                .FirstOrDefault(ec => ec.EmpleadoId == empleadoId && ec.ConceptoId == conceptoId);

            if (existente != null)
            {
                existente.Activo = false;
                db.SaveChanges();
            }
        }
    }
}
