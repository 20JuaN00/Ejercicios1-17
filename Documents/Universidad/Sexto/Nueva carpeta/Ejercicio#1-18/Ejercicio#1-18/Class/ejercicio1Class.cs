using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio_1_18.Class
{
    public class ejercicio1Class
    {
        public static double Multiplicar( double n1, double n2)
        {
            return n1 * n2;
        }

        public static string Multiplicacion (string num1, string num2)
        {
            try
            {
                double nu1 = double.Parse(num1);
                double nu2 = double.Parse(num2);
                double resultado = Multiplicar(nu1, nu2);

                return resultado.ToString();

            }
            catch (Exception ex)
            {
                return "¡SYNTAX ERROR!";
            }

        }

        public static void Borrar(TextBox num1, TextBox num2, TextBox rta )
        {
            
            num1.Clear();
            num2.Clear();
            rta?.Clear();
        }
    }
}
