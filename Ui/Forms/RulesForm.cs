using System.Text;
using AskMyBase.Models;
using AskMyBase.Services;
using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>
/// Janela de regras de UMA conexão, no modelo do MicroedCB: faixa superior com
/// links globais, grade de regras a esquerda e, a direita, o editor em abas
/// (Detalhes / Ajuda) com os botoes de acao embaixo. Reúne as regras técnicas
/// (geradas da estrutura do banco e do código-fonte) e as regras escritas pelo
/// usuário que a IA deve seguir nas análises desta conexão.
/// </summary>
public partial class RulesForm : AppForm
{
    /// <summary>Limite de regras pedidas a IA a cada geracao.</summary>
    private const int MaxRules = 25;

    private sealed class RuleRow
    {
        public long Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tabela { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Origem { get; set; } = string.Empty;
        public bool Ativa { get; set; }
        public string Instrucao { get; set; } = string.Empty;
    }

    private readonly ConnectionProfile _connection;
    private List<AiProviderConfig> _providers = new();
    private List<ModelCatalogEntry> _models = new();
    private List<AnalysisRule> _rules = new();
    private AnalysisRule? _currentRule;
    private bool _loading;

    private bool IsNoSql => DatabaseKindInfo.IsNoSql(_connection.Kind);
    private string ScopeCaption => IsNoSql ? "Coleção" : "Tabela";

    /// <summary>Escopo da regra no vocabulario do tipo do banco (tabela ou colecao).</summary>
    private string ScopeOf(AnalysisRule rule)
        => string.IsNullOrWhiteSpace(rule.TableName)
            ? "Todo o banco"
            : $"{ScopeCaption}: {rule.TableName}";

    public RulesForm(ConnectionProfile connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));

        InitializeComponent();
        Text = "Regras — " + connection.Display;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        cmbRuleType.Items.Add("Configurada (técnica)");
        cmbRuleType.Items.Add("Do usuário (negócio)");

        lblRuleTable.Values.Text = ScopeCaption;

        txtHelp.Text =
            "Regras técnicas x regras do usuário\r\n\r\n" +
            "Regras técnicas (geradas): criadas pela IA a partir do resumo da estrutura do banco "
            + (IsNoSql ? "(coleções e campos)" : "(tabelas, colunas, chaves e relacionamentos)")
            + " e do código-fonte do projeto, quando a pasta é informada. Elas descrevem o que existe "
            + "e como as partes se relacionam.\r\n\r\n" +
            "Regras do usuário: escritas à mão por você. Descrevem regras de negócio e orientações " +
            "que a IA deve seguir nas análises desta conexão.\r\n\r\n" +
            "Apenas as regras ativas entram no prompt enviado à IA. Use Ativar/Desativar para " +
            "controlar quais participam da análise sem precisar excluí-las.\r\n\r\n" +
            "Gerar regras envia à IA escolhida acima o resumo da estrutura desta conexão e, se a " +
            "pasta do projeto estiver preenchida, também o código-fonte lido dela — a IA cruza a " +
            "modelagem do banco com o que o sistema valida e cria as regras técnicas. Para isso o " +
            "resumo precisa existir: abra a tela Estrutura e clique em \"Ler e resumir\".\r\n\r\n" +
            "As regras geradas anteriormente por esta via são substituídas; as escritas por você " +
            "são mantidas. Excluir geradas remove apenas as regras geradas.\r\n\r\n" +
            "Exportar CSV gera um arquivo com todas as regras desta conexão.";

