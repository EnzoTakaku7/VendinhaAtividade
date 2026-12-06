using System.Data;
using Npgsql;
using Vendinha.Dados.Conexao;

namespace Vendinha.Dados
{
    public class ClienteDados
    {
        private readonly ConexaoPostgres _conexaoPostgres;

        public ClienteDados(ConexaoPostgres conexaoPostgres)
        {
            _conexaoPostgres = conexaoPostgres;
        }

        public void TestarConexao()
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();
        }

        public void Cadastrar(string nome, string cpf, DateTime nascimento, string? email)
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"
                INSERT INTO cliente
                    (nome_completo, cpf, data_nascimento, email)
                VALUES
                    (@nome, @cpf, @nascimento, @email);
            ";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("@nome", nome);
            comando.Parameters.AddWithValue("@cpf", cpf);
            comando.Parameters.AddWithValue("@nascimento", nascimento);
            comando.Parameters.AddWithValue("@email", (object?)email ?? DBNull.Value);

            comando.ExecuteNonQuery();
        }

        public DataTable Consultar()
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"SELECT id, nome_completo, cpf, data_nascimento, email FROM cliente ORDER BY nome_completo";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
            using NpgsqlDataReader leitor = comando.ExecuteReader();

            DataTable tabela = new DataTable();
            tabela.Load(leitor);
            return tabela;
        }

        public DataTable ConsultarPaginado(string pesquisa, int pagina)
        {
            if (pagina < 1) { pagina = 1; }
            int offset = (pagina - 1) * 10;

            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"
            SELECT c.id, c.nome_completo, c.cpf, c.data_nascimento, c.email,
            COALESCE(SUM(d.valor), 0) AS total_divida_aberta
            FROM cliente c
            LEFT JOIN divida d ON d.cliente_id = c.id AND d.paga = FALSE
            WHERE POSITION(LOWER(@pesquisa) IN LOWER(c.nome_completo)) > 0
            GROUP BY c.id
            ORDER BY total_divida_aberta DESC, c.nome_completo, c.id
            LIMIT 10 OFFSET @offset";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@pesquisa", pesquisa ?? "");
            comando.Parameters.AddWithValue("@offset", offset);
            using NpgsqlDataReader leitor = comando.ExecuteReader();

            DataTable tabela = new DataTable();
            tabela.Load(leitor);
            return tabela;
        }

        public int ContarClientes(string pesquisa)
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"SELECT COUNT(*) FROM cliente WHERE POSITION(LOWER(@pesquisa) IN LOWER(nome_completo)) > 0";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@pesquisa", pesquisa ?? "");

            return Convert.ToInt32(comando.ExecuteScalar());
        }

        public bool Atualizar(int id, string nome, string cpf, DateTime nascimento, string? email)
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"UPDATE cliente SET nome_completo = @nome, cpf = @cpf, data_nascimento = @nascimento, email = @email WHERE id = @id";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("@id", id);
            comando.Parameters.AddWithValue("@nome", nome);
            comando.Parameters.AddWithValue("@cpf", cpf);
            comando.Parameters.AddWithValue("@nascimento", nascimento);
            comando.Parameters.AddWithValue("@email", (object?)email ?? DBNull.Value);

            return comando.ExecuteNonQuery() > 0;
        }

        public bool Excluir(int clienteId)
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"DELETE FROM cliente WHERE id = @id";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@id", clienteId);

            return comando.ExecuteNonQuery() > 0;
        }

        public bool ExisteCpf(string cpf, int idIgnorar)
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"SELECT COUNT(*) FROM cliente WHERE cpf = @cpf AND id <> @id";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@cpf", cpf);
            comando.Parameters.AddWithValue("@id", idIgnorar);

            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }

        public bool PossuiDividas(int clienteId)
        {
            using NpgsqlConnection conexao = _conexaoPostgres.ObterConexao();
            conexao.Open();

            string sql = @"SELECT COUNT(*) FROM divida WHERE cliente_id = @clienteId";

            using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@clienteId", clienteId);

            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }
    }
}