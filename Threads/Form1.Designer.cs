namespace Threads
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pcbColor = new PictureBox();
            btnIniciar = new Button();
            pcbVerde = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pcbColor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbVerde).BeginInit();
            SuspendLayout();
            // 
            // pcbColor
            // 
            pcbColor.BorderStyle = BorderStyle.Fixed3D;
            pcbColor.Location = new Point(71, 44);
            pcbColor.Name = "pcbColor";
            pcbColor.Size = new Size(309, 287);
            pcbColor.TabIndex = 0;
            pcbColor.TabStop = false;
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(330, 356);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(112, 34);
            btnIniciar.TabIndex = 1;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // pcbVerde
            // 
            pcbVerde.BorderStyle = BorderStyle.Fixed3D;
            pcbVerde.Location = new Point(414, 44);
            pcbVerde.Name = "pcbVerde";
            pcbVerde.Size = new Size(309, 287);
            pcbVerde.TabIndex = 2;
            pcbVerde.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pcbVerde);
            Controls.Add(btnIniciar);
            Controls.Add(pcbColor);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pcbColor).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbVerde).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pcbColor;
        private Button btnIniciar;
        private PictureBox pcbVerde;
    }
}
