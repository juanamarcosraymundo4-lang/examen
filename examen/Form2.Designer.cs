namespace examen
{
    partial class textnota2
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
			this.calcular = new System.Windows.Forms.Button();
			this.textnota1 = new System.Windows.Forms.TextBox();
			this.textcontra = new System.Windows.Forms.TextBox();
			this.textnota3 = new System.Windows.Forms.TextBox();
			this.textnota4 = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// calcular
			// 
			this.calcular.Location = new System.Drawing.Point(163, 150);
			this.calcular.Name = "calcular";
			this.calcular.Size = new System.Drawing.Size(75, 23);
			this.calcular.TabIndex = 0;
			this.calcular.Text = "button1";
			this.calcular.UseVisualStyleBackColor = true;
			this.calcular.Click += new System.EventHandler(this.ingresar_Click);
			// 
			// textnota1
			// 
			this.textnota1.Location = new System.Drawing.Point(421, 92);
			this.textnota1.Name = "textnota1";
			this.textnota1.Size = new System.Drawing.Size(100, 22);
			this.textnota1.TabIndex = 1;
			// 
			// textcontra
			// 
			this.textcontra.Location = new System.Drawing.Point(411, 150);
			this.textcontra.Name = "textcontra";
			this.textcontra.Size = new System.Drawing.Size(100, 22);
			this.textcontra.TabIndex = 2;
			// 
			// textnota3
			// 
			this.textnota3.Location = new System.Drawing.Point(411, 192);
			this.textnota3.Name = "textnota3";
			this.textnota3.Size = new System.Drawing.Size(100, 22);
			this.textnota3.TabIndex = 3;
			// 
			// textnota4
			// 
			this.textnota4.Location = new System.Drawing.Point(410, 238);
			this.textnota4.Name = "textnota4";
			this.textnota4.Size = new System.Drawing.Size(100, 22);
			this.textnota4.TabIndex = 4;
			// 
			// textnota2
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.textnota4);
			this.Controls.Add(this.textnota3);
			this.Controls.Add(this.textcontra);
			this.Controls.Add(this.textnota1);
			this.Controls.Add(this.calcular);
			this.Name = "textnota2";
			this.Text = "Form2";
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button calcular;
        private System.Windows.Forms.TextBox textnota1;
        private System.Windows.Forms.TextBox textcontra;
        private System.Windows.Forms.TextBox textnota3;
        private System.Windows.Forms.TextBox textnota4;
    }
}