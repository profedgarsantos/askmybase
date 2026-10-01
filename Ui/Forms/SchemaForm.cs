using AskMyBase.Models;
using AskMyBase.Services;
using AskMyBase.Services.Database;
using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>
/// Janela de estrutura de UMA conexão, no modelo do MicroedCB: faixa superior
/// com links globais, conteúdo em abas (Estrutura / Ajuda) e os botoes de acao
/// embaixo. Em vez de listar tabelas e colunas, mostra o resumo analitico da
/// estrutura (com os relacionamentos) gerado pela IA escolhida e, a partir
/// desse resumo, cria as regras da conexão.
/// </summary>
public partial class SchemaForm : KryptonForm
{
    private readonly ConnectionProfile _connection;
    private List<AiProviderConfig> _providers = new();
    private bool _busy;

    public SchemaForm(ConnectionProfile connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));

        InitializeComponent();

        // A faixa superior e montada aqui (e nao no designer) porque o designer de
        // Windows Forms nao consegue processar chamadas com tuplas e delegates.
        UiTheme.FillBanner(pnlTop,
            "Estrutura",
            "Resumo da estrutura do banco interpretado pela IA, com os relacionamentos entre as tabelas.");

        Text = $"Estrutura — {connection.Display}";
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        txtHelp.Text =
            "Estrutura do banco\r\n\r\n" +
            "Esta tela lê a estrutura atual do banco diretamente da conexão selecionada — tabelas, " +
            "colunas, chaves primárias e, principalmente, os relacionamentos (chaves estrangeiras) " +
            "declarados no próprio banco.\r\n\r\n" +
            "Em vez de exibir a lista de tabelas e colunas, a estrutura é enviada à IA selecionada " +
            "acima, que devolve um resumo analítico: visão geral, entidades principais, " +
            "relacionamentos, regras de negócio implícitas, riscos e recomendações.\r\n\r\n" +
            "O resumo fica guardado nesta conexão e é reaproveitado nas próximas aberturas da tela.\r\n\r\n" +
            "Use \"Ler e resumir\" sempre que o banco mudar. As regras técnicas desta conexão são " +
            "criadas na tela Regras, a partir deste resumo e do código-fonte do projeto — quando " +
            "a pasta é informada lá.";

        LoadProviders();
        ShowSummary();
    }

    // ---------------- Provedores e modelos ----------------

    private void LoadProviders()
    {
        try
        {
            _providers = AppServices.Current.Providers.GetReady();

            cboProvider.Items.Clear();

            foreach (var provider in _providers)
                cboProvider.Items.Add(provider.Display + " — " + provider.ModeDisplay);

            if (cboProvider.Items.Count > 0)
                cboProvider.SelectedIndex = 0;
            else
                SetStatus("Cadastre e teste uma IA na tela de Inteligência Artificial.", UiTheme.Danger);
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao carregar os provedores: " + ex.Message, UiTheme.Danger);
        }
    }

    private AiProviderConfig? CurrentProvider()
        => cboProvider.SelectedIndex >= 0 && cboProvider.SelectedIndex < _providers.Count
            ? _providers[cboProvider.SelectedIndex]
            : null;

    private void OnProviderChanged(object? sender, EventArgs e) => LoadModelOptions();

    private void LoadModelOptions()
    {
        var provider = CurrentProvider();

        if (provider is null)
            return;

        try
        {
            var models = AppServices.Current.Catalog
                .ForProvider(provider.Kind)
                .Select(m => m.ModelId)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(m => m, StringComparer.OrdinalIgnoreCase)
                .ToList();

            cboModel.Items.Clear();

            foreach (var model in models)
                cboModel.Items.Add(model);

            cboModel.Text = provider.EffectiveModel;
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao carregar os modelos: " + ex.Message, UiTheme.Danger);
        }
    }

    // ---------------- Resumo da estrutura ----------------

    private void ShowSummary()
    {
        txtSummary.Text = string.IsNullOrWhiteSpace(_connection.SchemaSummary)
            ? "Nenhum resumo da estrutura foi gerado ainda.\r\n\r\n"
              + "Escolha a IA e o modelo acima e clique em \"Ler e resumir\"."
            : _connection.SchemaSummary;
    }

    private async void OnReadSchema(object? sender, EventArgs e) => await ReadAndSummarizeAsync();

    private async Task ReadAndSummarizeAsync()
    {
        var provider = CurrentProvider();

        if (provider is null)
        {
            UiTheme.Warn(this, "Cadastre e teste uma IA antes de resumir a estrutura.");
            return;
        }

        SetBusy(true);
        UiTheme.BeginWait(this, $"Lendo a estrutura de {_connection.Display}...");

        try
        {
            var schema = await AppServices.Current.Analysis.ReadSchemaAsync(_connection);

            if (schema.Tables.Count == 0)
            {
                SetStatus("O banco não retornou tabelas para esta conexão.", UiTheme.Danger);
                return;
            }

            SetStatus($"Estrutura lida: {schema.Summary} Gerando o resumo com {provider.Display}...", UiTheme.Muted);

            var result = await AppServices.Current.RuleGenerator.SummarizeSchemaAsync(
                provider, schema, cboModel.Text.Trim());

            if (!result.Ok)
            {
                SetStatus("Falha ao gerar o resumo: " + result.Message, UiTheme.Danger);
                return;
            }

            _connection.SchemaSummary = result.Summary;
            _connection.SchemaSummaryUtc = DateTime.UtcNow;
            AppServices.Current.Connections.Update(_connection);

            ShowSummary();
            SetStatus($"{result.Message} {schema.Summary} Resumo guardado na conexão.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao ler a estrutura: " + ex.Message, UiTheme.Danger);
        }
        finally
        {
            UiTheme.EndWait();
            SetBusy(false);
        }
    }

    // ---------------- Auxiliares ----------------

    private void OnClose(object? sender, EventArgs e) => Close();

    private void SetBusy(bool busy)
    {
        _busy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

        btnRead.Enabled = !busy;
        cboProvider.Enabled = !busy;
        cboModel.Enabled = !busy;
    }

    private void SetStatus(string message, Color color)
    {
        if (_busy && color == UiTheme.Muted)
        {
            lblStatus.Text = message;
            UiTheme.UpdateWait(message);
            return;
        }

        lblStatus.Text = message;
        lblStatus.Values.Text = message;
        lblStatus.StateCommon.ShortText.Color1 = color;
        UiTheme.Notice(this, message, color);
    }
}
