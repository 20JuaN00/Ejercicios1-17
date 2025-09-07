using Ejercicio_1_18.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio_1_18.Interface
{
    public partial class ejercicioN16: Form
    {
        public ejercicioN16()
        {
            InitializeComponent();
        }

        private void calcButton_Click(object sender, EventArgs e)
        {
            try
            {
                int numero = int.Parse(num.Text);
                if (numero <= 10 && numero >= 1)
                {
                    int numm = int.Parse(num.Text);
                    string rtaRomano = ejercicio16Class.roman(numm);
                    rta.Text = rtaRomano;
                }
                else
                {
                    MessageBox.Show("Ingrese un valor del 1 al 10.");
                    ejercicio1Class.Borrar(num, rta, null);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Valor incorrecto vuelva a intentarlo.");
                ejercicio1Class.Borrar(num, rta, null);
            }
            
                
        }

        private void num_TextChanged(object sender, EventArgs e)
        {

        }

        private void rta_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //  borrar
            ejercicio1Class.Borrar(num, rta, null);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // salir
            Application.Exit();
        }
    }
}
