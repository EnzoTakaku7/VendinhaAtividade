using System.ComponentModel.DataAnnotations;
using System.Data;
using Vendinha.Dados;
using Vendinha.Dados.Conexao;

namespace Vendinha.Negocio
{
    public class DividaNegocio
    {
        private readonly DividaDados dados;

        public DividaNegocio(string connectionString)
        {
            dados = new DividaDados(new ConexaoPostgres(connectionString));
        }

        public bool Validar(Divida divida, out List<ValidationResult> erros)
        {
            erros = new List<ValidationResult>();

            if (divida.ClienteId <= 0)
            {
                erros.Add(new ValidationResult("O cliente informado é inválido."));
            }
            else if (!dados.ClienteExiste(divida.ClienteId))
            {
                erros.Add(new ValidationResult("O cliente informado não existe no banco."));
            }
            else if (dados.PossuiDividaAberta(divida.ClienteId))
            {
                erros.Add(new ValidationResult("Este cliente já possui uma dívida em aberto."));
            }

            if (divida.Valor <= 0) { erros.Add(new ValidationResult("O valor da dívida deve ser maior que zero.")); }

            if (divida.Valor > 99999999.99m) { erros.Add(new ValidationResult("O valor da dívida é muito alto.")); }

            if (decimal.Round(divida.Valor, 2) != divida.Valor) { erros.Add(new ValidationResult("O valor deve ter no máximo duas casas decimais.")); }

            return erros.Count == 0;
        }

        public bool Criar(Divida divida, out List<ValidationResult> erros)
        {
            if (!Validar(divida, out erros)) { return false; }

            dados.Cadastrar(divida.ClienteId, divida.Valor);
            return true;
        }

        public List<Divida> ConsultarPorCliente(int clienteId)
        {
            DataTable tabela = dados.ConsultarPorCliente(clienteId);
            var dividas = new List<Divida>();

            foreach (DataRow linha in tabela.Rows)
            {
                var divida = new Divida((int)linha["cliente_id"], (decimal)linha["valor"]);

                divida.Id = (int)linha["id"];
                divida.Paga = (bool)linha["paga"];
                divida.DataCriacao = (DateTime)linha["data_criacao"];

                if (linha["data_pagamento"] != DBNull.Value)
                {
                    divida.DataPagamento = (DateTime)linha["data_pagamento"];
                }

                dividas.Add(divida);
            }

            return dividas;
        }

        public bool MarcarComoPaga(int dividaId, int clienteId)
        {
            if (dividaId <= 0 || clienteId <= 0) { return false; }

            return dados.MarcarComoPaga(dividaId, clienteId);
        }
    }
}