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
    public partial class ejercicioN4: Form
    {
        public ejercicioN4()
        {
            InitializeComponent();
        }

        private void rtaButton_Click(object sender, EventArgs e)
        {
            try
            {

                double n1 = double.Parse(textBox1.Text);
                double n2 = double.Parse(textBox2.Text);
                double n3 = double.Parse(textBox3.Text);

                double? prom = ejercicio4Class.Promedio(n1, n2, n3);
                proTextBox.Text = prom.ToString();
            }
            catch( Exception ex)
            {
                MessageBox.Show("Valor incorrecto vuelva a intentarlo.");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void proTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void borrar_Click(object sender, EventArgs e)
        {
            ejercicio1Class.Borrar(textBox1, textBox2, textBox3);
            proTextBox.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
