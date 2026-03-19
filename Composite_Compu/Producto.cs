using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite_Compu
{
    public class Producto : Componente
    {
        private double _precio;
        private string _tipo; // CPU, GPU y RAM

        public Producto(string nombre, string tipo, double precio) : base(nombre)
        {
            _tipo = tipo;
            _precio = precio;
        }

        public string Tipo => _tipo;
        public override double Precio => _precio;

        public override void Mostrar(int profundidad)
        {
            Console.WriteLine(new string('-', profundidad) + $" {_tipo}: {_nombre} (${_precio})");
        }
    }
}
