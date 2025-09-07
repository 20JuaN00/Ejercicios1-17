using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_1_18.Class
{
    class ejercicio5Class
    {
        public static double correctas(double crrc)
        {
            double rtaCorrectas = crrc * 4;
            return rtaCorrectas;
            
        }

        public static double incorrectas(double incrrc)
        {
            double rtaIncorrectas = incrrc * -1;
            return rtaIncorrectas;
            
        }

        public static double total(double crr, double incrr)
        {
            double rtaTotal =  crr + incrr;
            rtaTotal.ToString();
            return rtaTotal;
        }
    }
}
