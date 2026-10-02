using System.Text;
using System.Text.RegularExpressions;
using AskMyBase.Models;
using AskMyBase.Services.Database;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace AskMyBase.Services;

/// <summary>
/// Monta o PDF de uma pergunta respondida. O cabecalho leva o logo e o nome da
/// empresa (configurados em Administração e guardados pela <see cref="CompanyService"/>);
/// abaixo vem a pergunta e o resultado. Sem logo cadastrado, imprime apenas o nome.
/// </summary>
public sealed class ReportPdfService
{
    private static readonly XUnit MarginX = XUnit.FromMillimeter(20);
    private static readonly XUnit MarginTop = XUnit.FromMillimeter(15);
    private static readonly XUnit MarginBottom = XUnit.FromMillimeter(18);
    private static readonly XUnit LogoBoxWidth = XUnit.FromMillimeter(45);
    private static readonly XUnit LogoBoxHeight = XUnit.FromMillimeter(18);
    private static readonly XColor Accent = XColor.FromArgb(31, 78, 121);
    private static readonly XColor Muted = XColor.FromArgb(110, 110, 110);

    /// <summary>Preenchimento interno de cada celula da tabela, em pontos.</summary>
    private const double CellPadding = 3.0;

    private readonly CompanyInfo _company;
    private readonly string _fontFamily;

    private PdfDocument _document = null!;
    private XGraphics _gfx = null!;
    private XImage? _logoImage;
    private XFont _titleFont = null!;
    private XFont _sectionFont = null!;
    private XFont _bodyFont = null!;
    private XFont _metaFont = null!;
    private XFont _tableFont = null!;
    private XFont _tableHeaderFont = null!;
    private double _left;
    private double _right;
    private double _bottom;
    private double _y;

    public ReportPdfService(CompanyInfo company)
    {
        _company = company;
        _fontFamily = ResolveFontFamily();
    }

    /// <summary>
    /// Gera o PDF de uma pergunta respondida. O cabecalho traz a conexao e o banco
    /// de dados de origem, seguido da pergunta e do resultado.
    /// </summary>
    public string Build(AnalysisQuestion question, ConnectionProfile connection, string filePath, QueryResult? data = null)
    {
        Initialize(question.Name);
        StartPage(first: true);
        DrawFirstPageHeader();
        DrawMetadata(connection, question.LastRunUtc);

        DrawSection("Pergunta", question.Text);
        DrawSection("Resultado", question.Answer);

        // Tabela com as linhas retornadas pela consulta (quando houver dados).
        if (data is { Ok: true } && data.Rows.Count > 0)
            DrawDataTable(data);

        return Finish(filePath);
    }

    /// <summary>
    /// Gera o PDF do resumo da estrutura da conexao (tela Estrutura), com a mesma
    /// identificacao de conexao e banco de dados no cabecalho.
    /// </summary>
    public string BuildSchema(ConnectionProfile connection, string filePath)
    {
        Initialize($"Estrutura — {connection.Name}");
        StartPage(first: true);
        DrawFirstPageHeader();
        DrawMetadata(connection, connection.SchemaSummaryUtc);

        DrawSection("Resumo da estrutura", connection.SchemaSummary);

        return Finish(filePath);
    }

    private void Initialize(string title)
    {
        _document = new PdfDocument();
        _document.Info.Title = title;
        _document.Info.Author = _company.Name;
        _document.Info.Creator = "AskMyBase";

        _titleFont = new XFont(_fontFamily, 16, XFontStyleEx.Bold);
        _sectionFont = new XFont(_fontFamily, 12, XFontStyleEx.Bold);
        _bodyFont = new XFont(_fontFamily, 10.5, XFontStyleEx.Regular);
        _metaFont = new XFont(_fontFamily, 8, XFontStyleEx.Regular);
        _tableFont = new XFont(_fontFamily, 8.5, XFontStyleEx.Regular);
        _tableHeaderFont = new XFont(_fontFamily, 8.5, XFontStyleEx.Bold);
    }

