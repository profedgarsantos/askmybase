using AskMyBase.Core;
using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>Modo de uso da janela de senha mestra.</summary>
public enum MasterPasswordMode
{
    /// <summary>Primeira execucao: define a senha mestra.</summary>
    Create,

    /// <summary>Desbloqueia o cofre existente.</summary>
    Unlock,

    /// <summary>Troca a senha mestra (usado pela Administracao).</summary>
    Change
}

/// <summary>
/// Cria a senha mestra na primeira execucao, desbloqueia o banco local nas seguintes
/// ou troca a senha. A chave do banco (SQLCipher) e derivada da senha e nunca gravada;
/// a opcao "lembrar" guarda a chave cifrada pela DPAPI do Windows.
/// </summary>
public partial class MasterPasswordForm : AppForm
{
    private readonly MasterPasswordMode _mode;
    private bool _showRemember;

    public MasterPasswordForm() : this(MasterPasswordMode.Create)
    {
    }

    public MasterPasswordForm(MasterPasswordMode mode)
    {
        // Sem cofre criado nao ha o que desbloquear nem trocar.
        _mode = mode == MasterPasswordMode.Create && MasterKeyStore.Exists
            ? MasterPasswordMode.Unlock
            : mode;

        InitializeComponent();

        chkRemember.Checked = CredentialStore.HasSaved;

        ConfigureTexts();
        Arrange();
    }

    /// <summary>Chave do banco derivada da senha (disponivel apos DialogResult.OK).</summary>
    public string DatabaseKey { get; private set; } = string.Empty;

    /// <summary>Senha digitada (usada pelo chamador para ativar o "lembrar a senha").</summary>
    public string Password => _mode == MasterPasswordMode.Change ? newPasswordBox.Text : passwordBox.Text;

    /// <summary>O usuario marcou para lembrar a senha neste computador?</summary>
    /// <remarks>
    /// O estado e guardado em <see cref="_showRemember"/> porque Control.Visible volta a ser
    /// falso quando o dialogo fecha, o que faria o chamador descartar a senha lembrada.
    /// </remarks>
    public bool RememberPassword => _showRemember && chkRemember.Checked;

    private void ConfigureTexts()
    {
        switch (_mode)
        {
            case MasterPasswordMode.Create:
                Text = "AskMyBase - criar senha mestra";
                headerLabel.Text = "Defina a senha mestra";
                hintLabel.Text = "A senha protege o banco local (SQLite criptografado) com conexoes e API keys.\n"
                    + "Se voce esquece-la, o banco nao abre mais: nao ha como recuperar os dados.";
                captionLabel.Text = "Senha mestra";
                confirmCaption.Text = "Repita a senha";
                btnOk.Values.Text = "Criar e abrir";
                break;

            case MasterPasswordMode.Unlock:
                Text = "AskMyBase - desbloquear";
                headerLabel.Text = "Informe a senha mestra";
                hintLabel.Text = "Informe a senha criada anteriormente para abrir suas conexoes e chaves.";
                captionLabel.Text = "Senha mestra";
                btnOk.Values.Text = "Desbloquear";
                break;

            default:
                Text = "AskMyBase - alterar senha mestra";
                headerLabel.Text = "Altere a senha mestra";
                hintLabel.Text = "Informe a senha atual e defina a nova senha. O banco local sera\n"
                    + "reencriptado com a nova chave: nao ha como recuperar a senha.";
                captionLabel.Text = "Senha atual";
                btnOk.Values.Text = "Alterar senha";
                btnCancel.Values.Text = "Cancelar";
                break;
        }
    }

    /// <summary>Mostra apenas os campos do modo atual e ajusta as posicoes.</summary>
    private void Arrange()
    {
        const int left = 18;
        const int width = 400;

        var showNew = _mode == MasterPasswordMode.Change;
        var showConfirm = _mode != MasterPasswordMode.Unlock;
        var showRemember = _mode != MasterPasswordMode.Change;

        _showRemember = showRemember;

        newCaption.Visible = showNew;
        newPasswordBox.Visible = showNew;
        confirmCaption.Visible = showConfirm;
        confirmBox.Visible = showConfirm;
        chkRemember.Visible = showRemember;

        var y = 100;

        Place(captionLabel, ref y);
        Place(passwordBox, ref y);

        if (showNew)
        {
            Place(newCaption, ref y);
            Place(newPasswordBox, ref y);
        }

        if (showConfirm)
        {
            Place(confirmCaption, ref y);
            Place(confirmBox, ref y);
        }

        if (showRemember)
        {
            chkRemember.Location = new Point(left, y);
            chkRemember.Width = width;
            y += 30;
        }

        messageLabel.Location = new Point(left, y);
        messageLabel.Width = width + 20;
        y += 38;

        btnOk.Location = new Point(160, y);
        btnCancel.Location = new Point(318, y);

        ClientSize = new Size(460, y + 44);

        void Place(Control control, ref int top)
        {
            control.Location = new Point(left, top);
            control.Width = width;
            top += control is KryptonTextBox ? 30 : 20;
        }
    }

    private void OnShown(object? sender, EventArgs e) => passwordBox.Focus();

    private void OnFormKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
            OnOk(this, EventArgs.Empty);
    }

    private void OnCancel(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void OnOk(object? sender, EventArgs e)
    {
        messageLabel.Text = string.Empty;

        switch (_mode)
        {
            case MasterPasswordMode.Create:
                CreateVault();
                break;

            case MasterPasswordMode.Unlock:
                UnlockVault();
                break;

            default:
                ChangePassword();
                break;
        }
    }

    private void CreateVault()
    {
        var password = passwordBox.Text;

        if (string.IsNullOrWhiteSpace(password))
        {
            messageLabel.Text = "Informe a senha.";
            return;
        }

        if (password.Length < 8)
        {
            messageLabel.Text = "Use ao menos 8 caracteres.";
            return;
        }

        if (!string.Equals(password, confirmBox.Text, StringComparison.Ordinal))
        {
            messageLabel.Text = "As senhas nao conferem.";
            return;
        }

        try
        {
            DatabaseKey = MasterKeyStore.Create(password);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            messageLabel.Text = "Falha ao criar o cofre: " + ex.Message;
        }
    }

    private void UnlockVault()
    {
        var password = passwordBox.Text;

        if (string.IsNullOrWhiteSpace(password))
        {
            messageLabel.Text = "Informe a senha.";
            return;
        }

        if (MasterKeyStore.TryUnlock(password, out var key, out var error))
        {
            DatabaseKey = key;
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        messageLabel.Text = error;
        passwordBox.SelectAll();
        passwordBox.Focus();
    }

    private void ChangePassword()
    {
        var current = passwordBox.Text;
        var updated = newPasswordBox.Text;

        if (string.IsNullOrWhiteSpace(current))
        {
            messageLabel.Text = "Informe a senha atual.";
            return;
        }

        if (string.IsNullOrWhiteSpace(updated) || updated.Length < 8)
        {
            messageLabel.Text = "A nova senha precisa de ao menos 8 caracteres.";
            return;
        }

        if (!string.Equals(updated, confirmBox.Text, StringComparison.Ordinal))
        {
            messageLabel.Text = "As senhas nao conferem.";
            return;
        }

        if (MasterKeyStore.ChangePassword(current, updated, out var key, out var error))
        {
            DatabaseKey = key;
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        messageLabel.Text = error;
        passwordBox.SelectAll();
        passwordBox.Focus();
    }
}
