using AskMyBase.Core;
using AskMyBase.Models;
using AskMyBase.Services;
using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>
/// Formulário de criação/edição de uma conexão (servidor) no estilo HeidiSQL.
/// Reúne, em abas, os dados de rede, túnel SSH, opções avançadas, SSL e estatísticas.
/// Quando <c>profile</c> é informado, o próprio objeto é editado (não há clonagem).
/// </summary>
public partial class ConnectionEditForm : AppForm
{
    /// <summary>Texto de ajuda exibido quando a lista de bancos ainda nao foi consultada.</summary>
    private const string DatabasesHint =
        "Abra a lista para ver os bancos do servidor. Separe vários por ponto e vírgula: erp; erp_fiscal.";

    private bool _loading;
    private bool _syncingKinds;

    /// <summary>Assinatura dos dados de conexao da ultima listagem de bancos feita.</summary>
    private string _databasesKey = string.Empty;
    private bool _loadingDatabases;

    /// <summary>Campos ocultados pelo tipo escolhido (usado para reorganizar a tela).</summary>
    private readonly HashSet<Control> _hiddenFields = new();

    /// <summary>Altura original de cada campo da aba Configurações, para realinhar as linhas.</summary>
    private readonly Dictionary<Control, int> _designY = new();

    public ConnectionEditForm(ConnectionProfile? profile)
    {
        InitializeComponent();
        CaptureDesignPositions();

        Profile = profile ?? new ConnectionProfile();

        _loading = true;
        PopulateKinds();
        _loading = false;

        LoadInto(Profile);

        // Conexao nova: sugere os valores padrao do driver escolhido (host, porta,
        // usuario e banco inicial), como fazem as ferramentas de referencia.
        if (Profile.Id == 0)
            ApplyKindDefaults(Profile.Kind);

        Text = Profile.Id == 0 ? "Nova conexão" : $"Editar conexão — {Profile.Name}";
    }

    /// <summary>Perfil em edição: o mesmo objeto recebido (quando informado) ou um novo.</summary>
    public ConnectionProfile Profile { get; }

    // ---------------- Carregamento ----------------

    /// <summary>Preenche os seletores de tipo de rede e de biblioteca.</summary>
    private void PopulateKinds()
    {
        foreach (DatabaseKind kind in DatabaseKindInfo.All)
        {
            cboNetwork.Items.Add(DatabaseKindInfo.NetworkDisplay(kind));
            cboLibrary.Items.Add(DatabaseKindInfo.Display(kind));
        }

        cboNetwork.SelectedIndex = (int)DatabaseKind.MySql;
        cboLibrary.SelectedIndex = (int)DatabaseKind.MySql;
    }

    /// <summary>Transporta os dados do perfil para os controles da tela.</summary>
    private void LoadInto(ConnectionProfile profile)
    {
        _loading = true;

        var extra = profile.Extra;

        txtName.Text = profile.Name;
        cboNetwork.SelectedIndex = (int)profile.Kind;
        cboLibrary.SelectedIndex = (int)profile.Kind;
        UpdateKindFields();
        txtHost.Text = profile.Host;
        txtUser.Text = profile.Username;
        txtPassword.Text = profile.Password;
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        numPort.Value = Math.Clamp(profile.EffectivePort, 0, 65535);
        cboDatabases.Text = profile.Databases.Count == 0 ? string.Empty : string.Join("; ", profile.Databases);
        chkShowAllDatabases.Checked = extra.GetBool("ShowAllDatabases");
        txtComment.Text = profile.Comment;
        chkActive.Checked = profile.IsActive;

        txtSshHost.Text = extra.Get("SshHost") ?? string.Empty;
        numSshPort.Value = extra.GetInt("SshPort", 22);
        txtSshUser.Text = extra.Get("SshUser") ?? string.Empty;
        txtSshPassword.Text = extra.Get("SshPassword") ?? string.Empty;
        txtSshKeyFile.Text = extra.Get("SshKeyFile") ?? string.Empty;

        txtConnectionString.Text = profile.ConnectionString;
        txtInstanceName.Text = extra.Get("InstanceName") ?? string.Empty;
        txtAuthSource.Text = extra.Get("AuthSource") ?? string.Empty;
        chkUseSrv.Checked = extra.GetBool("UseSrv");
        txtProjectId.Text = extra.Get("ProjectId") ?? string.Empty;
        txtCredentialsPath.Text = extra.Get("CredentialsPath") ?? string.Empty;
        txtDatabaseId.Text = extra.Get("DatabaseId") ?? string.Empty;

        cboSslMode.SelectedIndex = IndexOfSslMode(extra.Get("SslMode"));

        chkEncrypt.Checked = extra.GetBool("Encrypt");
        chkTrustServer.Checked = extra.GetBool("TrustServerCertificate", true);

        _loading = false;

        if (profile.Id != 0)
            AppServices.Current.SelectedConnection = profile;

        LoadStatistics();
    }

