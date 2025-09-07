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
    public partial class ejercicioN6: Form
    {
        public ejercicioN6()
        {
            InitializeComponent();
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            try
            {
                double ganados = double.Parse(textBoxGanados.Text);
                ganados = Ejercicio6Class.ganados(ganados);

                double perdidos = double.Parse(textBoxPerdidos.Text);
                perdidos = Ejercicio6Class.perdidos(perdidos);

                double empatados = double.Parse(textBoxEmpatados.Text);
                empatados = Ejercicio6Class.empatados(empatados);

                double rtaFinal = ganados + perdidos + empatados;
                textBoxPuntajeFinal.Text = rtaFinal.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Valor incorrecto vuelva a intentarlo.");
                ejercicio1Class.Borrar(textBoxGanados, textBoxPerdidos, textBoxEmpatados);
                textBoxPuntajeFinal.Clear();
            }

            
        }

        private void textBoxGanados_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPerdidos_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxEmpatados_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPuntajeFinal_TextChanged(object sender, EventArgs e)
        {

        }

        private void borrar_Click(object sender, EventArgs e)
        {
            ejercicio1Class.Borrar(textBoxGanados, textBoxPerdidos, textBoxEmpatados);
            textBoxPuntajeFinal.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
