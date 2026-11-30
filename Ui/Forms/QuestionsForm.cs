using System.Diagnostics;
using AskMyBase.Models;
using AskMyBase.Services;
using AskMyBase.Services.Database;
using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>
/// Tela de perguntas de UMA conexão, no modelo do MicroedCB: faixa superior com
/// os links globais, a lista de perguntas salvas a esquerda e, a direita, o
/// editor em abas (Pergunta / Resultado / Ajuda) com os botoes de acao embaixo.
/// O usuario faz a pergunta, a IA gera o SQL com base nas regras da conexao,
/// o SQL e executado no banco e a IA devolve a resposta, que fica salva na lista.
/// </summary>
public partial class QuestionsForm : AppForm
{
    private sealed class QuestionRow
    {
        public long Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Pergunta { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Data { get; set; } = string.Empty;
    }

    private readonly ConnectionProfile _connection;
    private List<AnalysisQuestion> _questions = new();
    private List<AiProviderConfig> _providers = new();
    private List<ModelCatalogEntry> _models = new();
    private AnalysisQuestion? _current;
    private bool _loading;
    private bool _busy;

    /// <summary>Pergunta ja executada: o texto fica travado e so resta excluir.</summary>
    private bool _locked;

    public QuestionsForm(ConnectionProfile connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));

        InitializeComponent();
        Text = "Perguntas — " + connection.Display;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        ApplyDatabaseKindTexts();
        Reload();
        LoadProviders();

