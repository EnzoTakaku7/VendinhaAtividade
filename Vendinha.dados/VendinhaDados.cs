using System.Data;
using Npgsql;
using Vendinha.Dados.Conexao;

namespace Vendinha.Dados
{
    public class DividaDados
    {
        private readonly ConexaoPostgres _conexaoPostgres;

        public DividaDados(ConexaoPostgres conexaoPostgres)
        {
            _conexaoPostgres = conexaoPostgres;
        }

        public void Cadastrar(int clienteId, decimal valor)
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"INSERT INTO divida (cliente_id, valor) VALUES (@clienteId, @valor);";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@clienteId", clienteId);
            comando.Parameters.AddWithValue("@valor", valor);

            comando.ExecuteNonQuery();
        }

        public DataTable ConsultarPorCliente(int clienteId)
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"SELECT id, cliente_id, valor, paga, data_criacao, data_pagamento FROM divida WHERE cliente_id = @clienteId ORDER BY data_criacao DESC, id DESC;";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@clienteId", clienteId);
            using NpgsqlDataReader leitor = comando.ExecuteReader();

            DataTable tabela = new DataTable();
            tabela.Load(leitor);
            return tabela;
        }

        public bool MarcarComoPaga(int dividaId, int clienteId)
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"UPDATE divida SET paga = TRUE, data_pagamento = CURRENT_TIMESTAMP WHERE id = @dividaId AND cliente_id = @clienteId AND paga = FALSE;";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@dividaId", dividaId);
            comando.Parameters.AddWithValue("@clienteId", clienteId);

            return comando.ExecuteNonQuery() > 0;
        }

        public bool ClienteExiste(int clienteId)
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"SELECT COUNT(*) FROM cliente WHERE id = @clienteId;";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@clienteId", clienteId);

            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }

        public bool PossuiDividaAberta(int clienteId)
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"SELECT COUNT(*) FROM divida WHERE cliente_id = @clienteId AND paga = FALSE;";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@clienteId", clienteId);

            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }
    }
}