namespace Ra___Unidad___U3
{
    partial class Categorias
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
            this.RButTurista = new System.Windows.Forms.RadioButton();
            this.RButPrimera = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.butConfirmar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // RButTurista
            // 
            this.RButTurista.AutoSize = true;
            this.RButTurista.Location = new System.Drawing.Point(163, 141);
            this.RButTurista.Name = "RButTurista";
            this.RButTurista.Size = new System.Drawing.Size(107, 20);
            this.RButTurista.TabIndex = 0;
            this.RButTurista.TabStop = true;
            this.RButTurista.Text = "Clase Turista";
            this.RButTurista.UseVisualStyleBackColor = true;
            // 
            // RButPrimera
            // 
            this.RButPrimera.AutoSize = true;
            this.RButPrimera.Location = new System.Drawing.Point(163, 249);
            this.RButPrimera.Name = "RButPrimera";
            this.RButPrimera.Size = new System.Drawing.Size(113, 20);
            this.RButPrimera.TabIndex = 1;
            this.RButPrimera.TabStop = true;
            this.RButPrimera.Text = "Primera Clase";
            this.RButPrimera.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(173, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(257, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Escoge una de las opciones";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(160, 173);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 48);
            this.label2.TabIndex = 3;
            this.label2.Text = "Informacion de clase turista\r\nCosto: 1000$MNX\r\nIVA: 10%";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(160, 286);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(180, 48);
            this.label3.TabIndex = 4;
            this.label3.Text = "Informacion de primera clase\r\nCosto : 1200$ MXN\r\nIVA: 10%\r\n";
            // 
            // butConfirmar
            // 
            this.butConfirmar.Location = new System.Drawing.Point(275, 357);
            this.butConfirmar.Name = "butConfirmar";
            this.butConfirmar.Size = new System.Drawing.Size(75, 23);
            this.butConfirmar.TabIndex = 5;
            this.butConfirmar.Text = "Confirmar";
            this.butConfirmar.UseVisualStyleBackColor = true;
            this.butConfirmar.Click += new System.EventHandler(this.butConfirmar_Click);
            // 
            // Categorias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.butConfirmar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.RButPrimera);
            this.Controls.Add(this.RButTurista);
            this.Name = "Categorias";
            this.Text = "Categorias";
            this.Load += new System.EventHandler(this.Categorias_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton RButTurista;
        private System.Windows.Forms.RadioButton RButPrimera;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button butConfirmar;
    }
}