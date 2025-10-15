using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wEvaluación
{
    public abstract class Dispositivo
    {
        // La clase base debe ser abstracta para poder aplicar polimorfismo en las clases derivadas.
        // Esta clase estaba agrupando todos los metodos derivados sin estos tener su propio documento de clase para escalabilidad.
        // Muchos de los metodos de las funciones derivadas estaban mal escritos, usando new en vez de override o hasta ninguno.
        // Una clase ni siquiera estaba retornando en el metodo el valor correcto con la formula sino que daba un valor base.
        // Esta clase base no era abstract, lo que significa que no las otras clases no podian heredar de esta.
        public string Nombre { get; set; }
        public double CostoBase { get; set; }

        public Dispositivo(string nombre, double costoBase)
        {
            Nombre = nombre;
            CostoBase = costoBase;
        }

        public abstract double CalcularMantenimiento();
    }
}
