using AskMyBase.Core;
using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>
/// Janela de espera (wait) exibida enquanto uma tarefa demorada roda. Mostra a
/// mensagem corrente e uma barra de progresso animada. Nao e modal: a interface
/// continua respondendo e o texto pode ser atualizado durante a operacao.
/// </summary>
internal sealed class WaitForm : KryptonForm
{
    private readonly KryptonLabel _message;

    public WaitForm()
    {
        Text = AppConstants.AppName;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        ControlBox = false;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(430, 104);

        var panel = new KryptonPanel
        {
            Dock = DockStyle.Fill,
            PanelBackStyle = PaletteBackStyle.PanelClient
        };

        _message = new KryptonLabel
        {
            Text = "Aguarde...",
            AutoSize = false,
            Bounds = new Rectangle(18, 16, 394, 44),
            TabStop = false
        };

        _message.StateCommon.ShortText.Font = UiTheme.BodyFont;
        _message.StateCommon.ShortText.Color1 = UiTheme.Muted;
        _message.StateCommon.ShortText.MultiLine = InheritBool.True;
        _message.StateCommon.ShortText.MultiLineH = PaletteRelativeAlign.Near;
        _message.StateCommon.ShortText.TextH = PaletteRelativeAlign.Near;
        _message.StateCommon.ShortText.TextV = PaletteRelativeAlign.Center;

        var bar = new KryptonProgressBar
        {
            Bounds = new Rectangle(18, 68, 394, 16),
            Style = ProgressBarStyle.Marquee,
            MarqueeAnimationSpeed = 30
        };

        panel.Controls.Add(_message);
        panel.Controls.Add(bar);
        Controls.Add(panel);
    }

    /// <summary>A janela de espera nao deve roubar o foco de quem a abriu.</summary>
    protected override bool ShowWithoutActivation => true;

    /// <summary>Impede o fechamento pelo usuario; a janela some por UiTheme.EndWait.</summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
            e.Cancel = true;

        base.OnFormClosing(e);
    }

    /// <summary>Atualiza a mensagem exibida na janela de espera.</summary>
    public void Report(string message)
    {
        _message.Values.Text = message;
        _message.Refresh();
    }
}
