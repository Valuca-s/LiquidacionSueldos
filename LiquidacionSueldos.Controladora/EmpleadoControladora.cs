using LiquidacionSueldos.Modelo.Datos;
using LiquidacionSueldos.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidacionSueldos.Controladora
{
    public class EmpleadoControladora
    {
        private readonly EmpleadoDatos _empleadoDatos;
        private readonly AreaDatos _areaDatos;
        private readonly RolDatos _rolDatos;
        private readonly ConceptoDatos _conceptoDatos;

        public EmpleadoControladora()
        {
            _empleadoDatos = new EmpleadoDatos();
            _areaDatos = new AreaDatos();
            _rolDatos = new RolDatos();
            _conceptoDatos = new ConceptoDatos();
        }

        public List<Empleado> Listar()
        {
            return _empleadoDatos.Listar();
        }

        public Empleado? ObtenerPorId(int id)
        {
            return _empleadoDatos.ObtenerPorId(id);
        }

        public Empleado? ObtenerPorLegajo(int legajo)
        {
            return _empleadoDatos.ObtenerPorLegajo(legajo);
        }

        public void Agregar(int legajo, string dni, string nombre, string apellido, DateTime fechaIngreso, int areaId, int rolId)
        {
            ValidarDatosEmpleado(legajo, dni, nombre, apellido, fechaIngreso, areaId, rolId, excluirId: 0);

            var empleado = new Empleado
            {
                Legajo = legajo,
                Dni = dni.Trim(),
                Nombre = nombre.Trim(),
                Apellido = apellido.Trim(),
                FechaIngreso = fechaIngreso.Date,
                AreaId = areaId,
                RolId = rolId,
                Activo = true
            };

            _empleadoDatos.Agregar(empleado);
        }

        public void Modificar(int empleadoId, int legajo, string dni, string nombre, string apellido, DateTime fechaIngreso, int areaId, int rolId)
        {
            if (empleadoId <= 0)
                throw new ArgumentException("El identificador del empleado no es válido.");

            var existente = _empleadoDatos.ObtenerPorId(empleadoId);
            if (existente == null || !existente.Activo)
                throw new InvalidOperationException("El empleado no existe o está dado de baja.");

            ValidarDatosEmpleado(legajo, dni, nombre, apellido, fechaIngreso, areaId, rolId, excluirId: empleadoId);

            var empleado = new Empleado
            {
                EmpleadoId = empleadoId,
                Legajo = legajo,
                Dni = dni.Trim(),
                Nombre = nombre.Trim(),
                Apellido = apellido.Trim(),
                FechaIngreso = fechaIngreso.Date,
                AreaId = areaId,
                RolId = rolId
            };

            _empleadoDatos.Modificar(empleado);
        }

        public void DarDeBaja(int empleadoId)
        {
            if (empleadoId <= 0)
                throw new ArgumentException("El identificador del empleado no es válido.");

            var existente = _empleadoDatos.ObtenerPorId(empleadoId);
            if (existente == null || !existente.Activo)
                throw new InvalidOperationException("El empleado no existe o ya está dado de baja.");

            _empleadoDatos.DarDeBaja(empleadoId);
        }

        public List<EmpleadoConcepto> ListarConceptos(int empleadoId)
        {
            if (empleadoId <= 0)
                throw new ArgumentException("El identificador del empleado no es válido.");

            return _empleadoDatos.ListarConceptos(empleadoId);
        }

        public void AsignarConcepto(int empleadoId, int conceptoId)
        {
            if (empleadoId <= 0)
                throw new ArgumentException("El identificador del empleado no es válido.");

            if (conceptoId <= 0)
                throw new ArgumentException("El identificador del concepto no es válido.");

            var empleado = _empleadoDatos.ObtenerPorId(empleadoId);
            if (empleado == null || !empleado.Activo)
                throw new InvalidOperationException("El empleado no existe o está dado de baja.");

            var concepto = _conceptoDatos.ObtenerPorId(conceptoId);
            if (concepto == null || !concepto.Activo)
                throw new InvalidOperationException("El concepto no existe o está dado de baja.");

            _empleadoDatos.AsignarConcepto(empleadoId, conceptoId);
        }

        public void QuitarConcepto(int empleadoId, int conceptoId)
        {
            if (empleadoId <= 0)
                throw new ArgumentException("El identificador del empleado no es válido.");

            if (conceptoId <= 0)
                throw new ArgumentException("El identificador del concepto no es válido.");

            _empleadoDatos.QuitarConcepto(empleadoId, conceptoId);
        }

        private void ValidarDatosEmpleado(int legajo, string dni, string nombre, string apellido, DateTime fechaIngreso, int areaId, int rolId, int excluirId)
        {
            if (legajo <= 0)
                throw new ArgumentException("El legajo debe ser un número mayor a cero.");

            if (string.IsNullOrWhiteSpace(dni))
                throw new ArgumentException("El DNI es obligatorio.");

            string dniLimpio = dni.Trim();
            if (dniLimpio.Length > 15)
                throw new ArgumentException("El DNI no puede superar los 15 caracteres.");

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.");

            string nombreLimpio = nombre.Trim();
            if (nombreLimpio.Length > 100)
                throw new ArgumentException("El nombre no puede superar los 100 caracteres.");

            if (string.IsNullOrWhiteSpace(apellido))
                throw new ArgumentException("El apellido es obligatorio.");

            string apellidoLimpio = apellido.Trim();
            if (apellidoLimpio.Length > 100)
                throw new ArgumentException("El apellido no puede superar los 100 caracteres.");

            if (fechaIngreso == default)
                throw new ArgumentException("La fecha de ingreso es obligatoria.");

            if (areaId <= 0)
                throw new ArgumentException("Debe seleccionar un área válida.");

            var area = _areaDatos.ObtenerPorId(areaId);
            if (area == null || !area.Activa)
                throw new InvalidOperationException("El área seleccionada no existe o está inactiva.");

            if (rolId <= 0)
                throw new ArgumentException("Debe seleccionar un rol válido.");

            var rol = _rolDatos.ObtenerPorId(rolId);
            if (rol == null || !rol.Activo)
                throw new InvalidOperationException("El rol seleccionado no existe o está inactivo.");

            if (rol.AreaId != areaId)
                throw new InvalidOperationException("El rol seleccionado no pertenece al área elegida.");

            if (_empleadoDatos.ExisteLegajo(legajo, excluirId))
                throw new InvalidOperationException("Ya existe un empleado con ese legajo.");

            if (_empleadoDatos.ExisteDni(dniLimpio, excluirId))
                throw new InvalidOperationException("Ya existe un empleado con ese DNI.");
        }
    }
}
