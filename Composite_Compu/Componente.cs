using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite_Compu
{
    public abstract class Componente
    {
        protected string _nombre;

        public Componente(string nombre)
        {
            _nombre = nombre;
        }

        public string Nombre => _nombre;

        // Métodos comunes para la gestión de hijos 
        public virtual void AgregarHijo(Componente c)
        {
            throw new System.NotImplementedException("Este componente no puede tener hijos.");
        }

        public virtual IList<Componente> ObtenerHijos()
        {
            return null;
        }

        // Propiedad abstracta para obtener el precio (implementada en cada clase)
        public abstract double Precio { get; }

        // Método para mostrar la estructura jerárquica
        public abstract void Mostrar(int profundidad);
    }
}
