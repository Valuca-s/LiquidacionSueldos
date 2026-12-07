using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Modelo.Datos
{
    public class FeriadoDatos
    {
        // Devuelve todos los feriados ordenados por fecha.
        public List<Feriado> Listar()
        {
            using var db = new LiquidacionDbContext();
            return db.Feriados.OrderBy(f => f.Fecha).ToList();
        }

        // Devuelve las fechas de feriados de un mes (las usa el cálculo de horas extras).
        public List<DateTime> ListarFechas(int anio, int mes)
        {
            using var db = new LiquidacionDbContext();
            return db.Feriados
                     .Where(f => f.Fecha.Year == anio && f.Fecha.Month == mes)
                     .Select(f => f.Fecha)
                     .ToList();
        }

        // Indica si ya hay un feriado cargado en esa fecha.
        public bool ExisteFecha(DateTime fecha, int excluirId = 0)
        {
            using var db = new LiquidacionDbContext();
            return db.Feriados.Any(f => f.Fecha == fecha.Date && f.Id != excluirId);
        }

        // Inserta un feriado nuevo.
        public void Agregar(Feriado feriado)
        {
            using var db = new LiquidacionDbContext();
            db.Feriados.Add(feriado);
            db.SaveChanges();
        }

        // Actualiza fecha y descripción de un feriado.
        public void Modificar(Feriado feriado)
        {
            using var db = new LiquidacionDbContext();
            var existente = db.Feriados.Find(feriado.Id)
                ?? throw new InvalidOperationException("El feriado no existe.");

            existente.Fecha = feriado.Fecha.Date;
            existente.Descripcion = feriado.Descripcion;
            db.SaveChanges();
        }

        // Borra el feriado. Acá la baja es física, porque no tiene datos relacionados.
        public void Eliminar(int id)
        {
            using var db = new LiquidacionDbContext();
            var feriado = db.Feriados.Find(id)
                ?? throw new InvalidOperationException("El feriado no existe.");

            db.Feriados.Remove(feriado);
            db.SaveChanges();
        }

        // Busca un feriado por Id. Devuelve null si no existe.
        public Feriado? ObtenerPorId(int id)
        {
            using var db = new LiquidacionDbContext();
            return db.Feriados.Find(id);
        }
    }
}