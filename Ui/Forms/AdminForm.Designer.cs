namespace AskMyBase.Ui.Forms;

partial class AdminForm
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
        tabMain = new TabControl();
        tabDatabase = new TabPage();
        grpStorage = new Krypton.Toolkit.KryptonGroupBox();
        txtStorage = new Krypton.Toolkit.KryptonTextBox();
        grpCounts = new Krypton.Toolkit.KryptonGroupBox();
        gridCounts = new Krypton.Toolkit.KryptonDataGridView();
        pnlStorageToolbar = new Krypton.Toolkit.KryptonPanel();
        btnRefresh = new Krypton.Toolkit.KryptonButton();
        btnOpenData = new Krypton.Toolkit.KryptonButton();
        btnBackup = new Krypton.Toolkit.KryptonButton();
        btnOpenExports = new Krypton.Toolkit.KryptonButton();
        pnlStorageStatus = new Krypton.Toolkit.KryptonPanel();
        lblStorageStatus = new Krypton.Toolkit.KryptonLabel();
        tabAppearance = new TabPage();
        grpAppearance = new Krypton.Toolkit.KryptonGroupBox();
        lblPaletteCaption = new Krypton.Toolkit.KryptonLabel();
        cboPalette = new Krypton.Toolkit.KryptonComboBox();
        lblPaletteNote = new Krypton.Toolkit.KryptonLabel();
        pnlAppearanceToolbar = new Krypton.Toolkit.KryptonPanel();
        btnApply = new Krypton.Toolkit.KryptonButton();
        pnlAppearanceStatus = new Krypton.Toolkit.KryptonPanel();
        lblPaletteStatus = new Krypton.Toolkit.KryptonLabel();
        tabSecurity = new TabPage();
        grpSecurity = new Krypton.Toolkit.KryptonGroupBox();
        lblSecurityNote = new Krypton.Toolkit.KryptonLabel();
        chkRemember = new Krypton.Toolkit.KryptonCheckBox();
        lblRememberNote = new Krypton.Toolkit.KryptonLabel();
        pnlSecurityToolbar = new Krypton.Toolkit.KryptonPanel();
        btnApplyRemember = new Krypton.Toolkit.KryptonButton();
        btnChangePassword = new Krypton.Toolkit.KryptonButton();
        pnlSecurityStatus = new Krypton.Toolkit.KryptonPanel();
        lblSecurityStatus = new Krypton.Toolkit.KryptonLabel();
        tabAbout = new TabPage();
        txtAbout = new Krypton.Toolkit.KryptonTextBox();
        tabCompany = new TabPage();
        grpCompany = new Krypton.Toolkit.KryptonGroupBox();
        lblCompanyCaption = new Krypton.Toolkit.KryptonLabel();
        txtCompanyName = new Krypton.Toolkit.KryptonTextBox();
        lblCompanyNote = new Krypton.Toolkit.KryptonLabel();
        lblLogoCaption = new Krypton.Toolkit.KryptonLabel();
        picLogo = new PictureBox();
        lblLogoNote = new Krypton.Toolkit.KryptonLabel();
        pnlCompanyToolbar = new Krypton.Toolkit.KryptonPanel();
        btnPickLogo = new Krypton.Toolkit.KryptonButton();
        btnClearLogo = new Krypton.Toolkit.KryptonButton();
        btnSaveCompany = new Krypton.Toolkit.KryptonButton();
        pnlCompanyStatus = new Krypton.Toolkit.KryptonPanel();
        lblCompanyStatus = new Krypton.Toolkit.KryptonLabel();
        tabMain.SuspendLayout();
        tabDatabase.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grpStorage).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpStorage.Panel).BeginInit();
        grpStorage.Panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grpCounts).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpCounts.Panel).BeginInit();
        grpCounts.Panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridCounts).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlStorageToolbar).BeginInit();
        pnlStorageToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlStorageStatus).BeginInit();
        pnlStorageStatus.SuspendLayout();
        tabAppearance.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grpAppearance).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpAppearance.Panel).BeginInit();
        grpAppearance.Panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cboPalette).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAppearanceToolbar).BeginInit();
        pnlAppearanceToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlAppearanceStatus).BeginInit();
        pnlAppearanceStatus.SuspendLayout();
        tabSecurity.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grpSecurity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpSecurity.Panel).BeginInit();
        grpSecurity.Panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlSecurityToolbar).BeginInit();
        pnlSecurityToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlSecurityStatus).BeginInit();
        pnlSecurityStatus.SuspendLayout();
        tabAbout.SuspendLayout();
        tabCompany.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grpCompany).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpCompany.Panel).BeginInit();
        grpCompany.Panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlCompanyToolbar).BeginInit();
        pnlCompanyToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlCompanyStatus).BeginInit();
        pnlCompanyStatus.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        SuspendLayout();
        // 
        // tabMain
        // 
        tabMain.Controls.Add(tabDatabase);
        tabMain.Controls.Add(tabAppearance);
        tabMain.Controls.Add(tabSecurity);
        tabMain.Controls.Add(tabCompany);
        tabMain.Controls.Add(tabAbout);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Location = new Point(0, 85);
        tabMain.Margin = new Padding(3, 4, 3, 4);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(1051, 742);
        tabMain.TabIndex = 1;
        // 
        // tabDatabase
        // 
        tabDatabase.Controls.Add(grpStorage);
        tabDatabase.Controls.Add(grpCounts);
        tabDatabase.Controls.Add(pnlStorageToolbar);
        tabDatabase.Controls.Add(pnlStorageStatus);
        tabDatabase.Location = new Point(4, 29);
        tabDatabase.Margin = new Padding(3, 4, 3, 4);
        tabDatabase.Name = "tabDatabase";
        tabDatabase.Padding = new Padding(9, 11, 9, 11);
        tabDatabase.Size = new Size(1043, 709);
        tabDatabase.TabIndex = 0;
        tabDatabase.Text = "Banco local (SQLite)";
        tabDatabase.UseVisualStyleBackColor = true;
        // 
        // grpStorage
        // 
        grpStorage.CaptionOrientation = Krypton.Toolkit.ButtonOrientation.FixedTop;
        grpStorage.Dock = DockStyle.Fill;
        grpStorage.Location = new Point(9, 67);
        grpStorage.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        grpStorage.Panel.Controls.Add(txtStorage);
        grpStorage.Size = new Size(1025, 301);
        grpStorage.TabIndex = 2;
        grpStorage.Values.Heading = "Cofre local";
        // 
        // txtStorage
        // 
        txtStorage.Dock = DockStyle.Fill;
        txtStorage.Location = new Point(0, 0);
        txtStorage.Margin = new Padding(3, 4, 3, 4);
        txtStorage.Multiline = true;
        txtStorage.Name = "txtStorage";
        txtStorage.ReadOnly = true;
        txtStorage.ScrollBars = ScrollBars.Vertical;
        txtStorage.Size = new Size(1021, 273);
        txtStorage.TabIndex = 0;
        // 
        // grpCounts
        // 
        grpCounts.Dock = DockStyle.Bottom;
        grpCounts.Location = new Point(9, 368);
        grpCounts.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        grpCounts.Panel.Controls.Add(gridCounts);
        grpCounts.Size = new Size(1025, 293);
        grpCounts.TabIndex = 3;
        grpCounts.Values.Heading = "Registros por tabela";
        // 
        // gridCounts
        // 
        gridCounts.AllowUserToAddRows = false;
        gridCounts.AllowUserToDeleteRows = false;
        gridCounts.AllowUserToResizeRows = false;
        gridCounts.BorderStyle = BorderStyle.None;
        gridCounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridCounts.Dock = DockStyle.Fill;
        gridCounts.Location = new Point(0, 0);
        gridCounts.Margin = new Padding(3, 4, 3, 4);
        gridCounts.MultiSelect = false;
        gridCounts.Name = "gridCounts";
        gridCounts.ReadOnly = true;
        gridCounts.RowHeadersVisible = false;
        gridCounts.RowHeadersWidth = 51;
        gridCounts.RowTemplate.Height = 26;
        gridCounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridCounts.Size = new Size(1021, 265);
        gridCounts.TabIndex = 0;
        // 
        // pnlStorageToolbar
        // 
        pnlStorageToolbar.Controls.Add(btnRefresh);
        pnlStorageToolbar.Controls.Add(btnOpenData);
        pnlStorageToolbar.Controls.Add(btnBackup);
        pnlStorageToolbar.Controls.Add(btnOpenExports);
        pnlStorageToolbar.Dock = DockStyle.Top;
        pnlStorageToolbar.Location = new Point(9, 11);
        pnlStorageToolbar.Margin = new Padding(3, 4, 3, 4);
        pnlStorageToolbar.Name = "pnlStorageToolbar";
        pnlStorageToolbar.Size = new Size(1025, 56);
        pnlStorageToolbar.TabIndex = 0;
        // 
        // btnRefresh
        // 
        btnRefresh.Location = new Point(0, 8);
        btnRefresh.Margin = new Padding(3, 4, 3, 4);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(137, 37);
        btnRefresh.TabIndex = 0;
        btnRefresh.Values.DropDownArrowColor = Color.Empty;
        btnRefresh.Values.Text = "Atualizar";
        btnRefresh.Click += OnRefresh;
        // 
        // btnOpenData
        // 
        btnOpenData.Location = new Point(144, 8);
        btnOpenData.Margin = new Padding(3, 4, 3, 4);
        btnOpenData.Name = "btnOpenData";
        btnOpenData.Size = new Size(217, 37);
        btnOpenData.TabIndex = 1;
        btnOpenData.Values.DropDownArrowColor = Color.Empty;
        btnOpenData.Values.Text = "Abrir pasta de dados";
        btnOpenData.Click += OnOpenDataFolder;
        // 
        // btnBackup
        // 
        btnBackup.Location = new Point(368, 8);
        btnBackup.Margin = new Padding(3, 4, 3, 4);
        btnBackup.Name = "btnBackup";
        btnBackup.Size = new Size(229, 37);
        btnBackup.TabIndex = 2;
        btnBackup.Values.DropDownArrowColor = Color.Empty;
        btnBackup.Values.Text = "Fazer backup do banco";
        btnBackup.Click += OnBackup;
        // 
        // btnOpenExports
        // 
        btnOpenExports.Location = new Point(603, 8);
        btnOpenExports.Margin = new Padding(3, 4, 3, 4);
        btnOpenExports.Name = "btnOpenExports";
        btnOpenExports.Size = new Size(206, 37);
        btnOpenExports.TabIndex = 3;
        btnOpenExports.Values.DropDownArrowColor = Color.Empty;
        btnOpenExports.Values.Text = "Abrir exportações";
        btnOpenExports.Click += OnOpenExports;
        // 
        // pnlStorageStatus
        // 
        pnlStorageStatus.Controls.Add(lblStorageStatus);
        pnlStorageStatus.Dock = DockStyle.Bottom;
        pnlStorageStatus.Location = new Point(9, 661);
        pnlStorageStatus.Margin = new Padding(3, 4, 3, 4);
        pnlStorageStatus.Name = "pnlStorageStatus";
        pnlStorageStatus.Size = new Size(1025, 37);
        pnlStorageStatus.TabIndex = 4;
        // 
        // lblStorageStatus
        // 
        lblStorageStatus.AutoSize = false;
        lblStorageStatus.Dock = DockStyle.Fill;
        lblStorageStatus.Location = new Point(0, 0);
        lblStorageStatus.Margin = new Padding(3, 4, 3, 4);
        lblStorageStatus.Name = "lblStorageStatus";
        lblStorageStatus.Size = new Size(1025, 37);
        lblStorageStatus.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblStorageStatus.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
        lblStorageStatus.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblStorageStatus.TabIndex = 0;
        lblStorageStatus.TabStop = false;
        lblStorageStatus.Values.Text = "Pronto.";
        // 
        // tabAppearance
        // 
        tabAppearance.Controls.Add(grpAppearance);
        tabAppearance.Controls.Add(pnlAppearanceToolbar);
        tabAppearance.Controls.Add(pnlAppearanceStatus);
        tabAppearance.Location = new Point(4, 29);
        tabAppearance.Margin = new Padding(3, 4, 3, 4);
        tabAppearance.Name = "tabAppearance";
        tabAppearance.Padding = new Padding(9, 11, 9, 11);
        tabAppearance.Size = new Size(1043, 709);
        tabAppearance.TabIndex = 1;
        tabAppearance.Text = "Aparência";
        tabAppearance.UseVisualStyleBackColor = true;
        // 
        // grpAppearance
        // 
        grpAppearance.Dock = DockStyle.Fill;
        grpAppearance.Location = new Point(9, 67);
        grpAppearance.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        grpAppearance.Panel.Controls.Add(lblPaletteCaption);
        grpAppearance.Panel.Controls.Add(cboPalette);
        grpAppearance.Panel.Controls.Add(lblPaletteNote);
        grpAppearance.Size = new Size(1025, 594);
        grpAppearance.TabIndex = 2;
        grpAppearance.Values.Heading = "Tema";
        // 
        // lblPaletteCaption
        // 
        lblPaletteCaption.Location = new Point(18, 27);
        lblPaletteCaption.Margin = new Padding(3, 4, 3, 4);
        lblPaletteCaption.Name = "lblPaletteCaption";
        lblPaletteCaption.Size = new Size(114, 24);
        lblPaletteCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblPaletteCaption.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblPaletteCaption.TabIndex = 0;
        lblPaletteCaption.TabStop = false;
        lblPaletteCaption.Values.Text = "Paleta do tema";
        // 
        // cboPalette
        // 
        cboPalette.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPalette.Location = new Point(18, 64);
        cboPalette.Margin = new Padding(3, 4, 3, 4);
        cboPalette.Name = "cboPalette";
        cboPalette.Size = new Size(320, 26);
        cboPalette.TabIndex = 1;
        // 
        // lblPaletteNote
        // 
        lblPaletteNote.Location = new Point(18, 112);
        lblPaletteNote.Margin = new Padding(3, 4, 3, 4);
        lblPaletteNote.Name = "lblPaletteNote";
        lblPaletteNote.Size = new Size(429, 24);
        lblPaletteNote.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblPaletteNote.TabIndex = 2;
        lblPaletteNote.TabStop = false;
        lblPaletteNote.Values.Text = "O tema é aplicado a todos os controles Krypton da aplicação.";
        // 
        // pnlAppearanceToolbar
        // 
        pnlAppearanceToolbar.Controls.Add(btnApply);
        pnlAppearanceToolbar.Dock = DockStyle.Top;
        pnlAppearanceToolbar.Location = new Point(9, 11);
        pnlAppearanceToolbar.Margin = new Padding(3, 4, 3, 4);
        pnlAppearanceToolbar.Name = "pnlAppearanceToolbar";
        pnlAppearanceToolbar.Size = new Size(1025, 56);
        pnlAppearanceToolbar.TabIndex = 0;
        // 
        // btnApply
        // 
        btnApply.Location = new Point(0, 8);
        btnApply.Margin = new Padding(3, 4, 3, 4);
        btnApply.Name = "btnApply";
        btnApply.Size = new Size(137, 37);
        btnApply.TabIndex = 0;
        btnApply.Values.DropDownArrowColor = Color.Empty;
        btnApply.Values.Text = "Aplicar";
        btnApply.Click += OnApplyPalette;
        // 
        // pnlAppearanceStatus
        // 
        pnlAppearanceStatus.Controls.Add(lblPaletteStatus);
        pnlAppearanceStatus.Dock = DockStyle.Bottom;
        pnlAppearanceStatus.Location = new Point(9, 661);
        pnlAppearanceStatus.Margin = new Padding(3, 4, 3, 4);
        pnlAppearanceStatus.Name = "pnlAppearanceStatus";
        pnlAppearanceStatus.Size = new Size(1025, 37);
        pnlAppearanceStatus.TabIndex = 3;
        // 
        // lblPaletteStatus
        // 
        lblPaletteStatus.AutoSize = false;
        lblPaletteStatus.Dock = DockStyle.Fill;
        lblPaletteStatus.Location = new Point(0, 0);
        lblPaletteStatus.Margin = new Padding(3, 4, 3, 4);
        lblPaletteStatus.Name = "lblPaletteStatus";
        lblPaletteStatus.Size = new Size(1025, 37);
        lblPaletteStatus.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblPaletteStatus.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
        lblPaletteStatus.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblPaletteStatus.TabIndex = 0;
        lblPaletteStatus.TabStop = false;
        lblPaletteStatus.Values.Text = "Selecione uma paleta e clique em Aplicar.";
        // 
        // tabSecurity
        // 
        tabSecurity.Controls.Add(grpSecurity);
        tabSecurity.Controls.Add(pnlSecurityToolbar);
        tabSecurity.Controls.Add(pnlSecurityStatus);
        tabSecurity.Location = new Point(4, 29);
        tabSecurity.Margin = new Padding(3, 4, 3, 4);
        tabSecurity.Name = "tabSecurity";
        tabSecurity.Padding = new Padding(9, 11, 9, 11);
        tabSecurity.Size = new Size(1043, 709);
        tabSecurity.TabIndex = 2;
        tabSecurity.Text = "Segurança";
        tabSecurity.UseVisualStyleBackColor = true;
        // 
        // grpSecurity
        // 
        grpSecurity.Dock = DockStyle.Fill;
        grpSecurity.Location = new Point(9, 67);
        grpSecurity.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        grpSecurity.Panel.Controls.Add(lblSecurityNote);
        grpSecurity.Panel.Controls.Add(chkRemember);
        grpSecurity.Panel.Controls.Add(lblRememberNote);
        grpSecurity.Size = new Size(1025, 594);
        grpSecurity.TabIndex = 2;
        grpSecurity.Values.Heading = "Senha mestra";
        // 
        // lblSecurityNote
        // 
        lblSecurityNote.AutoSize = false;
        lblSecurityNote.Location = new Point(18, 27);
        lblSecurityNote.Margin = new Padding(3, 4, 3, 4);
        lblSecurityNote.Name = "lblSecurityNote";
        lblSecurityNote.Size = new Size(960, 80);
        lblSecurityNote.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblSecurityNote.TabIndex = 0;
        lblSecurityNote.Values.Text = "A senha mestra protege o banco local criptografado (SQLCipher). Ao alterá-la, o banco é\r\nreencriptado com a nova chave e a senha lembrada (se houver) é atualizada.";
        // 
        // chkRemember
        // 
        chkRemember.AutoSize = false;
        chkRemember.Location = new Point(18, 128);
        chkRemember.Margin = new Padding(3, 4, 3, 4);
        chkRemember.Name = "chkRemember";
        chkRemember.Size = new Size(960, 32);
        chkRemember.StateCommon.ShortText.Font = new Font("Segoe UI", 9F);
        chkRemember.TabIndex = 1;
        chkRemember.Values.Text = "Lembrar a senha mestra neste computador";
        // 
        // lblRememberNote
        // 
        lblRememberNote.AutoSize = false;
        lblRememberNote.Location = new Point(46, 168);
        lblRememberNote.Margin = new Padding(3, 4, 3, 4);
        lblRememberNote.Name = "lblRememberNote";
        lblRememberNote.Size = new Size(933, 53);
        lblRememberNote.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblRememberNote.TabIndex = 2;
        lblRememberNote.Values.Text = "A senha fica guardada de forma cifrada pela DPAPI do Windows, no escopo do seu usuário.\r\nEla não é gravada em texto plano e só pode ser lida neste computador.";
        // 
        // pnlSecurityToolbar
        // 
        pnlSecurityToolbar.Controls.Add(btnApplyRemember);
        pnlSecurityToolbar.Controls.Add(btnChangePassword);
        pnlSecurityToolbar.Dock = DockStyle.Top;
        pnlSecurityToolbar.Location = new Point(9, 11);
        pnlSecurityToolbar.Margin = new Padding(3, 4, 3, 4);
        pnlSecurityToolbar.Name = "pnlSecurityToolbar";
        pnlSecurityToolbar.Size = new Size(1025, 56);
        pnlSecurityToolbar.TabIndex = 0;
        // 
        // btnApplyRemember
        // 
        btnApplyRemember.Location = new Point(0, 8);
        btnApplyRemember.Margin = new Padding(3, 4, 3, 4);
        btnApplyRemember.Name = "btnApplyRemember";
        btnApplyRemember.Size = new Size(217, 37);
        btnApplyRemember.TabIndex = 0;
        btnApplyRemember.Values.DropDownArrowColor = Color.Empty;
        btnApplyRemember.Values.Text = "Salvar preferência";
        btnApplyRemember.Click += OnApplyRemember;
        // 
        // btnChangePassword
        // 
        btnChangePassword.Location = new Point(224, 8);
        btnChangePassword.Margin = new Padding(3, 4, 3, 4);
        btnChangePassword.Name = "btnChangePassword";
        btnChangePassword.Size = new Size(217, 37);
        btnChangePassword.TabIndex = 1;
        btnChangePassword.Values.DropDownArrowColor = Color.Empty;
        btnChangePassword.Values.Text = "Alterar senha mestra";
        btnChangePassword.Click += OnChangePassword;
        // 
        // pnlSecurityStatus
        // 
        pnlSecurityStatus.Controls.Add(lblSecurityStatus);
        pnlSecurityStatus.Dock = DockStyle.Bottom;
        pnlSecurityStatus.Location = new Point(9, 661);
        pnlSecurityStatus.Margin = new Padding(3, 4, 3, 4);
        pnlSecurityStatus.Name = "pnlSecurityStatus";
        pnlSecurityStatus.Size = new Size(1025, 37);
        pnlSecurityStatus.TabIndex = 3;
        // 
        // lblSecurityStatus
        // 
        lblSecurityStatus.AutoSize = false;
        lblSecurityStatus.Dock = DockStyle.Fill;
        lblSecurityStatus.Location = new Point(0, 0);
        lblSecurityStatus.Margin = new Padding(3, 4, 3, 4);
        lblSecurityStatus.Name = "lblSecurityStatus";
        lblSecurityStatus.Size = new Size(1025, 37);
        lblSecurityStatus.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblSecurityStatus.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
        lblSecurityStatus.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblSecurityStatus.TabIndex = 0;
        lblSecurityStatus.TabStop = false;
        lblSecurityStatus.Values.Text = "Pronto.";
        // 
        // tabAbout
        // 
        tabAbout.Controls.Add(txtAbout);
        tabAbout.Location = new Point(4, 29);
        tabAbout.Margin = new Padding(3, 4, 3, 4);
        tabAbout.Name = "tabAbout";
        tabAbout.Padding = new Padding(9, 11, 9, 11);
        tabAbout.Size = new Size(1043, 709);
        tabAbout.TabIndex = 2;
        tabAbout.Text = "Sobre";
        tabAbout.UseVisualStyleBackColor = true;
        // 
        // txtAbout
        // 
        txtAbout.Dock = DockStyle.Fill;
        txtAbout.Location = new Point(9, 11);
        txtAbout.Margin = new Padding(3, 4, 3, 4);
        txtAbout.Multiline = true;
        txtAbout.Name = "txtAbout";
        txtAbout.ReadOnly = true;
        txtAbout.ScrollBars = ScrollBars.Vertical;
        txtAbout.Size = new Size(1025, 687);
        txtAbout.TabIndex = 0;
        // 
        // tabCompany
        // 
        tabCompany.Controls.Add(grpCompany);
        tabCompany.Controls.Add(pnlCompanyToolbar);
        tabCompany.Controls.Add(pnlCompanyStatus);
        tabCompany.Location = new Point(4, 29);
        tabCompany.Margin = new Padding(3, 4, 3, 4);
        tabCompany.Name = "tabCompany";
        tabCompany.Padding = new Padding(9, 11, 9, 11);
        tabCompany.Size = new Size(1043, 709);
        tabCompany.TabIndex = 3;
        tabCompany.Text = "Empresa";
        tabCompany.UseVisualStyleBackColor = true;
        // 
        // grpCompany
        // 
        grpCompany.Dock = DockStyle.Fill;
        grpCompany.Location = new Point(9, 67);
        grpCompany.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        grpCompany.Panel.Controls.Add(lblCompanyCaption);
        grpCompany.Panel.Controls.Add(txtCompanyName);
        grpCompany.Panel.Controls.Add(lblCompanyNote);
        grpCompany.Panel.Controls.Add(lblLogoCaption);
        grpCompany.Panel.Controls.Add(picLogo);
        grpCompany.Panel.Controls.Add(lblLogoNote);
        grpCompany.Size = new Size(1025, 594);
        grpCompany.TabIndex = 2;
        grpCompany.Values.Heading = "Identificação";
        // 
        // lblCompanyCaption
        // 
        lblCompanyCaption.Location = new Point(18, 27);
        lblCompanyCaption.Margin = new Padding(3, 4, 3, 4);
        lblCompanyCaption.Name = "lblCompanyCaption";
        lblCompanyCaption.Size = new Size(200, 24);
        lblCompanyCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblCompanyCaption.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblCompanyCaption.TabIndex = 0;
        lblCompanyCaption.TabStop = false;
        lblCompanyCaption.Values.Text = "Nome ou nome da empresa";
        // 
        // txtCompanyName
        // 
        txtCompanyName.Location = new Point(18, 64);
        txtCompanyName.Margin = new Padding(3, 4, 3, 4);
        txtCompanyName.Name = "txtCompanyName";
        txtCompanyName.Size = new Size(480, 26);
        txtCompanyName.TabIndex = 1;
        // 
        // lblCompanyNote
        // 
        lblCompanyNote.Location = new Point(18, 104);
        lblCompanyNote.Margin = new Padding(3, 4, 3, 4);
        lblCompanyNote.Name = "lblCompanyNote";
        lblCompanyNote.Size = new Size(960, 24);
        lblCompanyNote.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblCompanyNote.TabIndex = 2;
        lblCompanyNote.TabStop = false;
        lblCompanyNote.Values.Text = "Este nome aparece no cabeçalho dos relatórios em PDF.";
        // 
        // lblLogoCaption
        // 
        lblLogoCaption.Location = new Point(18, 150);
        lblLogoCaption.Margin = new Padding(3, 4, 3, 4);
        lblLogoCaption.Name = "lblLogoCaption";
        lblLogoCaption.Size = new Size(200, 24);
        lblLogoCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblLogoCaption.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblLogoCaption.TabIndex = 3;
        lblLogoCaption.TabStop = false;
        lblLogoCaption.Values.Text = "Logo";
        // 
        // picLogo
        // 
        picLogo.BorderStyle = BorderStyle.FixedSingle;
        picLogo.Location = new Point(18, 182);
        picLogo.Margin = new Padding(3, 4, 3, 4);
        picLogo.Name = "picLogo";
        picLogo.Size = new Size(240, 130);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabIndex = 4;
        picLogo.TabStop = false;
        // 
        // lblLogoNote
        // 
        lblLogoNote.Location = new Point(276, 182);
        lblLogoNote.Margin = new Padding(3, 4, 3, 4);
        lblLogoNote.Name = "lblLogoNote";
        lblLogoNote.Size = new Size(702, 80);
        lblLogoNote.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblLogoNote.TabIndex = 5;
        lblLogoNote.TabStop = false;
        lblLogoNote.Values.Text = "Escolha uma imagem (PNG, JPG ou BMP). O arquivo é copiado para a pasta de dados\r\ndo aplicativo. Se nenhum logo for definido, o relatório imprime apenas o nome.";
        // 
        // pnlCompanyToolbar
        // 
        pnlCompanyToolbar.Controls.Add(btnPickLogo);
        pnlCompanyToolbar.Controls.Add(btnClearLogo);
        pnlCompanyToolbar.Controls.Add(btnSaveCompany);
        pnlCompanyToolbar.Dock = DockStyle.Top;
        pnlCompanyToolbar.Location = new Point(9, 11);
        pnlCompanyToolbar.Margin = new Padding(3, 4, 3, 4);
        pnlCompanyToolbar.Name = "pnlCompanyToolbar";
        pnlCompanyToolbar.Size = new Size(1025, 56);
        pnlCompanyToolbar.TabIndex = 0;
        // 
        // btnPickLogo
        // 
        btnPickLogo.Location = new Point(0, 8);
        btnPickLogo.Margin = new Padding(3, 4, 3, 4);
        btnPickLogo.Name = "btnPickLogo";
        btnPickLogo.Size = new Size(187, 37);
        btnPickLogo.TabIndex = 0;
        btnPickLogo.Values.DropDownArrowColor = Color.Empty;
        btnPickLogo.Values.Text = "Escolher logo...";
        btnPickLogo.Click += OnPickLogo;
        // 
        // btnClearLogo
        // 
        btnClearLogo.Location = new Point(194, 8);
        btnClearLogo.Margin = new Padding(3, 4, 3, 4);
        btnClearLogo.Name = "btnClearLogo";
        btnClearLogo.Size = new Size(167, 37);
        btnClearLogo.TabIndex = 1;
        btnClearLogo.Values.DropDownArrowColor = Color.Empty;
        btnClearLogo.Values.Text = "Remover logo";
        btnClearLogo.Click += OnClearLogo;
        // 
        // btnSaveCompany
        // 
        btnSaveCompany.Location = new Point(368, 8);
        btnSaveCompany.Margin = new Padding(3, 4, 3, 4);
        btnSaveCompany.Name = "btnSaveCompany";
        btnSaveCompany.Size = new Size(137, 37);
        btnSaveCompany.TabIndex = 2;
        btnSaveCompany.Values.DropDownArrowColor = Color.Empty;
        btnSaveCompany.Values.Text = "Salvar";
        btnSaveCompany.Click += OnSaveCompany;
        // 
        // pnlCompanyStatus
        // 
        pnlCompanyStatus.Controls.Add(lblCompanyStatus);
        pnlCompanyStatus.Dock = DockStyle.Bottom;
        pnlCompanyStatus.Location = new Point(9, 661);
        pnlCompanyStatus.Margin = new Padding(3, 4, 3, 4);
        pnlCompanyStatus.Name = "pnlCompanyStatus";
        pnlCompanyStatus.Size = new Size(1025, 37);
        pnlCompanyStatus.TabIndex = 3;
        // 
        // lblCompanyStatus
        // 
        lblCompanyStatus.AutoSize = false;
        lblCompanyStatus.Dock = DockStyle.Fill;
        lblCompanyStatus.Location = new Point(0, 0);
        lblCompanyStatus.Margin = new Padding(3, 4, 3, 4);
        lblCompanyStatus.Name = "lblCompanyStatus";
        lblCompanyStatus.Size = new Size(1025, 37);
        lblCompanyStatus.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblCompanyStatus.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
        lblCompanyStatus.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblCompanyStatus.TabIndex = 0;
        lblCompanyStatus.TabStop = false;
        lblCompanyStatus.Values.Text = "Pronto.";
        // 
        // AdminForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1051, 827);
        Controls.Add(tabMain);
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(935, 731);
        Name = "AdminForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Administração";
        tabMain.ResumeLayout(false);
        tabDatabase.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grpStorage.Panel).EndInit();
        grpStorage.Panel.ResumeLayout(false);
        grpStorage.Panel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grpStorage).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpCounts.Panel).EndInit();
        grpCounts.Panel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grpCounts).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridCounts).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlStorageToolbar).EndInit();
        pnlStorageToolbar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pnlStorageStatus).EndInit();
        pnlStorageStatus.ResumeLayout(false);
        tabAppearance.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grpAppearance.Panel).EndInit();
        grpAppearance.Panel.ResumeLayout(false);
        grpAppearance.Panel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grpAppearance).EndInit();
        ((System.ComponentModel.ISupportInitialize)cboPalette).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlAppearanceToolbar).EndInit();
        pnlAppearanceToolbar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pnlAppearanceStatus).EndInit();
        pnlAppearanceStatus.ResumeLayout(false);
        tabSecurity.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grpSecurity.Panel).EndInit();
        grpSecurity.Panel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grpSecurity).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlSecurityToolbar).EndInit();
        pnlSecurityToolbar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pnlSecurityStatus).EndInit();
        pnlSecurityStatus.ResumeLayout(false);
        tabAbout.ResumeLayout(false);
        tabAbout.PerformLayout();
        tabCompany.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grpCompany.Panel).EndInit();
        grpCompany.Panel.ResumeLayout(false);
        grpCompany.Panel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grpCompany).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlCompanyToolbar).EndInit();
        pnlCompanyToolbar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pnlCompanyStatus).EndInit();
        pnlCompanyStatus.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        ResumeLayout(false);
    }

    private Krypton.Toolkit.KryptonPanel pnlTop;
    private System.Windows.Forms.TabControl tabMain;
    private System.Windows.Forms.TabPage tabDatabase;
    private System.Windows.Forms.TabPage tabAppearance;
    private System.Windows.Forms.TabPage tabAbout;
    private Krypton.Toolkit.KryptonPanel pnlStorageToolbar;
    private Krypton.Toolkit.KryptonButton btnRefresh;
    private Krypton.Toolkit.KryptonButton btnOpenData;
    private Krypton.Toolkit.KryptonButton btnBackup;
    private Krypton.Toolkit.KryptonButton btnOpenExports;
    private Krypton.Toolkit.KryptonPanel pnlStorageStatus;
    private Krypton.Toolkit.KryptonLabel lblStorageStatus;
    private Krypton.Toolkit.KryptonGroupBox grpStorage;
    private Krypton.Toolkit.KryptonTextBox txtStorage;
    private Krypton.Toolkit.KryptonGroupBox grpCounts;
    private Krypton.Toolkit.KryptonDataGridView gridCounts;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCountTable;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCountRecords;
    private Krypton.Toolkit.KryptonPanel pnlAppearanceToolbar;
    private Krypton.Toolkit.KryptonButton btnApply;
    private Krypton.Toolkit.KryptonGroupBox grpAppearance;
    private Krypton.Toolkit.KryptonLabel lblPaletteCaption;
    private Krypton.Toolkit.KryptonComboBox cboPalette;
    private Krypton.Toolkit.KryptonLabel lblPaletteNote;
    private Krypton.Toolkit.KryptonPanel pnlAppearanceStatus;
    private Krypton.Toolkit.KryptonLabel lblPaletteStatus;
    private Krypton.Toolkit.KryptonTextBox txtAbout;
    private System.Windows.Forms.TabPage tabSecurity;
    private Krypton.Toolkit.KryptonGroupBox grpSecurity;
    private Krypton.Toolkit.KryptonLabel lblSecurityNote;
    private Krypton.Toolkit.KryptonCheckBox chkRemember;
    private Krypton.Toolkit.KryptonLabel lblRememberNote;
    private Krypton.Toolkit.KryptonPanel pnlSecurityToolbar;
    private Krypton.Toolkit.KryptonButton btnApplyRemember;
    private Krypton.Toolkit.KryptonButton btnChangePassword;
    private Krypton.Toolkit.KryptonPanel pnlSecurityStatus;
    private Krypton.Toolkit.KryptonLabel lblSecurityStatus;
    private System.Windows.Forms.TabPage tabCompany;
    private Krypton.Toolkit.KryptonGroupBox grpCompany;
    private Krypton.Toolkit.KryptonLabel lblCompanyCaption;
    private Krypton.Toolkit.KryptonTextBox txtCompanyName;
    private Krypton.Toolkit.KryptonLabel lblCompanyNote;
    private Krypton.Toolkit.KryptonLabel lblLogoCaption;
    private System.Windows.Forms.PictureBox picLogo;
    private Krypton.Toolkit.KryptonLabel lblLogoNote;
    private Krypton.Toolkit.KryptonPanel pnlCompanyToolbar;
    private Krypton.Toolkit.KryptonButton btnPickLogo;
    private Krypton.Toolkit.KryptonButton btnClearLogo;
    private Krypton.Toolkit.KryptonButton btnSaveCompany;
    private Krypton.Toolkit.KryptonPanel pnlCompanyStatus;
    private Krypton.Toolkit.KryptonLabel lblCompanyStatus;
}