    // ---------------- Eventos ----------------

    /// <summary>Mantém os seletores de rede e de biblioteca sincronizados.</summary>
    private void OnKindChanged(object? sender, EventArgs e)
    {
        if (_loading || _syncingKinds)
            return;

        var index = sender == cboLibrary ? cboLibrary.SelectedIndex : cboNetwork.SelectedIndex;

        if (index < 0)
            return;

        _syncingKinds = true;
        cboNetwork.SelectedIndex = index;
        cboLibrary.SelectedIndex = index;
        _syncingKinds = false;

        ApplyKindDefaults((DatabaseKind)index);
        UpdateKindFields();
    }

    /// <summary>
    /// Preenche host, porta, usuario e banco inicial com os valores sugeridos pelo
    /// driver. So substitui campos que ainda estao vazios ou com o padrao de outro
    /// tipo, para nao apagar o que o usuario digitou.
    /// </summary>
    private void ApplyKindDefaults(DatabaseKind kind)
    {
        if (IsDefaultText(txtHost.Text, DatabaseKindInfo.DefaultHost))
            txtHost.Text = DatabaseKindInfo.DefaultHost(kind);

        if (IsDefaultText(txtUser.Text, DatabaseKindInfo.DefaultUsername))
            txtUser.Text = DatabaseKindInfo.DefaultUsername(kind);

        if (IsDefaultText(cboDatabases.Text, DatabaseKindInfo.DefaultDatabase))
            cboDatabases.Text = DatabaseKindInfo.DefaultDatabase(kind);

        if (IsDefaultPort((int)numPort.Value))
            numPort.Value = Math.Clamp(DatabaseKindInfo.DefaultPort(kind), 0, 65535);
    }

