using backTotemAutoatendimento.Models.DTO;
using MySqlConnector;

namespace backTotemAutoatendimento.Repository
{
    public class ProdutoRepository
    {
        public List<Produto> Listar()
        {
            var produtos = new List<Produto>();

            MySqlDataReader leitor = Banco.ExecutarConsulta(
                @"
                    SELECT id_produto, nome, descricao, preco, imagem, id_categoria
                    FROM produto
                    ORDER BY nome
                "
            );

            while (leitor.Read())
            {
                produtos.Add(new Produto
                {
                    IdProduto = Convert.ToInt32(leitor["id_produto"]),
                    Nome = Convert.ToString(leitor["nome"]),
                    Descricao = Convert.ToString(leitor["descricao"]),
                    Preco = Convert.ToDecimal(leitor["preco"]),
                    Imagem = Convert.ToString(leitor["imagem"]),
                    IdCategoria = Convert.ToInt32(leitor["id_categoria"])
                });
            }

            return produtos;
        }
    }
}
