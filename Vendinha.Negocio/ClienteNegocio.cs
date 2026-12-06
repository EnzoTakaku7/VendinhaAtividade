using System.ComponentModel.DataAnnotations;
using System.Data;
using Vendinha.Dados;
using Vendinha.Dados.Conexao;

namespace Vendinha.Negocio
{
    public class ClienteNegocio
    {
        private readonly ClienteDados dados;

        public ClienteNegocio(string connectionString)
        {
            dados = new ClienteDados(new ConexaoPostgres(connectionString));
        }

        public void TestarConexao()
        {
            dados.TestarConexao();
        }

        public bool Validar(Cliente cliente, out List<ValidationResult> erros)
        {
            var contexto = new ValidationContext(cliente);

            erros = new List<ValidationResult>();

            var valido = Validator.TryValidateObject(cliente, contexto, erros, true);

            if (cliente.Idade < 18 || cliente.Idade > 120)
            {
                erros.Add(new ValidationResult("A idade do cliente deve estar entre 18 e 120 anos."));
                valido = false;
            }

            if (!CPFValidado(cliente.CPF))
            {
                erros.Add(new ValidationResult("O CPF é inválido."));
                valido = false;
            }
            else if (dados.ExisteCpf(cliente.CPF, cliente.Id))
            {
                erros.Add(new ValidationResult("Já existe um cliente com esse CPF."));
                valido = false;
            }

            return valido;
        }

        private bool CPFValidado(string cpf)
        {
            if (string.IsNullOrEmpty(cpf) || cpf.Length != 11)
            {
                return false;
            }

            for (int i = 0; i < 11; i++)
            {
                if (cpf[i] < '0' || cpf[i] > '9')
                {
                    return false;
                }
            }

            bool Igual = true;
            for (int i = 1; i < 11 && Igual; i++)
            {
                if (cpf[i] != cpf[0])
                {
                    Igual = false;
                    break;
                }
            }
            if (Igual) { return false; }

            int soma = 0;
            for (int i = 0; i < 9; i++)
            {
                soma += (cpf[i] - '0') * (10 - i);
            }
            int resto = soma % 11;

            int digito1 = 0;
            if (resto >= 2)
            {
                digito1 = 11 - resto;
            }

            if (digito1 != (cpf[9] - '0'))
            {
                return false;
            }

            soma = 0;
            for (int i = 0; i < 10; i++)
            {
                soma += (cpf[i] - '0') * (11 - i);
            }
            resto = soma % 11;

            int digito2 = 0;
            if (resto >= 2)
            {
                digito2 = 11 - resto;
            }

            return digito2 == (cpf[10] - '0');
        }

        public bool Criar(Cliente cliente, out List<ValidationResult> erros)
        {
            if (!Validar(cliente, out erros)) { return false; }

            dados.Cadastrar(cliente.NomeCompleto, cliente.CPF, cliente.DataNascimento, cliente.Email);
            return true;
        }

        public List<Cliente> Consultar()
        {
            DataTable tabela = dados.Consultar();
            var clientes = new List<Cliente>();

            foreach (DataRow linha in tabela.Rows)
            {
                clientes.Add(ConverterCliente(linha));
            }

            return clientes;
        }

        public List<Cliente> ConsultarPaginando(string pesquisa, int pagina)
        {
            DataTable tabela = dados.ConsultarPaginado(pesquisa, pagina);
            var clientes = new List<Cliente>();

            foreach (DataRow linha in tabela.Rows)
            {
                var cliente = ConverterCliente(linha);
                cliente.TotalDividaAberta = (decimal)linha["total_divida_aberta"];
                clientes.Add(cliente);
            }

            return clientes;
        }

        private Cliente ConverterCliente(DataRow linha)
        {
            var cliente = new Cliente(
                (string)linha["nome_completo"],
                (string)linha["cpf"],
                                ((DateOnly)linha["data_nascimento"]).ToDateTime(TimeOnly.MinValue)
            );

            cliente.Id = (int)linha["id"];

            if (linha["email"] != DBNull.Value)
            {
                cliente.Email = (string)linha["email"];
            }

            return cliente;
        }

        public int ContarClientes(string pesquisa)
        {
            return dados.ContarClientes(pesquisa);
        }

        public bool Atualizar(Cliente cliente, out List<ValidationResult> erros)
        {
            if (!Validar(cliente, out erros)) { return false; }

            if (cliente.Id <= 0)
            {
                erros.Add(new ValidationResult("O cliente informado é inválido."));
                return false;
            }

            if (dados.Atualizar(cliente.Id, cliente.NomeCompleto, cliente.CPF, cliente.DataNascimento, cliente.Email)) { return true; }

            erros.Add(new ValidationResult("Cliente não encontrado."));
            return false;
        }

        public bool Excluir(int clienteId, out List<ValidationResult> erros)
        {
            erros = new List<ValidationResult>();

            if (clienteId <= 0)
            {
                erros.Add(new ValidationResult("O cliente informado é inválido."));
                return false;
            }

            if (dados.PossuiDividas(clienteId))
            {
                erros.Add(new ValidationResult("Não é possível excluir este cliente pois ele possui dívidas registradas."));
                return false;
            }

            if (dados.Excluir(clienteId)) { return true; }

            erros.Add(new ValidationResult("Cliente não encontrado."));
            return false;
        }
    }
}