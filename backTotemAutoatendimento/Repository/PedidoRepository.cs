using backTotemAutoatendimento.Models.DTO;

namespace backTotemAutoatendimento.Repository
{
    public class PedidoRepository
    {
        public int CadastrarPedido(Pedido pedido)
        {
            int idPedido = Banco.ExecutarComando($"INSERT INTO pedido(data_pedido, valor_total, status_pedido) VALUES (CURRENT_TIMESTAMP, {pedido.Valor_total.ToString().Replace(",", ".")}, \"{pedido.Status_pedido}\")");

            foreach (ItemPedido item in pedido.Itens)
            {
                Banco.ExecutarComando($"INSERT INTO item_pedido(id_pedido, id_produto, quantidade, preco_unitario) VALUES ({idPedido}, {item.IdProduto}, {item.Quantidade}, {item.Preco_unitario.ToString().Replace(",", ".")})");
            }

            return idPedido;
        }
    }
}
