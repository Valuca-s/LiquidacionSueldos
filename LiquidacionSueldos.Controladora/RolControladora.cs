using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LiquidacionSueldos.Modelo.Datos;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Controladora
{
    public class RolControladora
    {
        private readonly RolDatos _rolDatos;
        private readonly AreaDatos _areaDatos;

        public RolControladora()
        {
            _rolDatos = new RolDatos();
            _areaDatos = new AreaDatos();
        }

        // Todos los roles activos, con su area.
        public List<Rol> ListarTodos()
        {
            return _rolDatos.Listar();
        }

        // Roles activos de un area (para el combo de Empleados).
        public List<Rol> ListarPorArea(int areaId)
        {
            if (areaId <= 0)
                throw new ArgumentException("Debe seleccionar un área válida.");

            return _rolDatos.ListarPorArea(areaId);
        }

        // Busca un rol por Id.
        public Rol? ObtenerPorId(int id)
        {
            return _rolDatos.ObtenerPorId(id);
        }

        // Valida y da de alta un rol.
        public void Agregar(Rol rol)
        {
            ValidarRol(rol);

            if (_rolDatos.ExisteNombre(rol.AreaId, rol.Nombre))
                throw new InvalidOperationException("Ya existe un rol con ese nombre en el área seleccionada.");

            rol.Activo = true;
            rol.Area = null;   // evita que EF intente insertar el área otra vez
            _rolDatos.Agregar(rol);
        }

        // Valida y modifica un rol. No deja cambiarlo de área si tiene empleados.
        public void Modificar(Rol rol)
        {
            var existente = ValidarRolActivo(rol.RolId);
            ValidarRol(rol);

            if (_rolDatos.ExisteNombre(rol.AreaId, rol.Nombre, rol.RolId))
                throw new InvalidOperationException("Ya existe otro rol con ese nombre en el área seleccionada.");

            if (existente.AreaId != rol.AreaId && _rolDatos.TieneEmpleadosActivos(rol.RolId))
                throw new InvalidOperationException("No se puede cambiar el área del rol porque tiene empleados asignados.");

            _rolDatos.Modificar(rol);
        }

        // Baja lógica, solo si no tiene empleados activos.
        public void Eliminar(int id)
        {
            ValidarRolActivo(id);

            if (_rolDatos.TieneEmpleadosActivos(id))
                throw new InvalidOperationException("No se puede dar de baja el rol porque tiene empleados asignados.");

            _rolDatos.DarDeBaja(id);
        }

        // Verifica que el rol exista y esté activo; lo devuelve.
        private Rol ValidarRolActivo(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El identificador del rol no es válido.");

            var rol = _rolDatos.ObtenerPorId(id);
            if (rol == null || !rol.Activo)
                throw new InvalidOperationException("El rol no existe o está dado de baja.");

            return rol;
        }

        // Nombre obligatorio (máx. 100), área existente y activa, sueldo mayor a cero.
        private void ValidarRol(Rol rol)
        {
            if (rol == null)
                throw new ArgumentNullException(nameof(rol), "Los datos del rol son obligatorios.");

            if (string.IsNullOrWhiteSpace(rol.Nombre))
                throw new ArgumentException("El nombre del rol es obligatorio.");

            rol.Nombre = rol.Nombre.Trim();

            if (rol.Nombre.Length > 100)
                throw new ArgumentException("El nombre no puede superar los 100 caracteres.");

            var area = _areaDatos.ObtenerPorId(rol.AreaId);
            if (area == null || !area.Activa)
                throw new ArgumentException("El rol debe pertenecer a un área existente y activa.");

            if (rol.SueldoBase <= 0)
                throw new ArgumentException("El sueldo base debe ser mayor a cero.");
        }
    }
}