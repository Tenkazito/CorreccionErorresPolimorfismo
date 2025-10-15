using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wEvaluación
{
    public class Celular : Dispositivo
    {
        //Se crea la clase celular heredando dispositivo, para realizar polimorfismo en calcular mantenimiento.
        public Celular(string nombre, double costoBase) : base(nombre, costoBase)
        {
        }

        public override double CalcularMantenimiento()
        {
            return CostoBase * 0.10;
        }
    }
}
