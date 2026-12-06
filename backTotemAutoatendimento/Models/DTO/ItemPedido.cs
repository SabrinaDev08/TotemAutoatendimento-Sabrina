using System;
using System.Collections.Generic;
using System.Text;

namespace backTotemAutoatendimento.Models.DTO
{
    public class ItemPedido
    {
        private int _idItem;
        private int _idPedido;
        private int _idProduto;
        private int _quantidade;
        private decimal _preco_unitario;

        public ItemPedido()
        {

        }

        public ItemPedido(int idItem, int idPedido, int idProduto, int quantidade, decimal preco_unitario) : this()
        {
            IdItem = idItem;
            IdPedido = idPedido;
            IdProduto = idProduto;
            Quantidade = quantidade;
            Preco_unitario = preco_unitario;
        }

        public int IdItem { get => _idItem; set => _idItem = value; }
        public int IdPedido { get => _idPedido; set => _idPedido = value; }
        public int IdProduto { get => _idProduto; set => _idProduto = value; }
        public int Quantidade { get => _quantidade; set => _quantidade = value; }
        public decimal Preco_unitario { get => _preco_unitario; set => _preco_unitario = value; }
    }
}
