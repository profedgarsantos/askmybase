using System.Diagnostics;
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
public partial class ConnectionsForm : AppForm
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
            ("Documentação", OnOpenHelp),
            ("Sobre", OnAbout));
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        MarkdownRenderer.Render(txtAbout, BuildAboutMarkdown());

        // A abertura do cofre e a leitura inicial rodam em segundo plano, com a
        // janela de espera visivel (ver StartupAsync). Aqui apenas indicamos isso.
        SetStatus("Abrindo o cofre...");
        UseWaitCursor = true;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        // O loop de mensagens ja esta ativo: dispara a abertura e a carga.
        _ = StartupAsync();
    }

    /// <summary>
    /// Abre o cofre (senha lembrada ou digitada) e carrega as conexoes. Tudo roda em
    /// segundo plano, para que a janela de espera apareca antes de qualquer trabalho.
    /// </summary>
    private async Task StartupAsync()
    {
        if (!AppServices.IsUnlocked && !await UnlockAsync())
        {
            Close();
            return;
        }

        StartReloadInBackground();
    }

    /// <summary>Usa a senha lembrada quando existir; caso contrario pede a senha mestra.</summary>
    private async Task<bool> UnlockAsync()
    {
        if (CredentialStore.TryLoad(out var savedKey))
        {
            if (await TryOpenVaultAsync(savedKey))
                return true;

            // Senha lembrada invalida (banco recriado, outro usuario, etc.).
            CredentialStore.Clear();
        }

        using var passwordForm = new MasterPasswordForm();

        if (passwordForm.ShowDialog(this) != DialogResult.OK)
            return false;

        if (!await TryOpenVaultAsync(passwordForm.DatabaseKey))
        {
            UiTheme.Error(this, "Não foi possível abrir o banco local com a senha informada.");
            return false;
        }

        if (passwordForm.RememberPassword)
            CredentialStore.Save(passwordForm.DatabaseKey);
        else
            CredentialStore.Clear();

        return true;
    }

    /// <summary>Abre o banco local na senha informada, em segundo plano e com a janela de espera.</summary>
    private async Task<bool> TryOpenVaultAsync(string databaseKey)
    {
        try
        {
            await UiTheme.RunBusyAsync(this, "Abrindo o cofre...", () => AppServices.Initialize(databaseKey));
            return true;
        }
        catch (Exception ex)
        {
            AppPaths.Log("Falha ao abrir o cofre: " + ex.Message);
            return false;
        }
    }

    // ---------------- Dados ----------------

    private void RefreshData()
    {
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
        UiTheme.BeginWait(this, $"Testando '{connection.Name}'...");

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
        finally
        {
            UiTheme.EndWait();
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
    /// A tela de perguntas exige pelo menos uma regra ativa na conexao: a IA
    /// responde seguindo essas regras e sem elas a resposta nao teria criterio.
    /// </summary>
    private void OpenQuestions(ConnectionProfile connection)
    {
        if (!HasRules(connection))
        {
            UiTheme.Warn(this,
                $"A conexão '{connection.Name}' ainda não tem nenhuma regra ativa."
                + " A IA responde às perguntas seguindo as regras desta conexão."
                + Environment.NewLine + Environment.NewLine
                + "Abra \"Regras\", crie ou ative pelo menos uma regra, e volte para perguntar.");

            return;
        }

        new QuestionsForm(connection).Show(this);
    }

    /// <summary>Existe pelo menos uma regra ativa nesta conexao?</summary>
    private static bool HasRules(ConnectionProfile connection)
        => AppServices.Current.Rules.GetByConnection(connection.Id).Any(r => r.IsEnabled);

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

    /// <summary>Abre a documentacao em HTML da aplicacao no navegador padrao.</summary>
    private void OnOpenHelp(object? sender, EventArgs e)
    {
        var helpFile = Path.Combine(AppContext.BaseDirectory, "Help", "index.html");

        if (!File.Exists(helpFile))
        {
            UiTheme.Warn(this,
                "A documentação não foi encontrada em:" + Environment.NewLine + helpFile);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo { FileName = helpFile, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            UiTheme.Warn(this, "Falha ao abrir a documentação: " + ex.Message);
        }
    }

    /// <summary>Abre no navegador o link clicado na aba Sobre.</summary>
    private void OnAboutLink(object? sender, LinkClickedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo { FileName = e.LinkText, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            SetStatus("Falha ao abrir o link: " + ex.Message, UiTheme.Danger);
        }
    }

    /// <summary>Paginas do site da Microed Sistemas (nome, descricao e endereco) mostradas na aba Sobre.</summary>
    private static readonly (string Name, string Description, string Url)[] SitePages =
    {
        ("ensaIA", "Seu ensaio oral com inteligência artificial. Envie o edital, a vaga ou o seu TCC — ou escolha um tema do catálogo — e dois avaliadores de IA fazem a entrevista com você, em voz alta, do jeitinho que vai ser de verdade. No final: nota de 0 a 10 e exatamente o que ajustar antes do dia real.", "https://ensaia.app.br"),
        ("BaixarPlanos", "Plataforma educacional com milhares de planos de aula prontos para download. Atualizada diariamente com conteúdo para todas as disciplinas e níveis de ensino.", "https://www.microed.com.br/planosdeaulas"),
        ("QRMob", "Sua placa de imóvel para vender ou alugar agora com QR code.", "https://qrmob.com.br"),
        ("SportsManager", "Sistema completo de gestão de campeonatos e torneios esportivos. Crie ligas de pontos corridos e copas com chaveamento eliminatório, gerencie equipes, súmulas, escalações, classificações e artilharia. Ideal para federações, clubes, escolas e organizadores de eventos esportivos.", "https://sportsmanager.app.br/"),
        ("AI Prompts", "Gere conteúdo criativo com ferramentas avançadas de IA.", "https://aiprompts.top"),
        ("AIFront", "Plataforma de inteligência artificial voltada para o desenvolvimento front-end. Acelere a criação de interfaces com ferramentas inteligentes e componentes prontos.", "https://aifront.com.br"),
        ("Sonora IA", "Crie músicas personalizadas para quem você ama! Digite o nome, escreva sua homenagem, escolha o estilo e a voz ideal. De Pop moderno a Jazz clássico, de Rock energético a Lo-Fi relaxante — temos o estilo perfeito para sua homenagem.", "https://sonora-ia.com.br"),
        ("CUPIDIN", "Descubra a compatibilidade afetiva entre você e alguém especial com inteligência artificial. O CUPIDIN analisa seu perfil, fotos e características, além dos dados do pretendente, para entregar uma leitura personalizada sobre a conexão entre vocês. Uma experiência interativa com quiz de afinidades, análise de fotos via IA e relatório detalhado de compatibilidade.", "https://cupidin.com.br"),
        ("MicroedCode AI", "Extensão para VS Code com inteligência artificial integrada. Aumente sua produtividade com sugestões inteligentes, geração de código e revisão automatizada diretamente no editor.", "https://microed.com.br/microedcodeai"),
        ("AskMyBase", "Aplicativo desktop que conecta seus bancos de dados, entende a estrutura e as regras do negócio com IA e responde perguntas em linguagem natural.", "https://microed.com.br/askmybase")
    };

    /// <summary>
    /// Texto da aba Sobre: identificacao da aplicacao, a apresentacao da Microed
    /// Sistemas (extraida do site), a lista dos nossos sites e os links oficiais.
    /// Fica em Markdown para sair formatado no RichTextBox.
    /// </summary>
    private static string BuildAboutMarkdown()
    {
        var lines = new List<string>
        {
            $"# {AppConstants.AppName} {AppConstants.Version}",
            string.Empty,
            "Aplicativo desktop para conectar a múltiplos bancos de dados, ler a estrutura, gerar regras a partir da estrutura e do código-fonte e responder perguntas com inteligência artificial.",
            string.Empty,
            "## Sobre a Microed Sistemas",
            string.Empty,
            "Somos uma empresa de tecnologia apaixonada por criar soluções digitais que transformam a maneira como as pessoas trabalham, aprendem e gerenciam suas vidas.",
            string.Empty,
            "### Nossa História",
            string.Empty,
            "A Microed Sistemas nasceu da visão de democratizar o acesso à tecnologia de qualidade. Desde o início, nossa missão tem sido desenvolver plataformas que realmente fazem a diferença na vida das pessoas.",
            string.Empty,
            "Com foco em educação, gestão financeira e inteligência artificial, construímos um portfólio diversificado de soluções que atendem desde professores até famílias e profissionais criativos.",
            string.Empty,
            "Nossa equipe é formada por desenvolvedores, designers e especialistas em UX que trabalham juntos para criar experiências digitais excepcionais.",
            string.Empty,
            "### Nossa Missão",
            string.Empty,
            "> \"Transformar ideias em soluções tecnológicas acessíveis que empoderam pessoas e organizações a alcançar seus objetivos.\"",
            string.Empty,
            "**Visão:** Ser referência em soluções tecnológicas inovadoras que facilitam a vida das pessoas.",
            string.Empty,
            "**Valores:** Inovação, qualidade, simplicidade e foco no usuário.",
            string.Empty,
            "### Nossos Valores",
            string.Empty,
            "- **Inovação Tecnológica** — Utilizamos as tecnologias mais modernas para criar soluções que realmente fazem a diferença no dia a dia dos usuários.",
            "- **Foco no Usuário** — Cada produto é desenvolvido pensando na experiência do usuário, priorizando usabilidade e eficiência.",
            "- **Criatividade** — Transformamos ideias em realidade, criando soluções criativas para problemas complexos.",
            "- **Resultados** — Nosso objetivo é entregar valor real e mensurável através de nossas plataformas tecnológicas.",
            "- **Agilidade** — Desenvolvimento ágil e entregas rápidas, sem comprometer a qualidade do produto final.",
            "- **Paixão** — Fazemos o que amamos: criar tecnologia que transforma vidas e facilita processos.",
            string.Empty,
            "---",
            string.Empty,
            "## O aplicativo",
            string.Empty,
            "Conexões multi-banco (MySQL/MariaDB, PostgreSQL, SQL Server, MongoDB e Firebase), regras e perguntas por conexão, leitura de código-fonte e análise com IA.",
            string.Empty,
            $"Pasta de dados: {AppPaths.Root}",
            string.Empty,
            "## Nossos sites",
            string.Empty,
            "Plataformas e aplicações mantidas pela Microed Sistemas, com a descrição e o endereço de cada uma:",
            string.Empty
        };

        foreach (var (name, description, url) in SitePages)
            lines.Add($"- **{name}** — {description} [{DisplayUrl(url)}]({url})");

        lines.Add(string.Empty);
        lines.Add("## Links");
        lines.Add(string.Empty);
        lines.Add("- Site: [microed.com.br](https://microed.com.br)");
        lines.Add("- Contato: [microed.com.br/#contact](https://microed.com.br/#contact)");
        lines.Add("- E-mail: microedonline@gmail.com");

        return string.Join(Environment.NewLine, lines);
    }

    /// <summary>Endereco sem o esquema, usado como rotulo do link na aba Sobre.</summary>
    private static string DisplayUrl(string url)
        => url.Replace("https://", string.Empty).Replace("http://", string.Empty).TrimEnd('/');
}
