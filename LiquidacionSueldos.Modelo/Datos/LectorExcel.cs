using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace LiquidacionSueldos.Modelo.Datos
{
    // Una fila de la hoja "Empleados", tal cual viene en el Excel.
    public class FilaEmpleadoExcel
    {
        public int Fila { get; set; }
        public int Legajo { get; set; }
        public string Dni { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public string Area { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }

    // Una fila de la hoja "Ingreso", tal cual viene en el Excel.
    public class FilaAsistenciaExcel
    {
        public int Fila { get; set; }
        public DateTime Fecha { get; set; }
        public int Legajo { get; set; }
        public TimeSpan HoraEntrada { get; set; }
        public TimeSpan HoraSalida { get; set; }
    }

    // Solo LEE el archivo y devuelve las filas. No valida reglas de negocio
    // (legajo existente, duplicados...): eso lo hace ImportacionControladora.
    public class LectorExcel
    {
        // Lee la hoja "Empleados" (se saltea la fila 1, que son los títulos).
        public List<FilaEmpleadoExcel> LeerEmpleados(string ruta)
        {
            using var libro = new XLWorkbook(ruta);
            var hoja = ObtenerHoja(libro, "Empleados");
            var filas = new List<FilaEmpleadoExcel>();

            foreach (var row in hoja.RowsUsed().Skip(1))
            {
                int n = row.RowNumber();
                filas.Add(new FilaEmpleadoExcel
                {
                    Fila = n,
                    Legajo = LeerEntero(row.Cell(1), n),
                    Dni = row.Cell(2).Value.ToString().Trim(),
                    Nombre = row.Cell(3).Value.ToString().Trim(),
                    Apellido = row.Cell(4).Value.ToString().Trim(),
                    FechaIngreso = LeerFecha(row.Cell(5), n),
                    Area = row.Cell(6).Value.ToString().Trim(),
                    Rol = row.Cell(7).Value.ToString().Trim()
                });
            }
            return filas;
        }

        // Lee la hoja "Ingreso": fecha, legajo, hora de entrada y hora de salida.
        public List<FilaAsistenciaExcel> LeerAsistencias(string ruta)
        {
            using var libro = new XLWorkbook(ruta);
            var hoja = ObtenerHoja(libro, "Ingreso");
            var filas = new List<FilaAsistenciaExcel>();

            foreach (var row in hoja.RowsUsed().Skip(1))
            {
                int n = row.RowNumber();
                filas.Add(new FilaAsistenciaExcel
                {
                    Fila = n,
                    Fecha = LeerFecha(row.Cell(1), n),
                    Legajo = LeerEntero(row.Cell(2), n),
                    HoraEntrada = LeerHora(row.Cell(3), n),
                    HoraSalida = LeerHora(row.Cell(4), n)
                });
            }
            return filas;
        }

        // ===== AYUDANTES PRIVADOS =====

        // Busca la hoja por nombre; si no está, avisa con un mensaje claro.
        private static IXLWorksheet ObtenerHoja(XLWorkbook libro, string nombre)
        {
            if (!libro.TryGetWorksheet(nombre, out var hoja))
                throw new InvalidOperationException($"El archivo no tiene la hoja \"{nombre}\".");
            return hoja;
        }

        // Lee un número entero (legajo).
        private static int LeerEntero(IXLCell celda, int fila)
        {
            var v = celda.Value;
            if (v.IsNumber) return (int)v.GetNumber();
            if (v.IsText && int.TryParse(v.GetText(), out var n)) return n;
            throw new FormatException($"Fila {fila}: \"{v}\" no es un número válido.");
        }

        // Lee una fecha (sin hora).
        private static DateTime LeerFecha(IXLCell celda, int fila)
        {
            var v = celda.Value;
            if (v.IsDateTime) return v.GetDateTime().Date;
            if (v.IsText && DateTime.TryParse(v.GetText(), out var f)) return f.Date;
            throw new FormatException($"Fila {fila}: \"{v}\" no es una fecha válida.");
        }

        // Lee una hora. Excel puede guardarla como hora, como fecha-hora o como número
        // (fracción del día: 0,5 = 12:00), así que contemplamos los tres casos.
        private static TimeSpan LeerHora(IXLCell celda, int fila)
        {
            var v = celda.Value;
            if (v.IsTimeSpan) return v.GetTimeSpan();
            if (v.IsDateTime) return v.GetDateTime().TimeOfDay;
            if (v.IsNumber) return TimeSpan.FromDays(v.GetNumber());
            if (v.IsText && TimeSpan.TryParse(v.GetText(), out var h)) return h;
            throw new FormatException($"Fila {fila}: \"{v}\" no es una hora válida.");
        }
    }
}