using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>
/// Janela base do AskMyBase. Aplica o icone da aplicacao a todas as telas,
/// inclusive as que nao declaram icone no designer.
/// </summary>
public class AppForm : KryptonForm
{
    public AppForm()
    {
        Icon = UiTheme.AppIcon;
    }
}
