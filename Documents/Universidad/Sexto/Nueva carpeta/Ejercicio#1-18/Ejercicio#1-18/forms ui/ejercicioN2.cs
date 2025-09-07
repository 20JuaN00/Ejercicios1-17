using Ejercicio_1_18.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio_1_18
{
    public partial class ejercicioN2: Form
    {
        public ejercicioN2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Borrar
            ejercicio1Class.Borrar(tempInicial, tempFinal, null);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Salir
            this.Close();
        }

        private void tempInicial_TextChanged(object sender, EventArgs e)
        {

        }

        private void FtoC_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(tempInicial.Text, out double c1))
            {
                MessageBox.Show("Por favor ingresa un número válido.");
                ejercicio1Class.Borrar(tempInicial, tempFinal, null);
            }
            else {
                double fh = double.Parse(tempInicial.Text);
                double? FtoC = ejercicio2Class.FtoC(fh);
                tempFinal.Text = FtoC.ToString();
            }
            
            

        }

        private void tempFinal_TextChanged(object sender, EventArgs e)
        {
            
            
        }

        private void CtoF_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(tempInicial.Text, out double c1))
            {
                MessageBox.Show("Por favor ingresa un número válido.");
                ejercicio1Class.Borrar(tempInicial, tempFinal, null);
                return;
            }
            else {
                double cls = double.Parse(tempInicial.Text);
                double? CtoF = ejercicio2Class.CtoF(cls);
                tempFinal.Text = CtoF.ToString();
            }
                
        }
    }
}
