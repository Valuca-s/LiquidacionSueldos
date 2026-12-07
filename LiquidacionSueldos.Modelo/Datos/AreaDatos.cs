using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Modelo.Datos
{
    public class AreaDatos
    {
        // Devuelve las áreas activas ordenadas por nombre.
        public List<Area> Listar()
        {
            using var db = new LiquidacionDbContext();
            return db.Areas
                     .Where(a => a.Activa)
                     .OrderBy(a => a.Nombre)
                     .ToList();
        }

        // Busca un área por Id. Devuelve null si no existe.
        public Area? ObtenerPorId(int id)
        {
            using var db = new LiquidacionDbContext();
            return db.Areas.Find(id);
        }

        // Indica si ya hay otra área activa con ese nombre.
        // excluirId evita que, al modificar, el área choque consigo misma.
        public bool ExisteNombre(string nombre, int excluirId = 0)
        {
            using var db = new LiquidacionDbContext();
            return db.Areas.Any(a => a.Activa && a.Nombre == nombre && a.AreaId != excluirId);
        }

        // Inserta un área nueva.
        public void Agregar(Area area)
        {
            using var db = new LiquidacionDbContext();
            db.Areas.Add(area);
            db.SaveChanges();
        }

        // Actualiza el nombre de un área existente.
        public void Modificar(Area area)
        {
            using var db = new LiquidacionDbContext();
            var existente = db.Areas.Find(area.AreaId)
                ?? throw new InvalidOperationException("El área no existe.");

            existente.Nombre = area.Nombre;
            db.SaveChanges();
        }

        // Baja lógica: marca el área como inactiva sin borrarla.
        public void DarDeBaja(int id)
        {
            using var db = new LiquidacionDbContext();
            var area = db.Areas.Find(id)
                ?? throw new InvalidOperationException("El área no existe.");

            area.Activa = false;
            db.SaveChanges();
        }

        // Indica si el área tiene roles activos (para no darla de baja en ese caso).
        public bool TieneRolesActivos(int areaId)
        {
            using var db = new LiquidacionDbContext();
            return db.Roles.Any(r => r.AreaId == areaId && r.Activo);
        }
    }
}