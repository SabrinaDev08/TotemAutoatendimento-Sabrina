using backTotemAutoatendimento.Models.DTO;
using backTotemAutoatendimento.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TotemAutoatendimento
{
    public partial class frmTelaPedidos : Form
    {
        private List<Produto> produtos;
        private List<Produto> produtosAdicionados;

        public frmTelaPedidos()
        {
            InitializeComponent();

            ProdutoRepository repositorio = new ProdutoRepository();
            produtos = repositorio.Listar();
            produtosAdicionados = new List<Produto>();
        }

        public void AdicionarProdutoCheckout(Produto novoProduto)
        {
            foreach (Produto produto in produtosAdicionados)
            {
                if (produto.IdProduto == novoProduto.IdProduto)
                {
                    produto.Quantidade++;
                    atualizarPainelCheckout();
                    return;
                }
            }

            novoProduto.Quantidade = 1;
            produtosAdicionados.Add(novoProduto);
            atualizarPainelCheckout();
        }

        public void DecrementarProdutoCheckout(Produto produtoDecrementado)
        {
            List<Produto> produtos = new List<Produto>(produtosAdicionados);
            foreach (Produto produto in produtos)
            {
                if (produto.IdProduto == produtoDecrementado.IdProduto)
                {
                    produto.Quantidade--;
                    if (produto.Quantidade <= 0)
                    {
                        produtosAdicionados.Remove(produtoDecrementado);
                    }
                }
            }
            atualizarPainelCheckout();
        }

        public void RemoverProdutoCheckout(int idProdutoCheckout)
        {
            List<Produto> produtosFiltrados = new List<Produto>();
            foreach (Produto produto in produtosAdicionados)
            {
                if (produto.IdProduto != idProdutoCheckout)
                {
                    produtosFiltrados.Add(produto);
                }
            }

            produtosAdicionados = produtosFiltrados;
            atualizarPainelCheckout();
        }

        public void atualizarPainelCheckout()
        {
            decimal valorTotal = 0;
            int quantidadeItens = 0;
            panelProdutosCheckout.Controls.Clear();
            foreach (Produto produto in produtosAdicionados)
            {
                CardProdutoCheckout card = new CardProdutoCheckout(this, produto);
                panelProdutosCheckout.Controls.Add(card);
                valorTotal += produto.Quantidade * produto.Preco;
                quantidadeItens += produto.Quantidade;
            }

            lblPreco.Text = "R$ " + valorTotal;
            labelQuantidadeProdutos.Text = "Itens: " + quantidadeItens;
        }

        private void lblTituloLogo_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void cardProduto2_Load(object sender, EventArgs e)
        {

        }

        private void frmTelaPedidos_Load(object sender, EventArgs e)
        {
            listarProdutos(produtos);
        }

        public void listarProdutos(List<Produto> produtos)
        {
            flpRegistros.Controls.Clear();
            foreach (Produto produto in produtos)
            {
                CardProduto card = new CardProduto(this);
                card.PreencherValores(produto);
                flpRegistros.Controls.Add(card);
            }
        }

        public List<Produto> ListarProdutosPorCategoria(int idCategoria)
        {
            List<Produto> produtosFiltrados = new List<Produto>();
            foreach (Produto produto in produtos)
            {
                if (produto.IdCategoria == idCategoria)
                {
                    produtosFiltrados.Add(produto);
                }
            }

            return produtosFiltrados;
        }

        private void cardProduto1_Load(object sender, EventArgs e)
        {

        }

        private void btnBebidas_Click(object sender, EventArgs e)
        {
            List<Produto> produtosFiltrados = ListarProdutosPorCategoria(2);
            listarProdutos(produtosFiltrados);
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            listarProdutos(produtos);
        }

        private void btnLanches_Click(object sender, EventArgs e)
        {
            List<Produto> produtosFiltrados = ListarProdutosPorCategoria(1);
            listarProdutos(produtosFiltrados);
        }

        private void btnSobremesas_Click(object sender, EventArgs e)
        {
            List<Produto> produtosFiltrados = ListarProdutosPorCategoria(3);
            listarProdutos(produtosFiltrados);
        }

        private void btnAcompanhamentos_Click(object sender, EventArgs e)
        {
            List<Produto> produtosFiltrados = ListarProdutosPorCategoria(4);
            listarProdutos(produtosFiltrados);
        }

        private void btnConfirmarPedido_Click(object sender, EventArgs e)
        {
            Pedido pedido = new Pedido();
            pedido.Itens = new List<ItemPedido>();
            pedido.Status_pedido = "Pendente";
            pedido.Data_pedido = DateTime.Now;

            decimal valorTotal = 0;
            foreach (Produto produto in produtosAdicionados)
            {
                valorTotal += produto.Quantidade * produto.Preco;
                ItemPedido itemPedido = new ItemPedido(0, 0, produto.IdProduto, produto.Quantidade, produto.Preco);
                pedido.Itens.Add(itemPedido);
            }
            pedido.Valor_total = valorTotal;

            PedidoRepository repositorio = new PedidoRepository();
            int idPedido = repositorio.CadastrarPedido(pedido);

            if (idPedido > 0)
            {
                MessageBox.Show("Pedido realizado com sucesso!");
                produtosAdicionados = new List<Produto>();
                atualizarPainelCheckout();
            } 
            else
            {
                MessageBox.Show("Erro!");
            }
        }
    }
}
