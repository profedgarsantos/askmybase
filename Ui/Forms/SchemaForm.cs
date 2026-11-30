using System.Diagnostics;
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
public partial class SchemaForm : AppForm
{
    private readonly ConnectionProfile _connection;
    private List<AiProviderConfig> _providers = new();
    private bool _busy;

    private bool IsNoSql => DatabaseKindInfo.IsNoSql(_connection.Kind);

    public SchemaForm(ConnectionProfile connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));

        InitializeComponent();

        // A faixa superior e montada aqui (e nao no designer) porque o designer de
        // Windows Forms nao consegue processar chamadas com tuplas e delegates.
        UiTheme.FillBanner(pnlTop,
            "Estrutura",
            IsNoSql
                ? "Resumo da estrutura do banco NoSQL interpretado pela IA, com as referências entre as coleções."
                : "Resumo da estrutura do banco interpretado pela IA, com os relacionamentos entre as tabelas.");

        Text = $"Estrutura — {connection.Display}";
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        txtHelp.Text = IsNoSql
            ? "Estrutura do banco NoSQL\r\n\r\n" +
              "Esta tela lê a estrutura atual do banco diretamente da conexão selecionada — as coleções " +
              "e os campos inferidos a partir de amostras de documentos (o NoSQL não declara chaves " +
              "estrangeiras nem tabelas).\r\n\r\n" +
              "Em vez de exibir a lista de coleções e campos, a estrutura é enviada à IA selecionada " +
              "acima, que devolve um resumo analítico: visão geral, entidades principais, referências " +
              "entre coleções, regras de negócio implícitas, riscos e recomendações.\r\n\r\n" +
              "O resumo fica guardado nesta conexão e é reaproveitado nas próximas aberturas da tela.\r\n\r\n" +
              "Use \"Ler e resumir\" sempre que a base mudar. As regras desta conexão são criadas na " +
              "tela Regras, a partir deste resumo e do código-fonte do projeto — quando a pasta é " +
              "informada lá."
            : "Estrutura do banco\r\n\r\n" +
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

        if (IsNoSql)
            hgSchema.ValuesSecondary.Heading = "Coleções, campos e referências interpretados pela IA";

        LoadProviders();
        ShowSummary();
    }

    // ---------------- Provedores e modelos ----------------

    private void LoadProviders()
    {
        try
        {
            // Provedores ativos e configurados (chave informada ou Claude via CLI); o
            // teste de chamada e opcional e, se a chave estiver errada, o erro aparece
            // ao clicar em "Ler e resumir".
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
                SetStatus("Informe a API key de uma IA (ou use o Claude via CLI) na tela de Inteligência Artificial.", UiTheme.Danger);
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
                .ForProvider(provider)
                .Select(m => m.ModelId)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(m => m, StringComparer.OrdinalIgnoreCase)
                .ToList();

            cboModel.Items.Clear();

            foreach (var model in models)
                cboModel.Items.Add(model);

            cboModel.Text = AppServices.Current.Providers.ModelFor(provider);
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao carregar os modelos: " + ex.Message, UiTheme.Danger);
        }
    }

    // ---------------- Resumo da estrutura ----------------

    private void ShowSummary()
    {
        var summary = string.IsNullOrWhiteSpace(_connection.SchemaSummary)
            ? "Nenhum resumo da estrutura foi gerado ainda.\r\n\r\n"
              + "Escolha a IA e o modelo acima e clique em \"Ler e resumir\"."
            : _connection.SchemaSummary;

        MarkdownRenderer.Render(rtbSummary, summary);
    }

    /// <summary>
    /// Gera o PDF do resumo da estrutura desta conexão. O cabeçalho identifica a
    /// conexão e o banco de dados usados na leitura.
    /// </summary>
    private void OnGeneratePdf(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_connection.SchemaSummary))
        {
            UiTheme.Warn(this, "Leia e resuma a estrutura antes de gerar o PDF.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Salvar estrutura em PDF",
            Filter = "PDF (*.pdf)|*.pdf",
            FileName = $"askmybase-estrutura-{SafeFileName(_connection.Name)}-{DateTime.Now:yyyyMMdd-HHmm}.pdf"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        UiTheme.BeginWait(this, "Gerando o PDF da estrutura...");

        try
        {
            var company = AppServices.Current.Company.Load();
            new ReportPdfService(company).BuildSchema(_connection, dialog.FileName);

            SetStatus("PDF gerado em " + dialog.FileName, UiTheme.Success);

            // Abre o arquivo para o usuário conferir o resultado.
            Process.Start(new ProcessStartInfo { FileName = dialog.FileName, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao gerar o PDF: " + ex.Message, UiTheme.Danger);
        }
        finally
        {
            UiTheme.EndWait();
        }
    }

    /// <summary>Limpa o nome da conexão para virar nome de arquivo válido.</summary>
    private static string SafeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string((name ?? string.Empty).Where(c => !invalid.Contains(c)).ToArray()).Trim();

        return cleaned.Length == 0 ? "estrutura" : cleaned;
    }

    private async void OnReadSchema(object? sender, EventArgs e) => await ReadAndSummarizeAsync();

    private async Task ReadAndSummarizeAsync()
    {
        var provider = CurrentProvider();

        if (provider is null)
        {
            UiTheme.Warn(this, "Informe a API key de uma IA (ou use o Claude via CLI) na tela de Inteligência Artificial.");
            return;
        }

        SetBusy(true);
        UiTheme.BeginWait(this, $"Lendo a estrutura de {_connection.Display}...");

        try
        {
            var schema = await AppServices.Current.Analysis.ReadSchemaAsync(_connection);

            if (schema.Tables.Count == 0)
            {
                SetStatus(EmptySchemaMessage(), UiTheme.Danger);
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

    /// <summary>Explica por que a estrutura veio vazia, conforme o tipo da conexão.</summary>
    private string EmptySchemaMessage() => _connection.Kind switch
    {
        DatabaseKind.MongoDb => _connection.Databases.Count == 0
            ? "O MongoDB não retornou coleções. Informe o banco de dados na conexão (Configurações) ou escolha um banco que tenha dados."
            : $"O MongoDB não retornou coleções em '{_connection.DatabasesDisplay}'. Confira o nome do banco informado na conexão.",
        DatabaseKind.Firebase => "O Firestore não retornou coleções raiz. Confira o ProjectId, o DatabaseId e o arquivo de credenciais, e verifique se o projeto tem coleções na raiz.",
        _ => "O banco não retornou tabelas para esta conexão."
    };

    private void OnClose(object? sender, EventArgs e) => Close();

    private void SetBusy(bool busy)
    {
        _busy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

        btnRead.Enabled = !busy;
        btnPdf.Enabled = !busy;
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
