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
public partial class AiProvidersForm : KryptonForm
{
    /// <summary>Quantidade de modelos recentes trazidos pelo botao "Atualizar modelos".</summary>
    private const int RecentModels = 15;

    private sealed class ProviderRow
    {
        public long Id { get; set; }
        public string Provedor { get; set; } = string.Empty;
        public string Modo { get; set; } = string.Empty;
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

        chkShowKey.CheckedChanged += (_, _) => txtApiKey.UseSystemPasswordChar = !chkShowKey.Checked;
        txtApiKey.UseSystemPasswordChar = true;

        txtHelp.Text =
            "Provedores de IA\r\n\r\n" +
            "O AskMyBase usa três provedores de IA: Claude Code, ChatGPT e DeepSeek. Selecione um " +
            "provedor na lista à esquerda para editar suas configurações.\r\n\r\n" +
            "Modo de uso:\r\n" +
            "• API (HTTP): chama o serviço pela internet usando a API key informada.\r\n" +
            "• CLI (claude instalado): usa o executável do Claude instalado na máquina, sem API key.\r\n\r\n" +
            "API key: fica gravada no banco local criptografado (SQLCipher), protegido pela senha " +
            "mestra. Use \"Mostrar chave\" apenas para conferir o valor digitado.\r\n\r\n" +
            "Endereço base, modelo padrão, máximo de tokens e temperatura são enviados nas chamadas. " +
            "\"Atualizar modelos\" consulta a API do provedor selecionado e recarrega a lista com os " +
            "15 modelos mais recentes. \"Testar chamada\" faz uma chamada curta para confirmar " +
            "que a configuração está funcionando.\r\n\r\n" +
            "Apenas provedores ativos com a chamada de teste aprovada aparecem como opção nas telas " +
            "de análise. No modo API a chave também precisa estar cadastrada; no modo CLI não é " +
            "necessária chave.";

        RefreshData();
    }

    // ---------------- Carga ----------------

    private void RefreshData()
    {
        try
        {
            _items = AppServices.Current.Providers.GetAll();

            _loading = true;
            gridProviders.DataSource = _items.Select(p => new ProviderRow
            {
                Id = p.Id,
                Provedor = p.Display,
                Modo = p.ModeDisplay,
                Chave = p.KeyStatus,
                Teste = p.TestDisplay,
                Ativo = p.IsActive
            }).ToList();
            _loading = false;

            if (_items.Count > 0)
                SelectProvider(_items[0].Id);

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
        cboMode.SelectedIndex = config.Mode == AiInvocationMode.Cli ? 1 : 0;
        txtApiKey.Text = config.ApiKey;
        txtBaseUrl.Text = config.BaseUrl;
        numMaxTokens.Value = Math.Clamp(config.MaxTokens, 256, 200000);
        numTemperature.Value = (decimal)Math.Clamp(config.Temperature, 0, 2);
        chkActive.Checked = config.IsActive;

        LoadModelOptions();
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

        try
        {
            var models = AppServices.Current.Catalog
                .ForProvider(config.Kind)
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

        config.Mode = cboMode.SelectedIndex == 1 ? AiInvocationMode.Cli : AiInvocationMode.Api;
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
            AppServices.Current.Providers.Save(config);
            RefreshData();
            SelectProvider(config.Id);
            SetStatus($"{config.Display} salvo. Chave: {config.KeyStatus}.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao salvar: " + ex.Message, UiTheme.Danger);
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
            var client = AiClientFactory.Create(config);
            var response = await client.CompleteAsync(config,
                "Voce responde de forma extremamente curta.",
                "Responda apenas: conexao ok");

            // Guarda o resultado para que as telas de analise possam filtrar
            // apenas os provedores cuja chamada foi aprovada.
            AppServices.Current.Providers.SaveTestResult(config.Id,
                response.Ok,
                response.Ok ? response.Detail : response.Error);

            RefreshData();
            SelectProvider(config.Id);

            SetStatus(response.Ok
                    ? $"{config.Display}: OK em {response.Detail} — resposta: {Flatten(response.Content)}"
                    : $"{config.Display}: falha — {response.Error}",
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
