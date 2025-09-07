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
    public partial class ejercicioN17 : Form
    {
        public ejercicioN17()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ejercicioN17_Load(object sender, EventArgs e)
        {

        }

        private void textBoxMonto_TextChanged(object sender, EventArgs e)
        {

        }

        private void calcButton_Click(object sender, EventArgs e)
        {

            switch (textBoxOpcion.Text)
            {
                case "1":
                    ejercicio17Class.op1(double.Parse(textBoxMonto.Text));
                    textBoxTotal.Text = ejercicio17Class.op1(double.Parse(textBoxMonto.Text)).ToString();
                    textBoxPorcentaje.Text = "0%";
                    break;

                case "2":
                    ejercicio17Class.op2(double.Parse(textBoxMonto.Text));
                    textBoxTotal.Text = ejercicio17Class.op2(double.Parse(textBoxMonto.Text)).ToString();
                    textBoxPorcentaje.Text = "3%";
                    break;

                case "3":
                    ejercicio17Class.op3(double.Parse(textBoxMonto.Text));
                    textBoxTotal.Text = ejercicio17Class.op3(double.Parse(textBoxMonto.Text)).ToString();
                    textBoxPorcentaje.Text = "5%";
                    break;

                case "4":
                    ejercicio17Class.op4(double.Parse(textBoxMonto.Text));
                    textBoxTotal.Text = ejercicio17Class.op4(double.Parse(textBoxMonto.Text)).ToString();
                    textBoxPorcentaje.Text = "8%";
                    break;

                default:
                    MessageBox.Show("Ingrese un numero del 1 al 4");
                    break;
            }
        }

        private void textBoxOpcion_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPorcentaje_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ejercicio1Class.Borrar(textBoxMonto, textBoxOpcion, textBoxTotal);
            textBoxPorcentaje.Clear();  
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
 }