        LoadProviders();
        txtFolder.Text = _connection.SourceFolder;
        Reload();
    }

    // ---------------- Provedores ----------------

    /// <summary>
    /// IA usada na geracao: apenas as ativas e configuradas (chave informada ou Claude
    /// via CLI). O teste de chamada e opcional.
    /// Quando nao ha nenhuma configurada, avisa e abre a tela de Inteligencia Artificial
    /// para cadastrar a API key.
    /// </summary>
    private void LoadProviders(bool promptIfEmpty = true)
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
            else
            {
                cboModel.Items.Clear();
                cboModel.Text = string.Empty;

                // Adia o aviso/abertura para quando esta janela ja estiver visivel.
                if (promptIfEmpty)
                    BeginInvoke(new Action(PromptAiSetup));
            }
        }
        catch (Exception ex)
        {
            Notify("Falha ao carregar os provedores: " + ex.Message, UiTheme.Danger);
        }
    }

    /// <summary>
    /// Mostra o aviso de que nenhuma IA esta pronta e abre a tela onde as API keys
    /// e os testes de chamada sao configurados. Ao fechar, recarrega a lista.
    /// </summary>
    private void PromptAiSetup()
    {
        Notify(
            "Nenhuma IA configurada. Cadastre a API key (ou use o Claude via CLI) na tela de Inteligência Artificial.",
            UiTheme.Danger);

        using var form = new AiProvidersForm();
        form.ShowDialog(this);

        LoadProviders(promptIfEmpty: false);
    }

    private AiProviderConfig? CurrentProvider()
        => cboProvider.SelectedIndex >= 0 && cboProvider.SelectedIndex < _providers.Count
            ? _providers[cboProvider.SelectedIndex]
            : null;

    private void OnProviderChanged(object? sender, EventArgs e) => LoadModelOptions();

    /// <summary>
    /// Lista os modelos do provedor selecionado e deixa marcado o modelo padrao
    /// definido na tela de Inteligencia Artificial.
    /// </summary>
    private void LoadModelOptions()
    {
        var provider = CurrentProvider();

        cboModel.Items.Clear();

        if (provider is null)
            return;

        try
        {
            _models = AppServices.Current.Catalog.ForProvider(provider);

            foreach (var model in _models.Select(m => m.ModelId).Distinct(StringComparer.OrdinalIgnoreCase))
                cboModel.Items.Add(model);

            cboModel.Text = AppServices.Current.Providers.ModelFor(provider);
        }
        catch (Exception ex)
        {
            Notify("Falha ao listar os modelos: " + ex.Message, UiTheme.Danger);
        }
    }

    // ---------------- Carga ----------------

    private void Reload()
    {
        try
        {
            _rules = AppServices.Current.Rules.GetByConnection(_connection.Id);

            var rows = _rules.Select(r => new RuleRow
            {
                Id = r.Id,
                Nome = r.Name,
                Tabela = ScopeOf(r),
                Tipo = r.RuleType == RuleType.Configured ? "Configurada" : "Do usuário",
                Origem = r.OriginDisplay,
                Ativa = r.IsEnabled,
                Instrucao = Truncate(r.Prompt)
            }).ToList();

            _loading = true;
            gridRules.DataSource = rows;

            if (rows.Count > 0)
                gridRules.Rows[0].Selected = true;

            _loading = false;

            if (rows.Count > 0)
                LoadDetails(_rules[0]);
            else
                ClearDetails();

            Notify($"{_rules.Count} regra(s) na conexão '{_connection.Name}'. Ativas: {_rules.Count(r => r.IsEnabled)}.", UiTheme.Muted);
        }
        catch (Exception ex)
        {
            _loading = false;
            Notify("Falha ao carregar as regras: " + ex.Message, UiTheme.Danger);
        }
    }

    private void OnRefresh(object? sender, EventArgs e) => Reload();

    private void OnRuleSelectionChanged(object? sender, EventArgs e)
    {
        if (_loading)
            return;

        if (gridRules.CurrentRow?.DataBoundItem is not RuleRow row)
            return;

        var rule = _rules.FirstOrDefault(r => r.Id == row.Id);

        if (rule is not null)
            LoadDetails(rule);
    }

    private void LoadDetails(AnalysisRule rule)
    {
        _currentRule = rule;
        txtRuleName.Text = rule.Name;
        txtRuleTable.Text = rule.TableName;
        cmbRuleType.SelectedIndex = rule.RuleType == RuleType.Configured ? 0 : 1;
        chkRuleEnabled.Checked = rule.IsEnabled;
        txtRulePrompt.Text = rule.Prompt;
    }

    private void ClearDetails()
    {
        _currentRule = null;
        txtRuleName.Text = string.Empty;
        txtRuleTable.Text = string.Empty;
        chkRuleEnabled.Checked = true;
        txtRulePrompt.Text = string.Empty;

        if (cmbRuleType.Items.Count > 0)
            cmbRuleType.SelectedIndex = 1;
    }

    // ---------------- Ações ----------------

    private void OnNewRule(object? sender, EventArgs e)
    {
        _currentRule = new AnalysisRule
        {
            ConnectionId = _connection.Id,
            RuleType = RuleType.UserDefined,
            Source = RuleSource.Manual,
            IsEnabled = true
        };

        _loading = true;
        gridRules.ClearSelection();
        _loading = false;

        txtRuleName.Text = string.Empty;
        txtRuleTable.Text = string.Empty;
        cmbRuleType.SelectedIndex = 1;
        chkRuleEnabled.Checked = true;
        txtRulePrompt.Text = string.Empty;
        txtRuleName.Focus();

        Notify("Nova regra: preencha os campos e clique em Salvar.", UiTheme.Muted);
    }

    private void OnSaveRule(object? sender, EventArgs e)
    {
        if (_currentRule is null)
        {
            UiTheme.Warn(this, "Selecione uma regra ou clique em Nova.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtRuleName.Text))
        {
            UiTheme.Warn(this, "Informe o nome da regra.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtRulePrompt.Text))
        {
            UiTheme.Warn(this, "Informe a instrução da regra.");
            return;
        }

        try
        {
            _currentRule.Name = txtRuleName.Text.Trim();
            _currentRule.Prompt = txtRulePrompt.Text.Trim();
            _currentRule.TableName = txtRuleTable.Text.Trim();
            _currentRule.IsEnabled = chkRuleEnabled.Checked;
            _currentRule.RuleType = cmbRuleType.SelectedIndex == 0 ? RuleType.Configured : RuleType.UserDefined;

            if (_currentRule.Id == 0)
                AppServices.Current.Rules.Insert(_currentRule);
            else
                AppServices.Current.Rules.Update(_currentRule);

            var name = _currentRule.Name;
            Reload();
            Notify($"Regra '{name}' salva.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            Notify("Falha ao salvar a regra: " + ex.Message, UiTheme.Danger);
        }
    }

    private void OnDeleteRule(object? sender, EventArgs e)
    {
        var rule = _currentRule;

        if (rule is null || rule.Id == 0)
        {
            UiTheme.Warn(this, "Selecione uma regra salva para excluir.");
            return;
        }

        if (!UiTheme.Confirm(this, $"Excluir a regra '{rule.Name}'?"))
            return;

        try
        {
            AppServices.Current.Rules.Delete(rule.Id);
            Reload();
            Notify($"Regra '{rule.Name}' excluída.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            Notify("Falha ao excluir a regra: " + ex.Message, UiTheme.Danger);
        }
    }

    private void OnToggleRule(object? sender, EventArgs e)
    {
        var rule = _currentRule;

        if (rule is null || rule.Id == 0)
        {
            UiTheme.Warn(this, "Selecione uma regra salva.");
            return;
        }

        try
        {
            rule.IsEnabled = !rule.IsEnabled;
            AppServices.Current.Rules.Update(rule);
            Reload();
            Notify($"Regra '{rule.Name}' agora está {(rule.IsEnabled ? "ativa" : "inativa")}.", UiTheme.Muted);
        }
        catch (Exception ex)
        {
            Notify("Falha ao alterar a regra: " + ex.Message, UiTheme.Danger);
        }
    }

    /// <summary>Escolhe a pasta do projeto e guarda a escolha na conexao.</summary>
    private void OnPickFolder(object? sender, EventArgs e)
    {
        var current = txtFolder.Text.Trim();

        using var dialog = new FolderBrowserDialog
        {
            Description = "Selecione a pasta do projeto que a IA deve analisar",
            SelectedPath = Directory.Exists(current) ? current : string.Empty,
            ShowNewFolderButton = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        txtFolder.Text = dialog.SelectedPath;
        SaveFolder();
    }

    /// <summary>Grava a pasta informada na conexao (a tela inicial tambem a mostra).</summary>
    private void SaveFolder()
    {
        var folder = txtFolder.Text.Trim();

        if (string.Equals(_connection.SourceFolder, folder, StringComparison.OrdinalIgnoreCase))
            return;

        try
        {
            _connection.SourceFolder = folder;
            AppServices.Current.Connections.Update(_connection);
        }
        catch (Exception ex)
        {
            Notify("Falha ao guardar a pasta do projeto: " + ex.Message, UiTheme.Danger);
        }
    }

    /// <summary>
    /// Gera as regras tecnicas: a IA analisa o resumo da estrutura desta conexao e,
    /// quando a pasta do projeto foi informada, tambem o codigo-fonte lido dela.
    /// </summary>
    private async void OnGenerateRules(object? sender, EventArgs e) => await GenerateRulesAsync();

    private async Task GenerateRulesAsync()
    {
        var provider = CurrentProvider();

        if (provider is null)
        {
            PromptAiSetup();
            return;
        }

        if (string.IsNullOrWhiteSpace(_connection.SchemaSummary))
        {
            UiTheme.Warn(this,
                $"A conexão '{_connection.Name}' ainda não tem a estrutura analisada, e as regras"
                + " técnicas são criadas a partir desse resumo."
                + Environment.NewLine + Environment.NewLine
                + "Abra \"Estrutura\", escolha a IA e clique em \"Ler e resumir\". Volte aqui para"
                + " gerar as regras.");

            return;
        }

        var folder = txtFolder.Text.Trim();

        if (folder.Length > 0 && !Directory.Exists(folder))
        {
            UiTheme.Warn(this, "A pasta informada não existe:" + Environment.NewLine + folder);
            return;
        }

        SaveFolder();
        SetBusy(true);
        UiTheme.BeginWait(this, $"{provider.Display} preparando a geração das regras...");

        // Usa o modelo escolhido no combo; se estiver vazio, cai no padrao do provedor.
        var model = cboModel.Text.Trim();

        if (model.Length == 0)
            model = AppServices.Current.Providers.ModelFor(provider);

        try
        {
            string? digest = null;

            if (folder.Length > 0)
            {
                Notify("Lendo o código-fonte do projeto...", UiTheme.Muted);

                var scan = await Task.Run(() => SourceCodeScanner.Scan(folder, new SourceScanOptions()));

                if (scan.Files.Count == 0)
                {
                    Notify("Nenhum arquivo de código foi encontrado na pasta informada.", UiTheme.Danger);
                    return;
                }

                digest = scan.Digest;
                Notify($"{scan.Summary} Analisando com {provider.Display}...", UiTheme.Muted);
            }
            else
            {
                Notify($"{provider.Display} analisando o resumo da estrutura...", UiTheme.Muted);
            }

            var result = await AppServices.Current.RuleGenerator.GenerateFromAnalysisAsync(
                provider, _connection.SchemaSummary, digest, _connection.Id, model, MaxRules);

            // Com a pasta informada, gera tambem um conjunto proprio de regras do
            // codigo-fonte (rotuladas "Codigo-fonte"), alem das da estrutura.
            RuleImportResult? sourceResult = null;

            if (digest is not null)
            {
                Notify($"{provider.Display} extraindo as regras do código-fonte...", UiTheme.Muted);

                sourceResult = await AppServices.Current.RuleGenerator.GenerateFromSourceCodeAsync(
                    provider, digest, _connection.Id, model, MaxRules);
            }

            Reload();

            var ok = result.Ok || (sourceResult?.Ok ?? false);
            var message = result.Ok ? result.Message : "Estrutura: " + result.Message;

            if (sourceResult is not null)
                message += " " + (sourceResult.Ok ? sourceResult.Message : "Código-fonte: " + sourceResult.Message);

            Notify(ok ? message : "Falha ao gerar as regras: " + message,
                ok ? UiTheme.Success : UiTheme.Danger);
        }
        catch (Exception ex)
        {
            Notify("Falha ao gerar as regras: " + ex.Message, UiTheme.Danger);
        }
        finally
        {
            UiTheme.EndWait();
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        cboProvider.Enabled = !busy;
        cboModel.Enabled = !busy;
        txtFolder.Enabled = !busy;
        btnPickFolder.Enabled = !busy;
        btnGenerate.Enabled = !busy;
    }

    private void OnDeleteGenerated(object? sender, EventArgs e)
    {
        if (!UiTheme.Confirm(this, "Excluir as regras geradas automaticamente (estrutura e código-fonte)? "
                                   + "Regras criadas por você são mantidas."))
        {
            return;
        }

        try
        {
            var generated = AppServices.Current.Rules.GetByConnection(_connection.Id)
                .Where(r => r.Source != RuleSource.Manual)
                .ToList();

            foreach (var rule in generated)
                AppServices.Current.Rules.Delete(rule.Id);

            Reload();
            Notify($"{generated.Count} regra(s) gerada(s) excluída(s).", UiTheme.Muted);
        }
        catch (Exception ex)
        {
            Notify("Falha ao excluir as regras geradas: " + ex.Message, UiTheme.Danger);
        }
    }

    private void OnExportCsv(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "CSV (*.csv)|*.csv",
            FileName = $"regras-{_connection.Name}-{DateTime.Now:yyyyMMdd-HHmm}.csv"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var csv = new StringBuilder();
            csv.AppendLine("Nome;Escopo;" + ScopeCaption + ";Tipo;Origem;Ativa;Instrucao");

            foreach (var rule in _rules)
            {
                csv.AppendLine(string.Join(';',
                    Quote(rule.Name), Quote(ScopeOf(rule)), Quote(rule.TableName),
                    rule.RuleType, rule.OriginDisplay, rule.IsEnabled ? "sim" : "nao",
                    Quote(rule.Prompt)));
            }

            File.WriteAllText(dialog.FileName, csv.ToString());
            Notify("Regras exportadas para " + dialog.FileName, UiTheme.Success);
        }
        catch (Exception ex)
        {
            Notify("Falha ao exportar: " + ex.Message, UiTheme.Danger);
        }
    }

    // ---------------- Auxiliares ----------------

    private static string Truncate(string value)
        => string.IsNullOrEmpty(value) ? string.Empty : value.Length > 240 ? value[..240] + "..." : value;

    private static string Quote(string value)
        => '"' + (value ?? string.Empty).Replace("\"", "\"\"").Replace('\n', ' ').Replace('\r', ' ') + '"';

    private void Notify(string message, System.Drawing.Color color)
    {
        lblStatus.Text = message;
        lblStatus.StateCommon.ShortText.Color1 = color;
        UiTheme.Notice(this, message, color);
    }
}
