namespace AskMyBase.Ui.Forms;

partial class CodeSourceForm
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
        pnlBottom = new Krypton.Toolkit.KryptonPanel();
        statusLabel = new Krypton.Toolkit.KryptonLabel();
        tabMain = new TabControl();
        tabRead = new TabPage();
        rootLayout = new TableLayoutPanel();
        hgOptions = new Krypton.Toolkit.KryptonHeaderGroup();
        optionsLayout = new TableLayoutPanel();
        lblFolder = new Krypton.Toolkit.KryptonLabel();
        txtFolder = new Krypton.Toolkit.KryptonTextBox();
        btnBrowse = new Krypton.Toolkit.KryptonButton();
        lblExtensions = new Krypton.Toolkit.KryptonLabel();
        txtExtensions = new Krypton.Toolkit.KryptonTextBox();
        lblMaxFiles = new Krypton.Toolkit.KryptonLabel();
        numMaxFiles = new Krypton.Toolkit.KryptonNumericUpDown();
        lblMaxChars = new Krypton.Toolkit.KryptonLabel();
        numMaxChars = new Krypton.Toolkit.KryptonNumericUpDown();
        lblProvider = new Krypton.Toolkit.KryptonLabel();
        cboProvider = new Krypton.Toolkit.KryptonComboBox();
        lblMaxRules = new Krypton.Toolkit.KryptonLabel();
        numMaxRules = new Krypton.Toolkit.KryptonNumericUpDown();
        chkUseAsContext = new Krypton.Toolkit.KryptonCheckBox();
        splitContent = new Krypton.Toolkit.KryptonSplitContainer();
        grpFiles = new Krypton.Toolkit.KryptonHeaderGroup();
        gridFiles = new Krypton.Toolkit.KryptonDataGridView();
        grpPreview = new Krypton.Toolkit.KryptonHeaderGroup();
        txtPreview = new Krypton.Toolkit.KryptonTextBox();
        tabHelp = new TabPage();
        txtHelp = new Krypton.Toolkit.KryptonTextBox();
        pnlActions = new Krypton.Toolkit.KryptonPanel();
        btnClear = new Krypton.Toolkit.KryptonButton();
        btnGenerate = new Krypton.Toolkit.KryptonButton();
        btnScan = new Krypton.Toolkit.KryptonButton();
        btnSelectFolder = new Krypton.Toolkit.KryptonButton();
        ((System.ComponentModel.ISupportInitialize)pnlBottom).BeginInit();
        pnlBottom.SuspendLayout();
        tabMain.SuspendLayout();
        tabRead.SuspendLayout();
        rootLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)hgOptions).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hgOptions.Panel).BeginInit();
        hgOptions.Panel.SuspendLayout();
        optionsLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cboProvider).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitContent).BeginInit();
        (splitContent.Panel1).BeginInit();
        splitContent.Panel1.SuspendLayout();
        (splitContent.Panel2).BeginInit();
        splitContent.Panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grpFiles).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpFiles.Panel).BeginInit();
        grpFiles.Panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridFiles).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpPreview).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpPreview.Panel).BeginInit();
        grpPreview.Panel.SuspendLayout();
        tabHelp.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlActions).BeginInit();
        pnlActions.SuspendLayout();
        SuspendLayout();
        // 
        // pnlBottom
        // 
        pnlBottom.Controls.Add(statusLabel);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Location = new Point(0, 843);
        pnlBottom.Margin = new Padding(3, 4, 3, 4);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Size = new Size(1189, 37);
        pnlBottom.TabIndex = 4;
        // 
        // statusLabel
        // 
        statusLabel.AutoSize = false;
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Location = new Point(0, 0);
        statusLabel.Margin = new Padding(3, 4, 3, 4);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(1189, 37);
        statusLabel.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        statusLabel.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
        statusLabel.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        statusLabel.TabIndex = 0;
        statusLabel.Values.Text = "Pronto.";
        // 
        // tabMain
        // 
        tabMain.Controls.Add(tabRead);
        tabMain.Controls.Add(tabHelp);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Location = new Point(0, 85);
        tabMain.Margin = new Padding(3, 4, 3, 4);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(1189, 697);
        tabMain.TabIndex = 1;
        // 
        // tabRead
        // 
        tabRead.Controls.Add(rootLayout);
        tabRead.Location = new Point(4, 29);
        tabRead.Margin = new Padding(3, 4, 3, 4);
        tabRead.Name = "tabRead";
        tabRead.Padding = new Padding(9, 11, 9, 11);
        tabRead.Size = new Size(1181, 664);
        tabRead.TabIndex = 0;
        tabRead.Text = "Leitura";
        tabRead.UseVisualStyleBackColor = true;
        // 
        // rootLayout
        // 
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(hgOptions, 0, 0);
        rootLayout.Controls.Add(splitContent, 0, 1);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(9, 11);
        rootLayout.Margin = new Padding(3, 4, 3, 4);
        rootLayout.Name = "rootLayout";
        rootLayout.RowCount = 2;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 275F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(1163, 642);
        rootLayout.TabIndex = 0;
        // 
        // hgOptions
        // 
        hgOptions.Dock = DockStyle.Fill;
        hgOptions.Location = new Point(3, 4);
        hgOptions.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        hgOptions.Panel.Controls.Add(optionsLayout);
        hgOptions.Panel.Padding = new Padding(9, 5, 9, 5);
        hgOptions.Size = new Size(1157, 267);
        hgOptions.TabIndex = 0;
        hgOptions.ValuesPrimary.Heading = "Leitura do código-fonte";
        hgOptions.ValuesPrimary.Image = null;
        hgOptions.ValuesSecondary.Heading = "Pasta, extensões e parâmetros da extração";
        // 
        // optionsLayout
        // 
        optionsLayout.ColumnCount = 5;
        optionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 171F));
        optionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        optionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 103F));
        optionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 149F));
        optionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 137F));
        optionsLayout.Controls.Add(lblFolder, 0, 0);
        optionsLayout.Controls.Add(txtFolder, 1, 0);
        optionsLayout.Controls.Add(btnBrowse, 4, 0);
        optionsLayout.Controls.Add(lblExtensions, 0, 1);
        optionsLayout.Controls.Add(txtExtensions, 1, 1);
        optionsLayout.Controls.Add(lblMaxFiles, 0, 2);
        optionsLayout.Controls.Add(numMaxFiles, 1, 2);
        optionsLayout.Controls.Add(lblMaxChars, 2, 2);
        optionsLayout.Controls.Add(numMaxChars, 3, 2);
        optionsLayout.Controls.Add(lblProvider, 0, 3);
        optionsLayout.Controls.Add(cboProvider, 1, 3);
        optionsLayout.Controls.Add(lblMaxRules, 2, 3);
        optionsLayout.Controls.Add(numMaxRules, 3, 3);
        optionsLayout.Controls.Add(chkUseAsContext, 1, 4);
        optionsLayout.Dock = DockStyle.Fill;
        optionsLayout.Location = new Point(9, 5);
        optionsLayout.Margin = new Padding(3, 4, 3, 4);
        optionsLayout.Name = "optionsLayout";
        optionsLayout.RowCount = 5;
        optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        optionsLayout.Size = new Size(1137, 194);
        optionsLayout.TabIndex = 0;
        // 
        // lblFolder
        // 
        lblFolder.Dock = DockStyle.Fill;
        lblFolder.Location = new Point(3, 4);
        lblFolder.Margin = new Padding(3, 4, 3, 4);
        lblFolder.Name = "lblFolder";
        lblFolder.Size = new Size(165, 35);
        lblFolder.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblFolder.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblFolder.TabIndex = 0;
        lblFolder.Values.Text = "Pasta do projeto";
        // 
        // txtFolder
        // 
        txtFolder.Dock = DockStyle.Fill;
        txtFolder.Location = new Point(174, 4);
        txtFolder.Margin = new Padding(3, 4, 3, 4);
        txtFolder.Name = "txtFolder";
        txtFolder.Size = new Size(571, 27);
        txtFolder.TabIndex = 1;
        // 
        // btnBrowse
        // 
        btnBrowse.Location = new Point(1007, 1);
        btnBrowse.Margin = new Padding(7, 1, 0, 0);
        btnBrowse.Name = "btnBrowse";
        btnBrowse.Size = new Size(46, 35);
        btnBrowse.TabIndex = 2;
        btnBrowse.Values.DropDownArrowColor = Color.Empty;
        btnBrowse.Values.Text = "...";
        btnBrowse.Click += OnBrowseClick;
        // 
        // lblExtensions
        // 
        lblExtensions.Dock = DockStyle.Fill;
        lblExtensions.Location = new Point(3, 47);
        lblExtensions.Margin = new Padding(3, 4, 3, 4);
        lblExtensions.Name = "lblExtensions";
        lblExtensions.Size = new Size(165, 35);
        lblExtensions.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblExtensions.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblExtensions.TabIndex = 3;
        lblExtensions.Values.Text = "Extensões";
        // 
        // txtExtensions
        // 
        optionsLayout.SetColumnSpan(txtExtensions, 4);
        txtExtensions.Dock = DockStyle.Fill;
        txtExtensions.Location = new Point(174, 47);
        txtExtensions.Margin = new Padding(3, 4, 3, 4);
        txtExtensions.Name = "txtExtensions";
        txtExtensions.Size = new Size(960, 27);
        txtExtensions.TabIndex = 4;
        txtExtensions.Text = ".cs, .vb, .ts, .tsx, .js, .jsx, .py, .java, .kt, .go, .rb, .php, .sql, .prisma, .json, .xml, .yml, .yaml, .cshtml, .razor, .vue, .config, .props, .targets";
        // 
        // lblMaxFiles
        // 
        lblMaxFiles.Dock = DockStyle.Fill;
        lblMaxFiles.Location = new Point(3, 90);
        lblMaxFiles.Margin = new Padding(3, 4, 3, 4);
        lblMaxFiles.Name = "lblMaxFiles";
        lblMaxFiles.Size = new Size(165, 35);
        lblMaxFiles.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblMaxFiles.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblMaxFiles.TabIndex = 5;
        lblMaxFiles.Values.Text = "Limite de arquivos";
        // 
        // numMaxFiles
        // 
        numMaxFiles.Dock = DockStyle.Fill;
        numMaxFiles.Increment = new decimal(new int[] { 1, 0, 0, 0 });
        numMaxFiles.Location = new Point(174, 90);
        numMaxFiles.Margin = new Padding(3, 4, 3, 4);
        numMaxFiles.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
        numMaxFiles.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
        numMaxFiles.Name = "numMaxFiles";
        numMaxFiles.Size = new Size(571, 35);
        numMaxFiles.TabIndex = 6;
        numMaxFiles.Value = new decimal(new int[] { 400, 0, 0, 0 });
        // 
        // lblMaxChars
        // 
        lblMaxChars.Dock = DockStyle.Fill;
        lblMaxChars.Location = new Point(751, 90);
        lblMaxChars.Margin = new Padding(3, 4, 3, 4);
        lblMaxChars.Name = "lblMaxChars";
        lblMaxChars.Size = new Size(97, 35);
        lblMaxChars.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblMaxChars.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblMaxChars.TabIndex = 7;
        lblMaxChars.Values.Text = "Limite de caracteres";
        // 
        // numMaxChars
        // 
        numMaxChars.Dock = DockStyle.Fill;
        numMaxChars.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
        numMaxChars.Location = new Point(854, 90);
        numMaxChars.Margin = new Padding(3, 4, 3, 4);
        numMaxChars.Maximum = new decimal(new int[] { 2000000, 0, 0, 0 });
        numMaxChars.Minimum = new decimal(new int[] { 10000, 0, 0, 0 });
        numMaxChars.Name = "numMaxChars";
        numMaxChars.Size = new Size(143, 35);
        numMaxChars.TabIndex = 8;
        numMaxChars.Value = new decimal(new int[] { 400000, 0, 0, 0 });
        // 
        // lblProvider
        // 
        lblProvider.Dock = DockStyle.Fill;
        lblProvider.Location = new Point(3, 133);
        lblProvider.Margin = new Padding(3, 4, 3, 4);
        lblProvider.Name = "lblProvider";
        lblProvider.Size = new Size(165, 35);
        lblProvider.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblProvider.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblProvider.TabIndex = 9;
        lblProvider.Values.Text = "IA para extrair";
        // 
        // cboProvider
        // 
        cboProvider.Dock = DockStyle.Fill;
        cboProvider.DropDownStyle = ComboBoxStyle.DropDownList;
        cboProvider.Location = new Point(174, 133);
        cboProvider.Margin = new Padding(3, 4, 3, 4);
        cboProvider.Name = "cboProvider";
        cboProvider.Size = new Size(571, 35);
        cboProvider.TabIndex = 10;
        // 
        // lblMaxRules
        // 
        lblMaxRules.Dock = DockStyle.Fill;
        lblMaxRules.Location = new Point(751, 133);
        lblMaxRules.Margin = new Padding(3, 4, 3, 4);
        lblMaxRules.Name = "lblMaxRules";
        lblMaxRules.Size = new Size(97, 35);
        lblMaxRules.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblMaxRules.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblMaxRules.TabIndex = 11;
        lblMaxRules.Values.Text = "Máx. regras";
        // 
        // numMaxRules
        // 
        numMaxRules.Dock = DockStyle.Fill;
        numMaxRules.Increment = new decimal(new int[] { 1, 0, 0, 0 });
        numMaxRules.Location = new Point(854, 133);
        numMaxRules.Margin = new Padding(3, 4, 3, 4);
        numMaxRules.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numMaxRules.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numMaxRules.Name = "numMaxRules";
        numMaxRules.Size = new Size(143, 35);
        numMaxRules.TabIndex = 12;
        numMaxRules.Value = new decimal(new int[] { 25, 0, 0, 0 });
        // 
        // chkUseAsContext
        // 
        chkUseAsContext.Checked = true;
        chkUseAsContext.CheckState = CheckState.Checked;
        optionsLayout.SetColumnSpan(chkUseAsContext, 4);
        chkUseAsContext.Location = new Point(174, 176);
        chkUseAsContext.Margin = new Padding(3, 4, 3, 4);
        chkUseAsContext.Name = "chkUseAsContext";
        chkUseAsContext.Size = new Size(320, 24);
        chkUseAsContext.TabIndex = 13;
        chkUseAsContext.Values.Text = "Usar este código como contexto na análise";
        // 
        // splitContent
        // 
        splitContent.Dock = DockStyle.Fill;
        splitContent.FixedPanel = FixedPanel.Panel1;
        splitContent.Location = new Point(3, 279);
        splitContent.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        splitContent.Panel1.Controls.Add(grpFiles);
        // 
        // 
        // 
        splitContent.Panel2.Controls.Add(grpPreview);
        splitContent.Size = new Size(1157, 359);
        splitContent.SplitterDistance = 505;
        splitContent.TabIndex = 1;
        // 
        // grpFiles
        // 
        grpFiles.Dock = DockStyle.Fill;
        grpFiles.Location = new Point(0, 0);
        grpFiles.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        grpFiles.Panel.Controls.Add(gridFiles);
        grpFiles.Panel.Padding = new Padding(7, 8, 7, 8);
        grpFiles.Size = new Size(505, 359);
        grpFiles.TabIndex = 0;
        grpFiles.ValuesPrimary.Heading = "Arquivos lidos";
        grpFiles.ValuesPrimary.Image = null;
        grpFiles.ValuesSecondary.Heading = "Relação de arquivos incluídos no resumo";
        // 
        // gridFiles
        // 
        gridFiles.AllowUserToAddRows = false;
        gridFiles.AllowUserToDeleteRows = false;
        gridFiles.AllowUserToResizeRows = false;
        gridFiles.BorderStyle = BorderStyle.None;
        gridFiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridFiles.Dock = DockStyle.Fill;
        gridFiles.Location = new Point(7, 8);
        gridFiles.Margin = new Padding(3, 4, 3, 4);
        gridFiles.MultiSelect = false;
        gridFiles.Name = "gridFiles";
        gridFiles.ReadOnly = true;
        gridFiles.RowHeadersVisible = false;
        gridFiles.RowHeadersWidth = 51;
        gridFiles.RowTemplate.Height = 26;
        gridFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridFiles.Size = new Size(489, 280);
        gridFiles.TabIndex = 0;
        // 
        // grpPreview
        // 
        grpPreview.Dock = DockStyle.Fill;
        grpPreview.Location = new Point(0, 0);
        grpPreview.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        grpPreview.Panel.Controls.Add(txtPreview);
        grpPreview.Panel.Padding = new Padding(7, 8, 7, 8);
        grpPreview.Size = new Size(647, 359);
        grpPreview.TabIndex = 1;
        grpPreview.ValuesPrimary.Heading = "Resumo enviado à IA";
        grpPreview.ValuesPrimary.Image = null;
        grpPreview.ValuesSecondary.Heading = "Prévia do conteúdo que será enviado";
        // 
        // txtPreview
        // 
        txtPreview.Dock = DockStyle.Fill;
        txtPreview.Location = new Point(7, 8);
        txtPreview.Margin = new Padding(3, 4, 3, 4);
        txtPreview.Multiline = true;
        txtPreview.Name = "txtPreview";
        txtPreview.ReadOnly = true;
        txtPreview.ScrollBars = ScrollBars.Both;
        txtPreview.Size = new Size(631, 280);
        txtPreview.TabIndex = 0;
        txtPreview.WordWrap = false;
        // 
        // tabHelp
        // 
        tabHelp.Controls.Add(txtHelp);
        tabHelp.Location = new Point(4, 29);
        tabHelp.Margin = new Padding(3, 4, 3, 4);
        tabHelp.Name = "tabHelp";
        tabHelp.Padding = new Padding(9, 11, 9, 11);
        tabHelp.Size = new Size(1181, 663);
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
        txtHelp.Size = new Size(1163, 641);
        txtHelp.TabIndex = 0;
        // 
        // pnlActions
        // 
        pnlActions.Controls.Add(btnClear);
        pnlActions.Controls.Add(btnGenerate);
        pnlActions.Controls.Add(btnScan);
        pnlActions.Controls.Add(btnSelectFolder);
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.Location = new Point(0, 782);
        pnlActions.Margin = new Padding(3, 4, 3, 4);
        pnlActions.Name = "pnlActions";
        pnlActions.Size = new Size(1189, 61);
        pnlActions.TabIndex = 2;
        // 
        // btnClear
        // 
        btnClear.Location = new Point(592, 11);
        btnClear.Margin = new Padding(3, 4, 3, 4);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(137, 40);
        btnClear.TabIndex = 3;
        btnClear.Values.DropDownArrowColor = Color.Empty;
        btnClear.Values.Text = "Limpar";
        btnClear.Click += OnClearClick;
        // 
        // btnGenerate
        // 
        btnGenerate.Location = new Point(368, 11);
        btnGenerate.Margin = new Padding(3, 4, 3, 4);
        btnGenerate.Name = "btnGenerate";
        btnGenerate.Size = new Size(217, 40);
        btnGenerate.TabIndex = 2;
        btnGenerate.Values.DropDownArrowColor = Color.Empty;
        btnGenerate.Values.Text = "Gerar regras com IA";
        btnGenerate.Click += OnGenerateClick;
        // 
        // btnScan
        // 
        btnScan.Location = new Point(213, 11);
        btnScan.Margin = new Padding(3, 4, 3, 4);
        btnScan.Name = "btnScan";
        btnScan.Size = new Size(149, 40);
        btnScan.TabIndex = 1;
        btnScan.Values.DropDownArrowColor = Color.Empty;
        btnScan.Values.Text = "Ler pasta";
        btnScan.Click += OnScanClick;
        // 
        // btnSelectFolder
        // 
        btnSelectFolder.Location = new Point(11, 11);
        btnSelectFolder.Margin = new Padding(3, 4, 3, 4);
        btnSelectFolder.Name = "btnSelectFolder";
        btnSelectFolder.Size = new Size(194, 40);
        btnSelectFolder.TabIndex = 0;
        btnSelectFolder.Values.DropDownArrowColor = Color.Empty;
        btnSelectFolder.Values.Text = "Selecionar pasta";
        btnSelectFolder.Click += OnSelectFolderClick;
        // 
        // CodeSourceForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1189, 880);
        Controls.Add(tabMain);
        Controls.Add(pnlActions);
        Controls.Add(pnlBottom);
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(1003, 758);
        Name = "CodeSourceForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Código-fonte";
        ((System.ComponentModel.ISupportInitialize)pnlBottom).EndInit();
        pnlBottom.ResumeLayout(false);
        tabMain.ResumeLayout(false);
        tabRead.ResumeLayout(false);
        rootLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)hgOptions.Panel).EndInit();
        hgOptions.Panel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)hgOptions).EndInit();
        optionsLayout.ResumeLayout(false);
        optionsLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)cboProvider).EndInit();
        (splitContent.Panel1).EndInit();
        splitContent.Panel1.ResumeLayout(false);
        (splitContent.Panel2).EndInit();
        splitContent.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContent).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpFiles.Panel).EndInit();
        grpFiles.Panel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grpFiles).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridFiles).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpPreview.Panel).EndInit();
        grpPreview.Panel.ResumeLayout(false);
        grpPreview.Panel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grpPreview).EndInit();
        tabHelp.ResumeLayout(false);
        tabHelp.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlActions).EndInit();
        pnlActions.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Krypton.Toolkit.KryptonPanel pnlTop;
    private Krypton.Toolkit.KryptonPanel pnlBottom;
    private Krypton.Toolkit.KryptonLabel statusLabel;
    private System.Windows.Forms.TabControl tabMain;
    private System.Windows.Forms.TabPage tabRead;
    private System.Windows.Forms.TabPage tabHelp;
    private Krypton.Toolkit.KryptonTextBox txtHelp;
    private Krypton.Toolkit.KryptonPanel pnlActions;
    private Krypton.Toolkit.KryptonButton btnSelectFolder;
    private Krypton.Toolkit.KryptonButton btnScan;
    private Krypton.Toolkit.KryptonButton btnGenerate;
    private Krypton.Toolkit.KryptonButton btnClear;
    private System.Windows.Forms.TableLayoutPanel rootLayout;
    private Krypton.Toolkit.KryptonHeaderGroup hgOptions;
    private System.Windows.Forms.TableLayoutPanel optionsLayout;
    private Krypton.Toolkit.KryptonLabel lblFolder;
    private Krypton.Toolkit.KryptonTextBox txtFolder;
    private Krypton.Toolkit.KryptonButton btnBrowse;
    private Krypton.Toolkit.KryptonLabel lblExtensions;
    private Krypton.Toolkit.KryptonTextBox txtExtensions;
    private Krypton.Toolkit.KryptonLabel lblMaxFiles;
    private Krypton.Toolkit.KryptonNumericUpDown numMaxFiles;
    private Krypton.Toolkit.KryptonLabel lblMaxChars;
    private Krypton.Toolkit.KryptonNumericUpDown numMaxChars;
    private Krypton.Toolkit.KryptonLabel lblProvider;
    private Krypton.Toolkit.KryptonComboBox cboProvider;
    private Krypton.Toolkit.KryptonLabel lblMaxRules;
    private Krypton.Toolkit.KryptonNumericUpDown numMaxRules;
    private Krypton.Toolkit.KryptonCheckBox chkUseAsContext;
    private Krypton.Toolkit.KryptonSplitContainer splitContent;
    private Krypton.Toolkit.KryptonHeaderGroup grpFiles;
    private Krypton.Toolkit.KryptonDataGridView gridFiles;
    private System.Windows.Forms.DataGridViewTextBoxColumn colFile;
    private System.Windows.Forms.DataGridViewTextBoxColumn colChars;
    private Krypton.Toolkit.KryptonHeaderGroup grpPreview;
    private Krypton.Toolkit.KryptonTextBox txtPreview;
}
