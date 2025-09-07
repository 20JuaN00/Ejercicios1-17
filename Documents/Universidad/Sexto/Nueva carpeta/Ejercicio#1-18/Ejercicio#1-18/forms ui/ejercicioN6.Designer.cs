namespace Ejercicio_1_18.Interface
{
    partial class ejercicioN6
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.borrar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonCalc = new System.Windows.Forms.Button();
            this.textBoxGanados = new System.Windows.Forms.TextBox();
            this.textBoxPerdidos = new System.Windows.Forms.TextBox();
            this.textBoxEmpatados = new System.Windows.Forms.TextBox();
            this.textBoxPuntajeFinal = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(86, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(332, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Numero de partidos ganados:";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(436, 334);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(114, 75);
            this.button2.TabIndex = 11;
            this.button2.Text = "Salir";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // borrar
            // 
            this.borrar.Location = new System.Drawing.Point(259, 334);
            this.borrar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.borrar.Name = "borrar";
            this.borrar.Size = new System.Drawing.Size(114, 75);
            this.borrar.TabIndex = 10;
            this.borrar.Text = "Borrar";
            this.borrar.UseVisualStyleBackColor = true;
            this.borrar.Click += new System.EventHandler(this.borrar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(86, 117);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(335, 29);
            this.label2.TabIndex = 12;
            this.label2.Text = "Numero de partidos perdidos:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(86, 178);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(359, 29);
            this.label3.TabIndex = 13;
            this.label3.Text = "Numero de partidos empatados:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(295, 244);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(150, 29);
            this.label4.TabIndex = 14;
            this.label4.Text = "Puntaje final:";
            // 
            // buttonCalc
            // 
            this.buttonCalc.Location = new System.Drawing.Point(117, 238);
            this.buttonCalc.Name = "buttonCalc";
            this.buttonCalc.Size = new System.Drawing.Size(144, 46);
            this.buttonCalc.TabIndex = 15;
            this.buttonCalc.Text = "Calcular";
            this.buttonCalc.UseVisualStyleBackColor = true;
            this.buttonCalc.Click += new System.EventHandler(this.buttonCalc_Click);
            // 
            // textBoxGanados
            // 
            this.textBoxGanados.Location = new System.Drawing.Point(563, 62);
            this.textBoxGanados.Name = "textBoxGanados";
            this.textBoxGanados.Size = new System.Drawing.Size(100, 26);
            this.textBoxGanados.TabIndex = 16;
            this.textBoxGanados.TextChanged += new System.EventHandler(this.textBoxGanados_TextChanged);
            // 
            // textBoxPerdidos
            // 
            this.textBoxPerdidos.Location = new System.Drawing.Point(563, 119);
            this.textBoxPerdidos.Name = "textBoxPerdidos";
            this.textBoxPerdidos.Size = new System.Drawing.Size(100, 26);
            this.textBoxPerdidos.TabIndex = 17;
            this.textBoxPerdidos.TextChanged += new System.EventHandler(this.textBoxPerdidos_TextChanged);
            // 
            // textBoxEmpatados
            // 
            this.textBoxEmpatados.Location = new System.Drawing.Point(563, 180);
            this.textBoxEmpatados.Name = "textBoxEmpatados";
            this.textBoxEmpatados.Size = new System.Drawing.Size(100, 26);
            this.textBoxEmpatados.TabIndex = 18;
            this.textBoxEmpatados.TextChanged += new System.EventHandler(this.textBoxEmpatados_TextChanged);
            // 
            // textBoxPuntajeFinal
            // 
            this.textBoxPuntajeFinal.Location = new System.Drawing.Point(563, 244);
            this.textBoxPuntajeFinal.Name = "textBoxPuntajeFinal";
            this.textBoxPuntajeFinal.ReadOnly = true;
            this.textBoxPuntajeFinal.Size = new System.Drawing.Size(100, 26);
            this.textBoxPuntajeFinal.TabIndex = 19;
            this.textBoxPuntajeFinal.TextChanged += new System.EventHandler(this.textBoxPuntajeFinal_TextChanged);
            // 
            // ejercicioN6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBoxPuntajeFinal);
            this.Controls.Add(this.textBoxEmpatados);
            this.Controls.Add(this.textBoxPerdidos);
            this.Controls.Add(this.textBoxGanados);
            this.Controls.Add(this.buttonCalc);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.borrar);
            this.Controls.Add(this.label1);
            this.Name = "ejercicioN6";
            this.Text = "ejercicioN6";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button borrar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonCalc;
        private System.Windows.Forms.TextBox textBoxGanados;
        private System.Windows.Forms.TextBox textBoxPerdidos;
        private System.Windows.Forms.TextBox textBoxEmpatados;
        private System.Windows.Forms.TextBox textBoxPuntajeFinal;
    }
}