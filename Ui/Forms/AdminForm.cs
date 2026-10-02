using System.Diagnostics;
using AskMyBase.Core;
using AskMyBase.Data;
using AskMyBase.Services;
using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>
/// Administração: informações do banco local (SQLite), aparência (paleta Krypton)
/// e dados gerais da aplicação.
/// </summary>
public partial class AdminForm : AppForm
{
    private sealed class CountRow
    {
        public string Tabela { get; set; } = string.Empty;
        public string Registros { get; set; } = string.Empty;
    }

    private static readonly (string Label, PaletteMode Mode)[] Palettes =
    {
        ("Microsoft 365 (azul)", PaletteMode.Microsoft365Blue),
        ("Material claro", PaletteMode.MaterialLight),
        ("Office 2010 (azul)", PaletteMode.Office2010Blue),
        ("Sparkle (azul)", PaletteMode.SparkleBlue)
    };

    public AdminForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        LoadPaletteOptions();
        LoadSecurityInfo();
        LoadCompanyInfo();
        LoadAboutInfo();

        // A leitura das informacoes do banco roda em segundo plano, com a janela de espera.
        _ = LoadStorageAsync();
    }

    // ---------------- Aba Banco local ----------------

    private void LoadStorageInfo() => _ = LoadStorageAsync();

    /// <summary>Le os dados do banco local em segundo plano e preenche a aba.</summary>
    private async Task LoadStorageAsync()
    {
        try
        {
            var counts = await UiTheme.RunBusyAsync(this, "Lendo as informações do banco...", ReadCounts);

            txtStorage.Text = BuildStorageText();
            gridCounts.DataSource = counts;

            SetStorageStatus("Informações atualizadas.", UiTheme.Muted);
        }
        catch (Exception ex)
        {
            SetStorageStatus("Falha ao ler as informações: " + ex.Message, UiTheme.Danger);
        }
    }

    /// <summary>Texto com os caminhos do cofre e as instrucoes de backup/recuperacao.</summary>
    private static string BuildStorageText()
    {
        var lines = new List<string>
        {
            $"Pasta de dados   : {AppPaths.Root}",
            $"Banco (SQLite)   : {AppPaths.DatabaseFile}",
            $"Tamanho          : {FormatSize(FileSize(AppPaths.DatabaseFile))}",
            $"Arquivo de senha : {AppPaths.MasterFile}",
            $"Log              : {AppPaths.LogFile}",
            $"Exportações      : {AppPaths.ExportFolder}",
            string.Empty,
            "O banco é criptografado (SQLCipher) e só abre com a senha mestra que o protege.",
            string.Empty,
            "Backup: o botão \"Fazer backup do banco\" grava uma cópia do arquivo askmybase.db no local escolhido.",
            string.Empty,
            "Como recuperar o backup",
            "1. Feche o AskMyBase por completo.",
            $"2. Abra a pasta de dados e renomeie o banco atual ({Path.GetFileName(AppPaths.DatabaseFile)}) para guardá-lo como cópia de segurança (ex.: askmybase-atual.db).",
            $"3. Copie o arquivo de backup para a pasta de dados e renomeie-o para {Path.GetFileName(AppPaths.DatabaseFile)}.",
            "4. Abra o AskMyBase novamente e informe a senha mestra usada quando o backup foi criado.",
            string.Empty,
            "Importante",
            $"- A chave do banco é derivada da senha mestra junto com o arquivo de senha ({Path.GetFileName(AppPaths.MasterFile)}).",
            "  Se a senha mestra foi trocada depois do backup, restaure também o arquivo de senha da mesma data; caso contrário o banco restaurado não abre.",
            "- Ao mover os dados para outro computador, leve junto o arquivo de senha, além do banco.",
            "- Esqueceu a senha mestra? Sem ela o banco não abre e os dados não podem ser recuperados: não há como recuperar a senha. Guarde-a em local seguro."
        };

        return string.Join(Environment.NewLine, lines);
    }

    /// <summary>Le a quantidade de registros de cada tabela do cofre (roda em segundo plano).</summary>
    private static List<CountRow> ReadCounts() => new()
    {
        new() { Tabela = "Conexões", Registros = Count("Connections").ToString() },
        new() { Tabela = "Regras", Registros = Count("Rules").ToString() },
        new() { Tabela = "Perguntas", Registros = Count("Questions").ToString() },
        new() { Tabela = "Provedores de IA", Registros = Count("AiProviders").ToString() },
        new() { Tabela = "Catálogo de modelos", Registros = Count("ModelCatalog").ToString() },
        new() { Tabela = "Execuções de análise", Registros = Count("AnalysisRuns").ToString() }
    };

    private static int Count(string table)
    {
        using var context = AppServices.Current.Database.CreateContext();

        return table switch
        {
            "Connections" => context.Connections.Count(),
            "Rules" => context.Rules.Count(),
            "Questions" => context.Questions.Count(),
            "AiProviders" => context.AiProviders.Count(),
            "ModelCatalog" => context.ModelCatalog.Count(),
            "AnalysisRuns" => context.AnalysisRuns.Count(),
            _ => 0
        };
    }

    private static long FileSize(string path)
        => File.Exists(path) ? new FileInfo(path).Length : 0;

    private static string FormatSize(long bytes) => bytes switch
    {
        <= 0 => "arquivo ainda não criado",
        < 1024 => $"{bytes} bytes",
        < 1024 * 1024 => $"{bytes / 1024.0:N1} KB",
        _ => $"{bytes / (1024.0 * 1024.0):N2} MB"
    };

    private void OnRefresh(object? sender, EventArgs e) => LoadStorageInfo();

    private void OnOpenDataFolder(object? sender, EventArgs e) => OpenFolder(AppPaths.Root);

    private void OnOpenExports(object? sender, EventArgs e) => OpenFolder(AppPaths.ExportFolder);

    private void OpenFolder(string folder)
    {
        try
        {
            Directory.CreateDirectory(folder);
            Process.Start(new ProcessStartInfo { FileName = folder, UseShellExecute = true });
            SetStorageStatus("Pasta aberta: " + folder, UiTheme.Muted);
        }
        catch (Exception ex)
        {
            SetStorageStatus("Falha ao abrir a pasta: " + ex.Message, UiTheme.Danger);
        }
    }

    private void OnBackup(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Banco SQLite (*.db)|*.db|Todos os arquivos (*.*)|*.*",
            FileName = $"askmybase-backup-{DateTime.Now:yyyyMMdd-HHmm}.db"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            File.Copy(AppPaths.DatabaseFile, dialog.FileName, overwrite: true);
            SetStorageStatus("Backup criado em " + dialog.FileName, UiTheme.Success);
        }
        catch (Exception ex)
        {
            SetStorageStatus("Falha ao criar o backup: " + ex.Message, UiTheme.Danger);
        }
    }

    // ---------------- Aba Aparência ----------------

    private void LoadPaletteOptions()
    {
        cboPalette.Items.Clear();

        foreach (var (label, _) in Palettes)
            cboPalette.Items.Add(label);

        var current = Array.FindIndex(Palettes, p => p.Mode == UiTheme.PaletteMode);
        cboPalette.SelectedIndex = current >= 0 ? current : 0;

        SetPaletteStatus($"Paleta atual: {Palettes[Math.Max(current, 0)].Label}.", UiTheme.Muted);
    }

    private void OnApplyPalette(object? sender, EventArgs e)
    {
        if (cboPalette.SelectedIndex < 0 || cboPalette.SelectedIndex >= Palettes.Length)
            return;

        var (label, mode) = Palettes[cboPalette.SelectedIndex];
        UiTheme.SwitchPalette(mode);
        SetPaletteStatus($"Paleta aplicada: {label}.", UiTheme.Success);
    }

    // ---------------- Aba Empresa ----------------

    private void LoadCompanyInfo()
    {
        var company = AppServices.Current.Company.Load();

        txtCompanyName.Text = company.Name;
        ShowLogo(company.LogoPath);

        SetCompanyStatus(company.HasLogo
                ? "Logo e nome configurados para os relatórios em PDF."
                : "Sem logo definido: o relatório imprime apenas o nome.",
            UiTheme.Muted);
    }

    private void ShowLogo(string? path)
    {
        var previous = picLogo.Image;
        picLogo.Image = null;
        previous?.Dispose();

        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            return;

        try
        {
            // Le os bytes para nao manter o arquivo travado em disco.
            using var stream = new MemoryStream(File.ReadAllBytes(path));
            picLogo.Image = Image.FromStream(stream);
        }
        catch (Exception ex)
        {
            SetCompanyStatus("Falha ao carregar o logo: " + ex.Message, UiTheme.Danger);
        }
    }

    private void OnPickLogo(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Escolher logo",
            Filter = "Imagens (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|Todos os arquivos (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var stored = AppServices.Current.Company.SaveLogo(dialog.FileName);
            ShowLogo(stored);
            SetCompanyStatus("Logo salvo. Clique em Salvar para gravar também o nome.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            SetCompanyStatus("Falha ao salvar o logo: " + ex.Message, UiTheme.Danger);
        }
    }

    private void OnClearLogo(object? sender, EventArgs e)
    {
        try
        {
            AppServices.Current.Company.ClearLogo();
            ShowLogo(null);
            SetCompanyStatus("Logo removido: o relatório imprime apenas o nome.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            SetCompanyStatus("Falha ao remover o logo: " + ex.Message, UiTheme.Danger);
        }
    }

    private void OnSaveCompany(object? sender, EventArgs e)
    {
        try
        {
            AppServices.Current.Company.SaveName(txtCompanyName.Text);
            SetCompanyStatus("Nome da empresa salvo.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            SetCompanyStatus("Falha ao salvar o nome: " + ex.Message, UiTheme.Danger);
        }
    }

    private void SetCompanyStatus(string message, Color color)
    {
        lblCompanyStatus.Text = message;
        lblCompanyStatus.Values.Text = message;
        lblCompanyStatus.StateCommon.ShortText.Color1 = color;
    }

    // ---------------- Aba Sobre ----------------

    private void LoadAboutInfo()
    {
        txtAbout.Text = string.Join(Environment.NewLine,
            $"{AppConstants.AppName} {AppConstants.Version}",
            string.Empty,
            "Aplicação desktop para conectar a múltiplos bancos de dados (MySQL/MariaDB, PostgreSQL,",
            "SQL Server, MongoDB e Firebase/Firestore), ler a estrutura, gerar regras a partir da",
            "estrutura e do código-fonte e executar análises de dados com IA (Claude Code, ChatGPT e DeepSeek).",
            string.Empty,
            "Os dados locais (conexões, regras, perguntas, chaves e histórico) ficam em um banco SQLite",
            "criptografado com SQLCipher, protegido pela senha mestra.",
            string.Empty,
            $"Pasta de dados : {AppPaths.Root}",
            $"Banco          : {AppPaths.DatabaseFile}",
            $"Log            : {AppPaths.LogFile}",
            $"Exportações    : {AppPaths.ExportFolder}");
    }

    // ---------------- Aba Segurança ----------------

    private void LoadSecurityInfo()
    {
        chkRemember.Checked = CredentialStore.HasSaved;

        SetSecurityStatus(CredentialStore.HasSaved
                ? "A senha mestra está lembrada neste computador."
                : "A senha mestra será pedida a cada abertura da aplicação.",
            UiTheme.Muted);
    }

    private void OnApplyRemember(object? sender, EventArgs e)
    {
        if (!chkRemember.Checked)
        {
            CredentialStore.Clear();
            SetSecurityStatus("A senha mestra não será mais lembrada neste computador.", UiTheme.Success);
            return;
        }

        if (CredentialStore.HasSaved)
        {
            SetSecurityStatus("A senha mestra já está lembrada neste computador.", UiTheme.Muted);
            return;
        }

        // Confirma a senha atual antes de guardá-la.
        using var dialog = new MasterPasswordForm(MasterPasswordMode.Unlock);

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            chkRemember.Checked = false;
            return;
        }

        try
        {
            CredentialStore.Save(dialog.DatabaseKey);
            SetSecurityStatus("Senha mestra lembrada neste computador.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            chkRemember.Checked = false;
            SetSecurityStatus("Falha ao lembrar a senha: " + ex.Message, UiTheme.Danger);
        }
    }

    private void OnChangePassword(object? sender, EventArgs e)
    {
        using var dialog = new MasterPasswordForm(MasterPasswordMode.Change);

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            // O banco passou a usar a nova chave: recria os serviços da aplicação.
            AppServices.Initialize(dialog.DatabaseKey);

            if (CredentialStore.HasSaved)
                CredentialStore.Save(dialog.DatabaseKey);

            SetSecurityStatus("Senha mestra alterada com sucesso.", UiTheme.Success);
            UiTheme.Info(this, "Senha mestra alterada. O banco local foi reencriptado com a nova chave.");
        }
        catch (Exception ex)
        {
            SetSecurityStatus("A senha foi alterada, mas falhou ao recarregar os dados: " + ex.Message, UiTheme.Danger);
        }
    }

    private void SetSecurityStatus(string message, Color color)
    {
        lblSecurityStatus.Text = message;
        lblSecurityStatus.Values.Text = message;
        lblSecurityStatus.StateCommon.ShortText.Color1 = color;
    }

    // ---------------- Barra de status ----------------

    private void SetStorageStatus(string message, Color color)
    {
        lblStorageStatus.Text = message;
        lblStorageStatus.Values.Text = message;
        lblStorageStatus.StateCommon.ShortText.Color1 = color;
    }

    private void SetPaletteStatus(string message, Color color)
    {
        lblPaletteStatus.Text = message;
        lblPaletteStatus.Values.Text = message;
        lblPaletteStatus.StateCommon.ShortText.Color1 = color;
    }
}
