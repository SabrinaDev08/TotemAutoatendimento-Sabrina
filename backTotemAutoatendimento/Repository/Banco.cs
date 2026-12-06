using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace backTotemAutoatendimento.Repository
{
    public static class Banco
    {

        // String de conexão para se conectar ao banco de dados
        private static readonly string stringDeConexao = "Server=127.0.0.1;Port=3306;Database=burguer_express;Uid=root;Pwd=;SslMode=None;Connection Timeout=15;";

        public static void TestarConexao()
        {
            using (var connection = new MySqlConnection(stringDeConexao))
            {
                try
                {
                    Console.WriteLine("Tentando conectar ao banco de dados...");

                    connection.Open();

                    Console.WriteLine("Conexão bem sucedida!");

                    using (var command = new MySqlCommand("SELECT VERSION();", connection))
                    {
                        string? version = command.ExecuteScalar()?.ToString();
                        Console.WriteLine($"Versão do Servidor: {version}");
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"Erro ao conectar no banco de dados. {ex.Number}");
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public static int ExecutarComando(string sql)
        {
            using (var conexao = new MySqlConnection(stringDeConexao))
            {
                using (var command = new MySqlCommand(sql, conexao))
                {
                    command.Connection = conexao;

                    try
                    {
                        conexao.Open();
                        int result = command.ExecuteNonQuery();
                        if (sql.ToLower().StartsWith("insert"))
                        {
                            return (int)command.LastInsertedId;
                        }
                        else
                        {
                            return result;
                        }
                    }
                    catch (MySqlException ex)
                    {
                        Console.WriteLine($"Erro de Banco de Dados: {ex.Message}");
                        return -1;
                    }
                }
            }
        }

        public static int ExecutarComandoRetornandoId(MySqlCommand command)
        {
            using (var conexao = new MySqlConnection(stringDeConexao))
            {
                command.Connection = conexao;

                try
                {
                    conexao.Open();

                    object objRetorno = command.ExecuteScalar();

                    if (objRetorno != null && objRetorno != DBNull.Value)
                    {
                        return Convert.ToInt32(objRetorno);
                    }

                    return 0;
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"Erro de Banco de Dados: {ex.Message}");
                    return -1;
                }
            }
        }

        public static MySqlDataReader ExecutarConsulta(string sql)
        {
            var conexao = new MySqlConnection(stringDeConexao);
            using (var command = new MySqlCommand(sql, conexao))
            {
                command.Connection = conexao;

                try
                {
                    conexao.Open();

                    return command.ExecuteReader(CommandBehavior.CloseConnection);
                }
                catch (MySqlException ex)
                {
                    conexao.Dispose();
                    Console.WriteLine($"Erro na leitura do banco de dados: {ex.Message}");

                    throw;
                }
            }
        }
    }
}
