using AskMyBase.Core;
using AskMyBase.Ui;
using AskMyBase.Ui.Forms;

namespace AskMyBase
{
    internal static class Program
    {
        /// <summary>Ponto de entrada do AskMyBase.</summary>
        [STAThread]
        private static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();

            // Diagnostico executavel: roda em pasta temporaria e nao abre janelas.
            if (args.Contains("--selftest", StringComparer.OrdinalIgnoreCase))
            {
                var home = Path.Combine(Path.GetTempPath(), "askmybase-selftest");
                Environment.SetEnvironmentVariable("ASKMYBASE_HOME", home);

                UiTheme.Initialize();

                try
                {
                    SQLitePCL.Batteries_V2.Init();
                }
                catch (Exception ex)
                {
                    AppPaths.Log("Falha ao inicializar o SQLite: " + ex);
                }

                Environment.ExitCode = SelfTest.Run(Path.Combine(home, "selftest-report.txt"));
                return;
            }

            // O tema global (Krypton) precisa existir antes de qualquer controle ser criado.
            UiTheme.Initialize();
            AppPaths.EnsureCreated();

            try
            {
                // Necessario para o bundle do SQLCipher (SQLitePCLRaw).
                SQLitePCL.Batteries_V2.Init();
            }
            catch (Exception ex)
            {
                AppPaths.Log("Falha ao inicializar o SQLite: " + ex);
            }

            try
            {
                // A janela principal abre primeiro. Todo o trabalho pesado (abrir o cofre
                // e ler os dados) roda em segundo plano, com a janela de espera visivel
                // (ver ConnectionsForm.StartupAsync), ja com o loop de mensagens ativo.
                using var mainForm = new ConnectionsForm();
                Application.Run(mainForm);
            }
            catch (Exception ex)
            {
                AppPaths.Log("Erro fatal: " + ex);

                MessageBox.Show(
                    "Nao foi possivel iniciar o AskMyBase." + Environment.NewLine + Environment.NewLine + ex.Message,
                    AppConstants.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
