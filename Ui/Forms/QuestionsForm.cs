using AskMyBase.Models;
using AskMyBase.Services;
using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>
/// Tela de perguntas de UMA conexão, no modelo do MicroedCB: faixa superior com
/// os links globais, a lista de perguntas salvas a esquerda e, a direita, o
/// editor em abas (Pergunta / Resultado / Ajuda) com os botoes de acao embaixo.
/// O usuario faz a pergunta, a IA gera o SQL com base nas regras da conexao,
/// o SQL e executado no banco e a IA devolve a resposta, que fica salva na lista.
/// </summary>
public partial class QuestionsForm : KryptonForm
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
        LoadProviders();
        Reload();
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
                cboProvider.SelectedIndex = 0;
            else
                Notify("Cadastre e teste uma IA na tela de Inteligência Artificial.", UiTheme.Danger);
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
            _models = AppServices.Current.Catalog.ForProvider(provider.Kind);

            cboModel.Items.Clear();

            foreach (var model in _models.Select(m => m.ModelId).Distinct(StringComparer.OrdinalIgnoreCase))
                cboModel.Items.Add(model);

            cboModel.Text = provider.EffectiveModel;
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
        txtSql.Text = question.SqlGenerated;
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
            Rules = AppServices.Current.Rules.GetByConnection(_connection.Id).Where(r => r.IsEnabled).ToList(),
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

    private static readonly Font AnswerProseFont = new("Segoe UI", 9.5F);
    private static readonly Font AnswerCodeFont = new("Consolas", 9.5F);

    private static readonly Font[] AnswerHeadingFonts =
    {
        new("Segoe UI Semibold", 13F),
        new("Segoe UI Semibold", 11.5F),
        new("Segoe UI Semibold", 10.5F),
        new("Segoe UI Semibold", 9.5F)
    };

    private readonly Dictionary<(string Family, float Size, FontStyle Style), Font> _answerFonts = new();

    /// <summary>
    /// Mostra a resposta da IA interpretando o Markdown que ela costuma devolver
    /// (titulos, listas, negrito, italico, codigo e tabelas), para que o texto
    /// apareca formatado em vez de exibir os marcadores.
    /// </summary>
    private void RenderAnswer(string? markdown)
    {
        rtbAnswer.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(markdown))
            return;

        var lines = markdown!.Replace("\r\n", "\n").Split('\n');
        var inCode = false;

        foreach (var raw in lines)
        {
            var line = raw.TrimEnd();
            var trimmed = line.Trim();

            if (trimmed.StartsWith("```", StringComparison.Ordinal))
            {
                inCode = !inCode;
                continue;
            }

            if (inCode)
            {
                AppendAnswerText("    " + line, AnswerCodeFont, rtbAnswer.ForeColor);
                AppendAnswerNewLine();
                continue;
            }

            if (trimmed.Length == 0)
            {
                AppendAnswerNewLine();
                continue;
            }

            if (trimmed is "---" or "***" or "___")
            {
                AppendAnswerText(new string('─', 50), AnswerProseFont, UiTheme.Muted);
                AppendAnswerNewLine();
                continue;
            }

            var level = 0;
            while (level < trimmed.Length && trimmed[level] == '#')
                level++;

            if (level is > 0 and <= 6 && level < trimmed.Length && trimmed[level] == ' ')
            {
                var heading = AnswerHeadingFonts[Math.Min(level, AnswerHeadingFonts.Length) - 1];
                AppendAnswerInline(trimmed[(level + 1)..], heading, UiTheme.Accent, bold: true);
                AppendAnswerNewLine();
                continue;
            }

            if (trimmed.StartsWith("> ", StringComparison.Ordinal))
            {
                AppendAnswerText("    ", AnswerProseFont, UiTheme.Muted);
                AppendAnswerInline(trimmed[2..], AnswerProseFont, UiTheme.Muted, italic: true);
                AppendAnswerNewLine();
                continue;
            }

            if (trimmed.StartsWith("- ", StringComparison.Ordinal) ||
                trimmed.StartsWith("* ", StringComparison.Ordinal) ||
                trimmed.StartsWith("+ ", StringComparison.Ordinal))
            {
                AppendAnswerText("  •  ", AnswerProseFont, UiTheme.Accent);
                AppendAnswerInline(trimmed[2..], AnswerProseFont, rtbAnswer.ForeColor);
                AppendAnswerNewLine();
                continue;
            }

            if (trimmed.StartsWith('|') && trimmed.EndsWith('|'))
            {
                // Linha separadora de tabela (|---|---|) nao agrega nada na leitura.
                if (trimmed.Replace("|", string.Empty).Replace("-", string.Empty)
                    .Replace(":", string.Empty).Trim().Length == 0)
                    continue;

                var cells = trimmed.Trim('|').Split('|').Select(c => c.Trim());
                AppendAnswerText("  " + string.Join("   ", cells), AnswerCodeFont, rtbAnswer.ForeColor);
                AppendAnswerNewLine();
                continue;
            }

            AppendAnswerInline(trimmed, AnswerProseFont, rtbAnswer.ForeColor);
            AppendAnswerNewLine();
        }
    }

    /// <summary>Grava um trecho aplicando negrito, italico, codigo em linha e links.</summary>
    private void AppendAnswerInline(string text, Font font, System.Drawing.Color color,
        bool bold = false, bool italic = false)
    {
        var index = 0;

        while (index < text.Length)
        {
            if (TryReadDelimited(text, index, "**", out var inner, out var next) ||
                TryReadDelimited(text, index, "__", out inner, out next))
            {
                AppendAnswerText(inner, font, color, bold: true, italic: italic);
                index = next;
                continue;
            }

            if (TryReadDelimited(text, index, "`", out inner, out next))
            {
                AppendAnswerText(inner, AnswerCodeFont, color, bold: bold, italic: italic);
                index = next;
                continue;
            }

            if (TryReadDelimited(text, index, "*", out inner, out next))
            {
                AppendAnswerText(inner, font, color, bold: bold, italic: true);
                index = next;
                continue;
            }

            if (text[index] == '[' && text.IndexOf("](", index, StringComparison.Ordinal) is var labelEnd
                && labelEnd > index && text.IndexOf(')', labelEnd + 2) is var urlEnd && urlEnd > labelEnd)
            {
                AppendAnswerText(text[(index + 1)..labelEnd] + " (" + text[(labelEnd + 2)..urlEnd] + ")",
                    font, UiTheme.Accent, bold: bold, italic: italic);
                index = urlEnd + 1;
                continue;
            }

            var runStart = index;

            while (index < text.Length && text[index] is not ('*' or '_' or '`' or '['))
                index++;

            AppendAnswerText(text[runStart..index], font, color, bold, italic);
        }
    }

    /// <summary>Le um trecho entre dois marcadores iguais (por exemplo **negrito**).</summary>
    private static bool TryReadDelimited(string text, int start, string delimiter,
        out string inner, out int next)
    {
        inner = string.Empty;
        next = start;

        if (!text.AsSpan(start).StartsWith(delimiter, StringComparison.Ordinal))
            return false;

        var from = start + delimiter.Length;
        var end = text.IndexOf(delimiter, from, StringComparison.Ordinal);

        if (end <= from)
            return false;

        inner = text[from..end];
        next = end + delimiter.Length;
        return true;
    }

    private void AppendAnswerText(string text, Font font, System.Drawing.Color color,
        bool bold = false, bool italic = false)
    {
        if (string.IsNullOrEmpty(text))
            return;

        rtbAnswer.SelectionFont = AnswerFont(font, bold, italic);
        rtbAnswer.SelectionColor = color;
        rtbAnswer.AppendText(text);
    }

    private void AppendAnswerNewLine() => rtbAnswer.AppendText(Environment.NewLine);

    /// <summary>Reaproveita as fontes usadas na resposta (evita criar uma por trecho).</summary>
    private Font AnswerFont(Font baseFont, bool bold, bool italic)
    {
        var style = FontStyle.Regular;

        if (bold || baseFont.Bold)
            style |= FontStyle.Bold;

        if (italic || baseFont.Italic)
            style |= FontStyle.Italic;

        var key = (baseFont.FontFamily.Name, baseFont.Size, style);

        if (_answerFonts.TryGetValue(key, out var cached))
            return cached;

        var font = new Font(baseFont.FontFamily, baseFont.Size, style);
        _answerFonts[key] = font;

        return font;
    }
}
