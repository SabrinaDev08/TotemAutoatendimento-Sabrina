namespace TotemAutoatendimento
{
    partial class frmTelaPedidos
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            picLogoTelaPedidos = new PictureBox();
            lblTituloLogo = new Label();
            flpRegistros = new FlowLayoutPanel();
            produtoBindingSource = new BindingSource(components);
            lblMonteSeuPedido = new Label();
            lblSelecioneQuantidade = new Label();
            btnTodos = new Button();
            btnBebidas = new Button();
            btnAcompanhamentos = new Button();
            btnSobremesas = new Button();
            btnLanches = new Button();
            panel2 = new Panel();
            labelQuantidadeProdutos = new Label();
            panelProdutosCheckout = new FlowLayoutPanel();
            lblPedido = new Label();
            panel3 = new Panel();
            btnConfirmarPedido = new Button();
            lblPreco = new Label();
            lblTotal = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogoTelaPedidos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)produtoBindingSource).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(picLogoTelaPedidos);
            panel1.Controls.Add(lblTituloLogo);
            panel1.Location = new Point(-7, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(839, 83);
            panel1.TabIndex = 0;
            // 
            // picLogoTelaPedidos
            // 
            picLogoTelaPedidos.Image = Properties.Resources.iconHam;
            picLogoTelaPedidos.Location = new Point(19, 3);
            picLogoTelaPedidos.Name = "picLogoTelaPedidos";
            picLogoTelaPedidos.Size = new Size(104, 79);
            picLogoTelaPedidos.SizeMode = PictureBoxSizeMode.CenterImage;
            picLogoTelaPedidos.TabIndex = 1;
            picLogoTelaPedidos.TabStop = false;
            // 
            // lblTituloLogo
            // 
            lblTituloLogo.AutoSize = true;
            lblTituloLogo.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloLogo.ForeColor = Color.FromArgb(184, 32, 43);
            lblTituloLogo.Location = new Point(129, -1);
            lblTituloLogo.Name = "lblTituloLogo";
            lblTituloLogo.Size = new Size(245, 45);
            lblTituloLogo.TabIndex = 0;
            lblTituloLogo.Text = "Burger Express";
            lblTituloLogo.Click += lblTituloLogo_Click;
            // 
            // flpRegistros
            // 
            flpRegistros.AutoScroll = true;
            flpRegistros.DataBindings.Add(new Binding("DataContext", produtoBindingSource, "", true));
            flpRegistros.Location = new Point(3, 197);
            flpRegistros.Name = "flpRegistros";
            flpRegistros.Size = new Size(840, 312);
            flpRegistros.TabIndex = 1;
            // 
            // produtoBindingSource
            // 
            produtoBindingSource.DataSource = typeof(backTotemAutoatendimento.Models.DTO.Produto);
            // 
            // lblMonteSeuPedido
            // 
            lblMonteSeuPedido.AutoSize = true;
            lblMonteSeuPedido.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMonteSeuPedido.Location = new Point(17, 84);
            lblMonteSeuPedido.Name = "lblMonteSeuPedido";
            lblMonteSeuPedido.Size = new Size(174, 25);
            lblMonteSeuPedido.TabIndex = 2;
            lblMonteSeuPedido.Text = "Monte seu pedido";
            // 
            // lblSelecioneQuantidade
            // 
            lblSelecioneQuantidade.AutoSize = true;
            lblSelecioneQuantidade.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSelecioneQuantidade.Location = new Point(17, 109);
            lblSelecioneQuantidade.Name = "lblSelecioneQuantidade";
            lblSelecioneQuantidade.Size = new Size(383, 20);
            lblSelecioneQuantidade.TabIndex = 3;
            lblSelecioneQuantidade.Text = "Selecione os produtos e informe a quantidade desejada.";
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(3, 139);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(131, 34);
            btnTodos.TabIndex = 4;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnBebidas
            // 
            btnBebidas.Location = new Point(310, 139);
            btnBebidas.Name = "btnBebidas";
            btnBebidas.Size = new Size(152, 34);
            btnBebidas.TabIndex = 5;
            btnBebidas.Text = "Bebidas";
            btnBebidas.UseVisualStyleBackColor = true;
            btnBebidas.Click += btnBebidas_Click;
            // 
            // btnAcompanhamentos
            // 
            btnAcompanhamentos.Location = new Point(670, 139);
            btnAcompanhamentos.Name = "btnAcompanhamentos";
            btnAcompanhamentos.Size = new Size(162, 34);
            btnAcompanhamentos.TabIndex = 5;
            btnAcompanhamentos.Text = "Acompanhamentos";
            btnAcompanhamentos.UseVisualStyleBackColor = true;
            btnAcompanhamentos.Click += btnAcompanhamentos_Click;
            // 
            // btnSobremesas
            // 
            btnSobremesas.Location = new Point(480, 139);
            btnSobremesas.Name = "btnSobremesas";
            btnSobremesas.Size = new Size(171, 34);
            btnSobremesas.TabIndex = 6;
            btnSobremesas.Text = "Sobremesas";
            btnSobremesas.UseVisualStyleBackColor = true;
            btnSobremesas.Click += btnSobremesas_Click;
            // 
            // btnLanches
            // 
            btnLanches.Location = new Point(155, 139);
            btnLanches.Name = "btnLanches";
            btnLanches.Size = new Size(138, 34);
            btnLanches.TabIndex = 7;
            btnLanches.Text = "Lanches";
            btnLanches.UseVisualStyleBackColor = true;
            btnLanches.Click += btnLanches_Click;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(labelQuantidadeProdutos);
            panel2.Controls.Add(panelProdutosCheckout);
            panel2.Controls.Add(lblPedido);
            panel2.Location = new Point(864, -2);
            panel2.Name = "panel2";
            panel2.Size = new Size(322, 511);
            panel2.TabIndex = 8;
            // 
            // labelQuantidadeProdutos
            // 
            labelQuantidadeProdutos.AutoSize = true;
            labelQuantidadeProdutos.Location = new Point(230, 10);
            labelQuantidadeProdutos.Name = "labelQuantidadeProdutos";
            labelQuantidadeProdutos.Size = new Size(35, 15);
            labelQuantidadeProdutos.TabIndex = 3;
            labelQuantidadeProdutos.Text = "Itens:";
            // 
            // panelProdutosCheckout
            // 
            panelProdutosCheckout.AutoScroll = true;
            panelProdutosCheckout.Location = new Point(3, 34);
            panelProdutosCheckout.Name = "panelProdutosCheckout";
            panelProdutosCheckout.Size = new Size(314, 367);
            panelProdutosCheckout.TabIndex = 2;
            // 
            // lblPedido
            // 
            lblPedido.AutoSize = true;
            lblPedido.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPedido.Location = new Point(3, 7);
            lblPedido.Name = "lblPedido";
            lblPedido.Size = new Size(87, 21);
            lblPedido.TabIndex = 0;
            lblPedido.Text = "Seu Pedido";
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(btnConfirmarPedido);
            panel3.Controls.Add(lblPreco);
            panel3.Controls.Add(lblTotal);
            panel3.Location = new Point(864, 406);
            panel3.Name = "panel3";
            panel3.Size = new Size(318, 100);
            panel3.TabIndex = 1;
            // 
            // btnConfirmarPedido
            // 
            btnConfirmarPedido.BackColor = Color.FromArgb(184, 32, 43);
            btnConfirmarPedido.FlatStyle = FlatStyle.Flat;
            btnConfirmarPedido.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirmarPedido.Location = new Point(3, 57);
            btnConfirmarPedido.Name = "btnConfirmarPedido";
            btnConfirmarPedido.Size = new Size(310, 38);
            btnConfirmarPedido.TabIndex = 2;
            btnConfirmarPedido.Text = "Confirmar Pedido";
            btnConfirmarPedido.UseVisualStyleBackColor = false;
            btnConfirmarPedido.Click += btnConfirmarPedido_Click;
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreco.Location = new Point(184, 8);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(84, 25);
            lblPreco.TabIndex = 1;
            lblPreco.Text = "R$00,00";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(3, 16);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(90, 15);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Total do Pedido";
            // 
            // frmTelaPedidos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1189, 510);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(btnLanches);
            Controls.Add(btnSobremesas);
            Controls.Add(btnAcompanhamentos);
            Controls.Add(btnBebidas);
            Controls.Add(btnTodos);
            Controls.Add(lblSelecioneQuantidade);
            Controls.Add(lblMonteSeuPedido);
            Controls.Add(flpRegistros);
            Controls.Add(panel1);
            Name = "frmTelaPedidos";
            Text = "Tela de Pedidos ";
            Load += frmTelaPedidos_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogoTelaPedidos).EndInit();
            ((System.ComponentModel.ISupportInitialize)produtoBindingSource).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private Label lblTituloLogo;
        private FlowLayoutPanel flpRegistros;
        private Label lblPedido;
        private PictureBox pictureBox1;
        private Label lblMonteSeuPedido;
        private Label lblSelecioneQuantidade;
        private Button btnTodos;
        private Button btnBebidas;
        private Button btnAcompanhamentos;
        private Button btnSobremesas;
        private Button button5;
        private BindingSource produtoBindingSource;
        private PictureBox picLogoTelaPedidos;
        private Button btnLanches;
        private Panel panel2;
        private Panel panel3;
        private Label lblPreco;
        private Label lblTotal;
        private Button btnConfirmarPedido;
        private FlowLayoutPanel panelProdutosCheckout;
        private Label labelQuantidadeProdutos;
    }
}