    /// <summary>Indica se o texto esta vazio ou reproduz o padrao de algum driver.</summary>
    private static bool IsDefaultText(string text, Func<DatabaseKind, string> selector)
    {
        if (string.IsNullOrWhiteSpace(text))
            return true;

        foreach (DatabaseKind kind in DatabaseKindInfo.All)
        {
            if (string.Equals(text.Trim(), selector(kind), StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    /// <summary>Indica se a porta esta zerada ou corresponde ao padrao de algum driver.</summary>
    private static bool IsDefaultPort(int port)
    {
        if (port == 0)
            return true;

        foreach (DatabaseKind kind in DatabaseKindInfo.All)
        {
            if (port == DatabaseKindInfo.DefaultPort(kind))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Adapta a tela ao tipo escolhido: cada banco pede credenciais diferentes, então
    /// campos e abas sem sentido para o tipo ficam ocultos. Ex.: o SQLite é um arquivo
    /// (sem porta, usuário ou túnel SSH) e o Firebase usa projectId/credenciais em vez
    /// de host e senha.
    /// </summary>
    private void UpdateKindFields()
    {
        var kind = SelectedKind();
        var isSqlite = kind == DatabaseKind.Sqlite;
        var isFirebase = kind == DatabaseKind.Firebase;
        var isMongo = kind == DatabaseKind.MongoDb;

        // SQL "de rede" (MySQL, PostgreSQL e SQL Server). O SQLite é SQL, mas é arquivo.
        var isRemoteSql = DatabaseKindInfo.IsSql(kind) && !isSqlite;
        var isRemote = isRemoteSql || isMongo;

        // --- Aba Configurações ---
        Show(!isFirebase, lblHost, txtHost);
        lblHost.Values.Text = isSqlite ? "Arquivo do banco (.db)" : "Servidor / IP";
        Show(isSqlite, btnBrowseSqlite);

        Show(isRemoteSql || isMongo, lblUser, txtUser);
        Show(isRemoteSql || isMongo || isSqlite, lblPassword, txtPassword, chkShowPassword);
        lblPassword.Values.Text = isSqlite ? "Senha (opcional)" : "Senha";

        Show(isRemote, lblPort, numPort);
        Show(isRemote, lblDatabases, cboDatabases, lblDatabasesHint);
        Show(DatabaseKindInfo.HasSystemDatabases(kind), chkShowAllDatabases);
        lblDatabases.Values.Text = isMongo ? "Banco de dados" : "Bancos de dados";

        // --- Aba Avançado ---
        Show(!isFirebase, lblConnectionString, txtConnectionString, lblConnectionStringHint);
        Show(kind == DatabaseKind.SqlServer, lblInstanceName, txtInstanceName);
        Show(isMongo, lblAuthSource, txtAuthSource, chkUseSrv);
        Show(isFirebase, lblProjectId, txtProjectId);
        Show(isFirebase, lblCredentialsPath, txtCredentialsPath, btnBrowseCredentials);
        Show(isFirebase, lblDatabaseId, txtDatabaseId);

        // --- Abas e organização ---
        ApplyTabs(isRemote, isRemote);
        ReflowConfigurationTab();
        ReflowAdvancedTab();

        lblAppSubtitle.Values.Text = SubtitleFor(kind);
    }

    /// <summary>Mostra ou oculta controles e guarda o estado para reorganizar a tela.</summary>
    private void Show(bool visible, params Control[] controls)
    {
        foreach (var control in controls)
        {
            control.Visible = visible;

            if (visible)
                _hiddenFields.Remove(control);
            else
                _hiddenFields.Add(control);
        }
    }

    /// <summary>Indica se o campo foi ocultado pelo tipo escolhido.</summary>
    private bool IsHidden(Control control) => _hiddenFields.Contains(control);

    /// <summary>Guarda a altura original de cada campo, para realinhar as linhas ao reordenar.</summary>
    private void CaptureDesignPositions()
    {
        foreach (var tab in new[] { tabConfiguracoes, tabAvancado })
        {
            foreach (Control control in tab.Controls)
                _designY[control] = control.Location.Y;
        }
    }

    /// <summary>
    /// Sobe as linhas ocultas da aba Configurações, evitando buracos quando o tipo de
    /// conexão esconde credenciais que não usa.
    /// </summary>
    private void ReflowConfigurationTab()
    {
        var rows = new (Control[] Controls, Control? Hint)[]
        {
            (new Control[] { lblName, txtName }, null),
            (new Control[] { lblNetwork, cboNetwork }, null),
            (new Control[] { lblLibrary, cboLibrary }, null),
            (new Control[] { lblHost, txtHost, btnBrowseSqlite }, null),
            (new Control[] { lblUser, txtUser }, null),
            (new Control[] { lblPassword, txtPassword, chkShowPassword }, null),
            (new Control[] { lblPort, numPort }, null),
            (new Control[] { lblDatabases, cboDatabases }, lblDatabasesHint),
            (new Control[] { chkShowAllDatabases }, null),
            (new Control[] { lblComment, txtComment }, null),
            (new Control[] { chkActive }, null)
        };

        ReflowRows(rows, _designY[lblName]);
    }

    /// <summary>Mesma reorganização para os campos da aba Avançado.</summary>
    private void ReflowAdvancedTab()
    {
        var rows = new (Control[] Controls, Control? Hint)[]
        {
            (new Control[] { lblConnectionString, txtConnectionString }, lblConnectionStringHint),
            (new Control[] { lblInstanceName, txtInstanceName }, null),
            (new Control[] { lblAuthSource, txtAuthSource }, null),
            (new Control[] { chkUseSrv }, null),
            (new Control[] { lblProjectId, txtProjectId }, null),
            (new Control[] { lblCredentialsPath, txtCredentialsPath, btnBrowseCredentials }, null),
            (new Control[] { lblDatabaseId, txtDatabaseId }, null)
        };

        ReflowRows(rows, _designY[lblConnectionString]);
    }

    /// <summary>Posiciona as linhas visíveis em sequência, mantendo os campos alinhados.</summary>
    private void ReflowRows((Control[] Controls, Control? Hint)[] rows, int startY)
    {
        var y = startY;

        foreach (var (controls, hint) in rows)
        {
            // O primeiro controle define se a linha aparece: botões e dicas podem estar
            // ocultos acompanhando um campo que continua visível.
            if (IsHidden(controls[0]))
                continue;

            var baseY = _designY[controls[0]];

            foreach (var control in controls)
                control.Location = new Point(control.Location.X, y + (_designY[control] - baseY));

            var maxHeight = controls.Max(c => c.Height);
            var next = y + (maxHeight > 30 ? maxHeight + 6 : 30);

            if (hint is not null && !IsHidden(hint))
            {
                hint.Location = new Point(hint.Location.X, y + (_designY[hint] - baseY));
                next = y + (_designY[hint] - baseY) + 30;
            }

            y = next;
        }
    }

    /// <summary>Oculta abas sem uso e mantem as restantes na ordem original.</summary>
    private void ApplyTabs(bool showSsh, bool showSsl)
    {
        var order = new List<TabPage> { tabConfiguracoes };
        if (showSsh) order.Add(tabSsh);
        order.Add(tabAvancado);
        if (showSsl) order.Add(tabSsl);
        order.Add(tabEstatisticas);

        var selected = tabMain.SelectedTab;

        tabMain.TabPages.Clear();
        tabMain.TabPages.AddRange(order.ToArray());

        tabMain.SelectedTab = order.Contains(selected!) ? selected : tabConfiguracoes;
    }

    /// <summary>Frase de ajuda da tela, conforme as credenciais pedidas pelo tipo.</summary>
    private static string SubtitleFor(DatabaseKind kind) => kind switch
    {
        DatabaseKind.Sqlite => "Arquivo do banco SQLite (senha opcional para bases cifradas) e estatísticas.",
        DatabaseKind.Firebase => "Credenciais do Firebase e estatísticas.",
        DatabaseKind.MongoDb => "Dados de rede, autenticação, túnel SSH, SSL e estatísticas.",
        _ => "Dados de rede, túnel SSH, opções avançadas, SSL e estatísticas."
    };

    private void OnShowPasswordChanged(object? sender, EventArgs e)
        => txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

    /// <summary>Escolhe o arquivo do banco SQLite e usa o caminho como alvo da conexão.</summary>
    private void OnBrowseSqlite(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Selecione o arquivo do banco SQLite",
            Filter = "SQLite (*.db;*.sqlite;*.sqlite3;*.db3)|*.db;*.sqlite;*.sqlite3;*.db3|Todos os arquivos (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
            txtHost.Text = dialog.FileName;
    }

    private void OnBrowseSshKey(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Chave (*.ppk;*.pem)|*.ppk;*.pem|Todos os arquivos (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
            txtSshKeyFile.Text = dialog.FileName;
    }

    private void OnBrowseCredentials(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Credenciais (*.json)|*.json|Todos os arquivos (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
            txtCredentialsPath.Text = dialog.FileName;
    }

    private void OnRefreshStats(object? sender, EventArgs e) => LoadStatistics();

    /// <summary>
    /// Ao abrir a lista de bancos, consulta o servidor e mostra as databases
    /// disponiveis. A consulta e repetida apenas quando os dados de conexao mudam.
    /// </summary>
    private async void OnDatabasesDropDown(object? sender, EventArgs e)
    {
        if (_loadingDatabases)
            return;

        var scope = new ConnectionProfile();
        ApplyToProfile(scope);

        var key = string.Join('|', scope.Kind, scope.Host, scope.EffectivePort, scope.Username,
            scope.Password, scope.ConnectionString, chkShowAllDatabases.Checked);

        if (key == _databasesKey)
            return;

        _loadingDatabases = true;
        UiTheme.BeginWait(this, "Consultando os bancos do servidor...");

        try
        {
            var names = await AppServices.Current.Connectors.For(scope).ListDatabasesAsync(scope);
            _databasesKey = key;

            var current = cboDatabases.Text;
            cboDatabases.Items.Clear();
            foreach (var name in names)
                cboDatabases.Items.Add(name);
            cboDatabases.Text = current;

            lblDatabasesHint.StateCommon.ShortText.Color1 = UiTheme.Muted;
            lblDatabasesHint.Values.Text = names.Count == 0
                ? DatabasesHint
                : $"{names.Count} banco(s) no servidor. Separe vários por ponto e vírgula.";
        }
        catch (Exception ex)
        {
            _databasesKey = key;
            lblDatabasesHint.StateCommon.ShortText.Color1 = UiTheme.Danger;
            lblDatabasesHint.Values.Text = "Não foi possível listar os bancos: " + ex.Message;
        }
        finally
        {
            UiTheme.EndWait();
            _loadingDatabases = false;
        }
    }

    private void OnSalvar(object? sender, EventArgs e)
    {
        ApplyToProfile(Profile);

        if (string.IsNullOrWhiteSpace(Profile.Name))
        {
            UiTheme.Warn(this, "Informe um nome para a conexão.");
            DialogResult = DialogResult.None;
            return;
        }

        try
        {
            if (Profile.Id == 0)
                Profile.Id = AppServices.Current.Connections.Insert(Profile);
            else
                AppServices.Current.Connections.Update(Profile);

            AppServices.Current.SelectedConnection = Profile;

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiTheme.Error(this, "Falha ao salvar a conexão: " + ex.Message);
            DialogResult = DialogResult.None;
        }
    }

    private async void OnTestar(object? sender, EventArgs e)
    {
        ApplyToProfile(Profile);

        if (string.IsNullOrWhiteSpace(Profile.Name))
        {
            UiTheme.Warn(this, "Informe um nome para a conexão antes de testá-la.");
            return;
        }

        btnTestar.Enabled = false;
        Cursor = Cursors.WaitCursor;
        UiTheme.BeginWait(this, "Testando a conexão...");

        try
        {
            var result = await AppServices.Current.Connectors.For(Profile).TestAsync(Profile);

            if (Profile.Id > 0)
                AppServices.Current.Connections.UpdateTestResult(Profile.Id, result.Ok, result.Message);

            UiTheme.EndWait();

            if (result.Ok)
                UiTheme.Info(this, $"Conexão bem-sucedida em {result.ElapsedMs} ms.\n\n{result.Message}");
            else
                UiTheme.Warn(this, "Falha ao conectar:\n\n" + result.Message);

            LoadStatistics();
        }
        catch (Exception ex)
        {
            UiTheme.Warn(this, "Falha ao testar a conexão: " + ex.Message);
        }
        finally
        {
            UiTheme.EndWait();
            Cursor = Cursors.Default;
            btnTestar.Enabled = true;
        }
    }

    // ---------------- Dados ----------------

    private DatabaseKind SelectedKind()
        => (DatabaseKind)Math.Clamp(cboLibrary.SelectedIndex, 0, DatabaseKindInfo.All.Length - 1);

    /// <summary>Localiza o índice do modo SSL pelo texto; -1 quando não encontrado.</summary>
    private int IndexOfSslMode(string? mode)
    {
        if (string.IsNullOrWhiteSpace(mode))
            return -1;

        for (var i = 0; i < cboSslMode.Items.Count; i++)
        {
            if (string.Equals(cboSslMode.Items[i]?.ToString(), mode, StringComparison.OrdinalIgnoreCase))
                return i;
        }

        return -1;
    }

    /// <summary>Copia os valores dos campos para o perfil informado.</summary>
    private void ApplyToProfile(ConnectionProfile profile)
    {
        var kind = SelectedKind();

        var extra = new JsonBag(profile.ExtraJson)
            .Set("SshHost", txtSshHost.Text)
            .Set("SshPort", ((int)numSshPort.Value).ToString())
            .Set("SshUser", txtSshUser.Text)
            .Set("SshPassword", txtSshPassword.Text)
            .Set("SshKeyFile", txtSshKeyFile.Text)
            .Set("InstanceName", txtInstanceName.Text)
            .Set("AuthSource", txtAuthSource.Text)
            .Set("ProjectId", txtProjectId.Text)
            .Set("CredentialsPath", txtCredentialsPath.Text)
            .Set("DatabaseId", txtDatabaseId.Text)
            .Set("SslMode", cboSslMode.SelectedIndex >= 0 ? cboSslMode.Text : string.Empty)
            .Set("ShowAllDatabases", chkShowAllDatabases.Checked.ToString());

        if (kind == DatabaseKind.SqlServer)
        {
            extra.Set("Encrypt", chkEncrypt.Checked.ToString());
            extra.Set("TrustServerCertificate", chkTrustServer.Checked.ToString());
        }

        if (kind == DatabaseKind.MongoDb)
            extra.Set("UseSrv", chkUseSrv.Checked.ToString());

        profile.Name = txtName.Text.Trim();
        profile.Kind = kind;
        profile.Host = txtHost.Text.Trim();
        profile.Port = (int)numPort.Value;
        profile.Databases = cboDatabases.Text
            .Split(new[] { ';', ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        profile.Username = txtUser.Text;
        profile.Password = txtPassword.Text;
        profile.ConnectionString = txtConnectionString.Text.Trim();
        profile.Comment = txtComment.Text.Trim();
        profile.ExtraJson = extra.ToJson();
        profile.IsActive = chkActive.Checked;
        profile.UpdatedUtc = DateTime.UtcNow;
    }

    /// <summary>Monta as estatísticas de regras e perguntas da conexão.</summary>
    private void LoadStatistics()
    {
        try
        {
            if (Profile.Id == 0)
            {
                txtStatistics.Text = "Conexão ainda não salva.";
                return;
            }

            var rules = AppServices.Current.Rules.GetByConnection(Profile.Id);
            var questions = AppServices.Current.Questions.GetByConnection(Profile.Id);

            txtStatistics.Text = string.Join(Environment.NewLine,
                $"Conexão          : {Profile.Display}",
                $"Bancos de dados  : {Profile.DatabasesDisplay}",
                $"Destino          : {Profile.Target}",
                $"Usuário          : {(string.IsNullOrWhiteSpace(Profile.Username) ? "-" : Profile.Username)}",
                $"Pasta de código  : {(string.IsNullOrWhiteSpace(Profile.SourceFolder) ? "-" : Profile.SourceFolder)}",
                $"Ativa            : {(Profile.IsActive ? "sim" : "não")}",
                string.Empty,
                $"Último teste     : {Profile.LastTestUtc?.ToLocalTime():dd/MM/yyyy HH:mm}",
                $"Resultado        : {Profile.TestDisplay}",
                $"Mensagem         : {Profile.LastTestMessage}",
                string.Empty,
                $"Regras           : {rules.Count} (habilitadas: {rules.Count(r => r.IsEnabled)})",
                $"  da estrutura   : {rules.Count(r => r.Source == RuleSource.Schema)}",
                $"  do código      : {rules.Count(r => r.Source == RuleSource.SourceCode)}",
                $"  manuais        : {rules.Count(r => r.Source == RuleSource.Manual)}",
                $"Perguntas        : {questions.Count}");
        }
        catch (Exception ex)
        {
            txtStatistics.Text = "Falha ao montar as estatísticas: " + ex.Message;
        }
    }
}
