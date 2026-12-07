using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiquidacionSueldos.Modelo.Datos;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Controladora
{
    // Resultado que se le devuelve a la Vista para mostrar el resumen.
    public class ResultadoImportacion
    {
        public int Importados { get; set; }
        public int Omitidos { get; set; }
    }

    public class ImportacionControladora
    {
        private readonly LectorExcel _lector;
        private readonly AsistenciaDatos _asistenciaDatos;
        private readonly EmpleadoDatos _empleadoDatos;
        private readonly LiquidacionDatos _liquidacionDatos;
        private readonly AreaDatos _areaDatos;
        private readonly RolDatos _rolDatos;

        public ImportacionControladora()
        {
            _lector = new LectorExcel();
            _asistenciaDatos = new AsistenciaDatos();
            _empleadoDatos = new EmpleadoDatos();
            _liquidacionDatos = new LiquidacionDatos();
            _areaDatos = new AreaDatos();
            _rolDatos = new RolDatos();
        }

        // ================= ASISTENCIA =================

        // Lee la hoja "Ingreso", valida todas las filas y graba las nuevas.
        // Si alguna fila tiene error, no graba nada y lanza la lista de errores.
        public ResultadoImportacion ImportarAsistencias(string ruta)
        {
            ValidarArchivo(ruta);

            var filas = _lector.LeerAsistencias(ruta);
            if (filas.Count == 0)
                throw new InvalidOperationException("La hoja \"Ingreso\" no tiene registros.");

            var errores = new List<string>();
            var nuevas = new List<Asistencia>();
            var vistasEnArchivo = new HashSet<(int, DateTime)>();     // para detectar repetidos dentro del Excel
            var cacheEmpleados = new Dictionary<int, Empleado?>();     // para no consultar la base por cada fila
            int omitidos = 0;

            foreach (var f in filas)
            {
                // ¿Existe el legajo?
                if (!cacheEmpleados.TryGetValue(f.Legajo, out var empleado))
                {
                    empleado = _empleadoDatos.ObtenerPorLegajo(f.Legajo);
                    cacheEmpleados[f.Legajo] = empleado;
                }
                if (empleado == null)
                {
                    errores.Add($"Fila {f.Fila}: el legajo {f.Legajo} no existe o está dado de baja.");
                    continue;
                }

                // ¿Los horarios tienen sentido?
                if (f.HoraSalida <= f.HoraEntrada)
                {
                    errores.Add($"Fila {f.Fila}: la hora de salida debe ser posterior a la de entrada.");
                    continue;
                }

                // ¿La fecha es futura?
                if (f.Fecha.Date > DateTime.Today)
                {
                    errores.Add($"Fila {f.Fila}: la fecha {f.Fecha:dd/MM/yyyy} es futura.");
                    continue;
                }

                // ¿Está repetida dentro del mismo archivo?
                if (!vistasEnArchivo.Add((empleado.EmpleadoId, f.Fecha.Date)))
                {
                    errores.Add($"Fila {f.Fila}: el legajo {f.Legajo} aparece dos veces el {f.Fecha:dd/MM/yyyy}.");
                    continue;
                }

                // ¿Ese mes ya está liquidado para ese empleado?
                if (_liquidacionDatos.Existe(empleado.EmpleadoId, f.Fecha.Year, f.Fecha.Month))
                {
                    errores.Add($"Fila {f.Fila}: el legajo {f.Legajo} ya tiene liquidado {f.Fecha:MM/yyyy}.");
                    continue;
                }

                // ¿Ya estaba cargada en la base? → se saltea sin error.
                if (_asistenciaDatos.Existe(empleado.EmpleadoId, f.Fecha))
                {
                    omitidos++;
                    continue;
                }

                nuevas.Add(new Asistencia
                {
                    EmpleadoId = empleado.EmpleadoId,
                    Fecha = f.Fecha.Date,
                    HoraEntrada = f.HoraEntrada,
                    HoraSalida = f.HoraSalida
                });
            }

            if (errores.Count > 0)
                throw new InvalidOperationException(ArmarMensajeErrores(errores));

            if (nuevas.Count > 0)
                _asistenciaDatos.AgregarVarias(nuevas);

            return new ResultadoImportacion { Importados = nuevas.Count, Omitidos = omitidos };
        }

        // ================= EMPLEADOS (opcional) =================

        // Lee la hoja "Empleados" y da de alta los que no existen.
        // El área y el rol tienen que estar cargados antes (el Excel no trae sueldos).
        public ResultadoImportacion ImportarEmpleados(string ruta)
        {
            ValidarArchivo(ruta);

            var filas = _lector.LeerEmpleados(ruta);
            if (filas.Count == 0)
                throw new InvalidOperationException("La hoja \"Empleados\" no tiene registros.");

            var areas = _areaDatos.Listar();
            var errores = new List<string>();
            var nuevos = new List<Empleado>();
            var legajosEnArchivo = new HashSet<int>();
            var dnisEnArchivo = new HashSet<string>();
            int omitidos = 0;

            foreach (var f in filas)
            {
                // Datos obligatorios.
                if (f.Legajo <= 0 || string.IsNullOrWhiteSpace(f.Dni) ||
                    string.IsNullOrWhiteSpace(f.Nombre) || string.IsNullOrWhiteSpace(f.Apellido))
                {
                    errores.Add($"Fila {f.Fila}: faltan datos obligatorios (legajo, DNI, nombre o apellido).");
                    continue;
                }

                // Repetidos dentro del archivo.
                if (!legajosEnArchivo.Add(f.Legajo) || !dnisEnArchivo.Add(f.Dni))
                {
                    errores.Add($"Fila {f.Fila}: legajo o DNI repetido dentro del archivo.");
                    continue;
                }

                // Si el legajo ya está en la base → se saltea.
                if (_empleadoDatos.ExisteLegajo(f.Legajo))
                {
                    omitidos++;
                    continue;
                }

                if (_empleadoDatos.ExisteDni(f.Dni))
                {
                    errores.Add($"Fila {f.Fila}: el DNI {f.Dni} ya pertenece a otro empleado.");
                    continue;
                }

                // El área tiene que existir (comparación sin importar mayúsculas).
                var area = areas.FirstOrDefault(a =>
                    string.Equals(a.Nombre, f.Area, StringComparison.OrdinalIgnoreCase));
                if (area == null)
                {
                    errores.Add($"Fila {f.Fila}: el área \"{f.Area}\" no existe. Cárguela primero.");
                    continue;
                }

                // El rol tiene que existir DENTRO de esa área.
                var rol = _rolDatos.ListarPorArea(area.AreaId).FirstOrDefault(r =>
                    string.Equals(r.Nombre, f.Rol, StringComparison.OrdinalIgnoreCase));
                if (rol == null)
                {
                    errores.Add($"Fila {f.Fila}: el rol \"{f.Rol}\" no existe en el área \"{f.Area}\". Cárguelo primero.");
                    continue;
                }

                nuevos.Add(new Empleado
                {
                    Legajo = f.Legajo,
                    Dni = f.Dni,
                    Nombre = f.Nombre,
                    Apellido = f.Apellido,
                    FechaIngreso = f.FechaIngreso.Date,
                    AreaId = area.AreaId,
                    RolId = rol.RolId,
                    Activo = true
                });
            }

            if (errores.Count > 0)
                throw new InvalidOperationException(ArmarMensajeErrores(errores));

            foreach (var e in nuevos)
                _empleadoDatos.Agregar(e);

            return new ResultadoImportacion { Importados = nuevos.Count, Omitidos = omitidos };
        }

        // ================= AYUDANTES =================

        // Verifica que se haya elegido un archivo .xlsx que exista.
        private static void ValidarArchivo(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta))
                throw new ArgumentException("Debe seleccionar un archivo.");

            if (!File.Exists(ruta))
                throw new InvalidOperationException("El archivo seleccionado no existe.");

            if (!ruta.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("El archivo debe ser un Excel (.xlsx).");
        }

        // Junta los errores en un solo mensaje (máximo 15, para que el MessageBox no sea eterno).
        private static string ArmarMensajeErrores(List<string> errores)
        {
            var texto = "No se importó ningún registro. Corrija estos errores:\n\n"
                        + string.Join("\n", errores.Take(15));

            if (errores.Count > 15)
                texto += $"\n... y {errores.Count - 15} errores más.";

            return texto;
        }
    }
}
