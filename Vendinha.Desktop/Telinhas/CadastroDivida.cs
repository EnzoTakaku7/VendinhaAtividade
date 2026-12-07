using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vendinha.Negocio;

namespace Vendinha.Desktop.Telinhas
{
    public partial class CadastroDivida : Form
    {
        private readonly ClienteNegocio? clienteNegocio;
        private readonly DividaNegocio? dividaNegocio;

        public CadastroDivida()
        {
            InitializeComponent();
        }

        public CadastroDivida(ClienteNegocio clienteNegocio, DividaNegocio dividaNegocio) : this()
        {
            this.clienteNegocio = clienteNegocio;
            this.dividaNegocio = dividaNegocio;

            CarregarClientes();
        }

        public void CarregarClientes()
        {
            if (clienteNegocio == null) { return; }
            try
            {
                var clientes = clienteNegocio.Consultar();
                cmbClientes.DataSource = clientes;
                cmbClientes.DisplayMember = "NomeCompleto";
                cmbClientes.ValueMember = "Id";
                cmbClientes.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao carregar os clientes:\n" + ex.Message);
            }
        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (dividaNegocio == null) { return; }

            if (cmbClientes.SelectedItem is not Cliente cliente) { MessageBox.Show("Selecione um cliente."); return; }

            if (!decimal.TryParse(txtValor.Text, out decimal valor))
            {
                MessageBox.Show("Valor inválido.");
                return;
            }

            Divida divida = new Divida(cliente.Id, valor);

            try
            {
                if (dividaNegocio.Criar(divida, out var erros))
                {
                    MessageBox.Show("Dívida cadastrada com sucesso.");
                    txtValor.Clear();
                    cmbClientes.SelectedIndex = -1;
                }
                else
                {
                    string mensagens = "";
                    foreach (var erro in erros)
                    {
                        mensagens += erro.ErrorMessage + "\n";
                    }
                    MessageBox.Show(mensagens);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao cadastrar a dívida:\n" + ex.Message);
            }
        }
    }
}
