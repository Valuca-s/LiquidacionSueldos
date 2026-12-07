using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiquidacionSueldos.Modelo.Datos;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Controladora
{
    public class FeriadoControladora
    {
        private readonly FeriadoDatos _feriadoDatos;

        public FeriadoControladora()
        {
            _feriadoDatos = new FeriadoDatos();
        }

        // Devuelve todos los feriados ordenados por fecha.
        public List<Feriado> Listar()
        {
            return _feriadoDatos.Listar();
        }

        // Devuelve las fechas de feriados de un mes (las usa el cálculo de horas extras).
        public List<DateTime> ListarFechas(int anio, int mes)
        {
            ValidarPeriodo(anio, mes);
            return _feriadoDatos.ListarFechas(anio, mes);
        }

        // Valida y da de alta un feriado nuevo.
        public void Agregar(DateTime fecha, string descripcion)
        {
            DateTime fechaLimpia = fecha.Date;
            string descLimpia = ValidarDescripcion(descripcion);

            if (_feriadoDatos.ExisteFecha(fechaLimpia))
                throw new InvalidOperationException("Ya hay un feriado cargado en esa fecha.");

            var feriado = new Feriado
            {
                Fecha = fechaLimpia,
                Descripcion = descLimpia
            };

            _feriadoDatos.Agregar(feriado);
        }

        // Valida y modifica la fecha y la descripción de un feriado.
        public void Modificar(int id, DateTime fecha, string descripcion)
        {
            ValidarExiste(id);

            DateTime fechaLimpia = fecha.Date;
            string descLimpia = ValidarDescripcion(descripcion);

            if (_feriadoDatos.ExisteFecha(fechaLimpia, id))
                throw new InvalidOperationException("Ya hay otro feriado cargado en esa fecha.");

            var feriado = new Feriado
            {
                Id = id,
                Fecha = fechaLimpia,
                Descripcion = descLimpia
            };

            _feriadoDatos.Modificar(feriado);
        }

        // Elimina un feriado.
        public void Eliminar(int id)
        {
            ValidarExiste(id);
            _feriadoDatos.Eliminar(id);
        }

        // ===== VALIDACIONES PRIVADAS =====

        // Verifica que el Id sea válido y que el feriado exista.
        private void ValidarExiste(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El identificador del feriado no es válido.");

            if (_feriadoDatos.ObtenerPorId(id) == null)
                throw new InvalidOperationException("El feriado no existe.");
        }

        // Valida que la descripción no esté vacía ni supere 100 caracteres.
        private static string ValidarDescripcion(string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("La descripción del feriado es obligatoria.");

            string limpia = descripcion.Trim();

            if (limpia.Length > 100)
                throw new ArgumentException("La descripción no puede superar los 100 caracteres.");

            return limpia;
        }

        // Valida que el año y el mes tengan sentido.
        private static void ValidarPeriodo(int anio, int mes)
        {
            if (mes < 1 || mes > 12)
                throw new ArgumentException("El mes debe estar entre 1 y 12.");

            if (anio < 2000 || anio > 2100)
                throw new ArgumentException("El año no es válido.");
        }
    }
}