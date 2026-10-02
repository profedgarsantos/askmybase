namespace AskMyBase.Ui.Forms;

partial class SchemaForm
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
        this.tabMain = new System.Windows.Forms.TabControl();
        this.tabSchema = new System.Windows.Forms.TabPage();
        this.tabHelp = new System.Windows.Forms.TabPage();
        this.txtHelp = new Krypton.Toolkit.KryptonTextBox();
        this.pnlActions = new Krypton.Toolkit.KryptonPanel();
        this.btnRead = new Krypton.Toolkit.KryptonButton();
        this.btnPdf = new Krypton.Toolkit.KryptonButton();
        this.btnClose = new Krypton.Toolkit.KryptonButton();
        this.lblProviderCaption = new Krypton.Toolkit.KryptonLabel();
        this.cboProvider = new Krypton.Toolkit.KryptonComboBox();
        this.lblModelCaption = new Krypton.Toolkit.KryptonLabel();
        this.cboModel = new Krypton.Toolkit.KryptonComboBox();
        this.pnlSchemaToolbar = new System.Windows.Forms.FlowLayoutPanel();
        this.hgSchema = new Krypton.Toolkit.KryptonHeaderGroup();
        this.rtbSummary = new System.Windows.Forms.RichTextBox();
        this.pnlStatus = new Krypton.Toolkit.KryptonPanel();
        this.lblStatus = new Krypton.Toolkit.KryptonLabel();
        ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).BeginInit();
        this.pnlTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.pnlActions)).BeginInit();
        this.pnlActions.SuspendLayout();
        this.pnlSchemaToolbar.SuspendLayout();
        this.tabMain.SuspendLayout();
        this.tabSchema.SuspendLayout();
        this.tabHelp.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.cboProvider)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.cboModel)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.hgSchema)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.hgSchema.Panel)).BeginInit();
        this.hgSchema.Panel.SuspendLayout();
        this.hgSchema.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.pnlStatus)).BeginInit();
        this.pnlStatus.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlTop
        // 
        this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTop.Location = new System.Drawing.Point(0, 0);
        this.pnlTop.Name = "pnlTop";
        this.pnlTop.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelClient;
        this.pnlTop.Size = new System.Drawing.Size(980, 64);
        this.pnlTop.TabIndex = 0;
        // 
        // tabMain
        // 
        this.tabMain.Controls.Add(this.tabSchema);
        this.tabMain.Controls.Add(this.tabHelp);
        this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabMain.Location = new System.Drawing.Point(0, 64);
        this.tabMain.Name = "tabMain";
        this.tabMain.SelectedIndex = 0;
        this.tabMain.Size = new System.Drawing.Size(980, 482);
        this.tabMain.TabIndex = 1;
        // 
        // tabSchema
        // 
        this.tabSchema.Controls.Add(this.hgSchema);
        this.tabSchema.Controls.Add(this.pnlSchemaToolbar);
        this.tabSchema.Location = new System.Drawing.Point(4, 24);
        this.tabSchema.Name = "tabSchema";
        this.tabSchema.Padding = new System.Windows.Forms.Padding(8);
        this.tabSchema.Size = new System.Drawing.Size(972, 454);
        this.tabSchema.TabIndex = 0;
        this.tabSchema.Text = "Estrutura";
        this.tabSchema.UseVisualStyleBackColor = true;
        // 
        // tabHelp
        // 
        this.tabHelp.Controls.Add(this.txtHelp);
        this.tabHelp.Location = new System.Drawing.Point(4, 24);
        this.tabHelp.Name = "tabHelp";
        this.tabHelp.Padding = new System.Windows.Forms.Padding(8);
        this.tabHelp.Size = new System.Drawing.Size(972, 454);
        this.tabHelp.TabIndex = 1;
        this.tabHelp.Text = "Ajuda";
        this.tabHelp.UseVisualStyleBackColor = true;
        // 
        // txtHelp
        // 
        this.txtHelp.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtHelp.Location = new System.Drawing.Point(8, 8);
        this.txtHelp.Multiline = true;
        this.txtHelp.Name = "txtHelp";
        this.txtHelp.ReadOnly = true;
        this.txtHelp.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtHelp.Size = new System.Drawing.Size(956, 438);
        this.txtHelp.TabIndex = 0;
        // 
        // pnlSchemaToolbar
        // 
        this.pnlSchemaToolbar.AutoScroll = true;
        this.pnlSchemaToolbar.Controls.Add(this.lblProviderCaption);
        this.pnlSchemaToolbar.Controls.Add(this.cboProvider);
        this.pnlSchemaToolbar.Controls.Add(this.lblModelCaption);
        this.pnlSchemaToolbar.Controls.Add(this.cboModel);
        this.pnlSchemaToolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlSchemaToolbar.Location = new System.Drawing.Point(8, 8);
        this.pnlSchemaToolbar.Name = "pnlSchemaToolbar";
        this.pnlSchemaToolbar.Padding = new System.Windows.Forms.Padding(0, 6, 0, 6);
        this.pnlSchemaToolbar.Size = new System.Drawing.Size(956, 42);
        this.pnlSchemaToolbar.TabIndex = 0;
        this.pnlSchemaToolbar.WrapContents = false;
        // 
        // lblProviderCaption
        // 
        this.lblProviderCaption.Location = new System.Drawing.Point(0, 11);
        this.lblProviderCaption.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
        this.lblProviderCaption.Name = "lblProviderCaption";
        this.lblProviderCaption.Size = new System.Drawing.Size(20, 20);
        this.lblProviderCaption.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblProviderCaption.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        this.lblProviderCaption.TabIndex = 0;
        this.lblProviderCaption.Values.Text = "IA";
        // 
        // cboProvider
        // 
        this.cboProvider.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboProvider.Location = new System.Drawing.Point(24, 6);
        this.cboProvider.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this.cboProvider.Name = "cboProvider";
        this.cboProvider.Size = new System.Drawing.Size(230, 25);
        this.cboProvider.TabIndex = 1;
        this.cboProvider.SelectedIndexChanged += new System.EventHandler(this.OnProviderChanged);
        // 
        // lblModelCaption
        // 
        this.lblModelCaption.Location = new System.Drawing.Point(266, 11);
        this.lblModelCaption.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
        this.lblModelCaption.Name = "lblModelCaption";
        this.lblModelCaption.Size = new System.Drawing.Size(55, 20);
        this.lblModelCaption.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblModelCaption.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        this.lblModelCaption.TabIndex = 2;
        this.lblModelCaption.Values.Text = "Modelo";
        // 
        // cboModel
        // 
        this.cboModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
        this.cboModel.Location = new System.Drawing.Point(325, 6);
        this.cboModel.Margin = new System.Windows.Forms.Padding(0);
        this.cboModel.Name = "cboModel";
        this.cboModel.Size = new System.Drawing.Size(270, 25);
        this.cboModel.TabIndex = 3;
        // 
        // hgSchema
        // 
        this.hgSchema.Dock = System.Windows.Forms.DockStyle.Fill;
        this.hgSchema.HeaderStylePrimary = Krypton.Toolkit.HeaderStyle.Primary;
        this.hgSchema.HeaderStyleSecondary = Krypton.Toolkit.HeaderStyle.Secondary;
        this.hgSchema.Location = new System.Drawing.Point(8, 50);
        this.hgSchema.Name = "hgSchema";
        // 
        // hgSchema.Panel
        // 
        this.hgSchema.Panel.Controls.Add(this.rtbSummary);
        this.hgSchema.Size = new System.Drawing.Size(956, 396);
        this.hgSchema.TabIndex = 1;
        this.hgSchema.ValuesPrimary.Heading = "Resumo da estrutura";
        this.hgSchema.ValuesPrimary.Image = null;
        this.hgSchema.ValuesSecondary.Heading = "Tabelas, chaves e relacionamentos interpretados pela IA";
        this.hgSchema.ValuesSecondary.Image = null;
        // 
        // rtbSummary
        // 
        this.rtbSummary.BackColor = System.Drawing.SystemColors.Window;
        this.rtbSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.rtbSummary.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rtbSummary.Location = new System.Drawing.Point(0, 0);
        this.rtbSummary.Name = "rtbSummary";
        this.rtbSummary.ReadOnly = true;
        this.rtbSummary.Size = new System.Drawing.Size(954, 350);
        this.rtbSummary.TabIndex = 0;
        this.rtbSummary.Text = "";
        this.rtbSummary.WordWrap = true;
        // 
        // pnlActions
        // 
        this.pnlActions.Controls.Add(this.btnClose);
        this.pnlActions.Controls.Add(this.btnPdf);
        this.pnlActions.Controls.Add(this.btnRead);
        this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlActions.Location = new System.Drawing.Point(0, 546);
        this.pnlActions.Name = "pnlActions";
        this.pnlActions.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelClient;
        this.pnlActions.Size = new System.Drawing.Size(980, 46);
        this.pnlActions.TabIndex = 2;
        // 
        // btnRead
        // 
        this.btnRead.ButtonStyle = Krypton.Toolkit.ButtonStyle.Standalone;
        this.btnRead.Location = new System.Drawing.Point(10, 8);
        this.btnRead.Name = "btnRead";
        this.btnRead.Size = new System.Drawing.Size(150, 30);
        this.btnRead.TabIndex = 0;
        this.btnRead.Values.Text = "Ler e resumir";
        this.btnRead.Click += new System.EventHandler(this.OnReadSchema);
        // 
        // btnPdf
        // 
        this.btnPdf.ButtonStyle = Krypton.Toolkit.ButtonStyle.Standalone;
        this.btnPdf.Location = new System.Drawing.Point(292, 8);
        this.btnPdf.Name = "btnPdf";
        this.btnPdf.Size = new System.Drawing.Size(140, 30);
        this.btnPdf.TabIndex = 2;
        this.btnPdf.Values.Text = "Gerar PDF";
        this.btnPdf.Click += new System.EventHandler(this.OnGeneratePdf);
        // 
        // btnClose
        // 
        this.btnClose.ButtonStyle = Krypton.Toolkit.ButtonStyle.Standalone;
        this.btnClose.Location = new System.Drawing.Point(166, 8);
        this.btnClose.Name = "btnClose";
        this.btnClose.Size = new System.Drawing.Size(120, 30);
        this.btnClose.TabIndex = 1;
        this.btnClose.Values.Text = "Fechar";
        this.btnClose.Click += new System.EventHandler(this.OnClose);
        // 
        // pnlStatus
        // 
        this.pnlStatus.Controls.Add(this.lblStatus);
        this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlStatus.Location = new System.Drawing.Point(0, 592);
        this.pnlStatus.Name = "pnlStatus";
        this.pnlStatus.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelClient;
        this.pnlStatus.Size = new System.Drawing.Size(980, 28);
        this.pnlStatus.TabIndex = 3;
        // 
        // lblStatus
        // 
        this.lblStatus.AutoSize = false;
        this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblStatus.Location = new System.Drawing.Point(0, 0);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(980, 28);
        this.lblStatus.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
        this.lblStatus.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
        this.lblStatus.StateCommon.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
        this.lblStatus.TabIndex = 0;
        this.lblStatus.TabStop = false;
        this.lblStatus.Values.Text = "Clique em Ler e resumir para consultar o banco.";
        // 
        // SchemaForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(980, 620);
        this.Controls.Add(this.tabMain);
        this.Controls.Add(this.pnlActions);
        this.Controls.Add(this.pnlStatus);
        this.Controls.Add(this.pnlTop);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize = new System.Drawing.Size(760, 480);
        this.Name = "SchemaForm";
        this.ShowInTaskbar = false;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Estrutura";
        ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).EndInit();
        this.pnlTop.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.pnlActions)).EndInit();
        this.pnlActions.ResumeLayout(false);
        this.pnlSchemaToolbar.ResumeLayout(false);
        this.pnlSchemaToolbar.PerformLayout();
        this.tabMain.ResumeLayout(false);
        this.tabSchema.ResumeLayout(false);
        this.tabSchema.PerformLayout();
        this.tabHelp.ResumeLayout(false);
        this.tabHelp.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.cboProvider)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.cboModel)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.hgSchema.Panel)).EndInit();
        this.hgSchema.Panel.ResumeLayout(false);
        this.hgSchema.Panel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.hgSchema)).EndInit();
        this.hgSchema.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.pnlStatus)).EndInit();
        this.pnlStatus.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    private Krypton.Toolkit.KryptonPanel pnlTop;
    private System.Windows.Forms.TabControl tabMain;
    private System.Windows.Forms.TabPage tabSchema;
    private System.Windows.Forms.TabPage tabHelp;
    private Krypton.Toolkit.KryptonTextBox txtHelp;
    private Krypton.Toolkit.KryptonPanel pnlActions;
    private Krypton.Toolkit.KryptonButton btnRead;
    private Krypton.Toolkit.KryptonButton btnPdf;
    private Krypton.Toolkit.KryptonButton btnClose;
    private System.Windows.Forms.FlowLayoutPanel pnlSchemaToolbar;
    private Krypton.Toolkit.KryptonLabel lblProviderCaption;
    private Krypton.Toolkit.KryptonComboBox cboProvider;
    private Krypton.Toolkit.KryptonLabel lblModelCaption;
    private Krypton.Toolkit.KryptonComboBox cboModel;
    private Krypton.Toolkit.KryptonHeaderGroup hgSchema;
    private System.Windows.Forms.RichTextBox rtbSummary;
    private Krypton.Toolkit.KryptonPanel pnlStatus;
    private Krypton.Toolkit.KryptonLabel lblStatus;
}
