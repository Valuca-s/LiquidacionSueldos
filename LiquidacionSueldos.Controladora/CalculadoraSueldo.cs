using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiquidacionSueldos.Modelo.Entidades;
using LiquidacionSueldos.Modelo.Enums;

namespace LiquidacionSueldos.Controladora
{
    // Para las horas extras 
    public class ResultadoHorasExtras
    {
        public decimal Horas50 { get; set; }
        public decimal Monto50 { get; set; }
        public decimal Horas100 { get; set; }
        public decimal Monto100 { get; set; }
    }

    public class ResultadoDemoras
    {
        public int DiasConDemora { get; set; }
        public decimal MontoDescuento { get; set; }
    }


    public class CalculadoraSueldo
    {
        public static readonly TimeSpan InicioJornada = new(8, 0, 0);
        public static readonly TimeSpan FinJornada = new(17, 0, 0);
        public static readonly TimeSpan Tolerancia = TimeSpan.FromMinutes(15);

        // Sueldo base / 30 (punto 4.D del enunciado).
        public decimal ValorDiario(decimal sueldoBase) => sueldoBase / 30m;

        // Sueldo base / 200 (punto 5.5 del enunciado).
        public decimal ValorHora(decimal sueldoBase) => sueldoBase / 200m;


        public decimal CalcularMontoConcepto(Concepto concepto, decimal sueldoBase)
        {
            decimal monto = concepto.ModoCalculo == ModoCalculo.Porcentaje
                ? sueldoBase * concepto.Valor / 100m
                : concepto.Valor;

            return Redondear(monto);
        }


        public ResultadoDemoras CalcularDemoras(List<Asistencia> asistencias, decimal sueldoBase)
        {
            int dias = asistencias.Count(a => a.HoraEntrada >= InicioJornada + Tolerancia);

            return new ResultadoDemoras
            {
                DiasConDemora = dias,
                MontoDescuento = Redondear(dias * ValorDiario(sueldoBase) * 0.10m)
            };
        }

        public ResultadoHorasExtras CalcularHorasExtras(List<Asistencia> asistencias,
                                                        HashSet<DateTime> feriados,
                                                        decimal sueldoBase)
        {
            decimal horas50 = 0m, horas100 = 0m;

            foreach (var a in asistencias)
            {
                bool noHabil = a.Fecha.DayOfWeek == DayOfWeek.Saturday
                            || a.Fecha.DayOfWeek == DayOfWeek.Sunday
                            || feriados.Contains(a.Fecha.Date);

                if (noHabil)
                    horas100 += EnHoras(a.HoraSalida - a.HoraEntrada);
                else if (a.HoraSalida > FinJornada)
                    horas50 += EnHoras(a.HoraSalida - FinJornada);
            }

            decimal valorHora = ValorHora(sueldoBase);

            return new ResultadoHorasExtras
            {
                Horas50 = horas50,
                Monto50 = Redondear(horas50 * valorHora * 1.5m),
                Horas100 = horas100,
                Monto100 = Redondear(horas100 * valorHora * 2m)
            };
        }

        // Pasa un TimeSpan a horas decimales (1:30 → 1,5).
        private static decimal EnHoras(TimeSpan t) => (decimal)t.TotalMinutes / 60m;

        // Redondea a 2 decimales 
        private static decimal Redondear(decimal x) => Math.Round(x, 2, MidpointRounding.AwayFromZero);
    }
}
