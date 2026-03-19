using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite_Compu
{
    public class Categoria : Componente
    {
        private List<Componente> _hijos;

        public Categoria(string nombre) : base(nombre)
        {
            _hijos = new List<Componente>();
        }

        public override double Precio
        {
            get
            {
                double total = 0;
                foreach (var hijo in _hijos)
                {
                    total += hijo.Precio;
                }
                return total;
            }
        }

        public override void AgregarHijo(Componente c)
        {
            _hijos.Add(c);
        }

        public override IList<Componente> ObtenerHijos()
        {
            return _hijos.AsReadOnly();
        }

        public override void Mostrar(int profundidad)
        {
            Console.WriteLine(new string('-', profundidad) + $" Categoría: {_nombre} (Precio total: ${Precio})");
            foreach (var hijo in _hijos)
            {
                hijo.Mostrar(profundidad + 2);
            }
        }

        // Método adicional para filtrar productos por tipo (CPU, GPU, RAM)
        public void MostrarProductosPorTipo(string tipo)
        {
            Console.WriteLine($"\n--- Productos de tipo '{tipo}' en la categoría '{_nombre}' ---");
            MostrarProductosPorTipoRecursivo(this, tipo, 0);
        }

        private void MostrarProductosPorTipoRecursivo(Componente componente, string tipo, int profundidad)
        {
            if (componente is Producto prod && prod.Tipo == tipo)
            {
                prod.Mostrar(profundidad);
            }
            else if (componente is Categoria cat)
            {
                foreach (var hijo in cat.ObtenerHijos())
                {
                    MostrarProductosPorTipoRecursivo(hijo, tipo, profundidad + 2);
                }
            }
        }
    }
}
