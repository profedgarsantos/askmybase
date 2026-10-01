namespace AskMyBase.Ui.Forms;

partial class MasterPasswordForm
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
        this.headerLabel = new Krypton.Toolkit.KryptonLabel();
        this.hintLabel = new Krypton.Toolkit.KryptonLabel();
        this.captionLabel = new Krypton.Toolkit.KryptonLabel();
        this.passwordBox = new Krypton.Toolkit.KryptonTextBox();
        this.newCaption = new Krypton.Toolkit.KryptonLabel();
        this.newPasswordBox = new Krypton.Toolkit.KryptonTextBox();
        this.confirmCaption = new Krypton.Toolkit.KryptonLabel();
        this.confirmBox = new Krypton.Toolkit.KryptonTextBox();
        this.chkRemember = new Krypton.Toolkit.KryptonCheckBox();
        this.messageLabel = new Krypton.Toolkit.KryptonLabel();
        this.btnOk = new Krypton.Toolkit.KryptonButton();
        this.btnCancel = new Krypton.Toolkit.KryptonButton();
        ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).BeginInit();
        this.pnlTop.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlTop
        // 
        this.pnlTop.Controls.Add(this.hintLabel);
        this.pnlTop.Controls.Add(this.headerLabel);
        this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTop.Location = new System.Drawing.Point(0, 0);
        this.pnlTop.Name = "pnlTop";
        this.pnlTop.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.PanelClient;
        this.pnlTop.Size = new System.Drawing.Size(460, 96);
        this.pnlTop.TabIndex = 0;
        // 
        // headerLabel
        // 
        this.headerLabel.AutoSize = false;
        this.headerLabel.Location = new System.Drawing.Point(18, 16);
        this.headerLabel.Name = "headerLabel";
        this.headerLabel.Size = new System.Drawing.Size(420, 26);
        this.headerLabel.StateCommon.ShortText.Color1 = AskMyBase.Ui.UiTheme.Accent;
        this.headerLabel.StateCommon.ShortText.Font = AskMyBase.Ui.UiTheme.TitleFont;
        this.headerLabel.TabIndex = 0;
        this.headerLabel.Text = "Defina a senha mestra";
        // 
        // hintLabel
        // 
        this.hintLabel.AutoSize = false;
        this.hintLabel.Location = new System.Drawing.Point(18, 46);
        this.hintLabel.Name = "hintLabel";
        this.hintLabel.Size = new System.Drawing.Size(426, 44);
        this.hintLabel.StateCommon.ShortText.Color1 = AskMyBase.Ui.UiTheme.Muted;
        this.hintLabel.StateCommon.ShortText.Font = AskMyBase.Ui.UiTheme.BodyFont;
        this.hintLabel.TabIndex = 1;
        this.hintLabel.Text = "A senha protege o banco local (SQLite criptografado com SQLCipher) que guarda\n" +
            "suas conexoes, API keys e regras. Nao ha recuperacao: guarde-a com cuidado.";
        // 
        // captionLabel
        // 
        this.captionLabel.AutoSize = false;
        this.captionLabel.Location = new System.Drawing.Point(18, 104);
        this.captionLabel.Name = "captionLabel";
        this.captionLabel.Size = new System.Drawing.Size(400, 18);
        this.captionLabel.StateCommon.ShortText.Color1 = AskMyBase.Ui.UiTheme.Muted;
        this.captionLabel.StateCommon.ShortText.Font = AskMyBase.Ui.UiTheme.BodyFont;
        this.captionLabel.TabIndex = 2;
        this.captionLabel.Text = "Senha mestra";
        // 
        // passwordBox
        // 
        this.passwordBox.Font = AskMyBase.Ui.UiTheme.BodyFont;
        this.passwordBox.Location = new System.Drawing.Point(18, 124);
        this.passwordBox.Name = "passwordBox";
        this.passwordBox.Size = new System.Drawing.Size(400, 23);
        this.passwordBox.TabIndex = 3;
        this.passwordBox.UseSystemPasswordChar = true;
        // 
        // newCaption
        // 
        this.newCaption.AutoSize = false;
        this.newCaption.Location = new System.Drawing.Point(18, 153);
        this.newCaption.Name = "newCaption";
        this.newCaption.Size = new System.Drawing.Size(400, 18);
        this.newCaption.StateCommon.ShortText.Color1 = AskMyBase.Ui.UiTheme.Muted;
        this.newCaption.StateCommon.ShortText.Font = AskMyBase.Ui.UiTheme.BodyFont;
        this.newCaption.TabIndex = 4;
        this.newCaption.Text = "Nova senha";
        this.newCaption.Visible = false;
        // 
        // newPasswordBox
        // 
        this.newPasswordBox.Font = AskMyBase.Ui.UiTheme.BodyFont;
        this.newPasswordBox.Location = new System.Drawing.Point(18, 173);
        this.newPasswordBox.Name = "newPasswordBox";
        this.newPasswordBox.Size = new System.Drawing.Size(400, 23);
        this.newPasswordBox.TabIndex = 5;
        this.newPasswordBox.UseSystemPasswordChar = true;
        this.newPasswordBox.Visible = false;
        // 
        // confirmCaption
        // 
        this.confirmCaption.AutoSize = false;
        this.confirmCaption.Location = new System.Drawing.Point(18, 202);
        this.confirmCaption.Name = "confirmCaption";
        this.confirmCaption.Size = new System.Drawing.Size(400, 18);
        this.confirmCaption.StateCommon.ShortText.Color1 = AskMyBase.Ui.UiTheme.Muted;
        this.confirmCaption.StateCommon.ShortText.Font = AskMyBase.Ui.UiTheme.BodyFont;
        this.confirmCaption.TabIndex = 6;
        this.confirmCaption.Text = "Repita a senha";
        // 
        // confirmBox
        // 
        this.confirmBox.Font = AskMyBase.Ui.UiTheme.BodyFont;
        this.confirmBox.Location = new System.Drawing.Point(18, 222);
        this.confirmBox.Name = "confirmBox";
        this.confirmBox.Size = new System.Drawing.Size(400, 23);
        this.confirmBox.TabIndex = 7;
        this.confirmBox.UseSystemPasswordChar = true;
        // 
        // chkRemember
        // 
        this.chkRemember.AutoSize = false;
        this.chkRemember.Location = new System.Drawing.Point(18, 252);
        this.chkRemember.Name = "chkRemember";
        this.chkRemember.Size = new System.Drawing.Size(400, 24);
        this.chkRemember.StateCommon.ShortText.Color1 = AskMyBase.Ui.UiTheme.Muted;
        this.chkRemember.StateCommon.ShortText.Font = AskMyBase.Ui.UiTheme.BodyFont;
        this.chkRemember.TabIndex = 8;
        this.chkRemember.Values.Text = "Lembrar a senha neste computador";
        // 
        // messageLabel
        // 
        this.messageLabel.AutoSize = false;
        this.messageLabel.Location = new System.Drawing.Point(18, 282);
        this.messageLabel.Name = "messageLabel";
        this.messageLabel.Size = new System.Drawing.Size(420, 36);
        this.messageLabel.StateCommon.ShortText.Color1 = AskMyBase.Ui.UiTheme.Danger;
        this.messageLabel.StateCommon.ShortText.Font = AskMyBase.Ui.UiTheme.BodyFont;
        this.messageLabel.TabIndex = 9;
        // 
        // btnOk
        // 
        this.btnOk.AutoSize = false;
        this.btnOk.ButtonStyle = Krypton.Toolkit.ButtonStyle.Standalone;
        this.btnOk.Font = AskMyBase.Ui.UiTheme.BodyFont;
        this.btnOk.Location = new System.Drawing.Point(160, 322);
        this.btnOk.Name = "btnOk";
        this.btnOk.Size = new System.Drawing.Size(150, 30);
        this.btnOk.TabIndex = 10;
        this.btnOk.Values.Text = "Criar e abrir";
        this.btnOk.Click += new System.EventHandler(this.OnOk);
        // 
        // btnCancel
        // 
        this.btnCancel.AutoSize = false;
        this.btnCancel.ButtonStyle = Krypton.Toolkit.ButtonStyle.Standalone;
        this.btnCancel.Font = AskMyBase.Ui.UiTheme.BodyFont;
        this.btnCancel.Location = new System.Drawing.Point(318, 322);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(100, 30);
        this.btnCancel.TabIndex = 11;
        this.btnCancel.Values.Text = "Sair";
        this.btnCancel.Click += new System.EventHandler(this.OnCancel);
        // 
        // MasterPasswordForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(460, 366);
        this.Controls.Add(this.pnlTop);
        this.Controls.Add(this.captionLabel);
        this.Controls.Add(this.passwordBox);
        this.Controls.Add(this.newCaption);
        this.Controls.Add(this.newPasswordBox);
        this.Controls.Add(this.confirmCaption);
        this.Controls.Add(this.confirmBox);
        this.Controls.Add(this.chkRemember);
        this.Controls.Add(this.messageLabel);
        this.Controls.Add(this.btnOk);
        this.Controls.Add(this.btnCancel);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.KeyPreview = true;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "MasterPasswordForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "AskMyBase - senha mestra";
        this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OnFormKeyDown);
        this.Shown += new System.EventHandler(this.OnShown);
        ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).EndInit();
        this.pnlTop.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Krypton.Toolkit.KryptonPanel pnlTop;
    private Krypton.Toolkit.KryptonLabel headerLabel;
    private Krypton.Toolkit.KryptonLabel hintLabel;
    private Krypton.Toolkit.KryptonLabel captionLabel;
    private Krypton.Toolkit.KryptonTextBox passwordBox;
    private Krypton.Toolkit.KryptonLabel newCaption;
    private Krypton.Toolkit.KryptonTextBox newPasswordBox;
    private Krypton.Toolkit.KryptonLabel confirmCaption;
    private Krypton.Toolkit.KryptonTextBox confirmBox;
    private Krypton.Toolkit.KryptonCheckBox chkRemember;
    private Krypton.Toolkit.KryptonLabel messageLabel;
    private Krypton.Toolkit.KryptonButton btnOk;
    private Krypton.Toolkit.KryptonButton btnCancel;
}
