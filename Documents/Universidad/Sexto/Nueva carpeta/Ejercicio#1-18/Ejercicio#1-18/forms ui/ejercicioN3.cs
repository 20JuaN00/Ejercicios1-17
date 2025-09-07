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

namespace Ejercicio_1_18.Interface
{
    public partial class ejercicioN3: Form
    {
        public ejercicioN3()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void ejercicioN3_Load(object sender, EventArgs e)
        {

        }

        private void mtTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void calcButton_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(velTextBox.Text, out double c1) || !double.TryParse(timeTextBox.Text, out double c2))
            {
                MessageBox.Show("Por favor ingresa un número válido.");
                ejercicio1Class.Borrar(velTextBox, timeTextBox, mtTextBox);

            }
            else
            {
                string distanciaTotal = ejercicio3Class.Distancia(velTextBox.Text, timeTextBox.Text);
                mtTextBox.Text = distanciaTotal;
            }
                
        }

        private void velTextBox_TextChanged(object sender, EventArgs e)
        {
            //Velocidad
        }

        private void timeTextBox_TextChanged(object sender, EventArgs e)
        {
            //Tiempo
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Borrar
            ejercicio1Class.Borrar(velTextBox, timeTextBox, mtTextBox);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
