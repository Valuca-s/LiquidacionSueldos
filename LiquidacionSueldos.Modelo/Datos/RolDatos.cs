using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Modelo.Datos
{
    public class RolDatos
    {
        // Devuelve los roles activos con su área, ordenados por área y nombre.
        public List<Rol> Listar()
        {
            using var db = new LiquidacionDbContext();
            return db.Roles
                     .Include(r => r.Area)
                     .Where(r => r.Activo)
                     .OrderBy(r => r.Area!.Nombre).ThenBy(r => r.Nombre)
                     .ToList();
        }

        // Devuelve los roles activos de un área (para el combo de Empleados).
        public List<Rol> ListarPorArea(int areaId)
        {
            using var db = new LiquidacionDbContext();
            return db.Roles
                     .Where(r => r.Activo && r.AreaId == areaId)
                     .OrderBy(r => r.Nombre)
                     .ToList();
        }

        // Busca un rol por Id, con su área. Devuelve null si no existe.
        public Rol? ObtenerPorId(int id)
        {
            using var db = new LiquidacionDbContext();
            return db.Roles.Include(r => r.Area).FirstOrDefault(r => r.RolId == id);
        }

        // Indica si ya hay un rol activo con ese nombre en esa área.
        public bool ExisteNombre(int areaId, string nombre, int excluirId = 0)
        {
            using var db = new LiquidacionDbContext();
            return db.Roles.Any(r => r.Activo && r.AreaId == areaId
                                  && r.Nombre == nombre && r.RolId != excluirId);
        }

        // Inserta un rol nuevo.
        public void Agregar(Rol rol)
        {
            using var db = new LiquidacionDbContext();
            db.Roles.Add(rol);
            db.SaveChanges();
        }

        // Actualiza nombre, sueldo base y área de un rol.
        public void Modificar(Rol rol)
        {
            using var db = new LiquidacionDbContext();
            var existente = db.Roles.Find(rol.RolId)
                ?? throw new InvalidOperationException("El rol no existe.");

            existente.Nombre = rol.Nombre;
            existente.SueldoBase = rol.SueldoBase;
            existente.AreaId = rol.AreaId;
            db.SaveChanges();
        }

        // Baja lógica del rol.
        public void DarDeBaja(int id)
        {
            using var db = new LiquidacionDbContext();
            var rol = db.Roles.Find(id)
                ?? throw new InvalidOperationException("El rol no existe.");

            rol.Activo = false;
            db.SaveChanges();
        }

        // Indica si el rol tiene empleados activos (no se puede dar de baja ni cambiar de área).
        public bool TieneEmpleadosActivos(int rolId)
        {
            using var db = new LiquidacionDbContext();
            return db.Empleados.Any(e => e.RolId == rolId && e.Activo);
        }
    }
}
