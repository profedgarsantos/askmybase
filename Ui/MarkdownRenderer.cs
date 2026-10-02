using System.Drawing;
using System.Windows.Forms;

namespace AskMyBase.Ui;

/// <summary>
/// Desenha um texto em Markdown dentro de um <see cref="RichTextBox"/>: titulos,
/// listas, citacoes, negrito, italico, codigo e tabelas. Assim o conteudo gerado
/// pela IA aparece formatado, em vez de exibir os marcadores. E usado tanto pela
/// resposta da pergunta quanto pelo resumo da estrutura.
/// </summary>
internal static class MarkdownRenderer
{
    private static readonly Font ProseFont = new("Segoe UI", 9.5F);
    private static readonly Font CodeFont = new("Consolas", 9.5F);

    private static readonly Font[] HeadingFonts =
    {
        new("Segoe UI Semibold", 13F),
        new("Segoe UI Semibold", 11.5F),
        new("Segoe UI Semibold", 10.5F),
        new("Segoe UI Semibold", 9.5F)
    };

    /// <summary>Reaproveita as fontes usadas na renderizacao (evita criar uma por trecho).</summary>
    private static readonly Dictionary<(string Family, float Size, FontStyle Style), Font> FontCache = new();

    /// <summary>Mostra o Markdown interpretado no RichTextBox informado.</summary>
    public static void Render(RichTextBox target, string? markdown)
    {
        target.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(markdown))
            return;

        var lines = markdown!.Replace("\r\n", "\n").Split('\n');
        var inCode = false;

        foreach (var raw in lines)
        {
            var line = raw.TrimEnd();
            var trimmed = line.Trim();

            if (trimmed.StartsWith("```", StringComparison.Ordinal))
            {
                inCode = !inCode;
                continue;
            }

            if (inCode)
            {
                Append(target, "    " + line, CodeFont, target.ForeColor);
                NewLine(target);
                continue;
            }

            if (trimmed.Length == 0)
            {
                NewLine(target);
                continue;
            }

            if (trimmed is "---" or "***" or "___")
            {
                Append(target, new string('─', 50), ProseFont, UiTheme.Muted);
                NewLine(target);
                continue;
            }

            var level = 0;
            while (level < trimmed.Length && trimmed[level] == '#')
                level++;

            if (level is > 0 and <= 6 && level < trimmed.Length && trimmed[level] == ' ')
            {
                var heading = HeadingFonts[Math.Min(level, HeadingFonts.Length) - 1];
                AppendInline(target, trimmed[(level + 1)..], heading, UiTheme.Accent, bold: true);
                NewLine(target);
                continue;
            }

            if (trimmed.StartsWith("> ", StringComparison.Ordinal))
            {
                Append(target, "    ", ProseFont, UiTheme.Muted);
                AppendInline(target, trimmed[2..], ProseFont, UiTheme.Muted, italic: true);
                NewLine(target);
                continue;
            }

            if (trimmed.StartsWith("- ", StringComparison.Ordinal) ||
                trimmed.StartsWith("* ", StringComparison.Ordinal) ||
                trimmed.StartsWith("+ ", StringComparison.Ordinal))
            {
                Append(target, "  •  ", ProseFont, UiTheme.Accent);
                AppendInline(target, trimmed[2..], ProseFont, target.ForeColor);
                NewLine(target);
                continue;
            }

            if (trimmed.StartsWith('|') && trimmed.EndsWith('|'))
            {
                // Linha separadora de tabela (|---|---|) nao agrega nada na leitura.
                if (trimmed.Replace("|", string.Empty).Replace("-", string.Empty)
                    .Replace(":", string.Empty).Trim().Length == 0)
                    continue;

                var cells = trimmed.Trim('|').Split('|').Select(c => c.Trim());
                Append(target, "  " + string.Join("   ", cells), CodeFont, target.ForeColor);
                NewLine(target);
                continue;
            }

            AppendInline(target, trimmed, ProseFont, target.ForeColor);
            NewLine(target);
        }
    }

    /// <summary>Grava um trecho aplicando negrito, italico, codigo em linha e links.</summary>
    private static void AppendInline(RichTextBox target, string text, Font font, Color color,
        bool bold = false, bool italic = false)
    {
        var index = 0;

        while (index < text.Length)
        {
            if (TryReadDelimited(text, index, "**", out var inner, out var next) ||
                TryReadDelimited(text, index, "__", out inner, out next))
            {
                Append(target, inner, font, color, bold: true, italic: italic);
                index = next;
                continue;
            }

            if (TryReadDelimited(text, index, "`", out inner, out next))
            {
                Append(target, inner, CodeFont, color, bold: bold, italic: italic);
                index = next;
                continue;
            }

            if (TryReadDelimited(text, index, "*", out inner, out next))
            {
                Append(target, inner, font, color, bold: bold, italic: true);
                index = next;
                continue;
            }

            if (text[index] == '[' && text.IndexOf("](", index, StringComparison.Ordinal) is var labelEnd
                && labelEnd > index && text.IndexOf(')', labelEnd + 2) is var urlEnd && urlEnd > labelEnd)
            {
                Append(target, text[(index + 1)..labelEnd] + " (" + text[(labelEnd + 2)..urlEnd] + ")",
                    font, UiTheme.Accent, bold: bold, italic: italic);
                index = urlEnd + 1;
                continue;
            }

            var runStart = index;

            while (index < text.Length && text[index] is not ('*' or '_' or '`' or '['))
                index++;

            if (index == runStart)
            {
                // Marcador sem par (por exemplo um "*" ou "_" solto): grava como
                // texto comum e avanca um caractere para o laco nunca travar.
                Append(target, text[index].ToString(), font, color, bold, italic);
                index++;
            }
            else
            {
                Append(target, text[runStart..index], font, color, bold, italic);
            }
        }
    }

    /// <summary>Le um trecho entre dois marcadores iguais (por exemplo **negrito**).</summary>
    private static bool TryReadDelimited(string text, int start, string delimiter,
        out string inner, out int next)
    {
        inner = string.Empty;
        next = start;

        if (!text.AsSpan(start).StartsWith(delimiter, StringComparison.Ordinal))
            return false;

        var from = start + delimiter.Length;
        var end = text.IndexOf(delimiter, from, StringComparison.Ordinal);

        if (end <= from)
            return false;

        inner = text[from..end];
        next = end + delimiter.Length;
        return true;
    }

    private static void Append(RichTextBox target, string text, Font font, Color color,
        bool bold = false, bool italic = false)
    {
        if (string.IsNullOrEmpty(text))
            return;

        target.SelectionFont = ResolveFont(font, bold, italic);
        target.SelectionColor = color;
        target.AppendText(text);
    }

    private static void NewLine(RichTextBox target) => target.AppendText(Environment.NewLine);

    private static Font ResolveFont(Font baseFont, bool bold, bool italic)
    {
        var style = FontStyle.Regular;

        if (bold || baseFont.Bold)
            style |= FontStyle.Bold;

        if (italic || baseFont.Italic)
            style |= FontStyle.Italic;

        var key = (baseFont.FontFamily.Name, baseFont.Size, style);

        if (FontCache.TryGetValue(key, out var cached))
            return cached;

        var font = new Font(baseFont.FontFamily, baseFont.Size, style);
        FontCache[key] = font;

        return font;
    }
}
