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
    public class ConceptoControladora
    {

        private readonly ConceptoDatos _conceptoDatos;

        public ConceptoControladora()
        {
            _conceptoDatos = new ConceptoDatos();
        }

        // Devuelve los conceptos activos
        public List<Concepto> Listar()
        {
            return _conceptoDatos.Listar();
        }

        // Busca un concepto por Id
        public Concepto? ObtenerPorId(int id)
        {
            return _conceptoDatos.ObtenerPorId(id);
        }

        // Valida y da de alta un concepto
        public void Agregar(string nombre, string descripcion, TipoConcepto tipo, ModoCalculo modo, decimal valor)
        {
            var concepto = Armar(nombre, descripcion, tipo, modo, valor);

            if (_conceptoDatos.ExisteNombre(concepto.Nombre))
                throw new InvalidOperationException("Ya existe un concepto activo con ese nombre.");

            concepto.Activo = true;
            _conceptoDatos.Agregar(concepto);
        }

        // Valida y modifica un concepto activo
        public void Modificar(int id, string nombre, string descripcion, TipoConcepto tipo, ModoCalculo modo, decimal valor)
        {
            ValidarActivo(id);

            var concepto = Armar(nombre, descripcion, tipo, modo, valor);
            concepto.Id = id;

            if (_conceptoDatos.ExisteNombre(concepto.Nombre, id))
                throw new InvalidOperationException("Ya existe otro concepto activo con ese nombre.");

            _conceptoDatos.Modificar(concepto);
        }

        // Baja logica. Deja de aplicarse en las liquidaciones nuevas;
        // las liquidaciones viejas no cambian porque guardan copia del monto.
        public void DarDeBaja(int id)
        {
            ValidarActivo(id);
            _conceptoDatos.DarDeBaja(id);
        }

        // Verifica que el concepto exista y este activo
        private void ValidarActivo(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El identificador del concepto no es válido.");

            var c = _conceptoDatos.ObtenerPorId(id);
            if (c == null || !c.Activo)
                throw new InvalidOperationException("El concepto no existe o está dado de baja.");
        }

        // Valida todos los campos y devuelve el concepto armado y limpio
        private static Concepto Armar(string nombre, string descripcion, TipoConcepto tipo, ModoCalculo modo, decimal valor)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del concepto es obligatorio.");

            string nom = nombre.Trim();
            if (nom.Length > 100)
                throw new ArgumentException("El nombre no puede superar los 100 caracteres.");

            string desc = (descripcion ?? string.Empty).Trim();
            if (desc.Length > 250)
                throw new ArgumentException("La descripción no puede superar los 250 caracteres.");

            if (!Enum.IsDefined(tipo))
                throw new ArgumentException("Debe elegir si es Adicional o Deducción.");

            if (!Enum.IsDefined(modo))
                throw new ArgumentException("Debe elegir si es Monto fijo o Porcentaje.");

            if (valor <= 0)
                throw new ArgumentException("El valor debe ser mayor a cero.");

            if (modo == ModoCalculo.Porcentaje && valor > 100)
                throw new ArgumentException("El porcentaje no puede superar el 100%.");

            return new Concepto
            {
                Nombre = nom,
                Descripcion = desc,
                Tipo = tipo,
                ModoCalculo = modo,
                Valor = valor
            };
        }

    }
}