        // A tela abre pronta para uma nova pergunta, com o provedor e o modelo
        // padrao da tela de Inteligencia Artificial ja selecionados.
        OnNewQuestion(null, EventArgs.Empty);
    }

    /// <summary>Ajusta os rotulos ao tipo do banco: NoSQL nao tem SQL.</summary>
    private void ApplyDatabaseKindTexts()
    {
        if (DatabaseKindInfo.IsNoSql(_connection.Kind))
            lblQSql.Values.Text = "Consulta NoSQL";
    }

    // ---------------- Carga ----------------

    private void LoadProviders()
    {
        try
        {
            _providers = AppServices.Current.Providers.GetReady();

            cboProvider.Items.Clear();

            foreach (var provider in _providers)
                cboProvider.Items.Add(provider.Display);

            if (cboProvider.Items.Count > 0)
            {
                // Seleciona o provedor padrao definido na tela de Inteligencia Artificial.
                var index = AppServices.Current.Providers.IndexOfDefault(_providers);
                cboProvider.SelectedIndex = index >= 0 ? index : 0;
            }
            else
                Notify("Configure uma IA (ativa e com a API key informada) na tela de Inteligência Artificial.", UiTheme.Danger);
        }
        catch (Exception ex)
        {
            Notify("Falha ao carregar os provedores: " + ex.Message, UiTheme.Danger);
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
            _models = AppServices.Current.Catalog.ForProvider(provider);

            cboModel.Items.Clear();

            foreach (var model in _models.Select(m => m.ModelId).Distinct(StringComparer.OrdinalIgnoreCase))
                cboModel.Items.Add(model);

            cboModel.Text = AppServices.Current.Providers.ModelFor(provider);
        }
        catch (Exception ex)
        {
            Notify("Falha ao listar os modelos: " + ex.Message, UiTheme.Danger);
        }
    }

    private void Reload(long? selectId = null)
    {
        try
        {
            _questions = AppServices.Current.Questions.GetByConnection(_connection.Id);

            var rows = _questions.Select(q => new QuestionRow
            {
                Id = q.Id,
                Nome = q.Name,
                Descricao = q.DescriptionDisplay,
                Pergunta = q.TextDisplay,
                Status = q.StatusDisplay,
                Data = q.DataDisplay
            }).ToList();

            _loading = true;
            gridQuestions.DataSource = rows;

            if (rows.Count > 0)
            {
                var index = selectId is null ? 0 : rows.FindIndex(r => r.Id == selectId.Value);

                if (index < 0)
                    index = 0;

                gridQuestions.ClearSelection();
                gridQuestions.Rows[index].Selected = true;
                _loading = false;

                LoadDetails(_questions[index]);
            }
            else
            {
                _loading = false;
                ClearDetails();
            }

            Notify($"{_questions.Count} pergunta(s) na conexão '{_connection.Name}'.", UiTheme.Muted);
        }
        catch (Exception ex)
        {
            _loading = false;
            Notify("Falha ao carregar as perguntas: " + ex.Message, UiTheme.Danger);
        }
    }

    private void OnRefresh(object? sender, EventArgs e) => Reload();

    private void OnQuestionSelectionChanged(object? sender, EventArgs e)
    {
        if (_loading)
            return;

        if (gridQuestions.CurrentRow?.DataBoundItem is not QuestionRow row)
            return;

        var question = _questions.FirstOrDefault(q => q.Id == row.Id);

        if (question is not null)
            LoadDetails(question);
    }

    private void LoadDetails(AnalysisQuestion question)
    {
        _current = question;
        txtQName.Text = question.Name;
        txtQDescription.Text = question.Description;
        txtQText.Text = question.Text;
        txtSql.Text = string.IsNullOrWhiteSpace(question.SqlGenerated) && DatabaseKindInfo.IsNoSql(_connection.Kind)
            ? "Este banco é NoSQL (MongoDB/Firestore): não há SQL. A IA respondeu a partir da estrutura, "
              + "das amostras de documentos e das regras."
            : question.SqlGenerated;
        RenderAnswer(question.Answer);

        if (!string.IsNullOrWhiteSpace(question.ProviderName))
        {
            var index = _providers.FindIndex(p =>
                p.Display.Equals(question.ProviderName, StringComparison.OrdinalIgnoreCase));

            if (index >= 0)
                cboProvider.SelectedIndex = index;
        }

        if (!string.IsNullOrWhiteSpace(question.Model))
            cboModel.Text = question.Model;

        ApplyLock(question);
    }

    private void ClearDetails()
    {
        _current = null;
        txtQName.Text = string.Empty;
        txtQDescription.Text = string.Empty;
        txtQText.Text = string.Empty;
        txtSql.Text = string.Empty;
        RenderAnswer(string.Empty);
        ApplyLock(null);
    }

    /// <summary>
    /// Depois de obtido o resultado a pergunta nao pode mais ser alterada: os
    /// campos ficam somente leitura e a unica acao disponivel passa a ser excluir.
    /// </summary>
    private void ApplyLock(AnalysisQuestion? question)
    {
        _locked = question?.LastRunUtc is not null;

        txtQName.ReadOnly = _locked;
        txtQDescription.ReadOnly = _locked;
        txtQText.ReadOnly = _locked;
        btnRun.Enabled = !_locked && !_busy;
        cboProvider.Enabled = !_locked && !_busy;
        cboModel.Enabled = !_locked && !_busy;
    }

    // ---------------- Ações ----------------

    private void OnNewQuestion(object? sender, EventArgs e)
    {
        var nextOrder = _questions.Select(q => q.SortOrder).DefaultIfEmpty(0).Max() + 1;

        _loading = true;
        gridQuestions.ClearSelection();
        _loading = false;

        ClearDetails();

        _current = new AnalysisQuestion
        {
            ConnectionId = _connection.Id,
            IsEnabled = true,
            SortOrder = nextOrder
        };

        // Ao criar uma pergunta nova, volta para a aba de edicao da pergunta.
        tabMain.SelectedTab = tabQuestion;
        txtQName.Focus();

        Notify("Nova pergunta: informe o nome e a pergunta e clique em Executar.", UiTheme.Muted);
    }

    private async void OnRun(object? sender, EventArgs e) => await RunCurrentAsync();

    private async Task RunCurrentAsync()
    {
        if (_busy)
            return;

        if (_current is null)
        {
            UiTheme.Warn(this, "Clique em 'Nova pergunta' ou selecione uma pergunta da lista.");
            return;
        }

        var provider = CurrentProvider();

        if (provider is null)
        {
            UiTheme.Warn(this, "Selecione a IA que responderá a pergunta.");
            return;
        }

        if (string.IsNullOrWhiteSpace(provider.ApiKey) && provider.Mode == AiInvocationMode.Api)
        {
            UiTheme.Warn(this, $"{provider.Display}: cadastre a API key na tela de Inteligência Artificial.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtQName.Text))
        {
            UiTheme.Warn(this, "Informe o nome da pergunta.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtQText.Text))
        {
            UiTheme.Warn(this, "Informe a pergunta.");
            return;
        }

        // Sem regras ativas a IA nao tem criterio para responder.
        var rules = AppServices.Current.Rules.GetByConnection(_connection.Id).Where(r => r.IsEnabled).ToList();

        if (rules.Count == 0)
        {
            UiTheme.Warn(this, "Esta conexão não tem regras ativas. Crie ou ative ao menos uma regra"
                + " na tela Regras antes de executar a pergunta.");
            return;
        }

        var question = _current;
        var model = cboModel.Text.Trim();

        question.Name = txtQName.Text.Trim();
        question.Description = txtQDescription.Text.Trim();
        question.Text = txtQText.Text.Trim();
        question.ProviderName = provider.Display;
        question.Model = string.IsNullOrWhiteSpace(model) ? provider.EffectiveModel : model;

        try
        {
            Save(question);
        }
        catch (Exception ex)
        {
            Notify("Falha ao salvar a pergunta: " + ex.Message, UiTheme.Danger);
            return;
        }

        var request = new AnalysisRequest
        {
            Connection = _connection,
            Provider = provider,
            Model = question.Model,
            Question = question.Text,
            Rules = rules,
            IncludeSamples = true,
            SampleRows = 5,
            MaxSampleTables = 10,
            SourceCodeDigest = AppServices.Current.LastScan?.Digest
        };

        SetBusy(true);
        Notify("Iniciando a consulta...", UiTheme.Muted);
        UiTheme.BeginWait(this, "Iniciando a consulta...");

        try
        {
            var outcome = await AppServices.Current.Analysis.AskAsync(request, message => Notify(message, UiTheme.Muted));

            question.SqlGenerated = outcome.Sql;

            question.Answer = outcome.Ok
                ? outcome.Answer
                : "Falha: " + outcome.Error;

            if (!string.IsNullOrWhiteSpace(outcome.ProviderName))
                question.ProviderName = outcome.ProviderName;

            if (!string.IsNullOrWhiteSpace(outcome.Model))
                question.Model = outcome.Model;

            question.LastRunUtc = DateTime.UtcNow;

            try
            {
                Save(question);
            }
            catch (Exception ex)
            {
                Notify("Falha ao gravar o resultado: " + ex.Message, UiTheme.Danger);
            }

            Reload(question.Id);

            // Ao obter o resultado, mostra a aba com o SQL e a resposta da IA.
            tabMain.SelectedTab = tabResult;

            Notify(outcome.Ok
                    ? $"Pergunta '{question.Name}' respondida em {outcome.ElapsedMs / 1000.0:N1}s."
                    : "Falha na consulta: " + outcome.Error,
                outcome.Ok ? UiTheme.Success : UiTheme.Danger);
        }
        catch (Exception ex)
        {
            Notify("Falha na consulta: " + ex.Message, UiTheme.Danger);
        }
        finally
        {
            UiTheme.EndWait();
            SetBusy(false);
        }
    }

    private void OnDeleteQuestion(object? sender, EventArgs e)
    {
        var question = _current;

        if (question is null || question.Id == 0)
        {
            UiTheme.Warn(this, "Selecione uma pergunta salva para excluir.");
            return;
        }

        if (!UiTheme.Confirm(this, $"Excluir a pergunta '{question.Name}'?"))
            return;

        try
        {
            AppServices.Current.Questions.Delete(question.Id);
            Reload();
            Notify($"Pergunta '{question.Name}' excluída.", UiTheme.Success);
        }
        catch (Exception ex)
        {
            Notify("Falha ao excluir a pergunta: " + ex.Message, UiTheme.Danger);
        }
    }

    // ---------------- Relatório em PDF ----------------

    /// <summary>Numero maximo de linhas da consulta trazidas para a tabela do PDF.</summary>
    private const int PdfResultRows = 200;

    private async void OnGeneratePdf(object? sender, EventArgs e)
    {
        var question = _current;

        if (question is null || question.Id == 0)
        {
            UiTheme.Warn(this, "Selecione uma pergunta salva para gerar o PDF.");
            return;
        }

        if (string.IsNullOrWhiteSpace(question.Answer))
        {
            UiTheme.Warn(this, "Execute a pergunta antes de gerar o PDF.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Salvar relatório em PDF",
            Filter = "PDF (*.pdf)|*.pdf",
            FileName = $"askmybase-{SafeFileName(question.Name)}-{DateTime.Now:yyyyMMdd-HHmm}.pdf"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        UiTheme.BeginWait(this, "Gerando o relatório em PDF...");

        try
        {
            // Reexecuta o SQL salvo para montar a tabela de dados no relatório.
            var data = await RunPdfQueryAsync(question);

            var company = AppServices.Current.Company.Load();
            new ReportPdfService(company).Build(question, _connection, dialog.FileName, data);

            Notify("PDF gerado em " + dialog.FileName, UiTheme.Success);

            // Abre o arquivo para o usuário conferir o resultado.
            Process.Start(new ProcessStartInfo { FileName = dialog.FileName, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Notify("Falha ao gerar o PDF: " + ex.Message, UiTheme.Danger);
        }
        finally
        {
            UiTheme.EndWait();
        }
    }

    /// <summary>Executa o SQL salvo da pergunta e devolve o resultado, quando houver dados.</summary>
    private async Task<QueryResult?> RunPdfQueryAsync(AnalysisQuestion question)
    {
        if (string.IsNullOrWhiteSpace(question.SqlGenerated))
            return null;

        try
        {
            var connector = AppServices.Current.Connectors.For(_connection);

            if (!connector.SupportsSql)
                return null;

            SetBusy(true);
            var result = await connector.RunQueryAsync(_connection, question.SqlGenerated, PdfResultRows);

            return result.Ok && result.Rows.Count > 0 ? result : null;
        }
        catch
        {
            // A tabela é complementar: se a consulta falhar, o PDF segue só com a resposta.
            return null;
        }
        finally
        {
            SetBusy(false);
        }
    }

    /// <summary>Limpa o nome da pergunta para virar um nome de arquivo válido.</summary>
    private static string SafeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string((name ?? string.Empty).Where(c => !invalid.Contains(c)).ToArray()).Trim();

        return cleaned.Length == 0 ? "pergunta" : cleaned;
    }

    // ---------------- Auxiliares ----------------

    private static void Save(AnalysisQuestion question)
    {
        if (question.Id == 0)
            AppServices.Current.Questions.Insert(question);
        else
            AppServices.Current.Questions.Update(question);
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

        btnNew.Enabled = !busy;
        btnDelete.Enabled = !busy;
        btnRefresh.Enabled = !busy;
        btnPdf.Enabled = !busy;
        btnRun.Enabled = !busy && !_locked;
        cboProvider.Enabled = !busy && !_locked;
        cboModel.Enabled = !busy && !_locked;
    }

    private void Notify(string message, System.Drawing.Color color)
    {
        lblStatus.Text = message;
        lblStatus.StateCommon.ShortText.Color1 = color;
        UiTheme.Notice(this, message, color);
    }

    // ---------------- Resposta formatada ----------------

    /// <summary>
    /// Mostra a resposta da IA interpretando o Markdown que ela costuma devolver
    /// (titulos, listas, negrito, italico, codigo e tabelas), para que o texto
    /// apareca formatado em vez de exibir os marcadores.
    /// </summary>
    private void RenderAnswer(string? markdown) => MarkdownRenderer.Render(rtbAnswer, markdown);
}
