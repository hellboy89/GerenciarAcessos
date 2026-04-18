namespace DerrubaProcessos
{
    partial class TelaCarregamento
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
            label1 = new Label();
            pictureBoxAnimado = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAnimado).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(10, 20);
            label1.Name = "label1";
            label1.Size = new Size(128, 35);
            label1.TabIndex = 0;
            label1.Text = "Carregando!";
            // 
            // pictureBoxAnimado
            // 
            pictureBoxAnimado.Location = new Point(138, 6);
            pictureBoxAnimado.Name = "pictureBoxAnimado";
            pictureBoxAnimado.Size = new Size(66, 61);
            pictureBoxAnimado.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxAnimado.TabIndex = 1;
            pictureBoxAnimado.TabStop = false;
            // 
            // TelaCarregamento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(212, 71);
            ControlBox = false;
            Controls.Add(pictureBoxAnimado);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TelaCarregamento";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Carregando!";
            TopMost = true;
            ((System.ComponentModel.ISupportInitialize)pictureBoxAnimado).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private PictureBox pictureBoxAnimado;
    }
}