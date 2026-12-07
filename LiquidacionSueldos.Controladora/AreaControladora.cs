using LiquidacionSueldos.Modelo.Datos;
using LiquidacionSueldos.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidacionSueldos.Controladora
{
    public class AreaControladora
    {
        private readonly AreaDatos _areaDatos;

        public AreaControladora()
        {
            _areaDatos = new AreaDatos();
        }

        public List<Area> Listar()
        {
            return _areaDatos.Listar();
        }

        public Area? ObtenerPorId(int id)
        {
            return _areaDatos.ObtenerPorId(id);
        }

        public void Agregar(string nombre)
        {
            string nombreLimpio = ValidarNombre(nombre);

            if (_areaDatos.ExisteNombre(nombreLimpio))
                throw new InvalidOperationException("Ya existe un área activa con ese nombre.");

            var area = new Area
            {
                Nombre = nombreLimpio,
                Activa = true
            };

            _areaDatos.Agregar(area);
        }

        public void Modificar(int id, string nombre)
        {
            if (id <= 0)
                throw new ArgumentException("El identificador del área no es válido.");

            string nombreLimpio = ValidarNombre(nombre);

            if (_areaDatos.ExisteNombre(nombreLimpio, id))
                throw new InvalidOperationException("Ya existe otra área activa con ese nombre.");

            var area = new Area
            {
                AreaId = id,
                Nombre = nombreLimpio
            };

            _areaDatos.Modificar(area);
        }

        public void DarDeBaja(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El identificador del área no es válido.");

            if (_areaDatos.TieneRolesActivos(id))
                throw new InvalidOperationException("No se puede dar de baja un área que tiene roles activos.");

            _areaDatos.DarDeBaja(id);
        }

        private static string ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del área es obligatorio.");

            return nombre.Trim();
        }
    }
}
