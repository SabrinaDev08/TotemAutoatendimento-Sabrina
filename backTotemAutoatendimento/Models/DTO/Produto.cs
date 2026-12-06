using System;
using System.Collections.Generic;
using System.Text;

namespace backTotemAutoatendimento.Models.DTO
{
    public class Produto
    {
        private int _idProduto;
        private string _nome;
        private string _descricao;
        private decimal _preco;
        private string _imagem;
        private int _idCategoria;
        private int _quantidade;


        public Produto()
        {
        }

        public Produto(int idProduto, string nome, string descricao, decimal preco, string imagem, int idCategoria) : this()
        {
            IdProduto = idProduto;
            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            Imagem = imagem;
            IdCategoria = idCategoria;
        }

        public int IdProduto { get => _idProduto; set => _idProduto = value; }
        public string Nome { get => _nome; set => _nome = value; }
        public string Descricao { get => _descricao; set => _descricao = value; }
        public decimal Preco { get => _preco; set => _preco = value; }
        public string Imagem { get => _imagem; set => _imagem = value; }
        public int IdCategoria { get => _idCategoria; set => _idCategoria = value; }
        public int Quantidade { get => _quantidade; set => _quantidade = value; }
    }
}