    private string Finish(string filePath)
    {
        // Fecha o desenho da ultima pagina antes de carimbar o rodape em todas elas.
        _gfx.Dispose();

        DrawFooters(DateTime.Now);

        _document.Save(filePath);
        _document.Dispose();

        // O logo so pode ser liberado depois que o documento foi gravado.
        _logoImage?.Dispose();
        _logoImage = null;

        return filePath;
    }

    // ---------------- Paginas ----------------

    private void StartPage(bool first)
    {
        var page = _document.AddPage();
        page.Size = PageSize.A4;

        _gfx?.Dispose();
        _gfx = XGraphics.FromPdfPage(page);

        _left = MarginX.Point;
        _right = page.Width.Point - MarginX.Point;
        _bottom = page.Height.Point - MarginBottom.Point;
        _y = MarginTop.Point;

        if (!first)
            DrawRunningHeader();
    }

    private void EnsureSpace(double height)
    {
        if (_y + height > _bottom)
            StartPage(first: false);
    }

    private void DrawFooters(DateTime generatedAt)
    {
        var total = _document.PageCount;

        for (var index = 0; index < total; index++)
        {
            var page = _document.Pages[index];
            using var gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);

            var y = page.Height.Point - XUnit.FromMillimeter(11).Point;
            var rect = new XRect(MarginX.Point, y, page.Width.Point - MarginX.Point * 2, 12);
            var text = $"{generatedAt:dd/MM/yyyy HH:mm}   •   Página {index + 1} de {total}";

            gfx.DrawString(text, _metaFont, XBrushes.Gray, rect, XStringFormats.TopRight);
        }
    }

    // ---------------- Cabecalho ----------------

    private void DrawFirstPageHeader()
    {
        var name = _company.Name.Trim();
        var nameSize = name.Length > 0 ? _gfx.MeasureString(name, _titleFont) : new XSize(0, 0);

        var hasLogo = _company.HasLogo;
        double logoWidth = 0;
        double logoHeight = 0;

        if (hasLogo)
        {
            _logoImage = XImage.FromFile(_company.LogoPath!);

            var factor = Math.Min(LogoBoxWidth.Point / _logoImage.PointWidth, LogoBoxHeight.Point / _logoImage.PointHeight);
            logoWidth = _logoImage.PointWidth * factor;
            logoHeight = _logoImage.PointHeight * factor;

            _gfx.DrawImage(_logoImage, _left, _y, logoWidth, logoHeight);
        }

        var headerHeight = Math.Max(logoHeight, nameSize.Height);

        if (name.Length > 0)
        {
            var textLeft = hasLogo ? _left + logoWidth + XUnit.FromMillimeter(6).Point : _left;
            var rect = new XRect(textLeft, _y, _right - textLeft, headerHeight);

            _gfx.DrawString(name, _titleFont, new XSolidBrush(Accent), rect, XStringFormats.CenterLeft);
        }

        _y += headerHeight + XUnit.FromMillimeter(4).Point;

        _gfx.DrawLine(new XPen(Accent, 1.2), _left, _y, _right, _y);
        _y += XUnit.FromMillimeter(6).Point;
    }

    /// <summary>
    /// Faixa com a origem do relatorio: conexao, banco de dados, tipo e servidor.
    /// Deixa explicito sobre qual banco o PDF foi gerado.
    /// </summary>
    private void DrawMetadata(ConnectionProfile connection, DateTime? dataFromUtc)
    {
        var spacing = XUnit.FromMillimeter(4).Point;
        var labelWidth = XUnit.FromMillimeter(30).Point;
        var lineHeight = _metaFont.Height + 2;

        var rows = new List<(string Label, string Value)>
        {
            ("Conexão", connection.Name),
            ("Banco de dados", connection.DatabasesDisplay),
            ("Tipo", DatabaseKindInfo.Display(connection.Kind)),
            ("Servidor", connection.Target)
        };

        if (dataFromUtc is not null)
            rows.Add(("Dados de", dataFromUtc.Value.ToLocalTime().ToString("dd/MM/yyyy HH:mm")));

        var boxHeight = rows.Count * lineHeight + spacing;

        EnsureSpace(boxHeight + spacing);

        var boxTop = _y;
        _gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(244, 246, 249)),
            _left, boxTop, _right - _left, boxHeight);

        var y = boxTop + spacing / 2;

        foreach (var (label, value) in rows)
        {
            _gfx.DrawString(label, _metaFont, new XSolidBrush(Accent),
                new XRect(_left + spacing, y, labelWidth, lineHeight), XStringFormats.CenterLeft);

            _gfx.DrawString(value, _metaFont, XBrushes.Black,
                new XRect(_left + spacing + labelWidth, y, _right - _left - labelWidth - spacing * 2, lineHeight),
                XStringFormats.CenterLeft);

            y += lineHeight;
        }

        _y = boxTop + boxHeight + spacing;
    }

    private void DrawRunningHeader()
    {
        var name = _company.Name.Trim();

        if (name.Length > 0)
        {
            _gfx.DrawString(name, _metaFont, new XSolidBrush(Muted),
                new XRect(_left, _y, _right - _left, _metaFont.Height), XStringFormats.TopLeft);

            _y += _metaFont.Height;
        }

        _y += XUnit.FromMillimeter(1).Point;
        _gfx.DrawLine(new XPen(XColor.FromArgb(200, 200, 200), 0.5), _left, _y, _right, _y);
        _y += XUnit.FromMillimeter(5).Point;
    }

    // ---------------- Conteudo ----------------

    private void DrawSection(string title, string? body)
    {
        var spacing = XUnit.FromMillimeter(5).Point;

        EnsureSpace(_sectionFont.Height + spacing * 2);

        _y += spacing;
        _gfx.DrawString(title, _sectionFont, new XSolidBrush(Accent),
            new XRect(_left, _y, _right - _left, _sectionFont.Height), XStringFormats.TopLeft);
        _y += _sectionFont.Height + XUnit.FromMillimeter(2).Point;

        DrawParagraph(ToPlainText(body));
    }

    private void DrawParagraph(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            DrawWrapped("(não informado)", _bodyFont, new XSolidBrush(Muted));
            return;
        }

        foreach (var raw in text.Split('\n'))
        {
            var line = raw.TrimEnd();

            if (line.Length == 0)
            {
                _y += _bodyFont.Height * 0.5;
                continue;
            }

            if (line.TrimStart().StartsWith("- ", StringComparison.Ordinal))
            {
                DrawListItem(line.TrimStart()[2..].Trim(), XUnit.FromMillimeter(4).Point);
                continue;
            }

            DrawWrapped(line, _bodyFont, XBrushes.Black);
        }
    }

    private void DrawListItem(string text, double indent)
    {
        var lineHeight = _bodyFont.Height + 1.5;
        var maxWidth = _right - _left - indent;
        var pieces = Wrap(text, _bodyFont, maxWidth);
        var first = true;

        foreach (var piece in pieces)
        {
            EnsureSpace(lineHeight);

            if (first)
            {
                _gfx.DrawString("•", _bodyFont, new XSolidBrush(Accent),
                    new XRect(_left, _y, indent, _bodyFont.Height), XStringFormats.TopLeft);
                first = false;
            }

            _gfx.DrawString(piece, _bodyFont, XBrushes.Black,
                new XRect(_left + indent, _y, maxWidth, _bodyFont.Height), XStringFormats.TopLeft);

            _y += lineHeight;
        }
    }

    // ---------------- Tabela de dados ----------------

    /// <summary>Desenha as linhas retornadas pela consulta em formato de tabela.</summary>
    private void DrawDataTable(QueryResult data)
    {
        var spacing = XUnit.FromMillimeter(5).Point;

        // O titulo e o cabecalho precisam caber juntos na mesma pagina.
        EnsureSpace(_sectionFont.Height + spacing);

        _y += spacing;
        var title = data.Truncated
            ? $"Dados da consulta ({data.Rows.Count} linha(s) — resultado parcial)"
            : $"Dados da consulta ({data.Rows.Count} linha(s))";

        _gfx.DrawString(title, _sectionFont, new XSolidBrush(Accent),
            new XRect(_left, _y, _right - _left, _sectionFont.Height), XStringFormats.TopLeft);
        _y += _sectionFont.Height + XUnit.FromMillimeter(2).Point;

        var widths = MeasureColumns(data);

        DrawHeaderRow(data.Columns, widths);

        foreach (var row in data.Rows)
        {
            var cells = new string[data.Columns.Length];

            for (var c = 0; c < cells.Length; c++)
                cells[c] = c < row.Length ? CleanCell(row[c]) : string.Empty;

            var height = RowHeight(cells, widths, _tableFont);

            if (_y + height > _bottom)
            {
                // Nova pagina: repete o cabecalho da tabela no topo.
                StartPage(first: false);
                DrawHeaderRow(data.Columns, widths);
            }

            DrawCells(cells, widths, _tableFont, XBrushes.Black, height, shaded: false);
        }
    }

    /// <summary>Calcula a largura de cada coluna (pela maior celula) e ajusta para preencher a pagina.</summary>
    private double[] MeasureColumns(QueryResult data)
    {
        var available = _right - _left;
        var maxColumn = available * 0.6;
        var widths = new double[data.Columns.Length];

        for (var c = 0; c < data.Columns.Length; c++)
        {
            var width = _gfx.MeasureString(data.Columns[c] ?? string.Empty, _tableHeaderFont).Width;

            foreach (var row in data.Rows)
            {
                if (c >= row.Length)
                    continue;

                var cellWidth = _gfx.MeasureString(CleanCell(row[c]), _tableFont).Width;

                if (cellWidth > width)
                    width = cellWidth;
            }

            widths[c] = Math.Min(width + CellPadding * 2, maxColumn);
        }

        var total = widths.Sum();

        if (total > 0)
        {
            // Distribui o espaco disponivel proporcionalmente, sem sobras nem estouro.
            var scale = available / total;

            for (var c = 0; c < widths.Length; c++)
                widths[c] = Math.Max(widths[c] * scale, CellPadding * 4);
        }

        return widths;
    }

    private void DrawHeaderRow(string[] columns, double[] widths)
    {
        var height = RowHeight(columns, widths, _tableHeaderFont);

        EnsureSpace(height);
        DrawCells(columns, widths, _tableHeaderFont, new XSolidBrush(Accent), height, shaded: true);
    }

    private void DrawCells(string[] cells, double[] widths, XFont font, XBrush brush, double height, bool shaded)
    {
        var total = widths.Sum();

        if (shaded)
            _gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(238, 242, 247)), _left, _y, total, height);

        var x = _left;

        for (var c = 0; c < widths.Length; c++)
        {
            var text = c < cells.Length ? cells[c] ?? string.Empty : string.Empty;
            var maxWidth = widths[c] - CellPadding * 2;
            var lines = Wrap(text, font, maxWidth);
            var lineY = _y + CellPadding;

            foreach (var line in lines)
            {
                _gfx.DrawString(line, font, brush,
                    new XRect(x + CellPadding, lineY, maxWidth, font.Height), XStringFormats.TopLeft);
                lineY += font.Height + 1;
            }

            x += widths[c];
        }

        DrawGrid(widths, height);
        _y += height;
    }

    private void DrawGrid(double[] widths, double height)
    {
        var pen = new XPen(XColor.FromArgb(205, 205, 205), 0.5);
        var total = widths.Sum();
        var x = _left;

        foreach (var width in widths)
        {
            _gfx.DrawLine(pen, x, _y, x, _y + height);
            x += width;
        }

        _gfx.DrawLine(pen, _left, _y, _left + total, _y);
        _gfx.DrawLine(pen, _left, _y + height, _left + total, _y + height);
    }

    /// <summary>Altura necessaria para a linha, considerando a celula que ocupa mais linhas.</summary>
    private double RowHeight(string[] cells, double[] widths, XFont font)
    {
        var lines = 1;

        for (var c = 0; c < widths.Length && c < cells.Length; c++)
        {
            var count = Wrap(cells[c] ?? string.Empty, font, widths[c] - CellPadding * 2).Count;

            if (count > lines)
                lines = count;
        }

        return lines * (font.Height + 1) + CellPadding * 2;
    }

    /// <summary>Normaliza o valor da celula para uma unica linha de texto.</summary>
    private static string CleanCell(string? value)
        => string.IsNullOrEmpty(value)
            ? "NULL"
            : value.Replace("\r", " ").Replace("\n", " ").Trim();

    private void DrawWrapped(string text, XFont font, XBrush brush)
    {
        var maxWidth = _right - _left;
        var lineHeight = font.Height + 1.5;

        foreach (var piece in Wrap(text, font, maxWidth))
        {
            EnsureSpace(lineHeight);
            _gfx.DrawString(piece, font, brush,
                new XRect(_left, _y, maxWidth, font.Height), XStringFormats.TopLeft);
            _y += lineHeight;
        }
    }

    /// <summary>Quebra o texto em linhas que cabem na largura informada.</summary>
    private List<string> Wrap(string text, XFont font, double maxWidth)
    {
        var lines = new List<string>();
        var current = new StringBuilder();

        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var candidate = current.Length == 0 ? word : current + " " + word;

            if (_gfx.MeasureString(candidate, font).Width <= maxWidth)
            {
                current.Clear();
                current.Append(candidate);
                continue;
            }

            if (current.Length > 0)
            {
                lines.Add(current.ToString());
                current.Clear();
            }

            if (_gfx.MeasureString(word, font).Width <= maxWidth)
            {
                current.Append(word);
                continue;
            }

            // Palavra maior que a linha (URL, por exemplo): quebra por caractere.
            var chunk = new StringBuilder();

            foreach (var character in word)
            {
                if (chunk.Length > 0 && _gfx.MeasureString(chunk.ToString() + character, font).Width > maxWidth)
                {
                    lines.Add(chunk.ToString());
                    chunk.Clear();
                }

                chunk.Append(character);
            }

            current.Append(chunk);
        }

        if (current.Length > 0)
            lines.Add(current.ToString());

        if (lines.Count == 0)
            lines.Add(string.Empty);

        return lines;
    }

    // ---------------- Apoio ----------------

    /// <summary>Remove as marcacoes de Markdown para o texto impresso ficar limpo.</summary>
    private static string ToPlainText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var value = text.Replace("\r\n", "\n").Replace('\r', '\n');

        value = Regex.Replace(value, @"\*\*(.+?)\*\*", "$1", RegexOptions.Singleline);
        value = Regex.Replace(value, @"__(.+?)__", "$1", RegexOptions.Singleline);
        value = Regex.Replace(value, @"`([^`]*)`", "$1");
        value = Regex.Replace(value, @"\[([^\]]+)\]\(([^)]+)\)", "$1 ($2)");
        value = Regex.Replace(value, @"(?m)^\s{0,3}#{1,6}\s*", string.Empty);
        value = Regex.Replace(value, @"(?m)^(\s*)[-*+]\s+", "$1- ");
        value = Regex.Replace(value, @"(?m)^(\s*)[-=|:\s]{3,}$", string.Empty);
        value = value.Replace("**", string.Empty).Replace("__", string.Empty);

        return value.Trim();
    }

    /// <summary>Escolhe uma familia de fonte instalada no Windows.</summary>
    private static string ResolveFontFamily()
    {
        foreach (var family in new[] { "Segoe UI", "Calibri", "Arial" })
        {
            try
            {
                using var font = new System.Drawing.FontFamily(family);
                return family;
            }
            catch (ArgumentException)
            {
                // Familia ausente: tenta a proxima.
            }
        }

        return "Arial";
    }
}
