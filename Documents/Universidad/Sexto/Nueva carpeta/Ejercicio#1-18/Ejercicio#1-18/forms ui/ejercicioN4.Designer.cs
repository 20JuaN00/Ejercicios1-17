namespace Ejercicio_1_18.Interface
{
    partial class ejercicioN4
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
            this.nota1Label = new System.Windows.Forms.Label();
            this.nota2Label = new System.Windows.Forms.Label();
            this.nota3Label = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.proTextBox = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.borrar = new System.Windows.Forms.Button();
            this.rtaButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // nota1Label
            // 
            this.nota1Label.AutoSize = true;
            this.nota1Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nota1Label.Location = new System.Drawing.Point(102, 71);
            this.nota1Label.Name = "nota1Label";
            this.nota1Label.Size = new System.Drawing.Size(120, 36);
            this.nota1Label.TabIndex = 0;
            this.nota1Label.Text = "Nota #1";
            // 
            // nota2Label
            // 
            this.nota2Label.AutoSize = true;
            this.nota2Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nota2Label.Location = new System.Drawing.Point(327, 71);
            this.nota2Label.Name = "nota2Label";
            this.nota2Label.Size = new System.Drawing.Size(120, 36);
            this.nota2Label.TabIndex = 1;
            this.nota2Label.Text = "Nota #2";
            // 
            // nota3Label
            // 
            this.nota3Label.AutoSize = true;
            this.nota3Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nota3Label.Location = new System.Drawing.Point(573, 71);
            this.nota3Label.Name = "nota3Label";
            this.nota3Label.Size = new System.Drawing.Size(120, 36);
            this.nota3Label.TabIndex = 2;
            this.nota3Label.Text = "Nota #3";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(162, 249);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 36);
            this.label1.TabIndex = 3;
            this.label1.Text = "Promedio";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(108, 137);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(114, 26);
            this.textBox1.TabIndex = 4;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(333, 135);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(113, 26);
            this.textBox2.TabIndex = 5;
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(579, 135);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(114, 26);
            this.textBox3.TabIndex = 6;
            this.textBox3.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // proTextBox
            // 
            this.proTextBox.Location = new System.Drawing.Point(333, 258);
            this.proTextBox.Name = "proTextBox";
            this.proTextBox.ReadOnly = true;
            this.proTextBox.Size = new System.Drawing.Size(117, 26);
            this.proTextBox.TabIndex = 7;
            this.proTextBox.TextChanged += new System.EventHandler(this.proTextBox_TextChanged);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(439, 346);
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
            this.borrar.Location = new System.Drawing.Point(262, 346);
            this.borrar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.borrar.Name = "borrar";
            this.borrar.Size = new System.Drawing.Size(114, 75);
            this.borrar.TabIndex = 8;
            this.borrar.Text = "Borrar";
            this.borrar.UseVisualStyleBackColor = true;
            this.borrar.Click += new System.EventHandler(this.borrar_Click);
            // 
            // rtaButton
            // 
            this.rtaButton.Location = new System.Drawing.Point(495, 252);
            this.rtaButton.Name = "rtaButton";
            this.rtaButton.Size = new System.Drawing.Size(129, 38);
            this.rtaButton.TabIndex = 10;
            this.rtaButton.Text = "CALCULAR";
            this.rtaButton.UseVisualStyleBackColor = true;
            this.rtaButton.Click += new System.EventHandler(this.rtaButton_Click);
            // 
            // ejercicioN4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.rtaButton);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.borrar);
            this.Controls.Add(this.proTextBox);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nota3Label);
            this.Controls.Add(this.nota2Label);
            this.Controls.Add(this.nota1Label);
            this.Name = "ejercicioN4";
            this.Text = "ejercicioN4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label nota1Label;
        private System.Windows.Forms.Label nota2Label;
        private System.Windows.Forms.Label nota3Label;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox proTextBox;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button borrar;
        private System.Windows.Forms.Button rtaButton;
    }
}