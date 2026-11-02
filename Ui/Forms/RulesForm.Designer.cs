namespace AskMyBase.Ui.Forms;

partial class RulesForm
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
        pnlActions = new Krypton.Toolkit.KryptonPanel();
        btnNew = new Krypton.Toolkit.KryptonButton();
        btnSave = new Krypton.Toolkit.KryptonButton();
        btnDelete = new Krypton.Toolkit.KryptonButton();
        btnToggle = new Krypton.Toolkit.KryptonButton();
        btnGenerate = new Krypton.Toolkit.KryptonButton();
        btnDeleteGenerated = new Krypton.Toolkit.KryptonButton();
        btnExportCsv = new Krypton.Toolkit.KryptonButton();
        btnRefresh = new Krypton.Toolkit.KryptonButton();
        pnlBottom = new Krypton.Toolkit.KryptonPanel();
        lblStatus = new Krypton.Toolkit.KryptonLabel();
        splitMain = new Krypton.Toolkit.KryptonSplitContainer();
        hgRules = new Krypton.Toolkit.KryptonHeaderGroup();
        gridRules = new Krypton.Toolkit.KryptonDataGridView();
        tabMain = new TabControl();
        tabDetails = new TabPage();
        detailsLayout = new TableLayoutPanel();
        lblRuleName = new Krypton.Toolkit.KryptonLabel();
        txtRuleName = new Krypton.Toolkit.KryptonTextBox();
        lblRuleTable = new Krypton.Toolkit.KryptonLabel();
        txtRuleTable = new Krypton.Toolkit.KryptonTextBox();
        lblRuleType = new Krypton.Toolkit.KryptonLabel();
        cmbRuleType = new Krypton.Toolkit.KryptonComboBox();
        chkRuleEnabled = new Krypton.Toolkit.KryptonCheckBox();
        lblRulePrompt = new Krypton.Toolkit.KryptonLabel();
        txtRulePrompt = new Krypton.Toolkit.KryptonTextBox();
        tabHelp = new TabPage();
        txtHelp = new Krypton.Toolkit.KryptonTextBox();
        pnlGenerate = new Krypton.Toolkit.KryptonPanel();
        lblGenerator = new Krypton.Toolkit.KryptonLabel();
        cboProvider = new Krypton.Toolkit.KryptonComboBox();
        lblModel = new Krypton.Toolkit.KryptonLabel();
        cboModel = new Krypton.Toolkit.KryptonComboBox();
        lblFolderCaption = new Krypton.Toolkit.KryptonLabel();
        txtFolder = new Krypton.Toolkit.KryptonTextBox();
        btnPickFolder = new Krypton.Toolkit.KryptonButton();
        ((System.ComponentModel.ISupportInitialize)pnlGenerate).BeginInit();
        pnlGenerate.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cboProvider).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cboModel).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlActions).BeginInit();
        pnlActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlBottom).BeginInit();
        pnlBottom.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        (splitMain.Panel1).BeginInit();
        splitMain.Panel1.SuspendLayout();
        (splitMain.Panel2).BeginInit();
        splitMain.Panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)hgRules).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hgRules.Panel).BeginInit();
        hgRules.Panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridRules).BeginInit();
        tabMain.SuspendLayout();
        tabDetails.SuspendLayout();
        detailsLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cmbRuleType).BeginInit();
        tabHelp.SuspendLayout();
        SuspendLayout();
        // 
        // pnlGenerate
        // 
        pnlGenerate.Controls.Add(lblGenerator);
        pnlGenerate.Controls.Add(cboProvider);
        pnlGenerate.Controls.Add(lblModel);
        pnlGenerate.Controls.Add(cboModel);
        pnlGenerate.Controls.Add(lblFolderCaption);
        pnlGenerate.Controls.Add(txtFolder);
        pnlGenerate.Controls.Add(btnPickFolder);
        pnlGenerate.Dock = DockStyle.Top;
        pnlGenerate.Location = new Point(0, 0);
        pnlGenerate.Margin = new Padding(3, 4, 3, 4);
        pnlGenerate.Name = "pnlGenerate";
        pnlGenerate.Size = new Size(1326, 50);
        pnlGenerate.TabIndex = 3;
        // 
        // lblGenerator
        // 
        lblGenerator.AutoSize = false;
        lblGenerator.Location = new Point(12, 14);
        lblGenerator.Margin = new Padding(3, 4, 3, 4);
        lblGenerator.Name = "lblGenerator";
        lblGenerator.Size = new Size(26, 25);
        lblGenerator.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblGenerator.TabIndex = 0;
        lblGenerator.Values.Text = "IA";
        // 
        // cboProvider
        // 
        cboProvider.DropDownStyle = ComboBoxStyle.DropDownList;
        cboProvider.Location = new Point(42, 12);
        cboProvider.Margin = new Padding(3, 4, 3, 4);
        cboProvider.Name = "cboProvider";
        cboProvider.Size = new Size(200, 25);
        cboProvider.TabIndex = 1;
        cboProvider.SelectedIndexChanged += OnProviderChanged;
        // 
        // lblModel
        // 
        lblModel.AutoSize = false;
        lblModel.Location = new Point(252, 14);
        lblModel.Margin = new Padding(3, 4, 3, 4);
        lblModel.Name = "lblModel";
        lblModel.Size = new Size(58, 25);
        lblModel.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblModel.TabIndex = 2;
        lblModel.Values.Text = "Modelo";
        // 
        // cboModel
        // 
        cboModel.Location = new Point(314, 12);
        cboModel.Margin = new Padding(3, 4, 3, 4);
        cboModel.Name = "cboModel";
        cboModel.Size = new Size(190, 25);
        cboModel.TabIndex = 3;
        // 
        // lblFolderCaption
        // 
        lblFolderCaption.AutoSize = false;
        lblFolderCaption.Location = new Point(516, 14);
        lblFolderCaption.Margin = new Padding(3, 4, 3, 4);
        lblFolderCaption.Name = "lblFolderCaption";
        lblFolderCaption.Size = new Size(108, 25);
        lblFolderCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblFolderCaption.TabIndex = 4;
        lblFolderCaption.Values.Text = "Pasta do projeto";
        // 
        // txtFolder
        // 
        txtFolder.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtFolder.Location = new Point(628, 10);
        txtFolder.Margin = new Padding(3, 4, 3, 4);
        txtFolder.Name = "txtFolder";
        txtFolder.Size = new Size(578, 30);
        txtFolder.TabIndex = 5;
        // 
        // btnPickFolder
        // 
        btnPickFolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnPickFolder.Location = new Point(1214, 10);
        btnPickFolder.Margin = new Padding(3, 4, 3, 4);
        btnPickFolder.Name = "btnPickFolder";
        btnPickFolder.Size = new Size(100, 30);
        btnPickFolder.TabIndex = 6;
        btnPickFolder.Values.DropDownArrowColor = Color.Empty;
        btnPickFolder.Values.Text = "Procurar...";
        btnPickFolder.Click += OnPickFolder;
        // 
        // pnlActions
        // 
        pnlActions.Controls.Add(btnNew);
        pnlActions.Controls.Add(btnSave);
        pnlActions.Controls.Add(btnDelete);
        pnlActions.Controls.Add(btnToggle);
        pnlActions.Controls.Add(btnGenerate);
        pnlActions.Controls.Add(btnDeleteGenerated);
        pnlActions.Controls.Add(btnExportCsv);
        pnlActions.Controls.Add(btnRefresh);
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.Location = new Point(0, 646);
        pnlActions.Margin = new Padding(3, 4, 3, 4);
        pnlActions.Name = "pnlActions";
        pnlActions.Size = new Size(661, 112);
        pnlActions.TabIndex = 1;
        // 
        // btnNew
        // 
        btnNew.Location = new Point(11, 11);
        btnNew.Margin = new Padding(3, 4, 3, 4);
        btnNew.Name = "btnNew";
        btnNew.Size = new Size(91, 37);
        btnNew.TabIndex = 0;
        btnNew.Values.DropDownArrowColor = Color.Empty;
        btnNew.Values.Text = "Nova";
        btnNew.Click += OnNewRule;
        // 
        // btnSave
        // 
        btnSave.Location = new Point(110, 11);
        btnSave.Margin = new Padding(3, 4, 3, 4);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(91, 37);
        btnSave.TabIndex = 1;
        btnSave.Values.DropDownArrowColor = Color.Empty;
        btnSave.Values.Text = "Salvar";
        btnSave.Click += OnSaveRule;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(208, 11);
        btnDelete.Margin = new Padding(3, 4, 3, 4);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(91, 37);
        btnDelete.TabIndex = 2;
        btnDelete.Values.DropDownArrowColor = Color.Empty;
        btnDelete.Values.Text = "Excluir";
        btnDelete.Click += OnDeleteRule;
        // 
        // btnToggle
        // 
        btnToggle.Location = new Point(306, 11);
        btnToggle.Margin = new Padding(3, 4, 3, 4);
        btnToggle.Name = "btnToggle";
        btnToggle.Size = new Size(126, 37);
        btnToggle.TabIndex = 3;
        btnToggle.Values.DropDownArrowColor = Color.Empty;
        btnToggle.Values.Text = "Ativar/Desativar";
        btnToggle.Click += OnToggleRule;
        // 
        // btnGenerate
        // 
        btnGenerate.Location = new Point(11, 59);
        btnGenerate.Margin = new Padding(3, 4, 3, 4);
        btnGenerate.Name = "btnGenerate";
        btnGenerate.Size = new Size(171, 37);
        btnGenerate.TabIndex = 4;
        btnGenerate.Values.DropDownArrowColor = Color.Empty;
        btnGenerate.Values.Text = "Gerar regras";
        btnGenerate.Click += OnGenerateRules;
        // 
        // btnDeleteGenerated
        // 
        btnDeleteGenerated.Location = new Point(190, 59);
        btnDeleteGenerated.Margin = new Padding(3, 4, 3, 4);
        btnDeleteGenerated.Name = "btnDeleteGenerated";
        btnDeleteGenerated.Size = new Size(149, 37);
        btnDeleteGenerated.TabIndex = 5;
        btnDeleteGenerated.Values.DropDownArrowColor = Color.Empty;
        btnDeleteGenerated.Values.Text = "Excluir geradas";
        btnDeleteGenerated.Click += OnDeleteGenerated;
        // 
        // btnExportCsv
        // 
        btnExportCsv.Location = new Point(345, 59);
        btnExportCsv.Margin = new Padding(3, 4, 3, 4);
        btnExportCsv.Name = "btnExportCsv";
        btnExportCsv.Size = new Size(126, 37);
        btnExportCsv.TabIndex = 6;
        btnExportCsv.Values.DropDownArrowColor = Color.Empty;
        btnExportCsv.Values.Text = "Exportar CSV";
        btnExportCsv.Click += OnExportCsv;
        // 
        // btnRefresh
        // 
        btnRefresh.Location = new Point(439, 11);
        btnRefresh.Margin = new Padding(3, 4, 3, 4);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(103, 37);
        btnRefresh.TabIndex = 7;
        btnRefresh.Values.DropDownArrowColor = Color.Empty;
        btnRefresh.Values.Text = "Atualizar";
        btnRefresh.Click += OnRefresh;
        // 
        // pnlBottom
        // 
        pnlBottom.Controls.Add(lblStatus);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Location = new Point(0, 843);
        pnlBottom.Margin = new Padding(3, 4, 3, 4);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Size = new Size(1326, 37);
        pnlBottom.TabIndex = 2;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = false;
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Location = new Point(0, 0);
        lblStatus.Margin = new Padding(3, 4, 3, 4);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1326, 37);
        lblStatus.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblStatus.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
        lblStatus.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblStatus.TabIndex = 0;
        lblStatus.Values.Text = "Pronto.";
        // 
        // splitMain
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.FixedPanel = FixedPanel.Panel1;
        splitMain.Location = new Point(0, 85);
        splitMain.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        splitMain.Panel1.Controls.Add(hgRules);
        // 
        // 
        // 
        splitMain.Panel2.Controls.Add(tabMain);
        splitMain.Panel2.Controls.Add(pnlActions);
        splitMain.Size = new Size(1326, 758);
        splitMain.SplitterDistance = 660;
        splitMain.TabIndex = 1;
        // 
        // hgRules
        // 
        hgRules.Dock = DockStyle.Fill;
        hgRules.Location = new Point(0, 0);
        hgRules.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        hgRules.Panel.Controls.Add(gridRules);
        hgRules.Size = new Size(660, 758);
        hgRules.TabIndex = 0;
        hgRules.ValuesPrimary.Heading = "Regras";
        hgRules.ValuesPrimary.Image = null;
        hgRules.ValuesSecondary.Heading = "Regras cadastradas nesta conexão";
        // 
        // gridRules
        // 
        gridRules.AllowUserToAddRows = false;
        gridRules.AllowUserToDeleteRows = false;
        gridRules.AllowUserToResizeRows = false;
        gridRules.BorderStyle = BorderStyle.None;
        gridRules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridRules.Dock = DockStyle.Fill;
        gridRules.Location = new Point(0, 0);
        gridRules.Margin = new Padding(3, 4, 3, 4);
        gridRules.MultiSelect = false;
        gridRules.Name = "gridRules";
        gridRules.ReadOnly = true;
        gridRules.RowHeadersVisible = false;
        gridRules.RowHeadersWidth = 51;
        gridRules.RowTemplate.Height = 26;
        gridRules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridRules.Size = new Size(658, 695);
        gridRules.TabIndex = 0;
        gridRules.SelectionChanged += OnRuleSelectionChanged;
        // 
        // tabMain
        // 
        tabMain.Controls.Add(tabDetails);
        tabMain.Controls.Add(tabHelp);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Location = new Point(0, 0);
        tabMain.Margin = new Padding(3, 4, 3, 4);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(661, 646);
        tabMain.TabIndex = 0;
        // 
        // tabDetails
        // 
        tabDetails.Controls.Add(detailsLayout);
        tabDetails.Location = new Point(4, 29);
        tabDetails.Margin = new Padding(3, 4, 3, 4);
        tabDetails.Name = "tabDetails";
        tabDetails.Padding = new Padding(7, 8, 7, 8);
        tabDetails.Size = new Size(653, 613);
        tabDetails.TabIndex = 0;
        tabDetails.Text = "Detalhes";
        tabDetails.UseVisualStyleBackColor = true;
        // 
        // detailsLayout
        // 
        detailsLayout.ColumnCount = 2;
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        detailsLayout.Controls.Add(lblRuleName, 0, 0);
        detailsLayout.Controls.Add(txtRuleName, 1, 0);
        detailsLayout.Controls.Add(lblRuleTable, 0, 1);
        detailsLayout.Controls.Add(txtRuleTable, 1, 1);
        detailsLayout.Controls.Add(lblRuleType, 0, 2);
        detailsLayout.Controls.Add(cmbRuleType, 1, 2);
        detailsLayout.Controls.Add(chkRuleEnabled, 1, 3);
        detailsLayout.Controls.Add(lblRulePrompt, 0, 4);
        detailsLayout.Controls.Add(txtRulePrompt, 1, 4);
        detailsLayout.Dock = DockStyle.Fill;
        detailsLayout.Location = new Point(7, 8);
        detailsLayout.Margin = new Padding(3, 4, 3, 4);
        detailsLayout.Name = "detailsLayout";
        detailsLayout.Padding = new Padding(7, 8, 7, 8);
        detailsLayout.RowCount = 5;
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        detailsLayout.Size = new Size(639, 597);
        detailsLayout.TabIndex = 0;
        // 
        // lblRuleName
        // 
        lblRuleName.AutoSize = false;
        lblRuleName.Dock = DockStyle.Fill;
        lblRuleName.Location = new Point(10, 12);
        lblRuleName.Margin = new Padding(3, 4, 3, 4);
        lblRuleName.Name = "lblRuleName";
        lblRuleName.Size = new Size(90, 35);
        lblRuleName.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblRuleName.TabIndex = 0;
        lblRuleName.Values.Text = "Nome";
        // 
        // txtRuleName
        // 
        txtRuleName.Dock = DockStyle.Fill;
        txtRuleName.Location = new Point(106, 12);
        txtRuleName.Margin = new Padding(3, 4, 3, 4);
        txtRuleName.Name = "txtRuleName";
        txtRuleName.Size = new Size(523, 27);
        txtRuleName.TabIndex = 1;
        // 
        // lblRuleTable
        // 
        lblRuleTable.AutoSize = false;
        lblRuleTable.Dock = DockStyle.Fill;
        lblRuleTable.Location = new Point(10, 55);
        lblRuleTable.Margin = new Padding(3, 4, 3, 4);
        lblRuleTable.Name = "lblRuleTable";
        lblRuleTable.Size = new Size(90, 35);
        lblRuleTable.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblRuleTable.TabIndex = 2;
        lblRuleTable.Values.Text = "Tabela";
        // 
        // txtRuleTable
        // 
        txtRuleTable.Dock = DockStyle.Fill;
        txtRuleTable.Location = new Point(106, 55);
        txtRuleTable.Margin = new Padding(3, 4, 3, 4);
        txtRuleTable.Name = "txtRuleTable";
        txtRuleTable.Size = new Size(523, 27);
        txtRuleTable.TabIndex = 3;
        // 
        // lblRuleType
        // 
        lblRuleType.AutoSize = false;
        lblRuleType.Dock = DockStyle.Fill;
        lblRuleType.Location = new Point(10, 98);
        lblRuleType.Margin = new Padding(3, 4, 3, 4);
        lblRuleType.Name = "lblRuleType";
        lblRuleType.Size = new Size(90, 35);
        lblRuleType.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblRuleType.TabIndex = 4;
        lblRuleType.Values.Text = "Tipo";
        // 
        // cmbRuleType
        // 
        cmbRuleType.Dock = DockStyle.Fill;
        cmbRuleType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRuleType.Location = new Point(106, 98);
        cmbRuleType.Margin = new Padding(3, 4, 3, 4);
        cmbRuleType.Name = "cmbRuleType";
        cmbRuleType.Size = new Size(523, 35);
        cmbRuleType.TabIndex = 5;
        // 
        // chkRuleEnabled
        // 
        chkRuleEnabled.Dock = DockStyle.Fill;
        chkRuleEnabled.Location = new Point(106, 141);
        chkRuleEnabled.Margin = new Padding(3, 4, 3, 4);
        chkRuleEnabled.Name = "chkRuleEnabled";
        chkRuleEnabled.Size = new Size(523, 35);
        chkRuleEnabled.TabIndex = 6;
        chkRuleEnabled.Values.Text = "Ativa";
        // 
        // lblRulePrompt
        // 
        lblRulePrompt.AutoSize = false;
        lblRulePrompt.Dock = DockStyle.Fill;
        lblRulePrompt.Location = new Point(10, 184);
        lblRulePrompt.Margin = new Padding(3, 4, 3, 4);
        lblRulePrompt.Name = "lblRulePrompt";
        lblRulePrompt.Size = new Size(90, 401);
        lblRulePrompt.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblRulePrompt.TabIndex = 7;
        lblRulePrompt.Values.Text = "Instrução";
        // 
        // txtRulePrompt
        // 
        txtRulePrompt.Dock = DockStyle.Fill;
        txtRulePrompt.Location = new Point(106, 184);
        txtRulePrompt.Margin = new Padding(3, 4, 3, 4);
        txtRulePrompt.Multiline = true;
        txtRulePrompt.Name = "txtRulePrompt";
        txtRulePrompt.ScrollBars = ScrollBars.Vertical;
        txtRulePrompt.Size = new Size(523, 401);
        txtRulePrompt.TabIndex = 8;
        // 
        // tabHelp
        // 
        tabHelp.Controls.Add(txtHelp);
        tabHelp.Location = new Point(4, 29);
        tabHelp.Margin = new Padding(3, 4, 3, 4);
        tabHelp.Name = "tabHelp";
        tabHelp.Padding = new Padding(9, 11, 9, 11);
        tabHelp.Size = new Size(557, 612);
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
        txtHelp.Size = new Size(539, 590);
        txtHelp.TabIndex = 0;
        // 
        // RulesForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1326, 880);
        Controls.Add(splitMain);
        Controls.Add(pnlBottom);
        Controls.Add(pnlGenerate);
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(1117, 731);
        Name = "RulesForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Regras";
        ((System.ComponentModel.ISupportInitialize)pnlGenerate).EndInit();
        pnlGenerate.ResumeLayout(false);
        pnlGenerate.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)cboProvider).EndInit();
        ((System.ComponentModel.ISupportInitialize)cboModel).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlActions).EndInit();
        pnlActions.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pnlBottom).EndInit();
        pnlBottom.ResumeLayout(false);
        (splitMain.Panel1).EndInit();
        splitMain.Panel1.ResumeLayout(false);
        (splitMain.Panel2).EndInit();
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        ((System.ComponentModel.ISupportInitialize)hgRules.Panel).EndInit();
        hgRules.Panel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)hgRules).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridRules).EndInit();
        tabMain.ResumeLayout(false);
        tabDetails.ResumeLayout(false);
        detailsLayout.ResumeLayout(false);
        detailsLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)cmbRuleType).EndInit();
        tabHelp.ResumeLayout(false);
        tabHelp.PerformLayout();
        ResumeLayout(false);
    }

    private Krypton.Toolkit.KryptonPanel pnlTop;
    private Krypton.Toolkit.KryptonPanel pnlGenerate;
    private Krypton.Toolkit.KryptonLabel lblGenerator;
    private Krypton.Toolkit.KryptonComboBox cboProvider;
    private Krypton.Toolkit.KryptonLabel lblModel;
    private Krypton.Toolkit.KryptonComboBox cboModel;
    private Krypton.Toolkit.KryptonLabel lblFolderCaption;
    private Krypton.Toolkit.KryptonTextBox txtFolder;
    private Krypton.Toolkit.KryptonButton btnPickFolder;
    private Krypton.Toolkit.KryptonPanel pnlActions;
    private Krypton.Toolkit.KryptonButton btnNew;
    private Krypton.Toolkit.KryptonButton btnSave;
    private Krypton.Toolkit.KryptonButton btnDelete;
    private Krypton.Toolkit.KryptonButton btnToggle;
    private Krypton.Toolkit.KryptonButton btnGenerate;
    private Krypton.Toolkit.KryptonButton btnDeleteGenerated;
    private Krypton.Toolkit.KryptonButton btnExportCsv;
    private Krypton.Toolkit.KryptonButton btnRefresh;
    private Krypton.Toolkit.KryptonPanel pnlBottom;
    private Krypton.Toolkit.KryptonLabel lblStatus;
    private Krypton.Toolkit.KryptonSplitContainer splitMain;
    private Krypton.Toolkit.KryptonHeaderGroup hgRules;
    private Krypton.Toolkit.KryptonDataGridView gridRules;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRuleName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRuleTable;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRuleType;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRuleOrigin;
    private System.Windows.Forms.DataGridViewCheckBoxColumn colRuleEnabled;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRulePrompt;
    private System.Windows.Forms.TabControl tabMain;
    private System.Windows.Forms.TabPage tabDetails;
    private System.Windows.Forms.TableLayoutPanel detailsLayout;
    private Krypton.Toolkit.KryptonLabel lblRuleName;
    private Krypton.Toolkit.KryptonTextBox txtRuleName;
    private Krypton.Toolkit.KryptonLabel lblRuleTable;
    private Krypton.Toolkit.KryptonTextBox txtRuleTable;
    private Krypton.Toolkit.KryptonLabel lblRuleType;
    private Krypton.Toolkit.KryptonComboBox cmbRuleType;
    private Krypton.Toolkit.KryptonCheckBox chkRuleEnabled;
    private Krypton.Toolkit.KryptonLabel lblRulePrompt;
    private Krypton.Toolkit.KryptonTextBox txtRulePrompt;
    private System.Windows.Forms.TabPage tabHelp;
    private Krypton.Toolkit.KryptonTextBox txtHelp;
}
