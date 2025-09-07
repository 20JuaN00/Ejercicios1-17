using Ejercicio_1_18.Class;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio_1_18
{
    public partial class ejercicioN1: Form
    {
        public ejercicioN1()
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
            ejercicio1Class.Borrar(num1, num2, rta);
            

        }

        private void label3_Click(object sender, EventArgs e)
        {
            
            
        }

        private void rta_TextChanged(object sender, EventArgs e)
        {
            
            
        }

        private void num1_TextChanged(object sender, EventArgs e)
        {
            
            //Primer numero
            
            
            
        }

        private void num2_TextChanged(object sender, EventArgs e)
        {
            //Segundo numero
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //SALIR
            this.Close();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string rtas = ejercicio1Class.Multiplicacion(num1.Text, num2.Text);
            if(rtas == "¡SYNTAX ERROR!")
            {
                MessageBox.Show("Solo se aceptan valores numericos, intente de nuevo");
            }
            //Selecciono el textboxx rta y le asigno el valor de la operacion
            rta.Text = rtas;
            

        }
    }
}
