using AskMyBase.Core;
using AskMyBase.Services;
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
                // A janela principal abre primeiro; sobre ela surge a tela modal da senha.
                using var mainForm = new ConnectionsForm();
                mainForm.Show();
                mainForm.Activate();

                if (!Unlock(mainForm))
                {
                    mainForm.Close();
                    return;
                }

                // A carga entra na fila e roda assim que o loop de mensagens iniciar.
                // Sem isso a janela de espera nao era desenhada: InitializeData abria
                // a janela antes de Application.Run, quando ainda nao havia loop.
                mainForm.BeginInvoke((Action)mainForm.InitializeData);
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

        /// <summary>
        /// Desbloqueia o cofre: usa a senha lembrada quando existir; caso contrario
        /// abre a tela modal de senha mestra sobre a janela principal.
        /// </summary>
        private static bool Unlock(IWin32Window owner)
        {
            if (CredentialStore.TryLoad(out var savedKey))
            {
                try
                {
                    AppServices.Initialize(savedKey);
                    return true;
                }
                catch (Exception ex)
                {
                    // Senha lembrada invalida (banco recriado, outro usuario, etc.).
                    AppPaths.Log("Senha lembrada invalida: " + ex.Message);
                    CredentialStore.Clear();
                }
            }

            using var passwordForm = new MasterPasswordForm();

            if (passwordForm.ShowDialog(owner) != DialogResult.OK)
                return false;

            AppServices.Initialize(passwordForm.DatabaseKey);

            if (passwordForm.RememberPassword)
                CredentialStore.Save(passwordForm.DatabaseKey);
            else
                CredentialStore.Clear();

            return true;
        }
    }
}
