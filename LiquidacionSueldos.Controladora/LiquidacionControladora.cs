using LiquidacionSueldos.Modelo.Datos;
using LiquidacionSueldos.Modelo.Entidades;
using LiquidacionSueldos.Modelo.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidacionSueldos.Controladora
{
    public class LiquidacionControladora
    {
        private readonly LiquidacionDatos _liquidacionDatos;
        private readonly EmpleadoDatos _empleadoDatos;
        private readonly AsistenciaDatos _asistenciaDatos;
        private readonly FeriadoDatos _feriadoDatos;
        private readonly CalculadoraSueldo _calculadora;

        public LiquidacionControladora()
        {
            _liquidacionDatos = new LiquidacionDatos();
            _empleadoDatos = new EmpleadoDatos();
            _asistenciaDatos = new AsistenciaDatos();
            _feriadoDatos = new FeriadoDatos();
            _calculadora = new CalculadoraSueldo();
        }

        public List<Liquidacion> ListarTodas()
        {
            return _liquidacionDatos.ObtenerTodas();
        }

        public List<Liquidacion> ListarPorPeriodo(int mes, int anio)
        {
            ValidarPeriodo(mes, anio);
            return _liquidacionDatos.ObtenerPorPeriodo(mes, anio);
        }

        public Liquidacion? ObtenerDetalleLiquidacion(int liquidacionId)
        {
            if (liquidacionId <= 0)
                throw new ArgumentException("Identificador de liquidación inválido.");

            return _liquidacionDatos.ObtenerConDetalles(liquidacionId);
        }

        /// <summary>
        /// Liquida el sueldo de un empleado específico para un mes y año dados.
        /// </summary>
        public Liquidacion LiquidarEmpleado(int empleadoId, int mes, int anio)
        {
            ValidarPeriodo(mes, anio);

            if (empleadoId <= 0)
                throw new ArgumentException("Debe seleccionar un empleado válido.");

            // Regla: Evitar duplicaciones de liquidaciones para un mismo empleado y período
            if (_liquidacionDatos.ExisteLiquidacion(empleadoId, mes, anio))
                throw new InvalidOperationException($"El empleado ya posee una liquidación registrada para el período {mes:D2}/{anio}.");

            // Trae Empleado incluyendo Rol, Area y EmpleadosConceptos -> Concepto
            var empleado = _empleadoDatos.ObtenerCompletoPorId(empleadoId);
            if (empleado == null)
                throw new InvalidOperationException("El empleado no existe.");

            if (empleado.Rol == null)
                throw new InvalidOperationException("El empleado no tiene un rol asignado.");

            // Regla: Garantizar que el rol pertenezca al área del empleado
            if (empleado.Rol.AreaId != empleado.AreaId)
                throw new InvalidOperationException("Inconsistencia de datos: el rol asignado no pertenece al área del empleado.");

            var asistenciasMes = _asistenciaDatos.ObtenerPorEmpleadoYPeriodo(empleadoId, mes, anio);
            var feriadosMes = _feriadoDatos.ObtenerFechasPorPeriodo(mes, anio);

            var liquidacion = ConstruirLiquidacion(empleado, mes, anio, asistenciasMes, feriadosMes);

            // Persiste cabecera y detalles dentro de una transacción en la capa de Datos
            _liquidacionDatos.GuardarConTransaccion(liquidacion);

            return liquidacion;
        }

        /// <summary>
        /// Procesa la liquidación mensual masiva de todos los empleados activos pendientes en el período.
        /// </summary>
        public List<Liquidacion> LiquidarMesCompleto(int mes, int anio)
        {
            ValidarPeriodo(mes, anio);

            var empleados = _empleadoDatos.ObtenerTodosCompletos();
            if (empleados.Count == 0)
                throw new InvalidOperationException("No hay empleados registrados para liquidar.");

            var feriadosMes = _feriadoDatos.ObtenerFechasPorPeriodo(mes, anio);
            var nuevasLiquidaciones = new List<Liquidacion>();

            foreach (var empleado in empleados)
            {
                if (_liquidacionDatos.ExisteLiquidacion(empleado.Id, mes, anio))
                    continue;

                if (empleado.Rol == null || empleado.Rol.AreaId != empleado.AreaId)
                    throw new InvalidOperationException($"El empleado {empleado.Nombre} {empleado.Apellido} (Legajo {empleado.Legajo}) tiene una asignación de área/rol inválida.");

                var asistenciasMes = _asistenciaDatos.ObtenerPorEmpleadoYPeriodo(empleado.Id, mes, anio);
                var liquidacion = ConstruirLiquidacion(empleado, mes, anio, asistenciasMes, feriadosMes);
                nuevasLiquidaciones.Add(liquidacion);
            }

            if (nuevasLiquidaciones.Count == 0)
                throw new InvalidOperationException($"Todos los empleados ya fueron liquidados para el período {mes:D2}/{anio}.");

            // Guarda todas las liquidaciones del lote en una única transacción
            _liquidacionDatos.GuardarLoteConTransaccion(nuevasLiquidaciones);

            return nuevasLiquidaciones;
        }

        private Liquidacion ConstruirLiquidacion(
            Empleado empleado,
            int mes,
            int anio,
            List<Asistencia> asistencias,
            HashSet<DateTime> feriados)
        {
            decimal sueldoBase = empleado.Rol.SueldoBase;

            var liquidacion = new Liquidacion
            {
                EmpleadoId = empleado.Id,
                Mes = mes,
                Anio = anio,
                FechaLiquidacion = DateTime.Now,
                SueldoBase = sueldoBase
            };

            // 1. Detalle del Sueldo Base
            liquidacion.Detalles.Add(new LiquidacionDetalle
            {
                Descripcion = $"Sueldo Base - {empleado.Rol.Nombre}",
                TipoDetalle = TipoDetalle.SueldoBase,
                Cantidad = 1,
                Monto = sueldoBase
            });

            // 2. Conceptos salariales activos asignados al empleado (Adicionales y Deducciones)
            decimal totalAdicionales = 0m;
            decimal totalDeducciones = 0m;

            var conceptosActivos = empleado.EmpleadosConceptos
                .Where(ec => ec.Activo && ec.Concepto != null && ec.Concepto.Activo)
                .Select(ec => ec.Concepto);

            foreach (var concepto in conceptosActivos)
            {
                decimal montoConcepto = _calculadora.CalcularMontoConcepto(concepto, sueldoBase);

                if (concepto.Tipo == TipoConcepto.Adicional)
                {
                    totalAdicionales += montoConcepto;
                    liquidacion.Detalles.Add(new LiquidacionDetalle
                    {
                        ConceptoId = concepto.Id,
                        Descripcion = concepto.Nombre,
                        TipoDetalle = TipoDetalle.Adicional,
                        Cantidad = 1,
                        Monto = montoConcepto
                    });
                }
                else
                {
                    totalDeducciones += montoConcepto;
                    liquidacion.Detalles.Add(new LiquidacionDetalle
                    {
                        ConceptoId = concepto.Id,
                        Descripcion = concepto.Nombre,
                        TipoDetalle = TipoDetalle.Deduccion,
                        Cantidad = 1,
                        Monto = montoConcepto
                    });
                }
            }

            // 3. Horas extras (50% hábiles, 100% fines de semana y feriados)
            var resultadoHorasExtras = _calculadora.CalcularHorasExtras(asistencias, feriados, sueldoBase);

            if (resultadoHorasExtras.Horas50 > 0)
            {
                liquidacion.Detalles.Add(new LiquidacionDetalle
                {
                    Descripcion = "Horas Extras al 50% (Lunes a Viernes)",
                    TipoDetalle = TipoDetalle.HoraExtra50,
                    Cantidad = resultadoHorasExtras.Horas50,
                    Monto = resultadoHorasExtras.Monto50
                });
            }

            if (resultadoHorasExtras.Horas100 > 0)
            {
                liquidacion.Detalles.Add(new LiquidacionDetalle
                {
                    Descripcion = "Horas Extras al 100% (Sábados, Domingos y Feriados)",
                    TipoDetalle = TipoDetalle.HoraExtra100,
                    Cantidad = resultadoHorasExtras.Horas100,
                    Monto = resultadoHorasExtras.Monto100
                });
            }

            decimal totalHorasExtras = resultadoHorasExtras.Monto50 + resultadoHorasExtras.Monto100;

            // 4. Descuentos por demoras (>= 15 min después de las 08:00 hs -> 10% sueldo diario por día)
            var resultadoDemoras = _calculadora.CalcularDemoras(asistencias, sueldoBase);

            if (resultadoDemoras.DiasConDemora > 0)
            {
                liquidacion.Detalles.Add(new LiquidacionDetalle
                {
                    Descripcion = $"Descuento por demoras en el ingreso ({resultadoDemoras.DiasConDemora} día/s)",
                    TipoDetalle = TipoDetalle.DescuentoDemora,
                    Cantidad = resultadoDemoras.DiasConDemora,
                    Monto = resultadoDemoras.MontoDescuento
                });
            }

            // 5. Totales y Sueldo Neto
            liquidacion.TotalAdicionales = totalAdicionales;
            liquidacion.TotalHorasExtras = totalHorasExtras;
            liquidacion.TotalDeducciones = totalDeducciones;
            liquidacion.TotalDescuentoDemoras = resultadoDemoras.MontoDescuento;

            liquidacion.SueldoNeto = sueldoBase
                                   + totalAdicionales
                                   + totalHorasExtras
                                   - totalDeducciones
                                   - resultadoDemoras.MontoDescuento;

            return liquidacion;
        }

        private void ValidarPeriodo(int mes, int anio)
        {
            if (mes < 1 || mes > 12)
                throw new ArgumentException("El mes debe estar comprendido entre 1 y 12.");

            if (anio < 2000 || anio > 2100)
                throw new ArgumentException("El año ingresado no es válido.");
        }
    }
}
