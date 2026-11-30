using System.Diagnostics;
using AskMyBase.Models;
using AskMyBase.Services;
using AskMyBase.Services.Ai;
using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>
/// Administração das três IAs (Claude Code, ChatGPT e DeepSeek) e suas API keys,
/// no modelo do MicroedCB: faixa superior com links globais, lista de provedores
/// a esquerda, editor em abas (Provedor / Ajuda) a direita e os botoes de acao
/// embaixo.
/// </summary>
public partial class AiProvidersForm : AppForm
{
    /// <summary>Quantidade de modelos recentes trazidos pelo botao "Atualizar modelos".</summary>
    private const int RecentModels = 15;

    /// <summary>Temperatura usada pelo app quando o modelo aceita o parametro.</summary>
    private const decimal DefaultTemperature = 0.20m;

    /// <summary>Valor que o provedor assume quando o parametro "temperature" e omitido.</summary>
    private const decimal ProviderDefaultTemperature = 1.00m;

    private sealed class ProviderRow
    {
        public long Id { get; set; }
        public string Provedor { get; set; } = string.Empty;
        public string Modo { get; set; } = string.Empty;
        public bool Padrao { get; set; }
        public string Chave { get; set; } = string.Empty;
        public string Teste { get; set; } = string.Empty;
        public bool Ativo { get; set; }
    }

    private List<AiProviderConfig> _items = new();
    private AiProviderConfig? _current;
    private bool _loading;

    public AiProvidersForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        cboMode.Items.Add("API (HTTP)");
        cboMode.Items.Add("CLI (claude instalado)");

        chkShowKey.CheckedChanged += (_, _) => ApplyApiKeyMask();
        ApplyApiKeyMask();

        cboModel.SelectedIndexChanged += (_, _) => ApplyModelTemperatureDefault();

        txtHelp.Text =
            "Provedores de IA\r\n\r\n" +
            "O AskMyBase já vem com três provedores: Claude Code, ChatGPT e DeepSeek. Além deles, use " +
            "\"Novo provedor\" para cadastrar outros serviços compatíveis com a API da OpenAI " +
            "(informe o nome, o endereço base e a API key).\r\n\r\n" +
            "Modo de uso:\r\n" +
            "• API (HTTP): chama o serviço pela internet usando a API key informada.\r\n" +
            "• CLI (claude instalado): usa o executável do Claude instalado na máquina, sem API key. " +
            "Disponível apenas para o Claude Code.\r\n\r\n" +
            "API key: fica gravada no banco local criptografado (SQLCipher), protegido pela senha " +
            "mestra. Use \"Mostrar chave\" apenas para conferir o valor digitado.\r\n\r\n" +
            "Endereço base, modelo padrão, máximo de tokens e temperatura são enviados nas chamadas. " +
            "Modelos que não aceitam temperatura (como os Claude 5) usam automaticamente o padrão do " +
            "provedor e o campo de temperatura fica desativado. \"Atualizar modelos\" carrega os 15 " +
            "modelos mais recentes do catálogo público de modelos " +
            "(Claude, ChatGPT e DeepSeek), sem precisar de API key; provedores personalizados consultam " +
            "a própria API e exigem a chave. \"Testar chamada\" faz uma chamada curta para confirmar " +
            "que a configuração está funcionando.\r\n\r\n" +
            "Marque \"Padrão das telas\" para que este provedor e o modelo escolhido sejam " +
            "selecionados automaticamente nas telas de Estrutura, Perguntas e Código-fonte.\r\n\r\n" +
            "Apenas provedores ativos e, no modo API, com a chave cadastrada aparecem como opção nas telas " +
            "de análise. No modo CLI não é necessária chave. O teste de chamada é opcional e serve para " +
            "conferir a configuração. Os provedores personalizados podem ser excluídos pelo botão " +
            "\"Excluir provedor\".";

