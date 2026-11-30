namespace AskMyBase.Ui.Forms;

partial class AiProvidersForm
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
        tabProvider = new TabPage();
        splitMain = new Krypton.Toolkit.KryptonSplitContainer();
        hgProviders = new Krypton.Toolkit.KryptonHeaderGroup();
        gridProviders = new Krypton.Toolkit.KryptonDataGridView();
        hgEditor = new Krypton.Toolkit.KryptonHeaderGroup();
        editorLayout = new TableLayoutPanel();
        lblCurrent = new Krypton.Toolkit.KryptonLabel();
        lblNameCaption = new Krypton.Toolkit.KryptonLabel();
        txtName = new Krypton.Toolkit.KryptonTextBox();
        lblModeCaption = new Krypton.Toolkit.KryptonLabel();
        cboMode = new Krypton.Toolkit.KryptonComboBox();
        lblApiKeyCaption = new Krypton.Toolkit.KryptonLabel();
        pnlApiKeyRow = new Panel();
        txtApiKey = new Krypton.Toolkit.KryptonTextBox();
        chkShowKey = new Krypton.Toolkit.KryptonCheckBox();
        lnkApiKey = new LinkLabel();
        lblBaseUrlCaption = new Krypton.Toolkit.KryptonLabel();
        txtBaseUrl = new Krypton.Toolkit.KryptonTextBox();
        lblModelCaption = new Krypton.Toolkit.KryptonLabel();
        cboModel = new Krypton.Toolkit.KryptonComboBox();
        lblMaxTokensCaption = new Krypton.Toolkit.KryptonLabel();
        pnlNumbersRow = new FlowLayoutPanel();
        numMaxTokens = new NumericUpDown();
        lblTemperature = new Krypton.Toolkit.KryptonLabel();
        numTemperature = new NumericUpDown();
        pnlFlags = new FlowLayoutPanel();
        chkActive = new Krypton.Toolkit.KryptonCheckBox();
        chkDefault = new Krypton.Toolkit.KryptonCheckBox();
        tabHelp = new TabPage();
        txtHelp = new Krypton.Toolkit.KryptonTextBox();
        pnlActions = new Krypton.Toolkit.KryptonPanel();
        btnReloadModels = new Krypton.Toolkit.KryptonButton();
        btnTest = new Krypton.Toolkit.KryptonButton();
        btnSave = new Krypton.Toolkit.KryptonButton();
        btnNew = new Krypton.Toolkit.KryptonButton();
        btnDelete = new Krypton.Toolkit.KryptonButton();
        pnlStatus = new Krypton.Toolkit.KryptonPanel();
        lblStatus = new Krypton.Toolkit.KryptonLabel();
        flowLayoutPanel1 = new FlowLayoutPanel();
        flowLayoutPanel3 = new FlowLayoutPanel();
        tabMain.SuspendLayout();
        tabProvider.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        (splitMain.Panel1).BeginInit();
        splitMain.Panel1.SuspendLayout();
        (splitMain.Panel2).BeginInit();
        splitMain.Panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)hgProviders).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hgProviders.Panel).BeginInit();
        hgProviders.Panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridProviders).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hgEditor).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hgEditor.Panel).BeginInit();
        hgEditor.Panel.SuspendLayout();
        editorLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cboMode).BeginInit();
        pnlApiKeyRow.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cboModel).BeginInit();
        pnlNumbersRow.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numMaxTokens).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numTemperature).BeginInit();
        pnlFlags.SuspendLayout();
        tabHelp.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlActions).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlStatus).BeginInit();
        pnlStatus.SuspendLayout();
        flowLayoutPanel1.SuspendLayout();
        flowLayoutPanel3.SuspendLayout();
        SuspendLayout();
        // 
        // tabMain
        // 
        tabMain.Controls.Add(tabProvider);
        tabMain.Controls.Add(tabHelp);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Location = new Point(0, 85);
        tabMain.Margin = new Padding(3, 4, 3, 4);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(1166, 838);
        tabMain.TabIndex = 1;
        // 
        // tabProvider
        // 
        tabProvider.Controls.Add(splitMain);
        tabProvider.Location = new Point(4, 29);
        tabProvider.Margin = new Padding(3, 4, 3, 4);
        tabProvider.Name = "tabProvider";
        tabProvider.Padding = new Padding(9, 11, 9, 11);
        tabProvider.Size = new Size(1158, 805);
        tabProvider.TabIndex = 0;
        tabProvider.Text = "Provedor";
        tabProvider.UseVisualStyleBackColor = true;
        // 
        // splitMain
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.FixedPanel = FixedPanel.Panel1;
        splitMain.Location = new Point(9, 11);
        splitMain.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        splitMain.Panel1.Controls.Add(hgProviders);
        // 
        // 
        // 
        splitMain.Panel2.Controls.Add(hgEditor);
        splitMain.Size = new Size(1140, 783);
        splitMain.SplitterDistance = 430;
        splitMain.TabIndex = 0;
        // 
        // hgProviders
        // 
        hgProviders.Dock = DockStyle.Fill;
        hgProviders.Location = new Point(0, 0);
        hgProviders.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        hgProviders.Panel.Controls.Add(gridProviders);
        hgProviders.Size = new Size(430, 783);
        hgProviders.TabIndex = 0;
        hgProviders.ValuesPrimary.Heading = "Provedores";
        hgProviders.ValuesPrimary.Image = null;
        hgProviders.ValuesSecondary.Heading = "Provedores de IA e chaves cadastradas";
        // 
        // gridProviders
        // 
        gridProviders.AllowUserToAddRows = false;
        gridProviders.AllowUserToDeleteRows = false;
        gridProviders.AllowUserToResizeRows = false;
        gridProviders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridProviders.BorderStyle = BorderStyle.None;
        gridProviders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridProviders.Dock = DockStyle.Fill;
        gridProviders.Location = new Point(0, 0);
        gridProviders.Margin = new Padding(3, 4, 3, 4);
        gridProviders.MultiSelect = false;
        gridProviders.Name = "gridProviders";
        gridProviders.ReadOnly = true;
        gridProviders.RowHeadersVisible = false;
        gridProviders.RowHeadersWidth = 51;
        gridProviders.RowTemplate.Height = 26;
        gridProviders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridProviders.Size = new Size(428, 720);
        gridProviders.TabIndex = 0;
        gridProviders.SelectionChanged += OnSelectionChanged;
        // 
        // hgEditor
        // 
        hgEditor.Dock = DockStyle.Fill;
        hgEditor.Location = new Point(0, 0);
        hgEditor.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        hgEditor.Panel.Controls.Add(editorLayout);
        hgEditor.Size = new Size(705, 783);
        hgEditor.TabIndex = 0;
        hgEditor.ValuesPrimary.Heading = "Provedor selecionado";
        hgEditor.ValuesPrimary.Image = null;
        hgEditor.ValuesSecondary.Heading = "Modo, chave, endereço, modelo e parâmetros";
        // 
        // editorLayout
        // 
        editorLayout.ColumnCount = 2;
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 149F));
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        editorLayout.Controls.Add(lblCurrent, 0, 0);
        editorLayout.Controls.Add(lblNameCaption, 0, 1);
        editorLayout.Controls.Add(txtName, 1, 1);
        editorLayout.Controls.Add(lblModeCaption, 0, 2);
        editorLayout.Controls.Add(cboMode, 1, 2);
        editorLayout.Controls.Add(lblApiKeyCaption, 0, 3);
        editorLayout.Controls.Add(pnlApiKeyRow, 1, 3);
        editorLayout.Controls.Add(lblBaseUrlCaption, 0, 4);
        editorLayout.Controls.Add(txtBaseUrl, 1, 4);
        editorLayout.Controls.Add(lblModelCaption, 0, 5);
        editorLayout.Controls.Add(flowLayoutPanel3, 1, 5);
        editorLayout.Controls.Add(lblMaxTokensCaption, 0, 6);
        editorLayout.Controls.Add(pnlNumbersRow, 1, 6);
        editorLayout.Controls.Add(pnlFlags, 1, 7);
        editorLayout.Controls.Add(flowLayoutPanel1, 1, 8);
        editorLayout.Dock = DockStyle.Fill;
        editorLayout.Location = new Point(0, 0);
        editorLayout.Margin = new Padding(3, 4, 3, 4);
        editorLayout.Name = "editorLayout";
        editorLayout.Padding = new Padding(9, 5, 9, 5);
        editorLayout.RowCount = 10;
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 103F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        editorLayout.Size = new Size(703, 720);
        editorLayout.TabIndex = 0;
        // 
        // lblCurrent
        // 
        lblCurrent.AutoSize = false;
        editorLayout.SetColumnSpan(lblCurrent, 2);
        lblCurrent.Dock = DockStyle.Fill;
        lblCurrent.Location = new Point(12, 9);
        lblCurrent.Margin = new Padding(3, 4, 3, 4);
        lblCurrent.Name = "lblCurrent";
        lblCurrent.Size = new Size(679, 37);
        lblCurrent.StateCommon.ShortText.Color1 = Color.FromArgb(0, 120, 212);
        lblCurrent.StateCommon.ShortText.Font = new Font("Segoe UI Semibold", 9F);
        lblCurrent.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
        lblCurrent.TabIndex = 0;
        lblCurrent.Values.Text = "Selecione um provedor na lista.";
        // 
        // lblNameCaption
        // 
        lblNameCaption.AutoSize = false;
        lblNameCaption.Dock = DockStyle.Fill;
        lblNameCaption.Location = new Point(12, 54);
        lblNameCaption.Margin = new Padding(3, 4, 3, 4);
        lblNameCaption.Name = "lblNameCaption";
        lblNameCaption.Size = new Size(143, 35);
        lblNameCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblNameCaption.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblNameCaption.TabIndex = 1;
        lblNameCaption.Values.Text = "Nome";
        // 
        // txtName
        // 
        txtName.Dock = DockStyle.Fill;
        txtName.Location = new Point(161, 54);
        txtName.Margin = new Padding(3, 4, 3, 4);
        txtName.Name = "txtName";
        txtName.Size = new Size(530, 27);
        txtName.TabIndex = 2;
        // 
        // lblModeCaption
        // 
        lblModeCaption.AutoSize = false;
        lblModeCaption.Dock = DockStyle.Fill;
        lblModeCaption.Location = new Point(12, 97);
        lblModeCaption.Margin = new Padding(3, 4, 3, 4);
        lblModeCaption.Name = "lblModeCaption";
        lblModeCaption.Size = new Size(143, 35);
        lblModeCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblModeCaption.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblModeCaption.TabIndex = 3;
        lblModeCaption.Values.Text = "Modo de uso";
        // 
        // cboMode
        // 
        cboMode.Dock = DockStyle.Fill;
        cboMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMode.Location = new Point(161, 97);
        cboMode.Margin = new Padding(3, 4, 3, 4);
        cboMode.Name = "cboMode";
        cboMode.Size = new Size(530, 35);
        cboMode.TabIndex = 4;
        // 
        // lblApiKeyCaption
        // 
        lblApiKeyCaption.AutoSize = false;
        lblApiKeyCaption.Dock = DockStyle.Fill;
        lblApiKeyCaption.Location = new Point(12, 140);
        lblApiKeyCaption.Margin = new Padding(3, 4, 3, 4);
        lblApiKeyCaption.Name = "lblApiKeyCaption";
        lblApiKeyCaption.Size = new Size(143, 35);
        lblApiKeyCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblApiKeyCaption.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblApiKeyCaption.TabIndex = 5;
        lblApiKeyCaption.Values.Text = "API key";
        // 
        // pnlApiKeyRow
        // 
        pnlApiKeyRow.Controls.Add(txtApiKey);
        pnlApiKeyRow.Controls.Add(chkShowKey);
        pnlApiKeyRow.Controls.Add(lnkApiKey);
        pnlApiKeyRow.Dock = DockStyle.Fill;
        pnlApiKeyRow.Location = new Point(161, 140);
        pnlApiKeyRow.Margin = new Padding(3, 4, 3, 4);
        pnlApiKeyRow.Name = "pnlApiKeyRow";
        pnlApiKeyRow.Size = new Size(530, 54);
        pnlApiKeyRow.TabIndex = 6;
        // 
        // txtApiKey
        // 
        txtApiKey.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtApiKey.Location = new Point(0, 3);
        txtApiKey.Margin = new Padding(0, 3, 9, 3);
        txtApiKey.Name = "txtApiKey";
        txtApiKey.PasswordChar = '●';
        txtApiKey.Size = new Size(528, 27);
        txtApiKey.TabIndex = 0;
        txtApiKey.UseSystemPasswordChar = false;
        // 
        // chkShowKey
        // 
        chkShowKey.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        chkShowKey.Location = new Point(404, 33);
        chkShowKey.Margin = new Padding(9, 4, 0, 0);
        chkShowKey.Name = "chkShowKey";
        chkShowKey.Size = new Size(124, 24);
        chkShowKey.TabIndex = 1;
        chkShowKey.Values.Text = "Mostrar chave";
        // 
        // lnkApiKey
        // 
        lnkApiKey.AutoSize = true;
        lnkApiKey.Location = new Point(0, 33);
        lnkApiKey.Margin = new Padding(0);
        lnkApiKey.Name = "lnkApiKey";
        lnkApiKey.Size = new Size(230, 20);
        lnkApiKey.TabIndex = 2;
        lnkApiKey.TabStop = true;
        lnkApiKey.Text = "Como obter uma API key";
        lnkApiKey.LinkClicked += OnOpenApiKeyPage;
        // 
        // lblBaseUrlCaption
        // 
        lblBaseUrlCaption.AutoSize = false;
        lblBaseUrlCaption.Dock = DockStyle.Fill;
        lblBaseUrlCaption.Location = new Point(12, 202);
        lblBaseUrlCaption.Margin = new Padding(3, 4, 3, 4);
        lblBaseUrlCaption.Name = "lblBaseUrlCaption";
        lblBaseUrlCaption.Size = new Size(143, 35);
        lblBaseUrlCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblBaseUrlCaption.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblBaseUrlCaption.TabIndex = 7;
        lblBaseUrlCaption.Values.Text = "Endereço base";
        // 
        // txtBaseUrl
        // 
        txtBaseUrl.Dock = DockStyle.Fill;
        txtBaseUrl.Location = new Point(161, 202);
        txtBaseUrl.Margin = new Padding(3, 4, 3, 4);
        txtBaseUrl.Name = "txtBaseUrl";
        txtBaseUrl.Size = new Size(530, 27);
        txtBaseUrl.TabIndex = 8;
        // 
        // lblModelCaption
        // 
        lblModelCaption.AutoSize = false;
        lblModelCaption.Dock = DockStyle.Fill;
        lblModelCaption.Location = new Point(12, 245);
        lblModelCaption.Margin = new Padding(3, 4, 3, 4);
        lblModelCaption.Name = "lblModelCaption";
        lblModelCaption.Size = new Size(143, 35);
        lblModelCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblModelCaption.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblModelCaption.TabIndex = 9;
        lblModelCaption.Values.Text = "Modelo padrão";
        // 
        // cboModel
        // 
        cboModel.Location = new Point(3, 4);
        cboModel.Margin = new Padding(3, 4, 3, 4);
        cboModel.Name = "cboModel";
        cboModel.Size = new Size(366, 26);
        cboModel.TabIndex = 0;
        // 
        // lblMaxTokensCaption
        // 
        lblMaxTokensCaption.AutoSize = false;
        lblMaxTokensCaption.Dock = DockStyle.Fill;
        lblMaxTokensCaption.Location = new Point(12, 288);
        lblMaxTokensCaption.Margin = new Padding(3, 4, 3, 4);
        lblMaxTokensCaption.Name = "lblMaxTokensCaption";
        lblMaxTokensCaption.Size = new Size(143, 35);
        lblMaxTokensCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblMaxTokensCaption.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblMaxTokensCaption.TabIndex = 11;
        lblMaxTokensCaption.Values.Text = "Máx. tokens";
        // 
        // pnlNumbersRow
        // 
        pnlNumbersRow.Controls.Add(numMaxTokens);
        pnlNumbersRow.Controls.Add(lblTemperature);
        pnlNumbersRow.Controls.Add(numTemperature);
        pnlNumbersRow.Dock = DockStyle.Fill;
        pnlNumbersRow.Location = new Point(161, 288);
        pnlNumbersRow.Margin = new Padding(3, 4, 3, 4);
        pnlNumbersRow.Name = "pnlNumbersRow";
        pnlNumbersRow.Size = new Size(530, 35);
        pnlNumbersRow.TabIndex = 12;
        pnlNumbersRow.WrapContents = false;
        // 
        // numMaxTokens
        // 
        numMaxTokens.Increment = new decimal(new int[] { 256, 0, 0, 0 });
        numMaxTokens.Location = new Point(0, 3);
        numMaxTokens.Margin = new Padding(0, 3, 27, 3);
        numMaxTokens.Maximum = new decimal(new int[] { 200000, 0, 0, 0 });
        numMaxTokens.Minimum = new decimal(new int[] { 256, 0, 0, 0 });
        numMaxTokens.Name = "numMaxTokens";
        numMaxTokens.Size = new Size(126, 27);
        numMaxTokens.TabIndex = 0;
        numMaxTokens.Value = new decimal(new int[] { 4096, 0, 0, 0 });
        // 
        // lblTemperature
        // 
        lblTemperature.Location = new Point(153, 4);
        lblTemperature.Margin = new Padding(0, 4, 9, 0);
        lblTemperature.Name = "lblTemperature";
        lblTemperature.Size = new Size(99, 24);
        lblTemperature.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblTemperature.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblTemperature.TabIndex = 1;
        lblTemperature.Values.Text = "Temperatura";
        // 
        // numTemperature
        // 
        numTemperature.DecimalPlaces = 2;
        numTemperature.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numTemperature.Location = new Point(261, 3);
        numTemperature.Margin = new Padding(0, 3, 0, 3);
        numTemperature.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
        numTemperature.Name = "numTemperature";
        numTemperature.Size = new Size(103, 27);
        numTemperature.TabIndex = 2;
        // 
        // pnlFlags
        // 
        pnlFlags.Controls.Add(chkActive);
        pnlFlags.Controls.Add(chkDefault);
        pnlFlags.Dock = DockStyle.Fill;
        pnlFlags.Location = new Point(161, 331);
        pnlFlags.Margin = new Padding(3, 4, 3, 4);
        pnlFlags.Name = "pnlFlags";
        pnlFlags.Size = new Size(530, 35);
        pnlFlags.TabIndex = 13;
        pnlFlags.WrapContents = false;
        // 
        // chkActive
        // 
        chkActive.Checked = true;
        chkActive.CheckState = CheckState.Checked;
        chkActive.Location = new Point(3, 4);
        chkActive.Margin = new Padding(3, 4, 27, 4);
        chkActive.Name = "chkActive";
        chkActive.Size = new Size(151, 24);
        chkActive.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        chkActive.TabIndex = 0;
        chkActive.Values.Text = "Provedor ativo";
        // 
        // chkDefault
        // 
        chkDefault.Location = new Point(184, 4);
        chkDefault.Margin = new Padding(3, 4, 3, 4);
        chkDefault.Name = "chkDefault";
        chkDefault.Size = new Size(300, 24);
        chkDefault.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        chkDefault.TabIndex = 1;
        chkDefault.Values.Text = "Padrão das telas (provedor e modelo)";
        // 
        // tabHelp
        // 
        tabHelp.Controls.Add(txtHelp);
        tabHelp.Location = new Point(4, 29);
        tabHelp.Margin = new Padding(3, 4, 3, 4);
        tabHelp.Name = "tabHelp";
        tabHelp.Padding = new Padding(9, 11, 9, 11);
        tabHelp.Size = new Size(1158, 743);
        tabHelp.TabIndex = 1;
        tabHelp.Text = "Ajuda";
        tabHelp.UseVisualStyleBackColor = true;
        // 
        // txtHelp
        // 
        txtHelp.Dock = DockStyle.Fill;
        txtHelp.Location = new Point(9, 11);
        txtHelp.Margin = new Padding(3, 4, 3, 4);
        txtHelp.Multiline = true;
        txtHelp.Name = "txtHelp";
        txtHelp.ReadOnly = true;
        txtHelp.ScrollBars = ScrollBars.Vertical;
        txtHelp.Size = new Size(1140, 721);
        txtHelp.TabIndex = 0;
        // 
        // pnlActions
        // 
        pnlActions.Dock = DockStyle.Fill;
        pnlActions.Location = new Point(0, 85);
        pnlActions.Margin = new Padding(3, 4, 3, 4);
        pnlActions.Name = "pnlActions";
        pnlActions.Size = new Size(1166, 838);
        pnlActions.TabIndex = 2;
        // 
        // btnSave
        // 
        btnSave.Location = new Point(3, 4);
        btnSave.Margin = new Padding(3, 4, 3, 4);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(92, 40);
        btnSave.TabIndex = 0;
        btnSave.Values.DropDownArrowColor = Color.Empty;
        btnSave.Values.Text = "Salvar";
        btnSave.Click += OnSave;
        // 
        // btnReloadModels
        // 
        btnReloadModels.Location = new Point(375, 4);
        btnReloadModels.Margin = new Padding(3, 4, 3, 4);
        btnReloadModels.Name = "btnReloadModels";
        btnReloadModels.Size = new Size(141, 26);
        btnReloadModels.TabIndex = 2;
        btnReloadModels.Values.DropDownArrowColor = Color.Empty;
        btnReloadModels.Values.Text = "Atualizar modelos";
        btnReloadModels.Click += OnReloadModels;
        // 
        // btnTest
        // 
        btnTest.Location = new Point(146, 4);
        btnTest.Margin = new Padding(3, 4, 3, 4);
        btnTest.Name = "btnTest";
        btnTest.Size = new Size(148, 40);
        btnTest.TabIndex = 1;
        btnTest.Values.DropDownArrowColor = Color.Empty;
        btnTest.Values.Text = "Testar chamada";
        btnTest.Click += OnTest;
        // 
        // btnNew
        // 
        btnNew.Location = new Point(335, 4);
        btnNew.Margin = new Padding(3, 4, 3, 4);
        btnNew.Name = "btnNew";
        btnNew.Size = new Size(126, 40);
        btnNew.TabIndex = 2;
        btnNew.Values.DropDownArrowColor = Color.Empty;
        btnNew.Values.Text = "Novo provedor";
        btnNew.Click += OnNewProvider;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(478, 4);
        btnDelete.Margin = new Padding(3, 4, 3, 4);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(130, 40);
        btnDelete.TabIndex = 3;
        btnDelete.Values.DropDownArrowColor = Color.Empty;
        btnDelete.Values.Text = "Excluir provedor";
        btnDelete.Click += OnDeleteProvider;
        // 
        // pnlStatus
        // 
        pnlStatus.Controls.Add(lblStatus);
        pnlStatus.Dock = DockStyle.Bottom;
        pnlStatus.Location = new Point(0, 923);
        pnlStatus.Margin = new Padding(3, 4, 3, 4);
        pnlStatus.Name = "pnlStatus";
        pnlStatus.Size = new Size(1166, 37);
        pnlStatus.TabIndex = 3;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = false;
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Location = new Point(0, 0);
        lblStatus.Margin = new Padding(3, 4, 3, 4);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1166, 37);
        lblStatus.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblStatus.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
        lblStatus.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblStatus.TabIndex = 0;
        lblStatus.Values.Text = "Pronto.";
        // 
        // flowLayoutPanel1
        // 
        flowLayoutPanel1.Controls.Add(btnSave);
        flowLayoutPanel1.Controls.Add(btnTest);
        flowLayoutPanel1.Controls.Add(btnNew);
        flowLayoutPanel1.Controls.Add(btnDelete);
        flowLayoutPanel1.Location = new Point(161, 365);
        flowLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
        flowLayoutPanel1.Name = "flowLayoutPanel1";
        flowLayoutPanel1.Size = new Size(530, 60);
        flowLayoutPanel1.TabIndex = 14;
        flowLayoutPanel1.WrapContents = false;
        // 
        // flowLayoutPanel3
        // 
        flowLayoutPanel3.Controls.Add(cboModel);
        flowLayoutPanel3.Controls.Add(btnReloadModels);
        flowLayoutPanel3.Dock = DockStyle.Fill;
        flowLayoutPanel3.Location = new Point(161, 245);
        flowLayoutPanel3.Margin = new Padding(3, 4, 3, 4);
        flowLayoutPanel3.Name = "flowLayoutPanel3";
        flowLayoutPanel3.Size = new Size(530, 35);
        flowLayoutPanel3.TabIndex = 10;
        flowLayoutPanel3.WrapContents = false;
        // 
        // AiProvidersForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1166, 960);
        Controls.Add(tabMain);
        Controls.Add(pnlActions);
        Controls.Add(pnlStatus);
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(1026, 811);
        Name = "AiProvidersForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Inteligência Artificial";
        tabMain.ResumeLayout(false);
        tabProvider.ResumeLayout(false);
        (splitMain.Panel1).EndInit();
        splitMain.Panel1.ResumeLayout(false);
        (splitMain.Panel2).EndInit();
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        ((System.ComponentModel.ISupportInitialize)hgProviders.Panel).EndInit();
        hgProviders.Panel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)hgProviders).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridProviders).EndInit();
        ((System.ComponentModel.ISupportInitialize)hgEditor.Panel).EndInit();
        hgEditor.Panel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)hgEditor).EndInit();
        editorLayout.ResumeLayout(false);
        editorLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)cboMode).EndInit();
        pnlApiKeyRow.ResumeLayout(false);
        pnlApiKeyRow.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)cboModel).EndInit();
        pnlNumbersRow.ResumeLayout(false);
        pnlNumbersRow.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numMaxTokens).EndInit();
        ((System.ComponentModel.ISupportInitialize)numTemperature).EndInit();
        tabHelp.ResumeLayout(false);
        tabHelp.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlActions).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlStatus).EndInit();
        pnlStatus.ResumeLayout(false);
        pnlFlags.ResumeLayout(false);
        flowLayoutPanel1.ResumeLayout(false);
        flowLayoutPanel3.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Krypton.Toolkit.KryptonPanel pnlTop;
    private System.Windows.Forms.TabControl tabMain;
    private System.Windows.Forms.TabPage tabProvider;
    private System.Windows.Forms.TabPage tabHelp;
    private Krypton.Toolkit.KryptonTextBox txtHelp;
    private Krypton.Toolkit.KryptonPanel pnlActions;
    private Krypton.Toolkit.KryptonButton btnSave;
    private Krypton.Toolkit.KryptonButton btnTest;
    private Krypton.Toolkit.KryptonSplitContainer splitMain;
    private Krypton.Toolkit.KryptonHeaderGroup hgProviders;
    private Krypton.Toolkit.KryptonDataGridView gridProviders;
    private System.Windows.Forms.DataGridViewTextBoxColumn colProvider;
    private System.Windows.Forms.DataGridViewTextBoxColumn colMode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKey;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTest;
    private System.Windows.Forms.DataGridViewCheckBoxColumn colActive;
    private Krypton.Toolkit.KryptonHeaderGroup hgEditor;
    private System.Windows.Forms.TableLayoutPanel editorLayout;
    private Krypton.Toolkit.KryptonLabel lblCurrent;
    private Krypton.Toolkit.KryptonLabel lblNameCaption;
    private Krypton.Toolkit.KryptonTextBox txtName;
    private Krypton.Toolkit.KryptonLabel lblModeCaption;
    private Krypton.Toolkit.KryptonComboBox cboMode;
    private Krypton.Toolkit.KryptonLabel lblApiKeyCaption;
    private System.Windows.Forms.Panel pnlApiKeyRow;
    private Krypton.Toolkit.KryptonTextBox txtApiKey;
    private Krypton.Toolkit.KryptonCheckBox chkShowKey;
    private System.Windows.Forms.LinkLabel lnkApiKey;
    private Krypton.Toolkit.KryptonLabel lblBaseUrlCaption;
    private Krypton.Toolkit.KryptonTextBox txtBaseUrl;
    private Krypton.Toolkit.KryptonLabel lblModelCaption;
    private Krypton.Toolkit.KryptonComboBox cboModel;
    private Krypton.Toolkit.KryptonButton btnReloadModels;
    private Krypton.Toolkit.KryptonLabel lblMaxTokensCaption;
    private System.Windows.Forms.FlowLayoutPanel pnlNumbersRow;
    private System.Windows.Forms.NumericUpDown numMaxTokens;
    private Krypton.Toolkit.KryptonLabel lblTemperature;
    private System.Windows.Forms.NumericUpDown numTemperature;
    private System.Windows.Forms.FlowLayoutPanel pnlFlags;
    private Krypton.Toolkit.KryptonCheckBox chkActive;
    private Krypton.Toolkit.KryptonCheckBox chkDefault;
    private Krypton.Toolkit.KryptonPanel pnlStatus;
    private Krypton.Toolkit.KryptonLabel lblStatus;
    private FlowLayoutPanel flowLayoutPanel1;
    private FlowLayoutPanel flowLayoutPanel3;
    private Krypton.Toolkit.KryptonButton btnNew;
    private Krypton.Toolkit.KryptonButton btnDelete;
}
