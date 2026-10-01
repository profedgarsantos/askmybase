using AskMyBase.Core;
using AskMyBase.Models;
using AskMyBase.Services;
using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>
/// Tela inicial no modelo do MicroedCB: faixa superior com os botoes de navegacao
/// global, lista de conexoes a esquerda e, a direita, os dados da conexao escolhida
/// em abas (Conexao / Sobre), com os botoes de acao embaixo.
/// </summary>
public partial class ConnectionsForm : KryptonForm
{
    private readonly List<ConnectionProfile> _items = new();
    private bool _loading;

    public ConnectionsForm()
    {
        InitializeComponent();

        // A faixa superior e montada aqui (e nao no designer) porque o designer de
        // Windows Forms nao consegue processar chamadas com tuplas e delegates.
        UiTheme.FillBanner(pnlTop,
            "Conexões",
            "Conexões multi-banco, regras por conexão, leitura de código-fonte e análise com IA.",
            ("Administração", OnOpenAdmin),
            ("Inteligência Artificial", OnOpenAi),
            ("Sobre", OnAbout));
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        txtAbout.Text =
            $"{AppConstants.AppName} {AppConstants.Version}\r\n\r\n" +
            "Conexões multi-banco (MySQL/MariaDB, PostgreSQL, SQL Server, MongoDB e Firebase),\r\n" +
            "regras e perguntas por conexão, leitura de código-fonte e análise com IA.\r\n\r\n" +
            "Navegue pelas conexões na lista à esquerda. Cada conexão tem suas próprias\r\n" +
            "regras, perguntas e pastas de código-fonte.\r\n\r\n" +
            $"Pasta de dados: {AppPaths.Root}";

        // Os dados só podem ser lidos depois que o cofre for desbloqueado (ver Program.Main).
        if (AppServices.IsUnlocked)
        {
            InitializeData();
        }
        else
        {
            // Deixa a tela em espera ate o desbloqueio da senha mestra terminar.
            SetStatus("Aguardando o desbloqueio do cofre...");
            UseWaitCursor = true;
        }
    }

    /// <summary>Carrega os dados da tela. Chamado depois do desbloqueio da senha mestra.</summary>
    public void InitializeData() => RefreshData(wait: true);

    // ---------------- Dados ----------------

    private void RefreshData(bool wait = false)
    {
        if (wait)
        {
            StartReloadInBackground();
            return;
        }

        try
        {
            ApplyConnections(AppServices.Current.Connections.GetAll(txtFilter.Text));
            SetStatus($"{_items.Count} conexão(ões).");
        }
        catch (Exception ex)
        {
            _loading = false;
            SetStatus("Falha ao carregar: " + ex.Message, UiTheme.Danger);
        }
    }

    /// <summary>
    /// Mostra a janela de espera e le as conexoes em segundo plano, devolvendo o
    /// resultado para a thread da interface. Assim a janela de espera aparece
    /// antes da consulta ao cofre e a tela continua respondendo durante a leitura.
    /// </summary>
    private void StartReloadInBackground()
    {
        SetStatus("Carregando as conexões salvas...");
        UiTheme.BeginWait(this, "Carregando as conexões salvas...");
        UseWaitCursor = true;
        Cursor.Current = Cursors.WaitCursor;

        // Desenha a janela de espera antes de a consulta ser disparada.
        Application.DoEvents();

        var filter = txtFilter.Text;

        Task.Run(() =>
        {
            List<ConnectionProfile> loaded;
            string? failure = null;

            try
            {
                loaded = AppServices.Current.Connections.GetAll(filter);
            }
            catch (Exception ex)
            {
                loaded = new List<ConnectionProfile>();
                failure = ex.Message;
            }

            BeginInvoke(() => FinishReload(loaded, failure));
        });
    }

    private void FinishReload(List<ConnectionProfile> loaded, string? failure)
    {
        UiTheme.EndWait();
        UseWaitCursor = false;
        Cursor.Current = Cursors.Default;

        if (failure is not null)
        {
            _loading = false;
            SetStatus("Falha ao carregar: " + failure, UiTheme.Danger);
            return;
        }

        try
        {
            ApplyConnections(loaded);
            SetStatus($"{_items.Count} conexão(ões).");
        }
        catch (Exception ex)
        {
            _loading = false;
            SetStatus("Falha ao carregar: " + ex.Message, UiTheme.Danger);
        }
    }

