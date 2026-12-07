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

        // Devuelve las áreas activas.
        public List<Area> Listar()
        {
            return _areaDatos.Listar();
        }

        // Busca un área por Id.
        public Area? ObtenerPorId(int id)
        {
            return _areaDatos.ObtenerPorId(id);
        }

        // Valida y da de alta un área nueva.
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

        // Valida y modifica el nombre de un área activa.
        public void Modificar(int id, string nombre)
        {
            ValidarAreaActiva(id);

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

        // Da de baja un área, siempre que no tenga roles activos.
        public void DarDeBaja(int id)
        {
            ValidarAreaActiva(id);

            if (_areaDatos.TieneRolesActivos(id))
                throw new InvalidOperationException("No se puede dar de baja un área que tiene roles activos.");

            _areaDatos.DarDeBaja(id);
        }

        // Verifica que el Id sea válido y que el área exista y esté activa.
        private void ValidarAreaActiva(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El identificador del área no es válido.");

            var existente = _areaDatos.ObtenerPorId(id);
            if (existente == null || !existente.Activa)
                throw new InvalidOperationException("El área no existe o está dada de baja.");
        }

        // Valida que el nombre no esté vacío ni supere 100 caracteres, y lo devuelve limpio.
        private static string ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del área es obligatorio.");

            string limpio = nombre.Trim();

            if (limpio.Length > 100)
                throw new ArgumentException("El nombre no puede superar los 100 caracteres.");

            return limpio;
        }
    }
}