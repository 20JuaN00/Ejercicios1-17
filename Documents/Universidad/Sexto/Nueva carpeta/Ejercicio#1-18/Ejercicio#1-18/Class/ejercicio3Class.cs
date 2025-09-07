using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_1_18.Class
{
    class ejercicio3Class
    {
        public static string Distancia (string tiempo, string velocidad)
        {
            double ti = double.Parse(tiempo);
            double vl = double.Parse(velocidad);
            double rta = ejercicio1Class.Multiplicar(ti, vl);

            return rta.ToString();

        }

    }

    

}
