namespace Ejercicio_1_18.Interface
{
    partial class ejercicioN5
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
            this.correctasTextBox = new System.Windows.Forms.TextBox();
            this.incorrectasTextBox = new System.Windows.Forms.TextBox();
            this.blancoTextBox = new System.Windows.Forms.TextBox();
            this.puntajeFinalTextBox = new System.Windows.Forms.TextBox();
            this.buttonCalc = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(56, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(549, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ingrese el numero de respuestas correctas";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(457, 348);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(114, 75);
            this.button2.TabIndex = 9;
            this.button2.Text = "Salir";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // borrar
            // 
            this.borrar.Location = new System.Drawing.Point(280, 348);
            this.borrar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.borrar.Name = "borrar";
            this.borrar.Size = new System.Drawing.Size(114, 75);
            this.borrar.TabIndex = 8;
            this.borrar.Text = "Borrar";
            this.borrar.UseVisualStyleBackColor = true;
            this.borrar.Click += new System.EventHandler(this.borrar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(56, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(572, 32);
            this.label2.TabIndex = 10;
            this.label2.Text = "Ingrese el numero de respuestas incorrectas";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(56, 188);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(557, 32);
            this.label3.TabIndex = 11;
            this.label3.Text = "Ingrese el numero de respuestas en blanco";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(298, 266);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(318, 32);
            this.label4.TabIndex = 12;
            this.label4.Text = "El puntaje final es de: ";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // correctasTextBox
            // 
            this.correctasTextBox.Location = new System.Drawing.Point(772, 61);
            this.correctasTextBox.Name = "correctasTextBox";
            this.correctasTextBox.Size = new System.Drawing.Size(100, 26);
            this.correctasTextBox.TabIndex = 13;
            this.correctasTextBox.TextChanged += new System.EventHandler(this.correctasTextBox_TextChanged);
            // 
            // incorrectasTextBox
            // 
            this.incorrectasTextBox.Location = new System.Drawing.Point(772, 124);
            this.incorrectasTextBox.Name = "incorrectasTextBox";
            this.incorrectasTextBox.Size = new System.Drawing.Size(100, 26);
            this.incorrectasTextBox.TabIndex = 14;
            this.incorrectasTextBox.TextChanged += new System.EventHandler(this.incorrectasTextBox_TextChanged);
            // 
            // blancoTextBox
            // 
            this.blancoTextBox.Location = new System.Drawing.Point(772, 190);
            this.blancoTextBox.Name = "blancoTextBox";
            this.blancoTextBox.Size = new System.Drawing.Size(100, 26);
            this.blancoTextBox.TabIndex = 15;
            this.blancoTextBox.TextChanged += new System.EventHandler(this.blancoTextBox_TextChanged);
            // 
            // puntajeFinalTextBox
            // 
            this.puntajeFinalTextBox.Location = new System.Drawing.Point(772, 272);
            this.puntajeFinalTextBox.Name = "puntajeFinalTextBox";
            this.puntajeFinalTextBox.ReadOnly = true;
            this.puntajeFinalTextBox.Size = new System.Drawing.Size(100, 26);
            this.puntajeFinalTextBox.TabIndex = 16;
            this.puntajeFinalTextBox.TextChanged += new System.EventHandler(this.puntajeFinalTextBox_TextChanged);
            // 
            // buttonCalc
            // 
            this.buttonCalc.Location = new System.Drawing.Point(87, 266);
            this.buttonCalc.Name = "buttonCalc";
            this.buttonCalc.Size = new System.Drawing.Size(176, 37);
            this.buttonCalc.TabIndex = 17;
            this.buttonCalc.Text = "Calcular";
            this.buttonCalc.UseVisualStyleBackColor = true;
            this.buttonCalc.Click += new System.EventHandler(this.buttonCalc_Click);
            // 
            // ejercicioN5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(897, 477);
            this.Controls.Add(this.buttonCalc);
            this.Controls.Add(this.puntajeFinalTextBox);
            this.Controls.Add(this.blancoTextBox);
            this.Controls.Add(this.incorrectasTextBox);
            this.Controls.Add(this.correctasTextBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.borrar);
            this.Controls.Add(this.label1);
            this.Name = "ejercicioN5";
            this.Text = "ejercicioN5";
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
        private System.Windows.Forms.TextBox correctasTextBox;
        private System.Windows.Forms.TextBox incorrectasTextBox;
        private System.Windows.Forms.TextBox blancoTextBox;
        private System.Windows.Forms.TextBox puntajeFinalTextBox;
        private System.Windows.Forms.Button buttonCalc;
    }
}