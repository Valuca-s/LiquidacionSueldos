using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Modelo.Datos
{
    public class ConceptoDatos
    {
        // Devuelve los conceptos activos ordenados por tipo y nombre.
        public List<Concepto> Listar()
        {
            using var db = new LiquidacionDbContext();
            return db.Conceptos
                     .Where(c => c.Activo)
                     .OrderBy(c => c.Tipo).ThenBy(c => c.Nombre)
                     .ToList();
        }

        // Busca un concepto por Id.
        public Concepto? ObtenerPorId(int id)
        {
            using var db = new LiquidacionDbContext();
            return db.Conceptos.Find(id);
        }

        // Indica si ya hay otro concepto activo con ese nombre.
        public bool ExisteNombre(string nombre, int excluirId = 0)
        {
            using var db = new LiquidacionDbContext();
            return db.Conceptos.Any(c => c.Activo && c.Nombre == nombre && c.Id != excluirId);
        }

        // Inserta un concepto nuevo.
        public void Agregar(Concepto concepto)
        {
            using var db = new LiquidacionDbContext();
            db.Conceptos.Add(concepto);
            db.SaveChanges();
        }

        // Actualiza los datos de un concepto.
        public void Modificar(Concepto concepto)
        {
            using var db = new LiquidacionDbContext();
            var existente = db.Conceptos.Find(concepto.Id)
                ?? throw new InvalidOperationException("El concepto no existe.");

            existente.Nombre = concepto.Nombre;
            existente.Descripcion = concepto.Descripcion;
            existente.Tipo = concepto.Tipo;
            existente.ModoCalculo = concepto.ModoCalculo;
            existente.Valor = concepto.Valor;
            db.SaveChanges();
        }

        // Baja lógica del concepto.
        public void DarDeBaja(int id)
        {
            using var db = new LiquidacionDbContext();
            var concepto = db.Conceptos.Find(id)
                ?? throw new InvalidOperationException("El concepto no existe.");

            concepto.Activo = false;
            db.SaveChanges();
        }
    }
}