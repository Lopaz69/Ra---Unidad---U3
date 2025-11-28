using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ra___Unidad___U3
{
    public abstract class Tipo
    {
        public abstract string Clase { get; }
        public abstract int Precio { get; }
        public abstract double Tarifa { get; }
    }
    public class  ClaseTurista : Tipo
    {
        private int opcion;
        private double iva = 1000 % 10;
        public ClaseTurista(int opcion)
        {
            this.opcion = opcion;
        }
            public override string Clase => opcion == 1 ? "Clase Turista" : "Overnight";
        public override int Precio => 1000;
        public override double Tarifa => Precio + iva;
    
    }
    public class ClasePrimera : Tipo
    {
        private int opcion;
        private double iva = 1000 % 10;
        public ClasePrimera(int opcion)
        {
            this.opcion = opcion;
        }
        public override string Clase => opcion == 1 ? "Primera clase" : "Overnight";
        public override int Precio => 1000;
        public override double Tarifa => Precio + iva;

    }
}
