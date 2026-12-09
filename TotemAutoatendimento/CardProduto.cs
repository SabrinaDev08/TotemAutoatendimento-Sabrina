using backTotemAutoatendimento.Models.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using TotemAutoatendimento.Properties;

namespace TotemAutoatendimento
{
    public partial class CardProduto : UserControl
    {

        private Produto produto;
        private frmTelaPedidos telaPedido;

        public CardProduto()
        {
            InitializeComponent();
        }

        public CardProduto(frmTelaPedidos telaPedido)
        {
            InitializeComponent();
            this.telaPedido = telaPedido;
        }

        private void CardProduto_Load(object sender, EventArgs e)
        {

        }

        // Preenchendo os valores do CardProduto num método para recuperarmos os valores do banco de dados 
        public void PreencherValores(Produto produto)
        {
            picProduto.Image = pegarImagem(produto.Imagem);
            lblNomeProduto.Text = produto.Nome;
            lblDescricaoProduto.Text = produto.Descricao;
            lblPrecoProduto.Text = "R$ " + produto.Preco;
            this.produto = produto;
        }

        // Método para retornar uma imagem em string 
        private Bitmap? pegarImagem(string imagem)
        {
            if (string.IsNullOrWhiteSpace(imagem))
                return null;

            // Pega o nome do arquivo sem a extensão
            string chave = Path.GetFileNameWithoutExtension(imagem);
            object? recurso = Resources.ResourceManager.GetObject(chave, CultureInfo.CurrentUICulture);

            return recurso as Bitmap;
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            telaPedido.AdicionarProdutoCheckout(produto);
        }
    }
}
