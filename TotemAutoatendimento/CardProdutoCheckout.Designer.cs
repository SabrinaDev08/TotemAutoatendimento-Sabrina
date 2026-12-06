namespace TotemAutoatendimento
{
    partial class CardProdutoCheckout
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
            lblNomeProduto = new Label();
            lblQtdPreco = new Label();
            btnSubtrair = new Button();
            btnRemover = new Button();
            btnSomar = new Button();
            lblPrecoCheckout = new Label();
            SuspendLayout();
            // 
            // lblNomeProduto
            // 
            lblNomeProduto.AutoSize = true;
            lblNomeProduto.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomeProduto.Location = new Point(7, 14);
            lblNomeProduto.Name = "lblNomeProduto";
            lblNomeProduto.Size = new Size(95, 17);
            lblNomeProduto.TabIndex = 0;
            lblNomeProduto.Text = "Nome Produto";
            // 
            // lblQtdPreco
            // 
            lblQtdPreco.AutoSize = true;
            lblQtdPreco.Location = new Point(7, 33);
            lblQtdPreco.Name = "lblQtdPreco";
            lblQtdPreco.Size = new Size(64, 15);
            lblQtdPreco.TabIndex = 1;
            lblQtdPreco.Text = "1 x R$00,00";
            // 
            // btnSubtrair
            // 
            btnSubtrair.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubtrair.Location = new Point(7, 51);
            btnSubtrair.Name = "btnSubtrair";
            btnSubtrair.Size = new Size(24, 23);
            btnSubtrair.TabIndex = 2;
            btnSubtrair.Text = "-";
            btnSubtrair.UseVisualStyleBackColor = true;
            btnSubtrair.Click += btnSubtrair_Click;
            // 
            // btnRemover
            // 
            btnRemover.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRemover.Location = new Point(65, 52);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(25, 23);
            btnRemover.TabIndex = 3;
            btnRemover.Text = "X";
            btnRemover.UseVisualStyleBackColor = true;
            btnRemover.Click += btnRemover_Click;
            // 
            // btnSomar
            // 
            btnSomar.Location = new Point(37, 52);
            btnSomar.Name = "btnSomar";
            btnSomar.Size = new Size(22, 23);
            btnSomar.TabIndex = 4;
            btnSomar.Text = "+";
            btnSomar.UseVisualStyleBackColor = true;
            btnSomar.Click += btnSomar_Click;
            // 
            // lblPrecoCheckout
            // 
            lblPrecoCheckout.AutoSize = true;
            lblPrecoCheckout.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrecoCheckout.Location = new Point(191, 14);
            lblPrecoCheckout.Name = "lblPrecoCheckout";
            lblPrecoCheckout.Size = new Size(59, 17);
            lblPrecoCheckout.TabIndex = 5;
            lblPrecoCheckout.Text = "R$ 00,00";
            // 
            // CardProdutoCheckout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblPrecoCheckout);
            Controls.Add(btnSomar);
            Controls.Add(btnRemover);
            Controls.Add(btnSubtrair);
            Controls.Add(lblQtdPreco);
            Controls.Add(lblNomeProduto);
            Name = "CardProdutoCheckout";
            Size = new Size(254, 86);
            Load += CardProdutoCheckout_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNomeProduto;
        private Label lblQtdPreco;
        private Button btnSubtrair;
        private Button btnRemover;
        private Button btnSomar;
        private Label lblPrecoCheckout;
    }
}
