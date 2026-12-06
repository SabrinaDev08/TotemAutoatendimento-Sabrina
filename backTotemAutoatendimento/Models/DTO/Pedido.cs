using System;
using System.Collections.Generic;
using System.Text;

namespace backTotemAutoatendimento.Models.DTO
{
    public class Pedido
    {
        private int _idPedido;
        private DateTime _data_pedido;
        private decimal _valor_total;
        private string _status_pedido;
        private List<ItemPedido> itens;

        public Pedido()
        {
        }

        public Pedido(int idPedido, DateTime data_pedido, decimal valor_total, string status_pedido) : this()
        {
            IdPedido = idPedido;
            Data_pedido = data_pedido;
            Valor_total = valor_total;
            Status_pedido = status_pedido;
        }

        public Pedido(int idPedido, DateTime data_pedido, decimal valor_total, string status_pedido, List<ItemPedido> itens) : this(idPedido, data_pedido, valor_total, status_pedido)
        {
            Itens = itens;
        }

        public int IdPedido { get => _idPedido; set => _idPedido = value; }
        public DateTime Data_pedido { get => _data_pedido; set => _data_pedido = value; }
        public decimal Valor_total { get => _valor_total; set => _valor_total = value; }
        public string Status_pedido { get => _status_pedido; set => _status_pedido = value; }
        public List<ItemPedido> Itens { get => itens; set => itens = value; }
    }
}
