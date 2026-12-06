using Microsoft.Extensions.Configuration;
using Vendinha.Negocio;

namespace Vendinha.Desktop
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            IConfiguration configuracao = new ConfigurationBuilder()
                .AddUserSecrets<Vendinha.Desktop.Form1>()
                .Build();

            string? connectionString =
                configuracao.GetConnectionString("Vendinha");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                MessageBox.Show("String de conexao nao encontrada");
                return;
            }

            ClienteNegocio clienteNegocio;
            DividaNegocio dividaNegocio;
            try
            {
                clienteNegocio = new ClienteNegocio(connectionString);
                clienteNegocio.TestarConexao();

                dividaNegocio = new DividaNegocio(connectionString);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                   $"Nao foi possivel conectar ao banco:\n{ex.Message}",
                   "Erro de conexao",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);

                return;
            }

            Application.Run(new Form1(clienteNegocio, dividaNegocio));
        }
    }
}