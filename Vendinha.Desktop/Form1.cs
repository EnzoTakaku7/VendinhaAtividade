using System.Security.Cryptography.X509Certificates;
using Vendinha.Negocio;
using Vendinha.Desktop.Telinhas;

namespace Vendinha.Desktop
{
    public partial class Form1 : Form
    {
        private readonly ClienteNegocio? clienteNegocio;
        private readonly DividaNegocio? dividaNegocio;

        public Form1()
        {
            InitializeComponent();
        }

        public Form1(ClienteNegocio clienteNegocio) : this() { this.clienteNegocio = clienteNegocio; }
        public Form1(ClienteNegocio clienteNegocio, DividaNegocio dividaNegocio) : this(clienteNegocio) { this.dividaNegocio = dividaNegocio; }

        public void btnCadastro_Click(object sender, EventArgs e)
        {
            if (clienteNegocio == null) { MessageBox.Show("Serviço de cliente não disponível."); return; }

            var cadastro = new CadastroClientela(clienteNegocio);
            cadastro.ShowDialog(this);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAbrirListagem_Click(object sender, EventArgs e)
        {
            if (clienteNegocio == null) { MessageBox.Show("Serviço de cliente não disponível."); return; }

            var listagem = new ListarClientela(clienteNegocio);
            listagem.ShowDialog(this);
        }

        private void btnCadastrarDivida_Click(object sender, EventArgs e)
        {
            if (clienteNegocio == null || dividaNegocio == null) { return; }

            var tela = new CadastroDivida(clienteNegocio, dividaNegocio);
            tela.ShowDialog(this);
        }

        private void btnListarDividas_Click(object sender, EventArgs e)
        {
            if (clienteNegocio == null || dividaNegocio == null) { return; }

            var tela = new ListarDividas(clienteNegocio, dividaNegocio);
            tela.ShowDialog(this);
        }
    }
}
