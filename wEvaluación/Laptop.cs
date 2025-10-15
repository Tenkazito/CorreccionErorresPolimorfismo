using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wEvaluación
{
    public class Laptop : Dispositivo
    {
        //Se crea la clase Laptop heredando dispositivo, para realizar polimorfismo en calcular mantenimiento.
        public Laptop(string nombre, double costoBase) : base(nombre, costoBase)
        {
        }

        public override double CalcularMantenimiento()
        {
            return CostoBase * 0.15;
        }
    }
}
