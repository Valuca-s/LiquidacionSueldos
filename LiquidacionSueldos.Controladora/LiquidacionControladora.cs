using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiquidacionSueldos.Modelo.Datos;
using LiquidacionSueldos.Modelo.Entidades;
using LiquidacionSueldos.Modelo.Enums;

namespace LiquidacionSueldos.Controladora
{
    public class LiquidacionControladora
    {
        private readonly LiquidacionDatos _liquidacionDatos;
        private readonly AsistenciaDatos _asistenciaDatos;
        private readonly FeriadoDatos _feriadoDatos;
        private readonly CalculadoraSueldo _calculadora;

        public LiquidacionControladora()
        {
            _liquidacionDatos = new LiquidacionDatos();
            _asistenciaDatos = new AsistenciaDatos();
            _feriadoDatos = new FeriadoDatos();
            _calculadora = new CalculadoraSueldo();
        }

       
        public List<Liquidacion> ListarPorPeriodo(int mes, int anio)
        {
            ValidarPeriodo(mes, anio);
            return _liquidacionDatos.ListarPorPeriodo(anio, mes);
        }

        // Una liquidacin con todos sus renglones.
        public Liquidacion? ObtenerDetalleLiquidacion(int liquidacionId)
        {
            if (liquidacionId <= 0)
                throw new ArgumentException("Identificador de liquidación inválido.");

            return _liquidacionDatos.ObtenerConDetalle(liquidacionId);
        }

        // Liquida a UN empleado en el período.
        public Liquidacion LiquidarEmpleado(int empleadoId, int mes, int anio)
        {
            ValidarPeriodo(mes, anio);

            if (empleadoId <= 0)
                throw new ArgumentException("Debe seleccionar un empleado válido.");

            if (_liquidacionDatos.Existe(empleadoId, anio, mes))
                throw new InvalidOperationException($"El empleado ya tiene liquidación del período {mes:D2}/{anio}.");

            var empleado = _liquidacionDatos.ListarEmpleadosSinLiquidar(anio, mes)
                                            .FirstOrDefault(e => e.EmpleadoId == empleadoId)
                ?? throw new InvalidOperationException("El empleado no existe o está dado de baja.");

            var feriados = new HashSet<DateTime>(_feriadoDatos.ListarFechas(anio, mes));
            var liquidacion = Construir(empleado, mes, anio, feriados);

            _liquidacionDatos.RegistrarVarias(new List<Liquidacion> { liquidacion });
            return liquidacion;
        }

        // Liquida a TODOS los empleados activos que falten en el período (una sola transacción).
        public List<Liquidacion> LiquidarMesCompleto(int mes, int anio)
        {
            ValidarPeriodo(mes, anio);

            var empleados = _liquidacionDatos.ListarEmpleadosSinLiquidar(anio, mes);
            if (empleados.Count == 0)
                throw new InvalidOperationException($"No hay empleados pendientes de liquidar en {mes:D2}/{anio}.");

            var feriados = new HashSet<DateTime>(_feriadoDatos.ListarFechas(anio, mes));
            var nuevas = empleados.Select(e => Construir(e, mes, anio, feriados)).ToList();

            _liquidacionDatos.RegistrarVarias(nuevas);
            return nuevas;
        }

        // Arma la liquidacion de un empleado: base + conceptos + horas extras − demoras.
        private Liquidacion Construir(Empleado empleado, int mes, int anio, HashSet<DateTime> feriados)
        {
            var rol = empleado.Rol
                ?? throw new InvalidOperationException($"El legajo {empleado.Legajo} no tiene rol asignado.");

            if (rol.AreaId != empleado.AreaId)
                throw new InvalidOperationException($"El legajo {empleado.Legajo} tiene un rol que no pertenece a su área.");

            decimal sueldoBase = rol.SueldoBase;
            var liq = new Liquidacion
            {
                EmpleadoId = empleado.EmpleadoId,     
                Mes = mes,
                Anio = anio,
                FechaGeneracion = DateTime.Now,
                SueldoBase = sueldoBase
            };

            // 1. Sueldo base
            AgregarDetalle(liq, $"Sueldo básico - {rol.Nombre}", TipoDetalle.SueldoBase, 1, sueldoBase);

            // 2. Adicionales y deducciones asignados (solo los activos)
            decimal adicionales = 0m, deducciones = 0m;
            var conceptos = empleado.EmpleadoConceptos
                                    .Where(ec => ec.Activo && ec.Concepto != null && ec.Concepto.Activo)
                                    .Select(ec => ec.Concepto);

            foreach (var c in conceptos)
            {
                decimal monto = _calculadora.CalcularMontoConcepto(c, sueldoBase);

                if (c.Tipo == TipoConcepto.Adicional)
                {
                    adicionales += monto;
                    AgregarDetalle(liq, c.Nombre, TipoDetalle.Adicional, 1, monto);
                }
                else
                {
                    deducciones += monto;
                    AgregarDetalle(liq, c.Nombre, TipoDetalle.Deduccion, 1, monto);
                }
            }

            // 3. Horas extras y 4. demoras, a partir de la asistencia del mes
            var asistencias = _asistenciaDatos.ListarPorEmpleadoYPeriodo(empleado.EmpleadoId, anio, mes);
            var extras = _calculadora.CalcularHorasExtras(asistencias, feriados, sueldoBase);
            var demoras = _calculadora.CalcularDemoras(asistencias, sueldoBase);

            if (extras.Horas50 > 0)
                AgregarDetalle(liq, "Horas extras 50% (lunes a viernes)", TipoDetalle.HoraExtra50, extras.Horas50, extras.Monto50);

            if (extras.Horas100 > 0)
                AgregarDetalle(liq, "Horas extras 100% (sáb., dom. y feriados)", TipoDetalle.HoraExtra100, extras.Horas100, extras.Monto100);

            if (demoras.DiasConDemora > 0)
                AgregarDetalle(liq, $"Descuento por demoras ({demoras.DiasConDemora} día/s)", TipoDetalle.DescuentoDemora, demoras.DiasConDemora, demoras.MontoDescuento);

            // 5. Totales y neto (punto 6 del enunciado)
            liq.TotalAdicionales = adicionales;
            liq.TotalHorasExtras = extras.Monto50 + extras.Monto100;
            liq.TotalDeducciones = deducciones;
            liq.TotalDescuentosDemora = demoras.MontoDescuento;
            liq.SueldoNeto = sueldoBase + liq.TotalAdicionales + liq.TotalHorasExtras
                           - liq.TotalDeducciones - liq.TotalDescuentosDemora;

            return liq;
        }

        // Agrega un renglón al recibo.
        private static void AgregarDetalle(Liquidacion liq, string concepto, TipoDetalle tipo,
                                           decimal cantidad, decimal monto)
        {
            liq.Detalles.Add(new LiquidacionDetalle
            {
                Concepto = concepto,
                Tipo = tipo,
                Cantidad = cantidad,
                Monto = monto
            });
        }

        // Mes entre 1 y 12, año razonable y período no futuro.
        private static void ValidarPeriodo(int mes, int anio)
        {
            if (mes < 1 || mes > 12)
                throw new ArgumentException("El mes debe estar entre 1 y 12.");

            if (anio < 2000 || anio > 2100)
                throw new ArgumentException("El año no es válido.");

            if (new DateTime(anio, mes, 1) > DateTime.Today)
                throw new InvalidOperationException("No se puede liquidar un período futuro.");
        }
    }
}
