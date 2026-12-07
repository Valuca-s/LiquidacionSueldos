using LiquidacionSueldos.Modelo.Datos;
using LiquidacionSueldos.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidacionSueldos.Controladora
{
    public class RolControladora
    {
        private readonly RolDatos _rolDatos;
        private readonly AreaDatos _areaDatos;
        private readonly EmpleadoDatos _empleadoDatos;

        public RolControladora()
        {
            _rolDatos = new RolDatos();
            _areaDatos = new AreaDatos();
            _empleadoDatos = new EmpleadoDatos();
        }

        public List<Rol> ListarTodos()
        {
            return _rolDatos.ObtenerTodos();
        }

        public List<Rol> ListarPorArea(int areaId)
        {
            if (areaId <= 0)
                throw new ArgumentException("Debe seleccionar un área válida.");

            return _rolDatos.ObtenerPorArea(areaId);
        }

        public Rol? ObtenerPorId(int id)
        {
            return _rolDatos.ObtenerPorId(id);
        }

        public void Agregar(Rol rol)
        {
            ValidarRol(rol);

            if (_rolDatos.ExisteNombreEnArea(rol.Nombre.Trim(), rol.AreaId))
                throw new InvalidOperationException("Ya existe un rol con ese nombre en el área seleccionada.");

            rol.Nombre = rol.Nombre.Trim();
            _rolDatos.Agregar(rol);
        }

        public void Modificar(Rol rol)
        {
            if (rol.Id <= 0)
                throw new ArgumentException("El identificador del rol no es válido.");

            ValidarRol(rol);

            var rolExistente = _rolDatos.ObtenerPorId(rol.Id);
            if (rolExistente == null)
                throw new InvalidOperationException("El rol que intenta modificar no existe.");

            if (_rolDatos.ExisteNombreEnArea(rol.Nombre.Trim(), rol.AreaId, rol.Id))
                throw new InvalidOperationException("Ya existe otro rol con ese nombre en el área seleccionada.");

            // Si cambia de área, verificar que no deje empleados con inconsistencia Área-Rol
            if (rolExistente.AreaId != rol.AreaId && _empleadoDatos.TieneEmpleadosConRol(rol.Id))
                throw new InvalidOperationException("No se puede cambiar el área del rol porque tiene empleados asignados.");

            rol.Nombre = rol.Nombre.Trim();
            _rolDatos.Modificar(rol);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El identificador del rol no es válido.");

            if (_empleadoDatos.TieneEmpleadosConRol(id))
                throw new InvalidOperationException("No se puede eliminar el rol porque tiene empleados asignados.");

            _rolDatos.Eliminar(id);
        }

        private void ValidarRol(Rol rol)
        {
            if (rol == null)
                throw new ArgumentNullException(nameof(rol), "Los datos del rol son obligatorios.");

            if (string.IsNullOrWhiteSpace(rol.Nombre))
                throw new ArgumentException("El nombre del rol es obligatorio.");

            if (rol.AreaId <= 0 || _areaDatos.ObtenerPorId(rol.AreaId) == null)
                throw new ArgumentException("El rol debe pertenecer a un área existente.");

            if (rol.SueldoBase <= 0)
                throw new ArgumentException("El sueldo base mensual del rol debe ser mayor a cero.");
        }
    }
}
