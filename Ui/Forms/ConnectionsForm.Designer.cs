namespace AskMyBase.Ui.Forms;

partial class ConnectionsForm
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
        pnlTop = new Krypton.Toolkit.KryptonPanel();
        pnlBottom = new Krypton.Toolkit.KryptonPanel();
        lblStatus = new Krypton.Toolkit.KryptonLabel();
        splitMain = new Krypton.Toolkit.KryptonSplitContainer();
        hgConnections = new Krypton.Toolkit.KryptonHeaderGroup();
        lstConnections = new Krypton.Toolkit.KryptonListBox();
        txtFilter = new Krypton.Toolkit.KryptonTextBox();
        lblFilter = new Krypton.Toolkit.KryptonLabel();
        tabMain = new TabControl();
        tabData = new TabPage();
        btnSchema = new Krypton.Toolkit.KryptonButton();
        btnOpenQuestions = new Krypton.Toolkit.KryptonButton();
        btnOpenRules = new Krypton.Toolkit.KryptonButton();
        lblSectionWindows = new Krypton.Toolkit.KryptonLabel();
        lblTestValue = new Krypton.Toolkit.KryptonLabel();
        lblTestCaption = new Krypton.Toolkit.KryptonLabel();
        lblFolderValue = new Krypton.Toolkit.KryptonLabel();
        lblFolderCaption = new Krypton.Toolkit.KryptonLabel();
        lblDatabasesValue = new Krypton.Toolkit.KryptonLabel();
        lblDatabasesCaption = new Krypton.Toolkit.KryptonLabel();
        lblServerValue = new Krypton.Toolkit.KryptonLabel();
        lblServerCaption = new Krypton.Toolkit.KryptonLabel();
        lblTypeValue = new Krypton.Toolkit.KryptonLabel();
        lblTypeCaption = new Krypton.Toolkit.KryptonLabel();
        lblNameValue = new Krypton.Toolkit.KryptonLabel();
        lblNameCaption = new Krypton.Toolkit.KryptonLabel();
        tabAbout = new TabPage();
        txtAbout = new System.Windows.Forms.RichTextBox();
        pnlActions = new Krypton.Toolkit.KryptonPanel();
        btnTest = new Krypton.Toolkit.KryptonButton();
        btnDelete = new Krypton.Toolkit.KryptonButton();
        btnDuplicate = new Krypton.Toolkit.KryptonButton();
        btnEdit = new Krypton.Toolkit.KryptonButton();
        btnNew = new Krypton.Toolkit.KryptonButton();
        ((System.ComponentModel.ISupportInitialize)pnlTop).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlBottom).BeginInit();
        pnlBottom.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        (splitMain.Panel1).BeginInit();
        splitMain.Panel1.SuspendLayout();
        (splitMain.Panel2).BeginInit();
        splitMain.Panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)hgConnections).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hgConnections.Panel).BeginInit();
        hgConnections.Panel.SuspendLayout();
        tabMain.SuspendLayout();
        tabData.SuspendLayout();
        tabAbout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlActions).BeginInit();
        pnlActions.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTop
        // 
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Margin = new Padding(3, 4, 3, 4);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1280, 85);
        pnlTop.TabIndex = 0;
        // 
        // pnlBottom
        // 
        pnlBottom.Controls.Add(lblStatus);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Location = new Point(0, 883);
        pnlBottom.Margin = new Padding(3, 4, 3, 4);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Size = new Size(1280, 37);
        pnlBottom.TabIndex = 2;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = false;
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Location = new Point(0, 0);
        lblStatus.Margin = new Padding(3, 4, 3, 4);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1280, 37);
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
        splitMain.Panel1.Controls.Add(hgConnections);
        // 
        // 
        // 
        splitMain.Panel2.Controls.Add(tabMain);
        splitMain.Panel2.Controls.Add(pnlActions);
        splitMain.Size = new Size(1280, 798);
        splitMain.SplitterDistance = 340;
        splitMain.TabIndex = 1;
        // 
        // hgConnections
        // 
        hgConnections.Dock = DockStyle.Fill;
        hgConnections.Location = new Point(0, 0);
        hgConnections.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        hgConnections.Panel.Controls.Add(lstConnections);
        hgConnections.Panel.Controls.Add(txtFilter);
        hgConnections.Panel.Controls.Add(lblFilter);
        hgConnections.Size = new Size(340, 798);
        hgConnections.TabIndex = 0;
        hgConnections.ValuesPrimary.Heading = "Conexões";
        hgConnections.ValuesPrimary.Image = null;
        hgConnections.ValuesSecondary.Heading = "Conexões a bancos de dados";
        // 
        // lstConnections
        // 
        lstConnections.Dock = DockStyle.Fill;
        lstConnections.Location = new Point(0, 56);
        lstConnections.Margin = new Padding(3, 4, 3, 4);
        lstConnections.Name = "lstConnections";
        lstConnections.Size = new Size(338, 679);
        lstConnections.TabIndex = 2;
        lstConnections.SelectedIndexChanged += OnSelectionChanged;
        // 
        // txtFilter
        // 
        txtFilter.Dock = DockStyle.Top;
        txtFilter.Location = new Point(0, 29);
        txtFilter.Margin = new Padding(3, 4, 3, 4);
        txtFilter.Name = "txtFilter";
        txtFilter.Size = new Size(338, 27);
        txtFilter.TabIndex = 1;
        txtFilter.TextChanged += OnFilterChanged;
        // 
        // lblFilter
        // 
        lblFilter.AutoSize = false;
        lblFilter.Dock = DockStyle.Top;
        lblFilter.Location = new Point(0, 0);
        lblFilter.Margin = new Padding(3, 4, 3, 4);
        lblFilter.Name = "lblFilter";
        lblFilter.Size = new Size(338, 29);
        lblFilter.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblFilter.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
        lblFilter.TabIndex = 0;
        lblFilter.Values.Text = "Filtrar por nome, servidor ou banco:";
        // 
        // tabMain
        // 
        tabMain.Controls.Add(tabData);
        tabMain.Controls.Add(tabAbout);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Location = new Point(0, 0);
        tabMain.Margin = new Padding(3, 4, 3, 4);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(935, 737);
        tabMain.TabIndex = 0;
        // 
        // tabData
        // 
        tabData.Controls.Add(btnSchema);
        tabData.Controls.Add(btnOpenQuestions);
        tabData.Controls.Add(btnOpenRules);
        tabData.Controls.Add(lblSectionWindows);
        tabData.Controls.Add(lblTestValue);
        tabData.Controls.Add(lblTestCaption);
        tabData.Controls.Add(lblFolderValue);
        tabData.Controls.Add(lblFolderCaption);
        tabData.Controls.Add(lblDatabasesValue);
        tabData.Controls.Add(lblDatabasesCaption);
        tabData.Controls.Add(lblServerValue);
        tabData.Controls.Add(lblServerCaption);
        tabData.Controls.Add(lblTypeValue);
        tabData.Controls.Add(lblTypeCaption);
        tabData.Controls.Add(lblNameValue);
        tabData.Controls.Add(lblNameCaption);
        tabData.Location = new Point(4, 29);
        tabData.Margin = new Padding(3, 4, 3, 4);
        tabData.Name = "tabData";
        tabData.Padding = new Padding(9, 11, 9, 11);
        tabData.Size = new Size(927, 704);
        tabData.TabIndex = 0;
        tabData.Text = "Conexão";
        tabData.UseVisualStyleBackColor = true;
        // 
        // btnSchema
        // 
        btnSchema.Location = new Point(21, 368);
        btnSchema.Margin = new Padding(3, 4, 3, 4);
        btnSchema.Name = "btnSchema";
        btnSchema.Size = new Size(251, 48);
        btnSchema.TabIndex = 15;
        btnSchema.Values.DropDownArrowColor = Color.Empty;
        btnSchema.Values.Text = "Estrutura";
        btnSchema.Click += OnSchema;
        // 
        // btnOpenQuestions
        // 
        btnOpenQuestions.Location = new Point(286, 309);
        btnOpenQuestions.Margin = new Padding(3, 4, 3, 4);
        btnOpenQuestions.Name = "btnOpenQuestions";
        btnOpenQuestions.Size = new Size(251, 48);
        btnOpenQuestions.TabIndex = 14;
        btnOpenQuestions.Values.DropDownArrowColor = Color.Empty;
        btnOpenQuestions.Values.Text = "Perguntas";
        btnOpenQuestions.Click += OnOpenQuestionsClicked;
        // 
        // btnOpenRules
        // 
        btnOpenRules.Location = new Point(21, 309);
        btnOpenRules.Margin = new Padding(3, 4, 3, 4);
        btnOpenRules.Name = "btnOpenRules";
        btnOpenRules.Size = new Size(251, 48);
        btnOpenRules.TabIndex = 13;
        btnOpenRules.Values.DropDownArrowColor = Color.Empty;
        btnOpenRules.Values.Text = "Regras";
        btnOpenRules.Click += OnOpenRulesClicked;
        // 
        // lblSectionWindows
        // 
        lblSectionWindows.AutoSize = false;
        lblSectionWindows.Location = new Point(21, 267);
        lblSectionWindows.Margin = new Padding(3, 4, 3, 4);
        lblSectionWindows.Name = "lblSectionWindows";
        lblSectionWindows.Size = new Size(686, 27);
        lblSectionWindows.StateCommon.ShortText.Color1 = Color.FromArgb(0, 120, 212);
        lblSectionWindows.StateCommon.ShortText.Font = new Font("Segoe UI Semibold", 9F);
        lblSectionWindows.TabIndex = 12;
        lblSectionWindows.Values.Text = "Janelas desta conexão";
        // 
        // lblTestValue
        // 
        lblTestValue.AutoSize = false;
        lblTestValue.Location = new Point(171, 211);
        lblTestValue.Margin = new Padding(3, 4, 3, 4);
        lblTestValue.Name = "lblTestValue";
        lblTestValue.Size = new Size(663, 27);
        lblTestValue.TabIndex = 11;
        lblTestValue.Values.Text = "—";
        // 
        // lblTestCaption
        // 
        lblTestCaption.AutoSize = false;
        lblTestCaption.Location = new Point(21, 211);
        lblTestCaption.Margin = new Padding(3, 4, 3, 4);
        lblTestCaption.Name = "lblTestCaption";
        lblTestCaption.Size = new Size(137, 27);
        lblTestCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblTestCaption.TabIndex = 10;
        lblTestCaption.Values.Text = "Último teste";
        // 
        // lblFolderValue
        // 
        lblFolderValue.AutoSize = false;
        lblFolderValue.Location = new Point(171, 173);
        lblFolderValue.Margin = new Padding(3, 4, 3, 4);
        lblFolderValue.Name = "lblFolderValue";
        lblFolderValue.Size = new Size(663, 27);
        lblFolderValue.TabIndex = 9;
        lblFolderValue.Values.Text = "—";
        // 
        // lblFolderCaption
        // 
        lblFolderCaption.AutoSize = false;
        lblFolderCaption.Location = new Point(21, 173);
        lblFolderCaption.Margin = new Padding(3, 4, 3, 4);
        lblFolderCaption.Name = "lblFolderCaption";
        lblFolderCaption.Size = new Size(137, 27);
        lblFolderCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblFolderCaption.TabIndex = 8;
        lblFolderCaption.Values.Text = "Pasta de código";
        // 
        // lblDatabasesValue
        // 
        lblDatabasesValue.AutoSize = false;
        lblDatabasesValue.Location = new Point(171, 136);
        lblDatabasesValue.Margin = new Padding(3, 4, 3, 4);
        lblDatabasesValue.Name = "lblDatabasesValue";
        lblDatabasesValue.Size = new Size(663, 27);
        lblDatabasesValue.TabIndex = 7;
        lblDatabasesValue.Values.Text = "—";
        // 
        // lblDatabasesCaption
        // 
        lblDatabasesCaption.AutoSize = false;
        lblDatabasesCaption.Location = new Point(21, 136);
        lblDatabasesCaption.Margin = new Padding(3, 4, 3, 4);
        lblDatabasesCaption.Name = "lblDatabasesCaption";
        lblDatabasesCaption.Size = new Size(137, 27);
        lblDatabasesCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblDatabasesCaption.TabIndex = 6;
        lblDatabasesCaption.Values.Text = "Bancos";
        // 
        // lblServerValue
        // 
        lblServerValue.AutoSize = false;
        lblServerValue.Location = new Point(171, 99);
        lblServerValue.Margin = new Padding(3, 4, 3, 4);
        lblServerValue.Name = "lblServerValue";
        lblServerValue.Size = new Size(663, 27);
        lblServerValue.TabIndex = 5;
        lblServerValue.Values.Text = "—";
        // 
        // lblServerCaption
        // 
        lblServerCaption.AutoSize = false;
        lblServerCaption.Location = new Point(21, 99);
        lblServerCaption.Margin = new Padding(3, 4, 3, 4);
        lblServerCaption.Name = "lblServerCaption";
        lblServerCaption.Size = new Size(137, 27);
        lblServerCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblServerCaption.TabIndex = 4;
        lblServerCaption.Values.Text = "Servidor";
        // 
        // lblTypeValue
        // 
        lblTypeValue.AutoSize = false;
        lblTypeValue.Location = new Point(171, 61);
        lblTypeValue.Margin = new Padding(3, 4, 3, 4);
        lblTypeValue.Name = "lblTypeValue";
        lblTypeValue.Size = new Size(663, 27);
        lblTypeValue.TabIndex = 3;
        lblTypeValue.Values.Text = "—";
        // 
        // lblTypeCaption
        // 
        lblTypeCaption.AutoSize = false;
        lblTypeCaption.Location = new Point(21, 61);
        lblTypeCaption.Margin = new Padding(3, 4, 3, 4);
        lblTypeCaption.Name = "lblTypeCaption";
        lblTypeCaption.Size = new Size(137, 27);
        lblTypeCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblTypeCaption.TabIndex = 2;
        lblTypeCaption.Values.Text = "Tipo";
        // 
        // lblNameValue
        // 
        lblNameValue.AutoSize = false;
        lblNameValue.Location = new Point(171, 24);
        lblNameValue.Margin = new Padding(3, 4, 3, 4);
        lblNameValue.Name = "lblNameValue";
        lblNameValue.Size = new Size(663, 27);
        lblNameValue.TabIndex = 1;
        lblNameValue.Values.Text = "—";
        // 
        // lblNameCaption
        // 
        lblNameCaption.AutoSize = false;
        lblNameCaption.Location = new Point(21, 24);
        lblNameCaption.Margin = new Padding(3, 4, 3, 4);
        lblNameCaption.Name = "lblNameCaption";
        lblNameCaption.Size = new Size(137, 27);
        lblNameCaption.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblNameCaption.TabIndex = 0;
        lblNameCaption.Values.Text = "Nome";
        // 
        // tabAbout
        // 
        tabAbout.Controls.Add(txtAbout);
        tabAbout.Location = new Point(4, 29);
        tabAbout.Margin = new Padding(3, 4, 3, 4);
        tabAbout.Name = "tabAbout";
        tabAbout.Padding = new Padding(9, 11, 9, 11);
        tabAbout.Size = new Size(927, 704);
        tabAbout.TabIndex = 1;
        tabAbout.Text = "Sobre";
        tabAbout.UseVisualStyleBackColor = true;
        // 
        // txtAbout
        // 
        txtAbout.BackColor = SystemColors.Window;
        txtAbout.BorderStyle = BorderStyle.None;
        txtAbout.DetectUrls = true;
        txtAbout.Dock = DockStyle.Fill;
        txtAbout.Font = new Font("Segoe UI", 9.5F);
        txtAbout.Location = new Point(9, 11);
        txtAbout.Margin = new Padding(3, 4, 3, 4);
        txtAbout.Name = "txtAbout";
        txtAbout.ReadOnly = true;
        txtAbout.ScrollBars = RichTextBoxScrollBars.Vertical;
        txtAbout.Size = new Size(909, 682);
        txtAbout.TabIndex = 0;
        txtAbout.LinkClicked += new LinkClickedEventHandler(this.OnAboutLink);
        // 
        // pnlActions
        // 
        pnlActions.Controls.Add(btnTest);
        pnlActions.Controls.Add(btnDelete);
        pnlActions.Controls.Add(btnDuplicate);
        pnlActions.Controls.Add(btnEdit);
        pnlActions.Controls.Add(btnNew);
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.Location = new Point(0, 737);
        pnlActions.Margin = new Padding(3, 4, 3, 4);
        pnlActions.Name = "pnlActions";
        pnlActions.Size = new Size(935, 61);
        pnlActions.TabIndex = 1;
        // 
        // btnTest
        // 
        btnTest.Location = new Point(679, 11);
        btnTest.Margin = new Padding(3, 4, 3, 4);
        btnTest.Name = "btnTest";
        btnTest.Size = new Size(183, 40);
        btnTest.TabIndex = 4;
        btnTest.Values.DropDownArrowColor = Color.Empty;
        btnTest.Values.Text = "Testar conexão";
        btnTest.Click += OnTest;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(512, 11);
        btnDelete.Margin = new Padding(3, 4, 3, 4);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(160, 40);
        btnDelete.TabIndex = 3;
        btnDelete.Values.DropDownArrowColor = Color.Empty;
        btnDelete.Values.Text = "Excluir conexão";
        btnDelete.Click += OnDelete;
        // 
        // btnDuplicate
        // 
        btnDuplicate.Location = new Point(345, 11);
        btnDuplicate.Margin = new Padding(3, 4, 3, 4);
        btnDuplicate.Name = "btnDuplicate";
        btnDuplicate.Size = new Size(160, 40);
        btnDuplicate.TabIndex = 2;
        btnDuplicate.Values.DropDownArrowColor = Color.Empty;
        btnDuplicate.Values.Text = "Duplicar";
        btnDuplicate.Click += OnDuplicate;
        // 
        // btnEdit
        // 
        btnEdit.Location = new Point(178, 11);
        btnEdit.Margin = new Padding(3, 4, 3, 4);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(160, 40);
        btnEdit.TabIndex = 1;
        btnEdit.Values.DropDownArrowColor = Color.Empty;
        btnEdit.Values.Text = "Editar conexão";
        btnEdit.Click += OnEdit;
        // 
        // btnNew
        // 
        btnNew.Location = new Point(11, 11);
        btnNew.Margin = new Padding(3, 4, 3, 4);
        btnNew.Name = "btnNew";
        btnNew.Size = new Size(160, 40);
        btnNew.TabIndex = 0;
        btnNew.Values.DropDownArrowColor = Color.Empty;
        btnNew.Values.Text = "Nova conexão";
        btnNew.Click += OnNew;
        // 
        // ConnectionsForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 920);
        Controls.Add(splitMain);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1072, 811);
        Name = "ConnectionsForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "AskMyBase — Conexões";
        ((System.ComponentModel.ISupportInitialize)pnlTop).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlBottom).EndInit();
        pnlBottom.ResumeLayout(false);
        (splitMain.Panel1).EndInit();
        splitMain.Panel1.ResumeLayout(false);
        (splitMain.Panel2).EndInit();
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        ((System.ComponentModel.ISupportInitialize)hgConnections.Panel).EndInit();
        hgConnections.Panel.ResumeLayout(false);
        hgConnections.Panel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)hgConnections).EndInit();
        tabMain.ResumeLayout(false);
        tabData.ResumeLayout(false);
        tabAbout.ResumeLayout(false);
        tabAbout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlActions).EndInit();
        pnlActions.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Krypton.Toolkit.KryptonPanel pnlTop;
    private Krypton.Toolkit.KryptonPanel pnlBottom;
    private Krypton.Toolkit.KryptonLabel lblStatus;
    private Krypton.Toolkit.KryptonSplitContainer splitMain;
    private Krypton.Toolkit.KryptonHeaderGroup hgConnections;
    private Krypton.Toolkit.KryptonLabel lblFilter;
    private Krypton.Toolkit.KryptonTextBox txtFilter;
    private Krypton.Toolkit.KryptonListBox lstConnections;
    private System.Windows.Forms.TabControl tabMain;
    private System.Windows.Forms.TabPage tabData;
    private System.Windows.Forms.TabPage tabAbout;
    private Krypton.Toolkit.KryptonLabel lblNameCaption;
    private Krypton.Toolkit.KryptonLabel lblNameValue;
    private Krypton.Toolkit.KryptonLabel lblTypeCaption;
    private Krypton.Toolkit.KryptonLabel lblTypeValue;
    private Krypton.Toolkit.KryptonLabel lblServerCaption;
    private Krypton.Toolkit.KryptonLabel lblServerValue;
    private Krypton.Toolkit.KryptonLabel lblDatabasesCaption;
    private Krypton.Toolkit.KryptonLabel lblDatabasesValue;
    private Krypton.Toolkit.KryptonLabel lblFolderCaption;
    private Krypton.Toolkit.KryptonLabel lblFolderValue;
    private Krypton.Toolkit.KryptonLabel lblTestCaption;
    private Krypton.Toolkit.KryptonLabel lblTestValue;
    private Krypton.Toolkit.KryptonLabel lblSectionWindows;
    private Krypton.Toolkit.KryptonButton btnOpenRules;
    private Krypton.Toolkit.KryptonButton btnOpenQuestions;
    private Krypton.Toolkit.KryptonButton btnSchema;
    private System.Windows.Forms.RichTextBox txtAbout;
    private Krypton.Toolkit.KryptonPanel pnlActions;
    private Krypton.Toolkit.KryptonButton btnNew;
    private Krypton.Toolkit.KryptonButton btnEdit;
    private Krypton.Toolkit.KryptonButton btnDuplicate;
    private Krypton.Toolkit.KryptonButton btnDelete;
    private Krypton.Toolkit.KryptonButton btnTest;
}
