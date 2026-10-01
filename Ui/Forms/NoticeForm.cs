using AskMyBase.Core;
using Krypton.Toolkit;

namespace AskMyBase.Ui.Forms;

/// <summary>Tom visual de um aviso exibido em janela.</summary>
internal enum NoticeKind
{
    Info,
    Success,
    Warning,
    Error
}

/// <summary>
/// Janela de aviso no visual do Krypton. Mostra um icone colorido, o texto da
/// mensagem e o botao de confirmacao (OK, ou Sim/Nao quando for uma pergunta).
/// Substitui as mensagens que antes apareciam apenas na barra de status.
/// </summary>
internal sealed class NoticeForm : KryptonForm
{
    private const int Edge = 18;
    private const int DialogWidth = 470;
    private const int IconArea = 58;
    private const int TextLeft = Edge + IconArea;
    private const int TextTop = 20;
    private const int TextWidth = DialogWidth - TextLeft - Edge;
    private const int ButtonWidth = 100;
    private const int ButtonHeight = 30;
    private const int MinHeight = 186;

    private NoticeForm(string message, NoticeKind kind, string title, bool confirm)
    {
        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;

        // O texto multilinha do Krypton nao quebra sozinho, so respeita as quebras
        // que ja existem na string: a quebra por largura e feita aqui e a janela
        // cresce conforme o numero de linhas.
        var body = Wrap(message, UiTheme.BodyFont, TextWidth);
        var bodyHeight = TextRenderer.MeasureText(body, UiTheme.BodyFont,
            new Size(TextWidth, int.MaxValue),
            TextFormatFlags.NoPadding | TextFormatFlags.WordBreak).Height;

        var buttonTop = Math.Max(146, TextTop + bodyHeight + 20);

        ClientSize = new Size(DialogWidth, Math.Max(MinHeight, buttonTop + ButtonHeight + Edge));

        var panel = new KryptonPanel
        {
            Dock = DockStyle.Fill,
            PanelBackStyle = PaletteBackStyle.PanelClient
        };

        var icon = new KryptonLabel
        {
            Text = Glyph(kind),
            AutoSize = false,
            Bounds = new Rectangle(Edge, 22, 46, 46),
            TabStop = false
        };

        icon.StateCommon.ShortText.Font = new Font("Segoe UI Symbol", 24F);
        icon.StateCommon.ShortText.Color1 = Tone(kind);
        icon.StateCommon.ShortText.TextH = PaletteRelativeAlign.Center;
        icon.StateCommon.ShortText.TextV = PaletteRelativeAlign.Center;

        var text = new KryptonLabel
        {
            Text = body,
            AutoSize = false,
            Bounds = new Rectangle(TextLeft, TextTop, TextWidth, buttonTop - TextTop - 6),
            TabStop = false
        };

        text.StateCommon.ShortText.Font = UiTheme.BodyFont;
        text.StateCommon.ShortText.Color1 = UiTheme.Muted;
        text.StateCommon.ShortText.MultiLine = InheritBool.True;
        text.StateCommon.ShortText.MultiLineH = PaletteRelativeAlign.Near;
        text.StateCommon.ShortText.TextH = PaletteRelativeAlign.Near;
        text.StateCommon.ShortText.TextV = PaletteRelativeAlign.Near;

        panel.Controls.Add(icon);
        panel.Controls.Add(text);

        var ok = new KryptonButton
        {
            Text = confirm ? "Sim" : "OK",
            AutoSize = false,
            Size = new Size(ButtonWidth, ButtonHeight),
            Location = new Point(DialogWidth - Edge - ButtonWidth, buttonTop),
            DialogResult = confirm ? DialogResult.Yes : DialogResult.OK
        };

        Style(ok);
        panel.Controls.Add(ok);
        AcceptButton = ok;

        if (confirm)
        {
            var no = new KryptonButton
            {
                Text = "Não",
                AutoSize = false,
                Size = new Size(ButtonWidth, ButtonHeight),
                Location = new Point(DialogWidth - Edge - ButtonWidth - ButtonWidth - 8, buttonTop),
                DialogResult = DialogResult.No
            };

            Style(no);
            panel.Controls.Add(no);
            CancelButton = no;
        }
        else
        {
            CancelButton = ok;
        }

        Controls.Add(panel);
    }

    /// <summary>Exibe um aviso em janela e aguarda o usuario fechar.</summary>
    public static void Alert(IWin32Window? owner, string message, NoticeKind kind,
        string title = AppConstants.AppName)
    {
        using var form = new NoticeForm(message, kind, title, confirm: false);
        Show(form, owner);
    }

    /// <summary>Exibe uma pergunta em janela e devolve true quando o usuario escolhe "Sim".</summary>
    public static bool Ask(IWin32Window? owner, string message, NoticeKind kind,
        string title = AppConstants.AppName)
    {
        using var form = new NoticeForm(message, kind, title, confirm: true);
        return Show(form, owner) == DialogResult.Yes;
    }

    private static DialogResult Show(NoticeForm form, IWin32Window? owner)
        => owner is null ? form.ShowDialog() : form.ShowDialog(owner);

    /// <summary>
    /// Quebra a mensagem em linhas que cabem na largura informada, respeitando os
    /// paragrafos que ja vem na string. As palavras sao medidas com a fonte real
    /// para nenhuma linha passar da area do texto.
    /// </summary>
    private static string Wrap(string message, Font font, int width)
    {
        var lines = new List<string>();

        foreach (var paragraph in message.Replace("\r\n", "\n").Split('\n'))
        {
            var current = string.Empty;

            foreach (var word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var candidate = current.Length == 0 ? word : current + " " + word;

                if (current.Length > 0 && TextRenderer.MeasureText(candidate, font).Width > width)
                {
                    lines.Add(current);
                    current = word;
                    continue;
                }

                current = candidate;
            }

            lines.Add(current);
        }

        return string.Join(Environment.NewLine, lines);
    }

    private static void Style(KryptonButton button)
    {
        button.StateCommon.Content.ShortText.Font = UiTheme.BodyFont;
        button.StateCommon.Content.ShortText.TextH = PaletteRelativeAlign.Center;
        button.StateCommon.Content.ShortText.TextV = PaletteRelativeAlign.Center;
    }

    private static string Glyph(NoticeKind kind) => kind switch
    {
        NoticeKind.Success => "\u2714",
        NoticeKind.Warning => "\u26A0",
        NoticeKind.Error => "\u2716",
        _ => "\u2139"
    };

    private static Color Tone(NoticeKind kind) => kind switch
    {
        NoticeKind.Success => UiTheme.Success,
        NoticeKind.Warning => Color.FromArgb(214, 124, 0),
        NoticeKind.Error => UiTheme.Danger,
        _ => UiTheme.Accent
    };
}
