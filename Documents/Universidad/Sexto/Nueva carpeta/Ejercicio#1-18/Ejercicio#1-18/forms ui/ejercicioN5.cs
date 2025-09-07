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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ejercicio_1_18.Interface
{
    public partial class ejercicioN5: Form
    {
        public ejercicioN5()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
            //Salir
        }

        private void borrar_Click(object sender, EventArgs e)
        {
            //Borrar
            ejercicio1Class.Borrar(incorrectasTextBox, correctasTextBox, blancoTextBox);
            puntajeFinalTextBox.Clear();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void correctasTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void incorrectasTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void blancoTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void puntajeFinalTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            try
            {
                double crr = double.Parse(correctasTextBox.Text);
                crr = ejercicio5Class.correctas(crr);
                


                double incrr = double.Parse(incorrectasTextBox.Text);
                incrr = ejercicio5Class.incorrectas(incrr);
                

                double rtaFinal = ejercicio5Class.total(crr, incrr);
                puntajeFinalTextBox.Text = rtaFinal.ToString();
            }
            catch( Exception ex)
            {
                MessageBox.Show("Valor incorrecto vuelva a intentarlo.");
                ejercicio1Class.Borrar(incorrectasTextBox, correctasTextBox, blancoTextBox);
                puntajeFinalTextBox.Clear();
            }

            
        }
    }
}
