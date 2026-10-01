namespace AskMyBase.Ui.Forms;

partial class ConnectionEditForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.pnlTop = new Krypton.Toolkit.KryptonPanel();
        this.lblAppSubtitle = new Krypton.Toolkit.KryptonLabel();
        this.lblAppTitle = new Krypton.Toolkit.KryptonLabel();
        this.tabMain = new System.Windows.Forms.TabControl();
        this.tabConfiguracoes = new System.Windows.Forms.TabPage();
        this.lblName = new Krypton.Toolkit.KryptonLabel();
        this.txtName = new Krypton.Toolkit.KryptonTextBox();
        this.lblNetwork = new Krypton.Toolkit.KryptonLabel();
        this.cboNetwork = new Krypton.Toolkit.KryptonComboBox();
        this.lblLibrary = new Krypton.Toolkit.KryptonLabel();
        this.cboLibrary = new Krypton.Toolkit.KryptonComboBox();
        this.lblHost = new Krypton.Toolkit.KryptonLabel();
        this.txtHost = new Krypton.Toolkit.KryptonTextBox();
        this.lblUser = new Krypton.Toolkit.KryptonLabel();
        this.txtUser = new Krypton.Toolkit.KryptonTextBox();
        this.lblPassword = new Krypton.Toolkit.KryptonLabel();
        this.txtPassword = new Krypton.Toolkit.KryptonTextBox();
        this.chkShowPassword = new Krypton.Toolkit.KryptonCheckBox();
        this.lblPort = new Krypton.Toolkit.KryptonLabel();
        this.numPort = new System.Windows.Forms.NumericUpDown();
        this.lblDatabases = new Krypton.Toolkit.KryptonLabel();
        this.cboDatabases = new Krypton.Toolkit.KryptonComboBox();
        this.lblDatabasesHint = new Krypton.Toolkit.KryptonLabel();
        this.lblSourceFolder = new Krypton.Toolkit.KryptonLabel();
        this.txtSourceFolder = new Krypton.Toolkit.KryptonTextBox();
        this.btnBrowseSourceFolder = new Krypton.Toolkit.KryptonButton();
        this.lblSourceHint = new Krypton.Toolkit.KryptonLabel();
        this.lblComment = new Krypton.Toolkit.KryptonLabel();
        this.txtComment = new Krypton.Toolkit.KryptonTextBox();
        this.chkActive = new Krypton.Toolkit.KryptonCheckBox();
        this.tabSsh = new System.Windows.Forms.TabPage();
        this.lblSshHost = new Krypton.Toolkit.KryptonLabel();
        this.txtSshHost = new Krypton.Toolkit.KryptonTextBox();
        this.lblSshPort = new Krypton.Toolkit.KryptonLabel();
        this.numSshPort = new System.Windows.Forms.NumericUpDown();
        this.lblSshUser = new Krypton.Toolkit.KryptonLabel();
        this.txtSshUser = new Krypton.Toolkit.KryptonTextBox();
        this.lblSshPassword = new Krypton.Toolkit.KryptonLabel();
        this.txtSshPassword = new Krypton.Toolkit.KryptonTextBox();
        this.lblSshKeyFile = new Krypton.Toolkit.KryptonLabel();
        this.txtSshKeyFile = new Krypton.Toolkit.KryptonTextBox();
        this.btnBrowseSshKey = new Krypton.Toolkit.KryptonButton();
        this.lblSshHint = new Krypton.Toolkit.KryptonLabel();
        this.tabAvancado = new System.Windows.Forms.TabPage();
        this.lblConnectionString = new Krypton.Toolkit.KryptonLabel();
        this.txtConnectionString = new Krypton.Toolkit.KryptonTextBox();
        this.lblConnectionStringHint = new Krypton.Toolkit.KryptonLabel();
        this.lblInstanceName = new Krypton.Toolkit.KryptonLabel();
        this.txtInstanceName = new Krypton.Toolkit.KryptonTextBox();
        this.lblAuthSource = new Krypton.Toolkit.KryptonLabel();
        this.txtAuthSource = new Krypton.Toolkit.KryptonTextBox();
        this.chkUseSrv = new Krypton.Toolkit.KryptonCheckBox();
        this.lblProjectId = new Krypton.Toolkit.KryptonLabel();
        this.txtProjectId = new Krypton.Toolkit.KryptonTextBox();
        this.lblCredentialsPath = new Krypton.Toolkit.KryptonLabel();
        this.txtCredentialsPath = new Krypton.Toolkit.KryptonTextBox();
        this.btnBrowseCredentials = new Krypton.Toolkit.KryptonButton();
        this.lblDatabaseId = new Krypton.Toolkit.KryptonLabel();
        this.txtDatabaseId = new Krypton.Toolkit.KryptonTextBox();
        this.tabSsl = new System.Windows.Forms.TabPage();
        this.lblSslMode = new Krypton.Toolkit.KryptonLabel();
        this.cboSslMode = new Krypton.Toolkit.KryptonComboBox();
        this.chkEncrypt = new Krypton.Toolkit.KryptonCheckBox();
        this.chkTrustServer = new Krypton.Toolkit.KryptonCheckBox();
        this.lblSslHint = new Krypton.Toolkit.KryptonLabel();
        this.tabEstatisticas = new System.Windows.Forms.TabPage();
        this.txtStatistics = new Krypton.Toolkit.KryptonTextBox();
        this.btnRefreshStats = new Krypton.Toolkit.KryptonButton();
        this.panelFooter = new Krypton.Toolkit.KryptonPanel();
        this.btnSalvar = new Krypton.Toolkit.KryptonButton();
        this.btnTestar = new Krypton.Toolkit.KryptonButton();
        this.btnCancelar = new Krypton.Toolkit.KryptonButton();
        ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).BeginInit();
        this.pnlTop.SuspendLayout();
        this.tabMain.SuspendLayout();
        this.tabConfiguracoes.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.cboNetwork)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.cboLibrary)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.cboDatabases)).BeginInit();
        this.tabSsh.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numSshPort)).BeginInit();
        this.tabAvancado.SuspendLayout();
        this.tabSsl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.cboSslMode)).BeginInit();
        this.tabEstatisticas.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.panelFooter)).BeginInit();
        this.panelFooter.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlTop
        // 
        this.pnlTop.Controls.Add(this.lblAppSubtitle);
        this.pnlTop.Controls.Add(this.lblAppTitle);
        this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTop.Location = new System.Drawing.Point(0, 0);
        this.pnlTop.Name = "pnlTop";
        this.pnlTop.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelClient;
        this.pnlTop.Size = new System.Drawing.Size(660, 66);
        this.pnlTop.TabIndex = 0;
        // 
        // lblAppTitle
        // 
        this.lblAppTitle.AutoSize = false;
        this.lblAppTitle.Location = new System.Drawing.Point(20, 10);
        this.lblAppTitle.Name = "lblAppTitle";
        this.lblAppTitle.Size = new System.Drawing.Size(520, 26);
        this.lblAppTitle.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
        this.lblAppTitle.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
        this.lblAppTitle.TabIndex = 0;
        this.lblAppTitle.Values.Text = "Conexão";
        // 
        // lblAppSubtitle
        // 
        this.lblAppSubtitle.AutoSize = false;
        this.lblAppSubtitle.Location = new System.Drawing.Point(22, 36);
        this.lblAppSubtitle.Name = "lblAppSubtitle";
        this.lblAppSubtitle.Size = new System.Drawing.Size(600, 20);
        this.lblAppSubtitle.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblAppSubtitle.TabIndex = 1;
        this.lblAppSubtitle.Values.Text = "Dados de rede, túnel SSH, opções avançadas, SSL e estatísticas.";
        // 
        // tabMain
        // 
        this.tabMain.Controls.Add(this.tabConfiguracoes);
        this.tabMain.Controls.Add(this.tabSsh);
        this.tabMain.Controls.Add(this.tabAvancado);
        this.tabMain.Controls.Add(this.tabSsl);
        this.tabMain.Controls.Add(this.tabEstatisticas);
        this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabMain.Location = new System.Drawing.Point(0, 66);
        this.tabMain.Name = "tabMain";
        this.tabMain.SelectedIndex = 0;
        this.tabMain.Size = new System.Drawing.Size(660, 500);
        this.tabMain.TabIndex = 1;
        // 
        // tabConfiguracoes
        // 
        this.tabConfiguracoes.AutoScroll = true;
        this.tabConfiguracoes.Controls.Add(this.lblName);
        this.tabConfiguracoes.Controls.Add(this.txtName);
        this.tabConfiguracoes.Controls.Add(this.lblNetwork);
        this.tabConfiguracoes.Controls.Add(this.cboNetwork);
        this.tabConfiguracoes.Controls.Add(this.lblLibrary);
        this.tabConfiguracoes.Controls.Add(this.cboLibrary);
        this.tabConfiguracoes.Controls.Add(this.lblHost);
        this.tabConfiguracoes.Controls.Add(this.txtHost);
        this.tabConfiguracoes.Controls.Add(this.lblUser);
        this.tabConfiguracoes.Controls.Add(this.txtUser);
        this.tabConfiguracoes.Controls.Add(this.lblPassword);
        this.tabConfiguracoes.Controls.Add(this.txtPassword);
        this.tabConfiguracoes.Controls.Add(this.chkShowPassword);
        this.tabConfiguracoes.Controls.Add(this.lblPort);
        this.tabConfiguracoes.Controls.Add(this.numPort);
        this.tabConfiguracoes.Controls.Add(this.lblDatabases);
        this.tabConfiguracoes.Controls.Add(this.cboDatabases);
        this.tabConfiguracoes.Controls.Add(this.lblDatabasesHint);
        this.tabConfiguracoes.Controls.Add(this.lblSourceFolder);
        this.tabConfiguracoes.Controls.Add(this.txtSourceFolder);
        this.tabConfiguracoes.Controls.Add(this.btnBrowseSourceFolder);
        this.tabConfiguracoes.Controls.Add(this.lblSourceHint);
        this.tabConfiguracoes.Controls.Add(this.lblComment);
        this.tabConfiguracoes.Controls.Add(this.txtComment);
        this.tabConfiguracoes.Controls.Add(this.chkActive);
        this.tabConfiguracoes.Location = new System.Drawing.Point(4, 24);
        this.tabConfiguracoes.Name = "tabConfiguracoes";
        this.tabConfiguracoes.Padding = new System.Windows.Forms.Padding(3);
        this.tabConfiguracoes.Size = new System.Drawing.Size(652, 472);
        this.tabConfiguracoes.TabIndex = 0;
        this.tabConfiguracoes.Text = "Configurações";
        // 
        // lblName
        // 
        this.lblName.AutoSize = false;
        this.lblName.Location = new System.Drawing.Point(12, 20);
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(150, 20);
        this.lblName.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblName.TabIndex = 0;
        this.lblName.Values.Text = "Nome da conexão *";
        // 
        // txtName
        // 
        this.txtName.Location = new System.Drawing.Point(170, 18);
        this.txtName.Name = "txtName";
        this.txtName.Size = new System.Drawing.Size(300, 23);
        this.txtName.TabIndex = 1;
        // 
        // lblNetwork
        // 
        this.lblNetwork.AutoSize = false;
        this.lblNetwork.Location = new System.Drawing.Point(12, 50);
        this.lblNetwork.Name = "lblNetwork";
        this.lblNetwork.Size = new System.Drawing.Size(150, 20);
        this.lblNetwork.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblNetwork.TabIndex = 2;
        this.lblNetwork.Values.Text = "Tipo de rede *";
        // 
        // cboNetwork
        // 
        this.cboNetwork.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboNetwork.Location = new System.Drawing.Point(170, 48);
        this.cboNetwork.Name = "cboNetwork";
        this.cboNetwork.Size = new System.Drawing.Size(350, 23);
        this.cboNetwork.TabIndex = 3;
        this.cboNetwork.SelectedIndexChanged += new System.EventHandler(this.OnKindChanged);
        // 
        // lblLibrary
        // 
        this.lblLibrary.AutoSize = false;
        this.lblLibrary.Location = new System.Drawing.Point(12, 80);
        this.lblLibrary.Name = "lblLibrary";
        this.lblLibrary.Size = new System.Drawing.Size(150, 20);
        this.lblLibrary.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblLibrary.TabIndex = 4;
        this.lblLibrary.Values.Text = "Biblioteca / Driver *";
        // 
        // cboLibrary
        // 
        this.cboLibrary.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboLibrary.Location = new System.Drawing.Point(170, 78);
        this.cboLibrary.Name = "cboLibrary";
        this.cboLibrary.Size = new System.Drawing.Size(350, 23);
        this.cboLibrary.TabIndex = 5;
        this.cboLibrary.SelectedIndexChanged += new System.EventHandler(this.OnKindChanged);
        // 
        // lblHost
        // 
        this.lblHost.AutoSize = false;
        this.lblHost.Location = new System.Drawing.Point(12, 110);
        this.lblHost.Name = "lblHost";
        this.lblHost.Size = new System.Drawing.Size(150, 20);
        this.lblHost.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblHost.TabIndex = 6;
        this.lblHost.Values.Text = "Servidor / IP";
        // 
        // txtHost
        // 
        this.txtHost.Location = new System.Drawing.Point(170, 108);
        this.txtHost.Name = "txtHost";
        this.txtHost.Size = new System.Drawing.Size(300, 23);
        this.txtHost.TabIndex = 7;
        // 
        // lblUser
        // 
        this.lblUser.AutoSize = false;
        this.lblUser.Location = new System.Drawing.Point(12, 140);
        this.lblUser.Name = "lblUser";
        this.lblUser.Size = new System.Drawing.Size(150, 20);
        this.lblUser.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblUser.TabIndex = 8;
        this.lblUser.Values.Text = "Usuário";
        // 
        // txtUser
        // 
        this.txtUser.Location = new System.Drawing.Point(170, 138);
        this.txtUser.Name = "txtUser";
        this.txtUser.Size = new System.Drawing.Size(300, 23);
        this.txtUser.TabIndex = 9;
        // 
        // lblPassword
        // 
        this.lblPassword.AutoSize = false;
        this.lblPassword.Location = new System.Drawing.Point(12, 170);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new System.Drawing.Size(150, 20);
        this.lblPassword.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblPassword.TabIndex = 10;
        this.lblPassword.Values.Text = "Senha";
        // 
        // txtPassword
        // 
        this.txtPassword.Location = new System.Drawing.Point(170, 168);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.Size = new System.Drawing.Size(300, 23);
        this.txtPassword.TabIndex = 11;
        this.txtPassword.UseSystemPasswordChar = true;
        // 
        // chkShowPassword
        // 
        this.chkShowPassword.Location = new System.Drawing.Point(480, 168);
        this.chkShowPassword.Name = "chkShowPassword";
        this.chkShowPassword.Size = new System.Drawing.Size(140, 24);
        this.chkShowPassword.TabIndex = 12;
        this.chkShowPassword.Values.Text = "Mostrar senha";
        this.chkShowPassword.CheckedChanged += new System.EventHandler(this.OnShowPasswordChanged);
        // 
        // lblPort
        // 
        this.lblPort.AutoSize = false;
        this.lblPort.Location = new System.Drawing.Point(12, 200);
        this.lblPort.Name = "lblPort";
        this.lblPort.Size = new System.Drawing.Size(150, 20);
        this.lblPort.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblPort.TabIndex = 13;
        this.lblPort.Values.Text = "Porta";
        // 
        // numPort
        // 
        this.numPort.Location = new System.Drawing.Point(170, 198);
        this.numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.numPort.Name = "numPort";
        this.numPort.Size = new System.Drawing.Size(120, 23);
        this.numPort.TabIndex = 14;
        // 
        // lblDatabases
        // 
        this.lblDatabases.AutoSize = false;
        this.lblDatabases.Location = new System.Drawing.Point(12, 230);
        this.lblDatabases.Name = "lblDatabases";
        this.lblDatabases.Size = new System.Drawing.Size(150, 20);
        this.lblDatabases.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblDatabases.TabIndex = 15;
        this.lblDatabases.Values.Text = "Bancos de dados";
        // 
        // cboDatabases
        // 
        this.cboDatabases.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
        this.cboDatabases.DropDown += new System.EventHandler(this.OnDatabasesDropDown);
        this.cboDatabases.Location = new System.Drawing.Point(170, 228);
        this.cboDatabases.Name = "cboDatabases";
        this.cboDatabases.Size = new System.Drawing.Size(400, 25);
        this.cboDatabases.TabIndex = 16;
        // 
        // lblDatabasesHint
        // 
        this.lblDatabasesHint.AutoSize = false;
        this.lblDatabasesHint.Location = new System.Drawing.Point(170, 258);
        this.lblDatabasesHint.Name = "lblDatabasesHint";
        this.lblDatabasesHint.Size = new System.Drawing.Size(440, 20);
        this.lblDatabasesHint.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblDatabasesHint.TabIndex = 17;
        this.lblDatabasesHint.Values.Text = "Abra a lista para ver os bancos do servidor. Separe vários por ponto e vírgula: erp; erp_fiscal.";
        // 
        // lblSourceFolder
        // 
        this.lblSourceFolder.AutoSize = false;
        this.lblSourceFolder.Location = new System.Drawing.Point(12, 322);
        this.lblSourceFolder.Name = "lblSourceFolder";
        this.lblSourceFolder.Size = new System.Drawing.Size(150, 20);
        this.lblSourceFolder.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblSourceFolder.TabIndex = 18;
        this.lblSourceFolder.Values.Text = "Pasta do código-fonte";
        // 
        // txtSourceFolder
        // 
        this.txtSourceFolder.Location = new System.Drawing.Point(170, 320);
        this.txtSourceFolder.Name = "txtSourceFolder";
        this.txtSourceFolder.Size = new System.Drawing.Size(320, 23);
        this.txtSourceFolder.TabIndex = 19;
        // 
        // btnBrowseSourceFolder
        // 
        this.btnBrowseSourceFolder.ButtonStyle = Krypton.Toolkit.ButtonStyle.Standalone;
        this.btnBrowseSourceFolder.Location = new System.Drawing.Point(498, 319);
        this.btnBrowseSourceFolder.Name = "btnBrowseSourceFolder";
        this.btnBrowseSourceFolder.Size = new System.Drawing.Size(110, 26);
        this.btnBrowseSourceFolder.TabIndex = 20;
        this.btnBrowseSourceFolder.Values.Text = "...";
        this.btnBrowseSourceFolder.Click += new System.EventHandler(this.OnBrowseSourceFolder);
        // 
        // lblSourceHint
        // 
        this.lblSourceHint.AutoSize = false;
        this.lblSourceHint.Location = new System.Drawing.Point(170, 350);
        this.lblSourceHint.Name = "lblSourceHint";
        this.lblSourceHint.Size = new System.Drawing.Size(440, 20);
        this.lblSourceHint.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblSourceHint.TabIndex = 21;
        this.lblSourceHint.Values.Text = "A IA usa esta pasta para criar regras de negócio a partir do código.";
        // 
        // lblComment
        // 
        this.lblComment.AutoSize = false;
        this.lblComment.Location = new System.Drawing.Point(12, 380);
        this.lblComment.Name = "lblComment";
        this.lblComment.Size = new System.Drawing.Size(150, 20);
        this.lblComment.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblComment.TabIndex = 22;
        this.lblComment.Values.Text = "Comentário";
        // 
        // txtComment
        // 
        this.txtComment.Location = new System.Drawing.Point(170, 378);
        this.txtComment.Multiline = true;
        this.txtComment.Name = "txtComment";
        this.txtComment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtComment.Size = new System.Drawing.Size(400, 60);
        this.txtComment.TabIndex = 23;
        // 
        // chkActive
        // 
        this.chkActive.Checked = true;
        this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkActive.Location = new System.Drawing.Point(170, 446);
        this.chkActive.Name = "chkActive";
        this.chkActive.Size = new System.Drawing.Size(200, 24);
        this.chkActive.TabIndex = 24;
        this.chkActive.Values.Text = "Conexão ativa";
        // 
        // tabSsh
        // 
        this.tabSsh.AutoScroll = true;
        this.tabSsh.Controls.Add(this.lblSshHost);
        this.tabSsh.Controls.Add(this.txtSshHost);
        this.tabSsh.Controls.Add(this.lblSshPort);
        this.tabSsh.Controls.Add(this.numSshPort);
        this.tabSsh.Controls.Add(this.lblSshUser);
        this.tabSsh.Controls.Add(this.txtSshUser);
        this.tabSsh.Controls.Add(this.lblSshPassword);
        this.tabSsh.Controls.Add(this.txtSshPassword);
        this.tabSsh.Controls.Add(this.lblSshKeyFile);
        this.tabSsh.Controls.Add(this.txtSshKeyFile);
        this.tabSsh.Controls.Add(this.btnBrowseSshKey);
        this.tabSsh.Controls.Add(this.lblSshHint);
        this.tabSsh.Location = new System.Drawing.Point(4, 24);
        this.tabSsh.Name = "tabSsh";
        this.tabSsh.Padding = new System.Windows.Forms.Padding(3);
        this.tabSsh.Size = new System.Drawing.Size(652, 472);
        this.tabSsh.TabIndex = 1;
        this.tabSsh.Text = "Túnel SSH";
        // 
        // lblSshHost
        // 
        this.lblSshHost.AutoSize = false;
        this.lblSshHost.Location = new System.Drawing.Point(12, 20);
        this.lblSshHost.Name = "lblSshHost";
        this.lblSshHost.Size = new System.Drawing.Size(150, 20);
        this.lblSshHost.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblSshHost.TabIndex = 0;
        this.lblSshHost.Values.Text = "Servidor SSH";
        // 
        // txtSshHost
        // 
        this.txtSshHost.Location = new System.Drawing.Point(170, 18);
        this.txtSshHost.Name = "txtSshHost";
        this.txtSshHost.Size = new System.Drawing.Size(300, 23);
        this.txtSshHost.TabIndex = 1;
        // 
        // lblSshPort
        // 
        this.lblSshPort.AutoSize = false;
        this.lblSshPort.Location = new System.Drawing.Point(12, 50);
        this.lblSshPort.Name = "lblSshPort";
        this.lblSshPort.Size = new System.Drawing.Size(150, 20);
        this.lblSshPort.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblSshPort.TabIndex = 2;
        this.lblSshPort.Values.Text = "Porta SSH";
        // 
        // numSshPort
        // 
        this.numSshPort.Location = new System.Drawing.Point(170, 48);
        this.numSshPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.numSshPort.Name = "numSshPort";
        this.numSshPort.Size = new System.Drawing.Size(120, 23);
        this.numSshPort.TabIndex = 3;
        this.numSshPort.Value = new decimal(new int[] { 22, 0, 0, 0 });
        // 
        // lblSshUser
        // 
        this.lblSshUser.AutoSize = false;
        this.lblSshUser.Location = new System.Drawing.Point(12, 80);
        this.lblSshUser.Name = "lblSshUser";
        this.lblSshUser.Size = new System.Drawing.Size(150, 20);
        this.lblSshUser.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblSshUser.TabIndex = 4;
        this.lblSshUser.Values.Text = "Usuário SSH";
        // 
        // txtSshUser
        // 
        this.txtSshUser.Location = new System.Drawing.Point(170, 78);
        this.txtSshUser.Name = "txtSshUser";
        this.txtSshUser.Size = new System.Drawing.Size(300, 23);
        this.txtSshUser.TabIndex = 5;
        // 
        // lblSshPassword
        // 
        this.lblSshPassword.AutoSize = false;
        this.lblSshPassword.Location = new System.Drawing.Point(12, 110);
        this.lblSshPassword.Name = "lblSshPassword";
        this.lblSshPassword.Size = new System.Drawing.Size(150, 20);
        this.lblSshPassword.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblSshPassword.TabIndex = 6;
        this.lblSshPassword.Values.Text = "Senha SSH";
        // 
        // txtSshPassword
        // 
        this.txtSshPassword.Location = new System.Drawing.Point(170, 108);
        this.txtSshPassword.Name = "txtSshPassword";
        this.txtSshPassword.Size = new System.Drawing.Size(300, 23);
        this.txtSshPassword.TabIndex = 7;
        this.txtSshPassword.UseSystemPasswordChar = true;
        // 
        // lblSshKeyFile
        // 
        this.lblSshKeyFile.AutoSize = false;
        this.lblSshKeyFile.Location = new System.Drawing.Point(12, 140);
        this.lblSshKeyFile.Name = "lblSshKeyFile";
        this.lblSshKeyFile.Size = new System.Drawing.Size(150, 20);
        this.lblSshKeyFile.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblSshKeyFile.TabIndex = 8;
        this.lblSshKeyFile.Values.Text = "Chave privada (.ppk/pem)";
        // 
        // txtSshKeyFile
        // 
        this.txtSshKeyFile.Location = new System.Drawing.Point(170, 138);
        this.txtSshKeyFile.Name = "txtSshKeyFile";
        this.txtSshKeyFile.Size = new System.Drawing.Size(320, 23);
        this.txtSshKeyFile.TabIndex = 9;
        // 
        // btnBrowseSshKey
        // 
        this.btnBrowseSshKey.ButtonStyle = Krypton.Toolkit.ButtonStyle.Standalone;
        this.btnBrowseSshKey.Location = new System.Drawing.Point(498, 137);
        this.btnBrowseSshKey.Name = "btnBrowseSshKey";
        this.btnBrowseSshKey.Size = new System.Drawing.Size(110, 26);
        this.btnBrowseSshKey.TabIndex = 10;
        this.btnBrowseSshKey.Values.Text = "...";
        this.btnBrowseSshKey.Click += new System.EventHandler(this.OnBrowseSshKey);
        // 
        // lblSshHint
        // 
        this.lblSshHint.AutoSize = false;
        this.lblSshHint.Location = new System.Drawing.Point(170, 172);
        this.lblSshHint.Name = "lblSshHint";
        this.lblSshHint.Size = new System.Drawing.Size(440, 20);
        this.lblSshHint.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblSshHint.TabIndex = 11;
        this.lblSshHint.Values.Text = "Dados do servidor SSH de salto. São gravados junto com a conexão.";
        // 
        // tabAvancado
        // 
        this.tabAvancado.AutoScroll = true;
        this.tabAvancado.Controls.Add(this.lblConnectionString);
        this.tabAvancado.Controls.Add(this.txtConnectionString);
        this.tabAvancado.Controls.Add(this.lblConnectionStringHint);
        this.tabAvancado.Controls.Add(this.lblInstanceName);
        this.tabAvancado.Controls.Add(this.txtInstanceName);
        this.tabAvancado.Controls.Add(this.lblAuthSource);
        this.tabAvancado.Controls.Add(this.txtAuthSource);
        this.tabAvancado.Controls.Add(this.chkUseSrv);
        this.tabAvancado.Controls.Add(this.lblProjectId);
        this.tabAvancado.Controls.Add(this.txtProjectId);
        this.tabAvancado.Controls.Add(this.lblCredentialsPath);
        this.tabAvancado.Controls.Add(this.txtCredentialsPath);
        this.tabAvancado.Controls.Add(this.btnBrowseCredentials);
        this.tabAvancado.Controls.Add(this.lblDatabaseId);
        this.tabAvancado.Controls.Add(this.txtDatabaseId);
        this.tabAvancado.Location = new System.Drawing.Point(4, 24);
        this.tabAvancado.Name = "tabAvancado";
        this.tabAvancado.Padding = new System.Windows.Forms.Padding(3);
        this.tabAvancado.Size = new System.Drawing.Size(652, 472);
        this.tabAvancado.TabIndex = 2;
        this.tabAvancado.Text = "Avançado";
        // 
        // lblConnectionString
        // 
        this.lblConnectionString.AutoSize = false;
        this.lblConnectionString.Location = new System.Drawing.Point(12, 20);
        this.lblConnectionString.Name = "lblConnectionString";
        this.lblConnectionString.Size = new System.Drawing.Size(150, 20);
        this.lblConnectionString.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblConnectionString.TabIndex = 0;
        this.lblConnectionString.Values.Text = "Connection string manual";
        // 
        // txtConnectionString
        // 
        this.txtConnectionString.Location = new System.Drawing.Point(170, 18);
        this.txtConnectionString.Multiline = true;
        this.txtConnectionString.Name = "txtConnectionString";
        this.txtConnectionString.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtConnectionString.Size = new System.Drawing.Size(400, 80);
        this.txtConnectionString.TabIndex = 1;
        // 
        // lblConnectionStringHint
        // 
        this.lblConnectionStringHint.AutoSize = false;
        this.lblConnectionStringHint.Location = new System.Drawing.Point(170, 102);
        this.lblConnectionStringHint.Name = "lblConnectionStringHint";
        this.lblConnectionStringHint.Size = new System.Drawing.Size(440, 20);
        this.lblConnectionStringHint.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblConnectionStringHint.TabIndex = 2;
        this.lblConnectionStringHint.Values.Text = "Quando informada, tem prioridade sobre host, porta, usuário e senha.";
        // 
        // lblInstanceName
        // 
        this.lblInstanceName.AutoSize = false;
        this.lblInstanceName.Location = new System.Drawing.Point(12, 132);
        this.lblInstanceName.Name = "lblInstanceName";
        this.lblInstanceName.Size = new System.Drawing.Size(150, 20);
        this.lblInstanceName.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblInstanceName.TabIndex = 3;
        this.lblInstanceName.Values.Text = "Instância (SQL Server)";
        // 
        // txtInstanceName
        // 
        this.txtInstanceName.Location = new System.Drawing.Point(170, 130);
        this.txtInstanceName.Name = "txtInstanceName";
        this.txtInstanceName.Size = new System.Drawing.Size(300, 23);
        this.txtInstanceName.TabIndex = 4;
        // 
        // lblAuthSource
        // 
        this.lblAuthSource.AutoSize = false;
        this.lblAuthSource.Location = new System.Drawing.Point(12, 162);
        this.lblAuthSource.Name = "lblAuthSource";
        this.lblAuthSource.Size = new System.Drawing.Size(150, 20);
        this.lblAuthSource.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblAuthSource.TabIndex = 5;
        this.lblAuthSource.Values.Text = "AuthSource (MongoDB)";
        // 
        // txtAuthSource
        // 
        this.txtAuthSource.Location = new System.Drawing.Point(170, 160);
        this.txtAuthSource.Name = "txtAuthSource";
        this.txtAuthSource.Size = new System.Drawing.Size(300, 23);
        this.txtAuthSource.TabIndex = 6;
        // 
        // chkUseSrv
        // 
        this.chkUseSrv.Location = new System.Drawing.Point(170, 190);
        this.chkUseSrv.Name = "chkUseSrv";
        this.chkUseSrv.Size = new System.Drawing.Size(320, 24);
        this.chkUseSrv.TabIndex = 7;
        this.chkUseSrv.Values.Text = "Usar SRV (mongodb+srv)";
        // 
        // lblProjectId
        // 
        this.lblProjectId.AutoSize = false;
        this.lblProjectId.Location = new System.Drawing.Point(12, 222);
        this.lblProjectId.Name = "lblProjectId";
        this.lblProjectId.Size = new System.Drawing.Size(150, 20);
        this.lblProjectId.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblProjectId.TabIndex = 8;
        this.lblProjectId.Values.Text = "ProjectId (Firebase)";
        // 
        // txtProjectId
        // 
        this.txtProjectId.Location = new System.Drawing.Point(170, 220);
        this.txtProjectId.Name = "txtProjectId";
        this.txtProjectId.Size = new System.Drawing.Size(300, 23);
        this.txtProjectId.TabIndex = 9;
        // 
        // lblCredentialsPath
        // 
        this.lblCredentialsPath.AutoSize = false;
        this.lblCredentialsPath.Location = new System.Drawing.Point(12, 252);
        this.lblCredentialsPath.Name = "lblCredentialsPath";
        this.lblCredentialsPath.Size = new System.Drawing.Size(150, 20);
        this.lblCredentialsPath.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblCredentialsPath.TabIndex = 10;
        this.lblCredentialsPath.Values.Text = "Credenciais (Firebase)";
        // 
        // txtCredentialsPath
        // 
        this.txtCredentialsPath.Location = new System.Drawing.Point(170, 250);
        this.txtCredentialsPath.Name = "txtCredentialsPath";
        this.txtCredentialsPath.Size = new System.Drawing.Size(320, 23);
        this.txtCredentialsPath.TabIndex = 11;
        // 
        // btnBrowseCredentials
        // 
        this.btnBrowseCredentials.ButtonStyle = Krypton.Toolkit.ButtonStyle.Standalone;
        this.btnBrowseCredentials.Location = new System.Drawing.Point(498, 249);
        this.btnBrowseCredentials.Name = "btnBrowseCredentials";
        this.btnBrowseCredentials.Size = new System.Drawing.Size(110, 26);
        this.btnBrowseCredentials.TabIndex = 12;
        this.btnBrowseCredentials.Values.Text = "...";
        this.btnBrowseCredentials.Click += new System.EventHandler(this.OnBrowseCredentials);
        // 
        // lblDatabaseId
        // 
        this.lblDatabaseId.AutoSize = false;
        this.lblDatabaseId.Location = new System.Drawing.Point(12, 282);
        this.lblDatabaseId.Name = "lblDatabaseId";
        this.lblDatabaseId.Size = new System.Drawing.Size(150, 20);
        this.lblDatabaseId.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblDatabaseId.TabIndex = 13;
        this.lblDatabaseId.Values.Text = "DatabaseId (Firestore)";
        // 
        // txtDatabaseId
        // 
        this.txtDatabaseId.Location = new System.Drawing.Point(170, 280);
        this.txtDatabaseId.Name = "txtDatabaseId";
        this.txtDatabaseId.Size = new System.Drawing.Size(300, 23);
        this.txtDatabaseId.TabIndex = 14;
        // 
        // tabSsl
        // 
        this.tabSsl.AutoScroll = true;
        this.tabSsl.Controls.Add(this.lblSslMode);
        this.tabSsl.Controls.Add(this.cboSslMode);
        this.tabSsl.Controls.Add(this.chkEncrypt);
        this.tabSsl.Controls.Add(this.chkTrustServer);
        this.tabSsl.Controls.Add(this.lblSslHint);
        this.tabSsl.Location = new System.Drawing.Point(4, 24);
        this.tabSsl.Name = "tabSsl";
        this.tabSsl.Padding = new System.Windows.Forms.Padding(3);
        this.tabSsl.Size = new System.Drawing.Size(652, 472);
        this.tabSsl.TabIndex = 3;
        this.tabSsl.Text = "SSL";
        // 
        // lblSslMode
        // 
        this.lblSslMode.AutoSize = false;
        this.lblSslMode.Location = new System.Drawing.Point(12, 20);
        this.lblSslMode.Name = "lblSslMode";
        this.lblSslMode.Size = new System.Drawing.Size(150, 20);
        this.lblSslMode.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblSslMode.TabIndex = 0;
        this.lblSslMode.Values.Text = "Modo SSL";
        // 
        // cboSslMode
        // 
        this.cboSslMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboSslMode.Items.AddRange(new object[] {
            "Disabled",
            "Preferred",
            "Required",
            "VerifyCA",
            "VerifyFull"});
        this.cboSslMode.Location = new System.Drawing.Point(170, 18);
        this.cboSslMode.Name = "cboSslMode";
        this.cboSslMode.Size = new System.Drawing.Size(220, 23);
        this.cboSslMode.TabIndex = 1;
        // 
        // chkEncrypt
        // 
        this.chkEncrypt.Location = new System.Drawing.Point(170, 48);
        this.chkEncrypt.Name = "chkEncrypt";
        this.chkEncrypt.Size = new System.Drawing.Size(320, 24);
        this.chkEncrypt.TabIndex = 2;
        this.chkEncrypt.Values.Text = "Criptografar conexão (Encrypt)";
        // 
        // chkTrustServer
        // 
        this.chkTrustServer.Checked = true;
        this.chkTrustServer.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkTrustServer.Location = new System.Drawing.Point(170, 78);
        this.chkTrustServer.Name = "chkTrustServer";
        this.chkTrustServer.Size = new System.Drawing.Size(340, 24);
        this.chkTrustServer.TabIndex = 3;
        this.chkTrustServer.Values.Text = "Confiar no certificado do servidor";
        // 
        // lblSslHint
        // 
        this.lblSslHint.AutoSize = false;
        this.lblSslHint.Location = new System.Drawing.Point(170, 110);
        this.lblSslHint.Name = "lblSslHint";
        this.lblSslHint.Size = new System.Drawing.Size(440, 20);
        this.lblSslHint.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblSslHint.TabIndex = 4;
        this.lblSslHint.Values.Text = "MySQL/PostgreSQL: Preferred, Required, Disabled, VerifyFull...";
        // 
        // tabEstatisticas
        // 
        this.tabEstatisticas.Controls.Add(this.txtStatistics);
        this.tabEstatisticas.Controls.Add(this.btnRefreshStats);
        this.tabEstatisticas.Location = new System.Drawing.Point(4, 24);
        this.tabEstatisticas.Name = "tabEstatisticas";
        this.tabEstatisticas.Padding = new System.Windows.Forms.Padding(3);
        this.tabEstatisticas.Size = new System.Drawing.Size(652, 472);
        this.tabEstatisticas.TabIndex = 4;
        this.tabEstatisticas.Text = "Estatísticas";
        // 
        // txtStatistics
        // 
        this.txtStatistics.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtStatistics.Location = new System.Drawing.Point(3, 43);
        this.txtStatistics.Multiline = true;
        this.txtStatistics.Name = "txtStatistics";
        this.txtStatistics.ReadOnly = true;
        this.txtStatistics.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        this.txtStatistics.Size = new System.Drawing.Size(646, 426);
        this.txtStatistics.TabIndex = 1;
        this.txtStatistics.WordWrap = false;
        // 
        // btnRefreshStats
        // 
        this.btnRefreshStats.ButtonStyle = Krypton.Toolkit.ButtonStyle.Standalone;
        this.btnRefreshStats.Dock = System.Windows.Forms.DockStyle.Top;
        this.btnRefreshStats.Location = new System.Drawing.Point(3, 3);
        this.btnRefreshStats.Name = "btnRefreshStats";
        this.btnRefreshStats.Size = new System.Drawing.Size(646, 40);
        this.btnRefreshStats.TabIndex = 0;
        this.btnRefreshStats.Values.Text = "Atualizar estatísticas";
        this.btnRefreshStats.Click += new System.EventHandler(this.OnRefreshStats);
        // 
        // panelFooter
        // 
        this.panelFooter.Controls.Add(this.btnSalvar);
        this.panelFooter.Controls.Add(this.btnTestar);
        this.panelFooter.Controls.Add(this.btnCancelar);
        this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.panelFooter.Location = new System.Drawing.Point(0, 566);
        this.panelFooter.Name = "panelFooter";
        this.panelFooter.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelClient;
        this.panelFooter.Size = new System.Drawing.Size(660, 54);
        this.panelFooter.TabIndex = 2;
        // 
        // btnSalvar
        // 
        this.btnSalvar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Standalone;
        this.btnSalvar.DialogResult = System.Windows.Forms.DialogResult.OK;
        this.btnSalvar.Location = new System.Drawing.Point(12, 11);
        this.btnSalvar.Name = "btnSalvar";
        this.btnSalvar.Size = new System.Drawing.Size(110, 32);
        this.btnSalvar.TabIndex = 0;
        this.btnSalvar.Values.Text = "Salvar";
        this.btnSalvar.Click += new System.EventHandler(this.OnSalvar);
        // 
        // btnTestar
        // 
        this.btnTestar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Standalone;
        this.btnTestar.Location = new System.Drawing.Point(130, 11);
        this.btnTestar.Name = "btnTestar";
        this.btnTestar.Size = new System.Drawing.Size(130, 32);
        this.btnTestar.TabIndex = 1;
        this.btnTestar.Values.Text = "Testar conexão";
        this.btnTestar.Click += new System.EventHandler(this.OnTestar);
        // 
        // btnCancelar
        // 
        this.btnCancelar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Standalone;
        this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancelar.Location = new System.Drawing.Point(268, 11);
        this.btnCancelar.Name = "btnCancelar";
        this.btnCancelar.Size = new System.Drawing.Size(110, 32);
        this.btnCancelar.TabIndex = 2;
        this.btnCancelar.Values.Text = "Cancelar";
        // 
        // ConnectionEditForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnCancelar;
        this.ClientSize = new System.Drawing.Size(660, 620);
        this.Controls.Add(this.tabMain);
        this.Controls.Add(this.panelFooter);
        this.Controls.Add(this.pnlTop);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.MinimumSize = new System.Drawing.Size(676, 659);
        this.Name = "ConnectionEditForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Conexão";
        ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).EndInit();
        this.pnlTop.ResumeLayout(false);
        this.tabMain.ResumeLayout(false);
        this.tabConfiguracoes.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.cboNetwork)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.cboLibrary)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.cboDatabases)).EndInit();
        this.tabSsh.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.numSshPort)).EndInit();
        this.tabAvancado.ResumeLayout(false);
        this.tabSsl.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.cboSslMode)).EndInit();
        this.tabEstatisticas.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.panelFooter)).EndInit();
        this.panelFooter.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    private Krypton.Toolkit.KryptonPanel pnlTop;
    private Krypton.Toolkit.KryptonLabel lblAppSubtitle;
    private Krypton.Toolkit.KryptonLabel lblAppTitle;
    private System.Windows.Forms.TabControl tabMain;
    private System.Windows.Forms.TabPage tabConfiguracoes;
    private Krypton.Toolkit.KryptonLabel lblName;
    private Krypton.Toolkit.KryptonTextBox txtName;
    private Krypton.Toolkit.KryptonLabel lblNetwork;
    private Krypton.Toolkit.KryptonComboBox cboNetwork;
    private Krypton.Toolkit.KryptonLabel lblLibrary;
    private Krypton.Toolkit.KryptonComboBox cboLibrary;
    private Krypton.Toolkit.KryptonLabel lblHost;
    private Krypton.Toolkit.KryptonTextBox txtHost;
    private Krypton.Toolkit.KryptonLabel lblUser;
    private Krypton.Toolkit.KryptonTextBox txtUser;
    private Krypton.Toolkit.KryptonLabel lblPassword;
    private Krypton.Toolkit.KryptonTextBox txtPassword;
    private Krypton.Toolkit.KryptonCheckBox chkShowPassword;
    private Krypton.Toolkit.KryptonLabel lblPort;
    private System.Windows.Forms.NumericUpDown numPort;
    private Krypton.Toolkit.KryptonLabel lblDatabases;
    private Krypton.Toolkit.KryptonComboBox cboDatabases;
    private Krypton.Toolkit.KryptonLabel lblDatabasesHint;
    private Krypton.Toolkit.KryptonLabel lblSourceFolder;
    private Krypton.Toolkit.KryptonTextBox txtSourceFolder;
    private Krypton.Toolkit.KryptonButton btnBrowseSourceFolder;
    private Krypton.Toolkit.KryptonLabel lblSourceHint;
    private Krypton.Toolkit.KryptonLabel lblComment;
    private Krypton.Toolkit.KryptonTextBox txtComment;
    private Krypton.Toolkit.KryptonCheckBox chkActive;
    private System.Windows.Forms.TabPage tabSsh;
    private Krypton.Toolkit.KryptonLabel lblSshHost;
    private Krypton.Toolkit.KryptonTextBox txtSshHost;
    private Krypton.Toolkit.KryptonLabel lblSshPort;
    private System.Windows.Forms.NumericUpDown numSshPort;
    private Krypton.Toolkit.KryptonLabel lblSshUser;
    private Krypton.Toolkit.KryptonTextBox txtSshUser;
    private Krypton.Toolkit.KryptonLabel lblSshPassword;
    private Krypton.Toolkit.KryptonTextBox txtSshPassword;
    private Krypton.Toolkit.KryptonLabel lblSshKeyFile;
    private Krypton.Toolkit.KryptonTextBox txtSshKeyFile;
    private Krypton.Toolkit.KryptonButton btnBrowseSshKey;
    private Krypton.Toolkit.KryptonLabel lblSshHint;
    private System.Windows.Forms.TabPage tabAvancado;
    private Krypton.Toolkit.KryptonLabel lblConnectionString;
    private Krypton.Toolkit.KryptonTextBox txtConnectionString;
    private Krypton.Toolkit.KryptonLabel lblConnectionStringHint;
    private Krypton.Toolkit.KryptonLabel lblInstanceName;
    private Krypton.Toolkit.KryptonTextBox txtInstanceName;
    private Krypton.Toolkit.KryptonLabel lblAuthSource;
    private Krypton.Toolkit.KryptonTextBox txtAuthSource;
    private Krypton.Toolkit.KryptonCheckBox chkUseSrv;
    private Krypton.Toolkit.KryptonLabel lblProjectId;
    private Krypton.Toolkit.KryptonTextBox txtProjectId;
    private Krypton.Toolkit.KryptonLabel lblCredentialsPath;
    private Krypton.Toolkit.KryptonTextBox txtCredentialsPath;
    private Krypton.Toolkit.KryptonButton btnBrowseCredentials;
    private Krypton.Toolkit.KryptonLabel lblDatabaseId;
    private Krypton.Toolkit.KryptonTextBox txtDatabaseId;
    private System.Windows.Forms.TabPage tabSsl;
    private Krypton.Toolkit.KryptonLabel lblSslMode;
    private Krypton.Toolkit.KryptonComboBox cboSslMode;
    private Krypton.Toolkit.KryptonCheckBox chkEncrypt;
    private Krypton.Toolkit.KryptonCheckBox chkTrustServer;
    private Krypton.Toolkit.KryptonLabel lblSslHint;
    private System.Windows.Forms.TabPage tabEstatisticas;
    private Krypton.Toolkit.KryptonTextBox txtStatistics;
    private Krypton.Toolkit.KryptonButton btnRefreshStats;
    private Krypton.Toolkit.KryptonPanel panelFooter;
    private Krypton.Toolkit.KryptonButton btnSalvar;
    private Krypton.Toolkit.KryptonButton btnTestar;
    private Krypton.Toolkit.KryptonButton btnCancelar;
}
