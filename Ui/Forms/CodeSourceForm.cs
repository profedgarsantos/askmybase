using AskMyBase.Models;
using AskMyBase.Services;
using AskMyBase.Ui;
using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>
/// Janela de código-fonte vinculada a UMA conexão, no modelo do MicroedCB:
/// faixa superior com links globais, conteúdo em abas (Leitura / Ajuda) e os
/// botoes de acao embaixo. Le a pasta do projeto, monta o resumo do codigo e
/// usa a IA escolhida para gerar regras de negocio.
/// </summary>
internal sealed partial class CodeSourceForm : AppForm
{
    private sealed class FileRow
    {
        public string Arquivo { get; set; } = string.Empty;
        public int Caracteres { get; set; }
    }

    private readonly ConnectionProfile _connection;
    private SourceScanResult? _scan;
    private List<AiProviderConfig> _providers = new();

    public CodeSourceForm(ConnectionProfile connection)
    {
        _connection = connection;
        InitializeComponent();

        Text = $"Código-fonte — {connection.Display}";
        txtFolder.Text = connection.SourceFolder;
        gridFiles.DataSource = new List<FileRow>();
        LoadProviders();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        txtHelp.Text =
            "Leitura de código-fonte\r\n\r\n" +
            "Selecione a pasta do projeto que a IA deve analisar. Ao ler a pasta, o AskMyBase " +
            "monta um resumo do código (arquivos e trechos mais relevantes) respeitando os limites " +
            "de arquivos e de caracteres definidos acima.\r\n\r\n" +
            "Esse resumo alimenta as regras de negócio: a IA escolhida interpreta o código e " +
            "cria regras técnicas ligadas a esta conexão, que depois passam a fazer parte do " +
            "contexto enviado à IA nas análises (Perguntas).\r\n\r\n" +
            "Quando a opção \"Usar este código como contexto na análise\" está marcada, o resumo " +
            "lido também é anexado ao prompt das análises desta conexão.\r\n\r\n" +
            "Extensões: lista separada por vírgula (ex.: .cs, .sql, .php). Limite de arquivos e " +
            "limite de caracteres evitam enviar volumes muito grandes para a IA.";
    }

    private void LoadProviders()
    {
        try
        {
            _providers = AppServices.Current.Providers.GetReady();

            cboProvider.Items.Clear();

            foreach (var provider in _providers)
                cboProvider.Items.Add(provider.Display + " — " + provider.ModeDisplay);

            if (cboProvider.Items.Count > 0)
            {
                // Seleciona o provedor padrao definido na tela de Inteligencia Artificial.
                var index = AppServices.Current.Providers.IndexOfDefault(_providers);
                cboProvider.SelectedIndex = index >= 0 ? index : 0;
            }
        }
        catch (Exception ex)
        {
            Notify("Falha ao carregar os provedores: " + ex.Message, UiTheme.Danger);
        }
    }

    private void OnSelectFolderClick(object? sender, EventArgs e) => PickFolder();

    private void OnBrowseClick(object? sender, EventArgs e) => PickFolder();

    private async void OnScanClick(object? sender, EventArgs e) => await ScanAsync();

    private void OnClearClick(object? sender, EventArgs e) => Clear();

    /// <summary>Abre o seletor de pasta e, se confirmado, lê os arquivos.</summary>
    private void PickFolder()
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Selecione a pasta do projeto que a IA deve analisar",
            ShowNewFolderButton = false
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            txtFolder.Text = dialog.SelectedPath;
            _ = ScanAsync();
        }
    }

    private void OnGenerateClick(object? sender, EventArgs e) => GenerateRules();

    private async Task ScanAsync()
    {
        var folder = txtFolder.Text.Trim();

        if (!Directory.Exists(folder))
        {
            Notify("Selecione uma pasta válida.", UiTheme.Danger);
            return;
        }

        var options = new SourceScanOptions
        {
            MaxFiles = (int)numMaxFiles.Value,
            MaxTotalChars = (int)numMaxChars.Value,
            Extensions = txtExtensions.Text
                .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.StartsWith('.') ? e : "." + e)
                .ToList()
        };

        try
        {
            // A leitura da pasta roda em segundo plano: a janela de espera aparece
            // antes do trabalho e a tela continua respondendo durante a leitura.
            var scan = await UiTheme.RunBusyAsync(this, "Lendo os arquivos da pasta...",
                () => SourceCodeScanner.Scan(folder, options));

            _scan = scan;
            AppServices.Current.LastScan = scan;

            ShowScan(scan);

            Notify($"{scan.Summary} Pronto para gerar as regras.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            Notify("Falha ao ler a pasta: " + ex.Message, UiTheme.Danger);
        }
    }

    private void ShowScan(SourceScanResult scan)
    {
        _scan = scan;
        txtFolder.Text = scan.RootFolder;

        gridFiles.DataSource = scan.Files
            .Select(file => new FileRow { Arquivo = file.RelativePath, Caracteres = file.Characters })
            .ToList();

        txtPreview.Text = scan.Digest.Length > 40000
            ? scan.Digest[..40000] + "\n... (prévia truncada)"
            : scan.Digest;
    }

    private async void GenerateRules()
    {
        if (_scan is null || _scan.Files.Count == 0)
        {
            Notify("Leia uma pasta antes de gerar as regras.", UiTheme.Danger);
            return;
        }

        if (cboProvider.SelectedIndex < 0 || cboProvider.SelectedIndex >= _providers.Count)
        {
            Notify("Selecione a IA que fará a extração.", UiTheme.Danger);
            return;
        }

        var provider = _providers[cboProvider.SelectedIndex];

        Cursor = Cursors.WaitCursor;
        cboProvider.Enabled = false;
        Notify($"{provider.Display} analisando {_scan.Files.Count} arquivo(s)...", UiTheme.Muted);
        UiTheme.BeginWait(this, $"{provider.Display} analisando {_scan.Files.Count} arquivo(s)...");

        try
        {
            // Respeita o modelo padrao definido na tela de Inteligencia Artificial quando
            // este for o provedor padrao das telas.
            var model = AppServices.Current.Providers.ModelFor(provider);

            var result = await AppServices.Current.RuleGenerator.GenerateFromSourceCodeAsync(
                provider, _scan.Digest, _connection.Id, model, (int)numMaxRules.Value);

            if (result.Ok)
            {
                Notify(result.Message, UiTheme.Success);
            }
            else
            {
                Notify(result.Message, UiTheme.Danger);

                if (!string.IsNullOrWhiteSpace(result.RawResponse))
                    txtPreview.Text = result.RawResponse;
            }
        }
        catch (Exception ex)
        {
            Notify("Falha na extração: " + ex.Message, UiTheme.Danger);
        }
        finally
        {
            UiTheme.EndWait();
            cboProvider.Enabled = true;
            Cursor = Cursors.Default;
        }
    }

    private void Clear()
    {
        _scan = null;
        gridFiles.DataSource = new List<FileRow>();
        txtPreview.Text = string.Empty;
        Notify("Dados limpos.", UiTheme.Muted);
    }

    private void Notify(string message, Color color)
    {
        statusLabel.Values.Text = message;
        statusLabel.StateCommon.ShortText.Color1 = color;
        UiTheme.Notice(this, message, color);
    }
}
