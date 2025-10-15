using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wEvaluación
{
    public static class DispositivoFactory
    {
        //Se crea de forma estatica la clase factory para no tener que instanciarla a la hora de crear un objeto.
        public static Dispositivo CrearDispositivo(string nombre, double costo)
        {
            switch (nombre)
            {
                case "laptop":
                    return new Laptop (nombre, costo);

                case "tablet":
                    return new Tablet (nombre, costo);

                case "celular":
                    return new Celular (nombre, costo);

                default:
                    // Si no coincide, retornamos null
                    return null;
            }
        }
    }
}
