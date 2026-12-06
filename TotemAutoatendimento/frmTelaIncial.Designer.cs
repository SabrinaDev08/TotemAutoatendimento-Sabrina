namespace TotemAutoatendimento
{
    partial class frmTelaIncial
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
            panel1 = new Panel();
            lblSubfrase = new Label();
            lblNomeMarca = new Label();
            picLogo = new PictureBox();
            lblSubtitulo = new Label();
            lblFrase = new Label();
            btnFazerPedido = new Button();
            picLancheHam = new PictureBox();
            picLancheBatata = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLancheHam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLancheBatata).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblSubfrase);
            panel1.Controls.Add(lblNomeMarca);
            panel1.Controls.Add(picLogo);
            panel1.Location = new Point(-3, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(717, 92);
            panel1.TabIndex = 0;
            // 
            // lblSubfrase
            // 
            lblSubfrase.AutoSize = true;
            lblSubfrase.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubfrase.Location = new Point(218, 50);
            lblSubfrase.Name = "lblSubfrase";
            lblSubfrase.Size = new Size(140, 20);
            lblSubfrase.TabIndex = 3;
            lblSubfrase.Text = "Seu lanche favorito!";
            lblSubfrase.Click += lblSubfrase_Click;
            // 
            // lblNomeMarca
            // 
            lblNomeMarca.AutoSize = true;
            lblNomeMarca.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomeMarca.ForeColor = Color.FromArgb(184, 32, 43);
            lblNomeMarca.Location = new Point(218, 10);
            lblNomeMarca.Name = "lblNomeMarca";
            lblNomeMarca.Size = new Size(223, 40);
            lblNomeMarca.TabIndex = 1;
            lblNomeMarca.Text = "Burger Express";
            lblNomeMarca.Click += lblNomeMarca_Click;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.iconHam;
            picLogo.Location = new Point(15, 3);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(197, 83);
            picLogo.SizeMode = PictureBoxSizeMode.CenterImage;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            picLogo.Click += picLogo_Click;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitulo.Location = new Point(275, 93);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(195, 45);
            lblSubtitulo.TabIndex = 2;
            lblSubtitulo.Text = "Bem-vindo!";
            lblSubtitulo.Click += lblSubtitulo_Click;
            // 
            // lblFrase
            // 
            lblFrase.AutoSize = true;
            lblFrase.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFrase.Location = new Point(283, 133);
            lblFrase.Name = "lblFrase";
            lblFrase.Size = new Size(179, 21);
            lblFrase.TabIndex = 3;
            lblFrase.Text = "O que deseja fazer hoje?";
            lblFrase.Click += lblFrase_Click;
            // 
            // btnFazerPedido
            // 
            btnFazerPedido.BackColor = Color.FromArgb(184, 32, 43);
            btnFazerPedido.FlatStyle = FlatStyle.Flat;
            btnFazerPedido.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFazerPedido.Location = new Point(222, 388);
            btnFazerPedido.Name = "btnFazerPedido";
            btnFazerPedido.Size = new Size(248, 37);
            btnFazerPedido.TabIndex = 4;
            btnFazerPedido.Text = "Fazer meu pedido ";
            btnFazerPedido.UseVisualStyleBackColor = false;
            btnFazerPedido.Click += btnFazerPedido_Click;
            // 
            // picLancheHam
            // 
            picLancheHam.BorderStyle = BorderStyle.Fixed3D;
            picLancheHam.Image = Properties.Resources.iconLanche;
            picLancheHam.Location = new Point(24, 157);
            picLancheHam.Name = "picLancheHam";
            picLancheHam.Size = new Size(332, 177);
            picLancheHam.SizeMode = PictureBoxSizeMode.Zoom;
            picLancheHam.TabIndex = 6;
            picLancheHam.TabStop = false;
            // 
            // picLancheBatata
            // 
            picLancheBatata.BorderStyle = BorderStyle.Fixed3D;
            picLancheBatata.Image = Properties.Resources.iconLancheBatata;
            picLancheBatata.Location = new Point(375, 157);
            picLancheBatata.Name = "picLancheBatata";
            picLancheBatata.Size = new Size(322, 177);
            picLancheBatata.SizeMode = PictureBoxSizeMode.Zoom;
            picLancheBatata.TabIndex = 7;
            picLancheBatata.TabStop = false;
            // 
            // frmTelaIncial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(709, 437);
            Controls.Add(picLancheBatata);
            Controls.Add(picLancheHam);
            Controls.Add(btnFazerPedido);
            Controls.Add(lblFrase);
            Controls.Add(panel1);
            Controls.Add(lblSubtitulo);
            Name = "frmTelaIncial";
            Text = "Tela de Boas-Vindas";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLancheHam).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLancheBatata).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox picLogo;
        private Label lblNomeMarca;
        private Label lblSubtitulo;
        private Label lblSubfrase;
        private Label lblFrase;
        private Button btnFazerPedido;
        private PictureBox picLanche;
        private PictureBox picLancheHam;
        private PictureBox picLancheBatata;
    }
}
