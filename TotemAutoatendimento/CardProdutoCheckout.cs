using backTotemAutoatendimento.Models.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TotemAutoatendimento
{
    public partial class CardProdutoCheckout : UserControl
    {
        private frmTelaPedidos telaPedido;
        private Produto produto;
        public CardProdutoCheckout()
        {
            InitializeComponent();
        }

        public CardProdutoCheckout(frmTelaPedidos telaPedido, Produto produto)
        {
            InitializeComponent();
            this.telaPedido = telaPedido;
            this.produto = produto;
            AtualizarValores();
        }

        // Atualizando os valores - atributos.
        public void AtualizarValores()
        {
            lblNomeProduto.Text = produto.Nome;
            lblQtdPreco.Text = produto.Quantidade + " x R$ " + produto.Preco;
            lblPrecoCheckout.Text = "R$ " + (produto.Quantidade * produto.Preco);
        }

        private void btnSubtrair_Click(object sender, EventArgs e)
        {
            telaPedido.DecrementarProdutoCheckout(produto);
        }

        private void btnSomar_Click(object sender, EventArgs e)
        {
            telaPedido.AdicionarProdutoCheckout(produto);
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            telaPedido.RemoverProdutoCheckout(produto.IdProduto);
        }

        private void CardProdutoCheckout_Load(object sender, EventArgs e)
        {

        }
    }
}