        RefreshData();
    }

    // ---------------- Carga ----------------

    private void RefreshData()
    {
        try
        {
            _items = AppServices.Current.Providers.GetAll();
            var defaultId = AppServices.Current.Providers.GetDefaultProviderId();

            _loading = true;
            gridProviders.DataSource = _items.Select(p => new ProviderRow
            {
                Id = p.Id,
                Provedor = p.Display,
                Modo = p.ModeDisplay,
                Padrao = defaultId == p.Id,
                Chave = p.KeyStatus,
                Teste = p.TestDisplay,
                Ativo = p.IsActive
            }).ToList();
            _loading = false;

            if (_items.Count > 0)
            {
                var index = AppServices.Current.Providers.IndexOfDefault(_items);
                SelectProvider(_items[index >= 0 ? index : 0].Id);
            }

            SetStatus("As chaves ficam no banco local criptografado (SQLCipher) protegido pela senha mestra.", UiTheme.Muted);
        }
        catch (Exception ex)
        {
            _loading = false;
            SetStatus("Falha ao carregar os provedores: " + ex.Message, UiTheme.Danger);
        }
    }

    private void SelectProvider(long id)
    {
        var target = _items.FirstOrDefault(p => p.Id == id);
        var index = target is null ? -1 : _items.IndexOf(target);

        if (index >= 0 && index < gridProviders.Rows.Count)
        {
            _loading = true;
            gridProviders.ClearSelection();
            gridProviders.CurrentCell = gridProviders.Rows[index].Cells[0];
            gridProviders.Rows[index].Selected = true;
            _loading = false;
        }

        _current = target;
        LoadSelected();
    }

    private void OnSelectionChanged(object? sender, EventArgs e)
    {
        if (_loading)
            return;

        var config = ResolveCurrent();

        if (config is not null)
            LoadSelected();
    }

    private void LoadSelected()
    {
        var config = ResolveCurrent();

        if (config is null)
            return;

        _current = config;
        lblCurrent.Values.Text = config.Display + " — " + (config.IsActive ? "ativo" : "inativo");
        txtName.Text = config.Display;
        txtName.ReadOnly = config.Kind != AiProviderKind.Custom;
        cboMode.SelectedIndex = config.Mode == AiInvocationMode.Cli ? 1 : 0;
        cboMode.Enabled = config.Kind != AiProviderKind.Custom;
        txtApiKey.Text = config.ApiKey;

        var keyPage = ApiKeyPageUrl(config.Kind);
        lnkApiKey.Text = ApiKeyPageLabel(config.Kind);
        lnkApiKey.Visible = !string.IsNullOrWhiteSpace(keyPage);

        txtBaseUrl.Text = config.BaseUrl;
        numMaxTokens.Value = Math.Clamp(config.MaxTokens, 256, 200000);
        numTemperature.Value = (decimal)Math.Clamp(config.Temperature, 0, 2);
        chkActive.Checked = config.IsActive;
        chkDefault.Checked = AppServices.Current.Providers.GetDefaultProviderId() == config.Id;

        LoadModelOptions();
        ApplyModelTemperatureDefault(notify: false);
    }

    private AiProviderConfig? ResolveCurrent()
    {
        if (gridProviders.CurrentRow?.DataBoundItem is ProviderRow row)
            return _items.FirstOrDefault(p => p.Id == row.Id);

        return _current;
    }

    private void LoadModelOptions()
    {
        var config = _current;

        if (config is null)
            return;

        // Evita que o preenchimento do combo dispare o ajuste automatico de temperatura
        // (que so deve reagir a uma escolha do usuario).
        _loading = true;

        try
        {
            var models = AppServices.Current.Catalog
                .ForProvider(config)
                .Select(m => m.ModelId)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(m => m, StringComparer.OrdinalIgnoreCase)
                .ToList();

            cboModel.Items.Clear();

            foreach (var model in models)
                cboModel.Items.Add(model);

            cboModel.Text = config.EffectiveModel;
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao carregar os modelos: " + ex.Message, UiTheme.Danger);
        }
        finally
        {
            _loading = false;
        }
    }

    // ---------------- Ações ----------------

    private AiProviderConfig? BuildFromFields()
    {
        var config = _current;

        if (config is null)
        {
            UiTheme.Warn(this, "Selecione um provedor na lista.");
            return null;
        }

        if (config.Kind == AiProviderKind.Custom)
        {
            var name = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                UiTheme.Warn(this, "Informe o nome do provedor personalizado.");
                return null;
            }

            config.DisplayName = name;
            config.Mode = AiInvocationMode.Api;
        }
        else
        {
            config.Mode = cboMode.SelectedIndex == 1 ? AiInvocationMode.Cli : AiInvocationMode.Api;
        }

        config.ApiKey = txtApiKey.Text.Trim();
        config.BaseUrl = txtBaseUrl.Text.Trim();
        config.DefaultModel = cboModel.Text.Trim();
        config.MaxTokens = (int)numMaxTokens.Value;
        config.Temperature = (double)numTemperature.Value;
        config.IsActive = chkActive.Checked;

        return config;
    }

    private void OnSave(object? sender, EventArgs e)
    {
        var config = BuildFromFields();

        if (config is null)
            return;

        try
        {
            var providers = AppServices.Current.Providers;
            providers.Save(config);

            if (chkDefault.Checked)
                providers.SetDefault(config.Id, config.DefaultModel);
            else if (providers.GetDefaultProviderId() == config.Id)
                providers.SetDefault(null, string.Empty);

            RefreshData();
            SelectProvider(config.Id);
            SetStatus($"{config.Display} salvo. Chave: {config.KeyStatus}.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao salvar: " + ex.Message, UiTheme.Danger);
        }
    }

    /// <summary>Cadastra um provedor personalizado (API compativel com a OpenAI).</summary>
    private void OnNewProvider(object? sender, EventArgs e)
    {
        try
        {
            var id = AppServices.Current.Providers.Insert(new AiProviderConfig
            {
                Kind = AiProviderKind.Custom,
                DisplayName = "Novo provedor",
                Mode = AiInvocationMode.Api,
                MaxTokens = 4096,
                Temperature = 0.2,
                IsActive = true
            });

            RefreshData();
            SelectProvider(id);

            txtName.Focus();
            txtName.SelectAll();

            SetStatus("Provedor personalizado criado: informe o nome, o endereço base e a API key, " +
                      "e clique em \"Atualizar modelos\".", UiTheme.Muted);
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao criar o provedor: " + ex.Message, UiTheme.Danger);
        }
    }

    /// <summary>Exclui um provedor personalizado (os embutidos apenas podem ser desativados).</summary>
    private void OnDeleteProvider(object? sender, EventArgs e)
    {
        var config = _current;

        if (config is null)
        {
            UiTheme.Warn(this, "Selecione um provedor na lista.");
            return;
        }

        if (config.Kind != AiProviderKind.Custom)
        {
            UiTheme.Warn(this, $"{config.Display} é um provedor do aplicativo e não pode ser excluído. " +
                               "Desmarque \"Provedor ativo\" para deixar de usá-lo.");
            return;
        }

        if (!UiTheme.Confirm(this, $"Excluir o provedor '{config.Display}' e a chave cadastrada?"))
            return;

        try
        {
            AppServices.Current.Providers.Delete(config.Id);
            _current = null;
            RefreshData();
            SetStatus($"Provedor '{config.Display}' excluído.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao excluir o provedor: " + ex.Message, UiTheme.Danger);
        }
    }

    /// <summary>
    /// Consulta a API do provedor selecionado e recarrega o select de modelos com os
    /// mais recentes. O catalogo local tambem e atualizado com o que a API devolveu.
    /// </summary>
    private async void OnReloadModels(object? sender, EventArgs e)
    {
        var config = BuildFromFields();

        if (config is null)
            return;

        var current = cboModel.Text.Trim();
        var message = $"Buscando os modelos mais recentes de {config.Display}...";

        SetStatus(message, UiTheme.Muted);
        Cursor = Cursors.WaitCursor;
        UiTheme.BeginWait(this, message);
        btnReloadModels.Enabled = false;

        try
        {
            var models = await AppServices.Current.Catalog.RefreshRecentAsync(config, RecentModels);

            cboModel.Items.Clear();

            foreach (var model in models)
                cboModel.Items.Add(model);

            cboModel.Text = string.IsNullOrWhiteSpace(current)
                ? models.FirstOrDefault() ?? string.Empty
                : current;

            SetStatus($"{config.Display}: {models.Count} modelos recentes carregados. " +
                      "Use \"Salvar\" para gravar o modelo escolhido.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao atualizar os modelos: " + ex.Message, UiTheme.Danger);
        }
        finally
        {
            btnReloadModels.Enabled = true;
            UiTheme.EndWait();
            Cursor = Cursors.Default;
        }
    }

    private async void OnTest(object? sender, EventArgs e)
    {
        var config = BuildFromFields();

        if (config is null)
            return;

        SetStatus($"Chamando {config.Display} em modo {config.ModeDisplay}...", UiTheme.Muted);
        Cursor = Cursors.WaitCursor;
        UiTheme.BeginWait(this, $"Chamando {config.Display} em modo {config.ModeDisplay}...");

        try
        {
            // A chamada usa exatamente os valores do formulario (BuildFromFields),
            // inclusive a API key digitada, mesmo que ainda nao tenha sido salva.
            var client = AiClientFactory.Create(config);
            var response = await client.CompleteAsync(config,
                "Voce responde de forma extremamente curta.",
                "Responda apenas: conexao ok");

            // Guarda o resultado para exibicao na lista; o teste e apenas diagnostico
            // e nao bloqueia o uso do provedor nas telas de analise.
            AppServices.Current.Providers.SaveTestResult(config.Id,
                response.Ok,
                response.Ok ? response.Detail : response.Error);

            config.LastTestUtc = DateTime.UtcNow;
            config.LastTestOk = response.Ok;
            config.LastTestMessage = response.Ok ? response.Detail : response.Error;

            // Atualiza so a coluna "Teste" da lista: recarregar o provedor do banco
            // aqui devolveria ao campo a chave salva e descartaria o que foi digitado.
            UpdateTestRow(config);

            var savedKey = AppServices.Current.Providers.Get(config.Id)?.ApiKey;
            var pendingKey = savedKey is not null && !string.Equals(savedKey, config.ApiKey, StringComparison.Ordinal)
                ? " O teste usou a chave digitada no campo; clique em Salvar para grava-la."
                : string.Empty;

            SetStatus((response.Ok
                    ? $"{config.Display}: OK em {response.Detail} — resposta: {Flatten(response.Content)}"
                    : $"{config.Display}: falha — {response.Error}")
                + pendingKey,
                response.Ok ? UiTheme.Success : UiTheme.Danger);
        }
        catch (Exception ex)
        {
            SetStatus("Falha no teste: " + ex.Message, UiTheme.Danger);
        }
        finally
        {
            UiTheme.EndWait();
            Cursor = Cursors.Default;
        }
    }

    // ---------------- Auxiliares ----------------

    /// <summary>
    /// Ajusta o campo de temperatura ao modelo escolhido no combo. Modelos recentes
    /// (ex.: Claude 5) recusam "temperature"; nesse caso o campo fica desativado e a
    /// chamada omite o parametro, valendo o padrao do provedor.
    /// </summary>
    private void ApplyModelTemperatureDefault(bool notify = true)
    {
        var config = _current;

        if (_loading || config is null)
            return;

        var model = cboModel.Text.Trim();
        var supported = true;

        if (!string.IsNullOrWhiteSpace(model))
        {
            try
            {
                supported = AppServices.Current.Catalog.SupportsTemperature(config, model);
            }
            catch
            {
                supported = true;
            }
        }

        var wasDisabled = !numTemperature.Enabled;
        numTemperature.Enabled = supported;

        if (!supported)
        {
            if (notify)
            {
                numTemperature.Value = ProviderDefaultTemperature;
                SetStatus($"{model} nao aceita o parametro temperatura; sera usado o padrao do provedor.",
                    UiTheme.Muted);
            }
        }
        else if (wasDisabled && notify)
        {
            numTemperature.Value = DefaultTemperature;
        }
    }

    /// <summary>
    /// Atualiza apenas a coluna "Teste" da lista, sem recarregar o editor: o teste
    /// usa os valores digitados (inclusive a API key) e eles nao podem ser perdidos.
    /// </summary>
    private void UpdateTestRow(AiProviderConfig config)
    {
        foreach (DataGridViewRow row in gridProviders.Rows)
        {
            if (row.DataBoundItem is not ProviderRow item || item.Id != config.Id)
                continue;

            item.Teste = config.TestDisplay;

            if (gridProviders.Columns.Contains("Teste"))
                row.Cells["Teste"].Value = item.Teste;

            break;
        }
    }

    /// <summary>
    /// Mostra ou esconde a API key conforme a caixa "Mostrar chave". O KryptonTextBox
    /// mantem o texto mascarado enquanto PasswordChar estiver definido, mesmo com
    /// UseSystemPasswordChar desligado, por isso as duas propriedades sao alternadas.
    /// </summary>
    private void ApplyApiKeyMask()
    {
        var masked = !chkShowKey.Checked;

        txtApiKey.UseSystemPasswordChar = false;
        txtApiKey.PasswordChar = masked ? '●' : '\0';
    }

    /// <summary>Página oficial onde a API key do provedor é gerada.</summary>
    private static string ApiKeyPageUrl(AiProviderKind kind) => kind switch
    {
        AiProviderKind.ClaudeCode => "https://console.anthropic.com/settings/keys",
        AiProviderKind.ChatGpt => "https://platform.openai.com/api-keys",
        AiProviderKind.DeepSeek => "https://platform.deepseek.com/api_keys",
        _ => string.Empty
    };

    /// <summary>Texto do link exibido logo abaixo do campo da API key.</summary>
    private static string ApiKeyPageLabel(AiProviderKind kind) => kind switch
    {
        AiProviderKind.ClaudeCode => "Obter uma API key em console.anthropic.com",
        AiProviderKind.ChatGpt => "Obter uma API key em platform.openai.com",
        AiProviderKind.DeepSeek => "Obter uma API key em platform.deepseek.com",
        _ => "Como obter uma API key"
    };

    private void OnOpenApiKeyPage(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        var config = _current;

        if (config is null)
            return;

        var url = ApiKeyPageUrl(config.Kind);

        if (string.IsNullOrWhiteSpace(url))
            return;

        try
        {
            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            SetStatus($"{config.Display}: página de API keys aberta no navegador.", UiTheme.Muted);
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao abrir o navegador: " + ex.Message, UiTheme.Danger);
        }
    }

    private static string Flatten(string text)
    {
        var single = text.Replace(Environment.NewLine, " ").Trim();
        return single.Length > 120 ? single[..120] + "..." : single;
    }

    private void SetStatus(string message, Color color)
    {
        lblStatus.Values.Text = message;
        lblStatus.StateCommon.ShortText.Color1 = color;
        UiTheme.Notice(this, message, color);
    }
}
