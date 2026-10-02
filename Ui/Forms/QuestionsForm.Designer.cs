namespace AskMyBase.Ui.Forms;

partial class QuestionsForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QuestionsForm));
        pnlActions = new Krypton.Toolkit.KryptonPanel();
        btnNew = new Krypton.Toolkit.KryptonButton();
        btnRun = new Krypton.Toolkit.KryptonButton();
        btnDelete = new Krypton.Toolkit.KryptonButton();
        btnRefresh = new Krypton.Toolkit.KryptonButton();
        btnPdf = new Krypton.Toolkit.KryptonButton();
        pnlBottom = new Krypton.Toolkit.KryptonPanel();
        lblStatus = new Krypton.Toolkit.KryptonLabel();
        splitMain = new Krypton.Toolkit.KryptonSplitContainer();
        hgQuestions = new Krypton.Toolkit.KryptonHeaderGroup();
        gridQuestions = new Krypton.Toolkit.KryptonDataGridView();
        tabMain = new TabControl();
        tabQuestion = new TabPage();
        questionLayout = new TableLayoutPanel();
        lblQProvider = new Krypton.Toolkit.KryptonLabel();
        cboProvider = new Krypton.Toolkit.KryptonComboBox();
        lblQModel = new Krypton.Toolkit.KryptonLabel();
        cboModel = new Krypton.Toolkit.KryptonComboBox();
        lblQName = new Krypton.Toolkit.KryptonLabel();
        txtQName = new Krypton.Toolkit.KryptonTextBox();
        lblQDescription = new Krypton.Toolkit.KryptonLabel();
        txtQDescription = new Krypton.Toolkit.KryptonTextBox();
        lblQText = new Krypton.Toolkit.KryptonLabel();
        txtQText = new Krypton.Toolkit.KryptonTextBox();
        tabResult = new TabPage();
        resultLayout = new TableLayoutPanel();
        lblQSql = new Krypton.Toolkit.KryptonLabel();
        txtSql = new Krypton.Toolkit.KryptonTextBox();
        lblQAnswer = new Krypton.Toolkit.KryptonLabel();
        rtbAnswer = new RichTextBox();
        tabHelp = new TabPage();
        txtHelp = new Krypton.Toolkit.KryptonTextBox();
        ((System.ComponentModel.ISupportInitialize)pnlActions).BeginInit();
        pnlActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlBottom).BeginInit();
        pnlBottom.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        (splitMain.Panel1).BeginInit();
        splitMain.Panel1.SuspendLayout();
        (splitMain.Panel2).BeginInit();
        splitMain.Panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)hgQuestions).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hgQuestions.Panel).BeginInit();
        hgQuestions.Panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridQuestions).BeginInit();
        tabMain.SuspendLayout();
        tabQuestion.SuspendLayout();
        questionLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cboProvider).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cboModel).BeginInit();
        tabResult.SuspendLayout();
        resultLayout.SuspendLayout();
        tabHelp.SuspendLayout();
        SuspendLayout();
        // 
        // pnlActions
        // 
        pnlActions.Controls.Add(btnNew);
        pnlActions.Controls.Add(btnRun);
        pnlActions.Controls.Add(btnDelete);
        pnlActions.Controls.Add(btnRefresh);
        pnlActions.Controls.Add(btnPdf);
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.Location = new Point(0, 697);
        pnlActions.Margin = new Padding(3, 4, 3, 4);
        pnlActions.Name = "pnlActions";
        pnlActions.Size = new Size(701, 61);
        pnlActions.TabIndex = 1;
        // 
        // btnNew
        // 
        btnNew.Location = new Point(21, 12);
        btnNew.Margin = new Padding(3, 4, 3, 4);
        btnNew.Name = "btnNew";
        btnNew.Size = new Size(137, 37);
        btnNew.TabIndex = 0;
        btnNew.Values.DropDownArrowColor = Color.Empty;
        btnNew.Values.Text = "Nova pergunta";
        btnNew.Click += OnNewQuestion;
        // 
        // btnRun
        // 
        btnRun.Location = new Point(167, 12);
        btnRun.Margin = new Padding(3, 4, 3, 4);
        btnRun.Name = "btnRun";
        btnRun.Size = new Size(137, 37);
        btnRun.TabIndex = 1;
        btnRun.Values.DropDownArrowColor = Color.Empty;
        btnRun.Values.Text = "Executar";
        btnRun.Click += OnRun;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(313, 12);
        btnDelete.Margin = new Padding(3, 4, 3, 4);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(114, 37);
        btnDelete.TabIndex = 2;
        btnDelete.Values.DropDownArrowColor = Color.Empty;
        btnDelete.Values.Text = "Excluir";
        btnDelete.Click += OnDeleteQuestion;
        // 
        // btnRefresh
        // 
        btnRefresh.Location = new Point(437, 12);
        btnRefresh.Margin = new Padding(3, 4, 3, 4);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(114, 37);
        btnRefresh.TabIndex = 3;
        btnRefresh.Values.DropDownArrowColor = Color.Empty;
        btnRefresh.Values.Text = "Atualizar";
        btnRefresh.Click += OnRefresh;
        // 
        // btnPdf
        // 
        btnPdf.Location = new Point(561, 12);
        btnPdf.Margin = new Padding(3, 4, 3, 4);
        btnPdf.Name = "btnPdf";
        btnPdf.Size = new Size(137, 37);
        btnPdf.TabIndex = 4;
        btnPdf.Values.DropDownArrowColor = Color.Empty;
        btnPdf.Values.Text = "Gerar PDF";
        btnPdf.Click += OnGeneratePdf;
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
        splitMain.Panel1.Controls.Add(hgQuestions);
        // 
        // 
        // 
        splitMain.Panel2.Controls.Add(tabMain);
        splitMain.Panel2.Controls.Add(pnlActions);
        splitMain.Size = new Size(1326, 758);
        splitMain.SplitterDistance = 620;
        splitMain.TabIndex = 1;
        // 
        // hgQuestions
        // 
        hgQuestions.Dock = DockStyle.Fill;
        hgQuestions.Location = new Point(0, 0);
        hgQuestions.Margin = new Padding(3, 4, 3, 4);
        // 
        // 
        // 
        hgQuestions.Panel.Controls.Add(gridQuestions);
        hgQuestions.Size = new Size(620, 758);
        hgQuestions.TabIndex = 0;
        hgQuestions.ValuesPrimary.Heading = "Perguntas salvas";
        hgQuestions.ValuesPrimary.Image = null;
        hgQuestions.ValuesSecondary.Heading = "Perguntas e respostas desta conexão";
        // 
        // gridQuestions
        // 
        gridQuestions.AllowUserToAddRows = false;
        gridQuestions.AllowUserToDeleteRows = false;
        gridQuestions.AllowUserToResizeRows = false;
        gridQuestions.BorderStyle = BorderStyle.None;
        gridQuestions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridQuestions.Dock = DockStyle.Fill;
        gridQuestions.Location = new Point(0, 0);
        gridQuestions.Margin = new Padding(3, 4, 3, 4);
        gridQuestions.MultiSelect = false;
        gridQuestions.Name = "gridQuestions";
        gridQuestions.ReadOnly = true;
        gridQuestions.RowHeadersVisible = false;
        gridQuestions.RowHeadersWidth = 51;
        gridQuestions.RowTemplate.Height = 26;
        gridQuestions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridQuestions.Size = new Size(618, 695);
        gridQuestions.TabIndex = 0;
        gridQuestions.SelectionChanged += OnQuestionSelectionChanged;
        // 
        // tabMain
        // 
        tabMain.Controls.Add(tabQuestion);
        tabMain.Controls.Add(tabResult);
        tabMain.Controls.Add(tabHelp);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Location = new Point(0, 0);
        tabMain.Margin = new Padding(3, 4, 3, 4);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(701, 697);
        tabMain.TabIndex = 0;
        // 
        // tabQuestion
        // 
        tabQuestion.Controls.Add(questionLayout);
        tabQuestion.Location = new Point(4, 29);
        tabQuestion.Margin = new Padding(3, 4, 3, 4);
        tabQuestion.Name = "tabQuestion";
        tabQuestion.Padding = new Padding(9, 11, 9, 11);
        tabQuestion.Size = new Size(693, 664);
        tabQuestion.TabIndex = 0;
        tabQuestion.Text = "Pergunta";
        tabQuestion.UseVisualStyleBackColor = true;
        // 
        // questionLayout
        // 
        questionLayout.ColumnCount = 2;
        questionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        questionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        questionLayout.Controls.Add(lblQProvider, 0, 0);
        questionLayout.Controls.Add(cboProvider, 1, 0);
        questionLayout.Controls.Add(lblQModel, 0, 1);
        questionLayout.Controls.Add(cboModel, 1, 1);
        questionLayout.Controls.Add(lblQName, 0, 2);
        questionLayout.Controls.Add(txtQName, 1, 2);
        questionLayout.Controls.Add(lblQDescription, 0, 3);
        questionLayout.Controls.Add(txtQDescription, 1, 3);
        questionLayout.Controls.Add(lblQText, 0, 4);
        questionLayout.Controls.Add(txtQText, 1, 4);
        questionLayout.Dock = DockStyle.Fill;
        questionLayout.Location = new Point(9, 11);
        questionLayout.Margin = new Padding(3, 4, 3, 4);
        questionLayout.Name = "questionLayout";
        questionLayout.Padding = new Padding(7, 8, 7, 8);
        questionLayout.RowCount = 5;
        questionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        questionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        questionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        questionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        questionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        questionLayout.Size = new Size(675, 642);
        questionLayout.TabIndex = 0;
        // 
        // lblQProvider
        // 
        lblQProvider.AutoSize = false;
        lblQProvider.Dock = DockStyle.Fill;
        lblQProvider.Location = new Point(10, 12);
        lblQProvider.Margin = new Padding(3, 4, 3, 4);
        lblQProvider.Name = "lblQProvider";
        lblQProvider.Size = new Size(104, 32);
        lblQProvider.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblQProvider.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblQProvider.TabIndex = 0;
        lblQProvider.Values.Text = "IA";
        // 
        // cboProvider
        // 
        cboProvider.Dock = DockStyle.Fill;
        cboProvider.DropDownStyle = ComboBoxStyle.DropDownList;
        cboProvider.Location = new Point(120, 12);
        cboProvider.Margin = new Padding(3, 4, 3, 4);
        cboProvider.Name = "cboProvider";
        cboProvider.Size = new Size(545, 32);
        cboProvider.TabIndex = 1;
        cboProvider.SelectedIndexChanged += OnProviderChanged;
        // 
        // lblQModel
        // 
        lblQModel.AutoSize = false;
        lblQModel.Dock = DockStyle.Fill;
        lblQModel.Location = new Point(10, 52);
        lblQModel.Margin = new Padding(3, 4, 3, 4);
        lblQModel.Name = "lblQModel";
        lblQModel.Size = new Size(104, 32);
        lblQModel.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblQModel.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblQModel.TabIndex = 2;
        lblQModel.Values.Text = "Modelo";
        // 
        // cboModel
        // 
        cboModel.Dock = DockStyle.Fill;
        cboModel.Location = new Point(120, 52);
        cboModel.Margin = new Padding(3, 4, 3, 4);
        cboModel.Name = "cboModel";
        cboModel.Size = new Size(545, 32);
        cboModel.TabIndex = 3;
        // 
        // lblQName
        // 
        lblQName.AutoSize = false;
        lblQName.Dock = DockStyle.Fill;
        lblQName.Location = new Point(10, 92);
        lblQName.Margin = new Padding(3, 4, 3, 4);
        lblQName.Name = "lblQName";
        lblQName.Size = new Size(104, 32);
        lblQName.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblQName.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblQName.TabIndex = 4;
        lblQName.Values.Text = "Nome *";
        // 
        // txtQName
        // 
        txtQName.Dock = DockStyle.Fill;
        txtQName.Location = new Point(120, 92);
        txtQName.Margin = new Padding(3, 4, 3, 4);
        txtQName.Name = "txtQName";
        txtQName.Size = new Size(545, 27);
        txtQName.TabIndex = 5;
        // 
        // lblQDescription
        // 
        lblQDescription.AutoSize = false;
        lblQDescription.Dock = DockStyle.Fill;
        lblQDescription.Location = new Point(10, 132);
        lblQDescription.Margin = new Padding(3, 4, 3, 4);
        lblQDescription.Name = "lblQDescription";
        lblQDescription.Size = new Size(104, 32);
        lblQDescription.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblQDescription.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        lblQDescription.TabIndex = 6;
        lblQDescription.Values.Text = "Descrição";
        // 
        // txtQDescription
        // 
        txtQDescription.Dock = DockStyle.Fill;
        txtQDescription.Location = new Point(120, 132);
        txtQDescription.Margin = new Padding(3, 4, 3, 4);
        txtQDescription.Name = "txtQDescription";
        txtQDescription.Size = new Size(545, 27);
        txtQDescription.TabIndex = 7;
        // 
        // lblQText
        // 
        lblQText.AutoSize = false;
        lblQText.Dock = DockStyle.Fill;
        lblQText.Location = new Point(10, 172);
        lblQText.Margin = new Padding(3, 4, 3, 4);
        lblQText.Name = "lblQText";
        lblQText.Size = new Size(104, 458);
        lblQText.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblQText.TabIndex = 8;
        lblQText.Values.Text = "Pergunta *";
        // 
        // txtQText
        // 
        txtQText.Dock = DockStyle.Fill;
        txtQText.Location = new Point(120, 172);
        txtQText.Margin = new Padding(3, 4, 3, 4);
        txtQText.Multiline = true;
        txtQText.Name = "txtQText";
        txtQText.ScrollBars = ScrollBars.Vertical;
        txtQText.Size = new Size(545, 458);
        txtQText.TabIndex = 9;
        // 
        // tabResult
        // 
        tabResult.Controls.Add(resultLayout);
        tabResult.Location = new Point(4, 29);
        tabResult.Margin = new Padding(3, 4, 3, 4);
        tabResult.Name = "tabResult";
        tabResult.Padding = new Padding(9, 11, 9, 11);
        tabResult.Size = new Size(605, 663);
        tabResult.TabIndex = 1;
        tabResult.Text = "Resultado";
        tabResult.UseVisualStyleBackColor = true;
        // 
        // resultLayout
        // 
        resultLayout.ColumnCount = 2;
        resultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        resultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        resultLayout.Controls.Add(lblQSql, 0, 0);
        resultLayout.Controls.Add(txtSql, 1, 0);
        resultLayout.Controls.Add(lblQAnswer, 0, 1);
        resultLayout.Controls.Add(rtbAnswer, 1, 1);
        resultLayout.Dock = DockStyle.Fill;
        resultLayout.Location = new Point(9, 11);
        resultLayout.Margin = new Padding(3, 4, 3, 4);
        resultLayout.Name = "resultLayout";
        resultLayout.Padding = new Padding(7, 8, 7, 8);
        resultLayout.RowCount = 2;
        resultLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        resultLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        resultLayout.Size = new Size(587, 641);
        resultLayout.TabIndex = 0;
        // 
        // lblQSql
        // 
        lblQSql.AutoSize = false;
        lblQSql.Dock = DockStyle.Fill;
        lblQSql.Location = new Point(10, 12);
        lblQSql.Margin = new Padding(3, 4, 3, 4);
        lblQSql.Name = "lblQSql";
        lblQSql.Size = new Size(104, 304);
        lblQSql.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblQSql.TabIndex = 0;
        lblQSql.Values.Text = "SQL gerado";
        // 
        // txtSql
        // 
        txtSql.Dock = DockStyle.Fill;
        txtSql.Location = new Point(120, 12);
        txtSql.Margin = new Padding(3, 4, 3, 4);
        txtSql.Multiline = true;
        txtSql.Name = "txtSql";
        txtSql.ReadOnly = true;
        txtSql.ScrollBars = ScrollBars.Both;
        txtSql.Size = new Size(457, 304);
        txtSql.StateCommon.Content.Font = new Font("Consolas", 9.5F);
        txtSql.TabIndex = 1;
        // 
        // lblQAnswer
        // 
        lblQAnswer.AutoSize = false;
        lblQAnswer.Dock = DockStyle.Fill;
        lblQAnswer.Location = new Point(10, 324);
        lblQAnswer.Margin = new Padding(3, 4, 3, 4);
        lblQAnswer.Name = "lblQAnswer";
        lblQAnswer.Size = new Size(104, 305);
        lblQAnswer.StateCommon.ShortText.Color1 = Color.FromArgb(96, 96, 96);
        lblQAnswer.TabIndex = 2;
        lblQAnswer.Values.Text = "Resposta da IA";
        // 
        // rtbAnswer
        // 
        rtbAnswer.BackColor = SystemColors.Window;
        rtbAnswer.BorderStyle = BorderStyle.FixedSingle;
        rtbAnswer.Dock = DockStyle.Fill;
        rtbAnswer.Location = new Point(120, 324);
        rtbAnswer.Margin = new Padding(3, 4, 3, 4);
        rtbAnswer.Name = "rtbAnswer";
        rtbAnswer.ReadOnly = true;
        rtbAnswer.Size = new Size(457, 305);
        rtbAnswer.TabIndex = 3;
        rtbAnswer.Text = "";
        // 
        // tabHelp
        // 
        tabHelp.Controls.Add(txtHelp);
        tabHelp.Location = new Point(4, 29);
        tabHelp.Margin = new Padding(3, 4, 3, 4);
        tabHelp.Name = "tabHelp";
        tabHelp.Padding = new Padding(9, 11, 9, 11);
        tabHelp.Size = new Size(605, 663);
        tabHelp.TabIndex = 2;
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
        txtHelp.Size = new Size(587, 641);
        txtHelp.TabIndex = 0;
        txtHelp.Text = resources.GetString("txtHelp.Text");
        // 
        // QuestionsForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1326, 880);
        Controls.Add(splitMain);
        Controls.Add(pnlBottom);
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(1117, 731);
        Name = "QuestionsForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Perguntas";
        ((System.ComponentModel.ISupportInitialize)pnlActions).EndInit();
        pnlActions.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pnlBottom).EndInit();
        pnlBottom.ResumeLayout(false);
        (splitMain.Panel1).EndInit();
        splitMain.Panel1.ResumeLayout(false);
        (splitMain.Panel2).EndInit();
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        ((System.ComponentModel.ISupportInitialize)hgQuestions.Panel).EndInit();
        hgQuestions.Panel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)hgQuestions).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridQuestions).EndInit();
        tabMain.ResumeLayout(false);
        tabQuestion.ResumeLayout(false);
        questionLayout.ResumeLayout(false);
        questionLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)cboProvider).EndInit();
        ((System.ComponentModel.ISupportInitialize)cboModel).EndInit();
        tabResult.ResumeLayout(false);
        resultLayout.ResumeLayout(false);
        resultLayout.PerformLayout();
        tabHelp.ResumeLayout(false);
        tabHelp.PerformLayout();
        ResumeLayout(false);
    }

    private Krypton.Toolkit.KryptonPanel pnlTop;
    private Krypton.Toolkit.KryptonPanel pnlActions;
    private Krypton.Toolkit.KryptonButton btnNew;
    private Krypton.Toolkit.KryptonButton btnRun;
    private Krypton.Toolkit.KryptonButton btnDelete;
    private Krypton.Toolkit.KryptonButton btnRefresh;
    private Krypton.Toolkit.KryptonButton btnPdf;
    private Krypton.Toolkit.KryptonPanel pnlBottom;
    private Krypton.Toolkit.KryptonLabel lblStatus;
    private Krypton.Toolkit.KryptonSplitContainer splitMain;
    private Krypton.Toolkit.KryptonHeaderGroup hgQuestions;
    private Krypton.Toolkit.KryptonDataGridView gridQuestions;
    private System.Windows.Forms.DataGridViewTextBoxColumn colQId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colQName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colQDescription;
    private System.Windows.Forms.DataGridViewTextBoxColumn colQText;
    private System.Windows.Forms.DataGridViewTextBoxColumn colQStatus;
    private System.Windows.Forms.DataGridViewTextBoxColumn colQData;
    private System.Windows.Forms.TabControl tabMain;
    private System.Windows.Forms.TabPage tabQuestion;
    private System.Windows.Forms.TableLayoutPanel questionLayout;
    private Krypton.Toolkit.KryptonLabel lblQProvider;
    private Krypton.Toolkit.KryptonComboBox cboProvider;
    private Krypton.Toolkit.KryptonLabel lblQModel;
    private Krypton.Toolkit.KryptonComboBox cboModel;
    private Krypton.Toolkit.KryptonLabel lblQName;
    private Krypton.Toolkit.KryptonTextBox txtQName;
    private Krypton.Toolkit.KryptonLabel lblQDescription;
    private Krypton.Toolkit.KryptonTextBox txtQDescription;
    private Krypton.Toolkit.KryptonLabel lblQText;
    private Krypton.Toolkit.KryptonTextBox txtQText;
    private System.Windows.Forms.TabPage tabResult;
    private System.Windows.Forms.TableLayoutPanel resultLayout;
    private Krypton.Toolkit.KryptonLabel lblQSql;
    private Krypton.Toolkit.KryptonTextBox txtSql;
    private Krypton.Toolkit.KryptonLabel lblQAnswer;
    private System.Windows.Forms.RichTextBox rtbAnswer;
    private System.Windows.Forms.TabPage tabHelp;
    private Krypton.Toolkit.KryptonTextBox txtHelp;
}