    /// <summary>Preenche a lista e os detalhes com as conexoes recem-lidas.</summary>
    private void ApplyConnections(List<ConnectionProfile> loaded)
    {
        var selectedId = SelectedConnection()?.Id;

        _items.Clear();
        _items.AddRange(loaded);

        _loading = true;
        lstConnections.Items.Clear();

        foreach (var connection in _items)
            lstConnections.Items.Add(connection.Name);

        _loading = false;

        if (_items.Count > 0)
            SelectRow(selectedId ?? _items[0].Id);
        else
            ClearDetails();
    }

    private void SelectRow(long id)
    {
        var index = _items.FindIndex(c => c.Id == id);

        if (index < 0)
            index = 0;

        if (index >= lstConnections.Items.Count)
            return;

        _loading = true;
        lstConnections.SelectedIndex = index;
        _loading = false;

        UpdateDetails();
    }

    private void OnSelectionChanged(object? sender, EventArgs e)
    {
        if (_loading)
            return;

        UpdateDetails();
    }

    private ConnectionProfile? SelectedConnection()
    {
        var index = lstConnections.SelectedIndex;

        return index >= 0 && index < _items.Count ? _items[index] : null;
    }

    private ConnectionProfile? RequireSelection()
    {
        var connection = SelectedConnection();

        if (connection is null)
            UiTheme.Warn(this, "Selecione uma conexão na lista.");

        return connection;
    }

    // ---------------- Detalhes ----------------

    private void UpdateDetails()
    {
        var connection = SelectedConnection();

        if (connection is null)
        {
            ClearDetails();
            return;
        }

        lblNameValue.Values.Text = connection.Name;
        lblTypeValue.Values.Text = DatabaseKindInfo.Display(connection.Kind);
        lblServerValue.Values.Text = connection.Target;
        lblDatabasesValue.Values.Text = connection.DatabasesDisplay;
        lblFolderValue.Values.Text = string.IsNullOrWhiteSpace(connection.SourceFolder)
            ? "(não informada)"
            : connection.SourceFolder;
        lblTestValue.Values.Text = connection.TestDisplay;
    }

    private void ClearDetails()
    {
        lblNameValue.Values.Text = "—";
        lblTypeValue.Values.Text = "—";
        lblServerValue.Values.Text = "—";
        lblDatabasesValue.Values.Text = "—";
        lblFolderValue.Values.Text = "—";
        lblTestValue.Values.Text = "—";
    }

    private void SetStatus(string message, Color? color = null)
    {
        var tone = color ?? UiTheme.Muted;

        lblStatus.Values.Text = message;
        lblStatus.StateCommon.ShortText.Color1 = tone;
        UiTheme.Notice(this, message, tone);
    }

    // ---------------- Acoes de conexao ----------------

    private void OnNew(object? sender, EventArgs e)
    {
        using var dialog = new ConnectionEditForm(null);

        if (dialog.ShowDialog(this) == DialogResult.OK)
            RefreshData();
    }

    private void OnEdit(object? sender, EventArgs e)
    {
        var connection = RequireSelection();

        if (connection is null)
            return;

        using var dialog = new ConnectionEditForm(connection);

        if (dialog.ShowDialog(this) == DialogResult.OK)
            RefreshData();
    }

    private void OnDuplicate(object? sender, EventArgs e)
    {
        var connection = RequireSelection();

        if (connection is null)
            return;

        var copy = connection.Clone();
        copy.Id = 0;
        copy.Name = connection.Name + " (cópia)";

        AppServices.Current.Connections.Insert(copy);
        RefreshData();
        SetStatus($"Conexão '{copy.Name}' duplicada.", UiTheme.Success);
    }

    private void OnDelete(object? sender, EventArgs e)
    {
        var connection = RequireSelection();

        if (connection is null)
            return;

        if (!UiTheme.Confirm(this, $"Excluir a conexão '{connection.Name}'?\nAs regras e perguntas dela também serão removidas."))
            return;

        AppServices.Current.Connections.Delete(connection.Id);
        RefreshData();
        SetStatus($"Conexão '{connection.Name}' excluída.", UiTheme.Success);
    }

