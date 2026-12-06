namespace TotemAutoatendimento
{
    partial class CardProduto
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            picProduto = new PictureBox();
            btnAdicionar = new Button();
            lblNomeProduto = new Label();
            lblPrecoProduto = new Label();
            lblDescricaoProduto = new Label();
            numericUpDownQuantidadeProduto = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)picProduto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantidadeProduto).BeginInit();
            SuspendLayout();
            // 
            // picProduto
            // 
            picProduto.BorderStyle = BorderStyle.FixedSingle;
            picProduto.Image = Properties.Resources.iconXBurguer;
            picProduto.Location = new Point(-1, -1);
            picProduto.Name = "picProduto";
            picProduto.Size = new Size(256, 96);
            picProduto.SizeMode = PictureBoxSizeMode.Zoom;
            picProduto.TabIndex = 0;
            picProduto.TabStop = false;
            // 
            // btnAdicionar
            // 
            btnAdicionar.BackColor = Color.FromArgb(184, 32, 43);
            btnAdicionar.FlatStyle = FlatStyle.Flat;
            btnAdicionar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdicionar.Location = new Point(110, 204);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(141, 30);
            btnAdicionar.TabIndex = 4;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = false;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // lblNomeProduto
            // 
            lblNomeProduto.AutoSize = true;
            lblNomeProduto.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomeProduto.Location = new Point(3, 98);
            lblNomeProduto.Name = "lblNomeProduto";
            lblNomeProduto.Size = new Size(113, 20);
            lblNomeProduto.TabIndex = 6;
            lblNomeProduto.Text = "Nome Produto";
            // 
            // lblPrecoProduto
            // 
            lblPrecoProduto.AutoSize = true;
            lblPrecoProduto.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrecoProduto.Location = new Point(3, 177);
            lblPrecoProduto.Name = "lblPrecoProduto";
            lblPrecoProduto.Size = new Size(64, 21);
            lblPrecoProduto.TabIndex = 8;
            lblPrecoProduto.Text = "R$ 0,00";
            // 
            // lblDescricaoProduto
            // 
            lblDescricaoProduto.AutoSize = true;
            lblDescricaoProduto.Location = new Point(3, 118);
            lblDescricaoProduto.Name = "lblDescricaoProduto";
            lblDescricaoProduto.Size = new Size(104, 15);
            lblDescricaoProduto.TabIndex = 9;
            lblDescricaoProduto.Text = "Descricao produto";
            // 
            // numericUpDownQuantidadeProduto
            // 
            numericUpDownQuantidadeProduto.Location = new Point(3, 210);
            numericUpDownQuantidadeProduto.Name = "numericUpDownQuantidadeProduto";
            numericUpDownQuantidadeProduto.Size = new Size(85, 23);
            numericUpDownQuantidadeProduto.TabIndex = 10;
            // 
            // CardProduto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(numericUpDownQuantidadeProduto);
            Controls.Add(lblDescricaoProduto);
            Controls.Add(lblPrecoProduto);
            Controls.Add(lblNomeProduto);
            Controls.Add(btnAdicionar);
            Controls.Add(picProduto);
            Name = "CardProduto";
            Size = new Size(254, 238);
            Load += CardProduto_Load;
            ((System.ComponentModel.ISupportInitialize)picProduto).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantidadeProduto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picProduto;
        private Button btnAdicionar;
        private Label lblNomeProduto;
        private Label lblPrecoProduto;
        private Label lblDescricaoProduto;
        private NumericUpDown numericUpDownQuantidadeProduto;
    }
}
