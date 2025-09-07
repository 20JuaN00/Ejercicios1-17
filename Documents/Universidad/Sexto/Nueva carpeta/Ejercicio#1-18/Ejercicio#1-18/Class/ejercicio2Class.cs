using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio_1_18.Class
{
    class ejercicio2Class
    {
        public static double FtoC (double Fanhrenheint)
        {

            try
            {
                double resultado = ((Fanhrenheint - 32) / 1.8);
                resultado.ToString();
                return resultado;
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("¡SYNTAX ERROR!");
                return 0;
            }


        }
        public static double CtoF(double Celcius)
        {
            double resultado = ((Celcius * 1.8) + 32);
            resultado.ToString();
            return resultado;
        }
    }
}