    private async void OnTest(object? sender, EventArgs e)
    {
        var connection = RequireSelection();

        if (connection is null)
            return;

        SetStatus($"Testando '{connection.Name}'...");

        try
        {
            var result = await AppServices.Current.Connectors.For(connection).TestAsync(connection);
            AppServices.Current.Connections.UpdateTestResult(connection.Id, result.Ok, result.Message);
            RefreshData();
            SetStatus(result.Ok
                    ? $"'{connection.Name}': {result.Message}"
                    : $"'{connection.Name}': falhou — {result.Message}",
                result.Ok ? UiTheme.Success : UiTheme.Danger);
        }
        catch (Exception ex)
        {
            SetStatus("Falha no teste: " + ex.Message, UiTheme.Danger);
        }
    }

    private void OnSchema(object? sender, EventArgs e)
    {
        var connection = RequireSelection();

        if (connection is null)
            return;

        using var dialog = new SchemaForm(connection);
        dialog.ShowDialog(this);
    }

    private void OnFilterChanged(object? sender, EventArgs e) => RefreshData();

    // ---------------- Janelas da conexao ----------------

    private void OnListDoubleClick(object? sender, EventArgs e)
    {
        var connection = SelectedConnection();

        if (connection is not null)
            OpenRules(connection);
    }

    private void OnOpenRulesClicked(object? sender, EventArgs e)
    {
        var connection = RequireSelection();

        if (connection is not null)
            OpenRules(connection);
    }

    private void OnOpenQuestionsClicked(object? sender, EventArgs e)
    {
        var connection = RequireSelection();

        if (connection is not null)
            OpenQuestions(connection);
    }

    /// <summary>
    /// As regras saem da estrutura do banco interpretada pela IA; sem esse resumo
    /// a tela explica o motivo e nao abre.
    /// </summary>
    private void OpenRules(ConnectionProfile connection)
    {
        if (string.IsNullOrWhiteSpace(connection.SchemaSummary))
        {
            UiTheme.Warn(this,
                $"A conexão '{connection.Name}' ainda não tem a estrutura analisada,"
                + " e as regras técnicas são criadas a partir dela."
                + Environment.NewLine + Environment.NewLine
                + "Abra \"Estrutura\", escolha a IA e clique em \"Ler e resumir\"."
                + " Depois volte aqui para gerar e revisar as regras.");

            return;
        }

        new RulesForm(connection).Show(this);
    }

    /// <summary>
    /// As perguntas precisam da estrutura do banco ou, na falta dela, de regras
    /// cadastradas nesta conexao. Sem nenhuma das duas, explica e nao abre.
    /// </summary>
    private void OpenQuestions(ConnectionProfile connection)
    {
        if (string.IsNullOrWhiteSpace(connection.SchemaSummary) && !HasRules(connection))
        {
            UiTheme.Warn(this,
                $"A conexão '{connection.Name}' ainda não tem a estrutura analisada nem regras."
                + " A IA precisa de uma das duas para responder sobre este banco."
                + Environment.NewLine + Environment.NewLine
                + "Abra \"Estrutura\" e use \"Ler e resumir\", ou crie regras na tela \"Regras\".");

            return;
        }

        new QuestionsForm(connection).Show(this);
    }

    /// <summary>Existe alguma regra (gerada ou escrita por voce) nesta conexao?</summary>
    private static bool HasRules(ConnectionProfile connection)
        => AppServices.Current.Rules.GetByConnection(connection.Id).Count > 0;

    // ---------------- Janelas globais ----------------

    private void OnOpenAi(object? sender, EventArgs e)
        => new AiProvidersForm().Show(this);

    private void OnOpenAdmin(object? sender, EventArgs e)
        => new AdminForm().Show(this);

    private void OnAbout(object? sender, EventArgs e)
    {
        // O botao "Sobre" da faixa superior apenas abre a aba Sobre desta tela.
        tabMain.SelectedTab = tabAbout;
    }
}
