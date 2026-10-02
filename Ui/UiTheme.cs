using AskMyBase.Core;
using AskMyBase.Ui.Forms;
using Krypton.Toolkit;
using Krypton.Navigator;

namespace AskMyBase.Ui;

/// <summary>
/// Tema e fabricas de controles Krypton usados por todas as telas.
/// Substitui o antigo tema Syncfusion: o visual vem do KryptonManager global.
/// </summary>
internal static class UiTheme
{
    public static readonly Font BodyFont = new("Segoe UI", 9F);
    public static readonly Font BoldFont = new("Segoe UI Semibold", 9F);
    public static readonly Font TitleFont = new("Segoe UI Semibold", 13F);
    public static readonly Font SubtitleFont = new("Segoe UI", 9F, FontStyle.Italic);
    public static readonly Font MonoFont = new("Consolas", 9.5F);

    public static readonly Color Accent = Color.FromArgb(0, 120, 212);
    public static readonly Color Muted = Color.FromArgb(96, 96, 96);
    public static readonly Color Success = Color.FromArgb(16, 124, 16);
    public static readonly Color Danger = Color.FromArgb(196, 43, 28);

    private static KryptonManager? _manager;

    /// <summary>Aplica o tema global do Krypton. Deve ser chamado antes de criar controles.</summary>
    public static void Initialize()
    {
        if (_manager is not null)
            return;

        _manager = new KryptonManager { GlobalPaletteMode = PaletteMode.Microsoft365Blue };
    }

    /// <summary>Paleta usada pelo tema global (exposta para a tela de administracao).</summary>
    public static PaletteMode PaletteMode => _manager?.GlobalPaletteMode ?? PaletteMode.Microsoft365Blue;

    public static void SwitchPalette(PaletteMode mode)
    {
        if (_manager is not null)
            _manager.GlobalPaletteMode = mode;
    }

    private static Icon? _appIcon;
    private static bool _appIconLoaded;

    /// <summary>Icone da aplicacao, aplicado a todas as janelas (ver AppForm).</summary>
    public static Icon? AppIcon
    {
        get
        {
            if (_appIconLoaded)
                return _appIcon;

            _appIconLoaded = true;

            using var stream = typeof(UiTheme).Assembly
                .GetManifestResourceStream("AskMyBase.microed.ico");

            if (stream is not null)
                _appIcon = new Icon(stream);

            return _appIcon;
        }
    }

    // ---------- Botoes ----------

    public static KryptonButton Button(string text, EventHandler? onClick = null, int width = 140)
    {
        var button = new KryptonButton
        {
            Text = text,
            AutoSize = false,
            Size = new Size(width, 30),
            Font = BodyFont,
            Margin = new Padding(0, 0, 6, 0)
        };

        if (onClick is not null)
            button.Click += onClick;

        return button;
    }

    // ---------- Grade de dados ----------

    public static KryptonDataGridView Grid(bool editable = false)
        => new()
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AllowUserToOrderColumns = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            ReadOnly = !editable,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            RowTemplate = { Height = 26 },
            Font = BodyFont,
            BackgroundColor = Color.White,
            EnableHeadersVisualStyles = false
        };

    public static KryptonDataGridViewTextBoxColumn TextColumn(string property, string header, int width)
        => new()
        {
            DataPropertyName = property,
            Name = property,
            HeaderText = header,
            Width = width,
            ReadOnly = true
        };

    public static KryptonDataGridViewCheckBoxColumn CheckColumn(string property, string header, int width, bool editable)
        => new()
        {
            DataPropertyName = property,
            Name = property,
            HeaderText = header,
            Width = width,
            ReadOnly = !editable,
            ThreeState = false
        };

    /// <summary>Item de dados da linha selecionada na grade.</summary>
    public static T? SelectedItem<T>(KryptonDataGridView grid) where T : class
        => grid.CurrentRow?.DataBoundItem as T;

    // ---------- Campos ----------

    public static KryptonTextBox TextBox(string? text = null, int width = 240, bool multiline = false)
        => new()
        {
            Font = BodyFont,
            Width = width,
            Multiline = multiline,
            Text = text ?? string.Empty
        };

    public static KryptonComboBox ComboBox(int width = 240)
    {
        var combo = new KryptonComboBox
        {
            Font = BodyFont,
            Width = width,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        return combo;
    }

    public static KryptonComboBox EditableComboBox(int width = 240)
        => new()
        {
            Font = BodyFont,
            Width = width,
            DropDownStyle = ComboBoxStyle.DropDown
        };

    public static KryptonCheckBox CheckBox(string text, bool isChecked = false, int width = 240)
        => new()
        {
            Text = text,
            Checked = isChecked,
            AutoSize = false,
            Width = width,
            Height = 24,
            Font = BodyFont
        };

    public static NumericUpDown Numeric(int width = 110, decimal min = 0, decimal max = 65535, decimal value = 0,
        decimal increment = 1)
        => new()
        {
            Width = width,
            Minimum = min,
            Maximum = max,
            Value = Math.Clamp(value, min, max),
            Increment = increment,
            Font = BodyFont
        };

    // ---------- Textos ----------

    public static KryptonLabel Caption(string text, int width = 150)
    {
        var label = NewLabel(text, BodyFont, Muted);
        label.AutoSize = false;
        label.Width = width;
        label.Height = 24;
        return label;
    }

    public static KryptonLabel Value(string text, int width = 240)
    {
        var label = NewLabel(text, BodyFont, Muted);
        label.AutoSize = false;
        label.Width = width;
        label.Height = 22;
        return label;
    }

    public static KryptonLabel Header(string text)
    {
        var label = NewLabel(text, TitleFont, Accent);
        label.AutoSize = false;
        label.Dock = DockStyle.Top;
        label.Height = 30;
        label.Padding = new Padding(2, 0, 0, 0);
        return label;
    }

    public static KryptonLabel Hint(string text)
    {
        var label = NewLabel(text, SubtitleFont, Muted);
        label.AutoSize = false;
        label.Dock = DockStyle.Top;
        label.Height = 24;
        label.Padding = new Padding(2, 0, 0, 0);
        return label;
    }

    public static KryptonLabel Note(string text)
    {
        var label = NewLabel(text, SubtitleFont, Muted);
        label.AutoSize = true;
        return label;
    }

    public static KryptonLabel SectionTitle(string text)
    {
        var label = NewLabel(text, BoldFont, Accent);
        label.AutoSize = true;
        label.Margin = new Padding(0, 10, 0, 4);
        return label;
    }

    private static KryptonLabel NewLabel(string text, Font font, Color color)
    {
        var label = new KryptonLabel
        {
            Text = text,
            Font = font
        };

        label.StateCommon.ShortText.Font = font;
        label.StateCommon.ShortText.Color1 = color;
        label.StateCommon.ShortText.TextH = PaletteRelativeAlign.Near;
        label.StateCommon.ShortText.TextV = PaletteRelativeAlign.Center;
        return label;
    }

    // ---------- Banner ----------

    /// <summary>Botao de navegacao global usado na faixa superior da tela inicial.</summary>
    public static KryptonButton BannerButton(string text, EventHandler? onClick, int width)
    {
        var button = new KryptonButton
        {
            Text = text,
            AutoSize = false,
            Size = new Size(width, 28),
            ButtonStyle = ButtonStyle.Standalone,
            TabStop = false
        };

        button.StateCommon.Content.ShortText.Font = BodyFont;
        button.StateCommon.Content.ShortText.TextH = PaletteRelativeAlign.Center;
        button.StateCommon.Content.ShortText.TextV = PaletteRelativeAlign.Center;

        if (onClick is not null)
            button.Click += onClick;

        return button;
    }

    /// <summary>
    /// Preenche a faixa superior no modelo do MicroedCB: titulo e subtitulo a esquerda.
    /// Os botoes de navegacao global (opcionais, informados como pares texto/acao) ficam
    /// alinhados a direita e sao usados apenas na tela inicial.
    /// O painel e criado pelo designer (InitializeComponent) e preenchido aqui, porque o
    /// designer de Windows Forms nao consegue processar chamadas com tuplas.
    /// </summary>
    public static void FillBanner(KryptonPanel panel, string title, string subtitle,
        params (string Text, EventHandler? Handler)[] buttons)
    {
        const int gap = 8;
        var widths = buttons.Select(b => Math.Max(110, (b.Text?.Length ?? 0) * 8 + 30)).ToArray();

        var titleLabel = NewLabel(title, TitleFont, Accent);
        titleLabel.AutoSize = false;
        titleLabel.SetBounds(20, 10, 620, 26);

        var subtitleLabel = NewLabel(subtitle, SubtitleFont, Muted);
        subtitleLabel.AutoSize = false;
        subtitleLabel.SetBounds(22, 36, 720, 20);

        panel.Controls.Add(titleLabel);
        panel.Controls.Add(subtitleLabel);

        var created = new KryptonButton[buttons.Length];

        for (var i = 0; i < buttons.Length; i++)
        {
            var button = BannerButton(buttons[i].Text, buttons[i].Handler, widths[i]);
            button.Location = new Point(0, 18);
            panel.Controls.Add(button);
            created[i] = button;
        }

        // Recalcula o posicionamento a cada redimensionamento. Os rotulos sao
        // adicionados antes dos botoes e ficariam por cima deles; por isso os
        // botoes voltam para a frente e o texto para antes da area dos botoes.
        void Reflow()
        {
            var total = widths.Sum() + gap * Math.Max(0, buttons.Length - 1);
            var x = panel.Width - 20 - total;
            var available = buttons.Length > 0 ? x - 22 - 12 : panel.Width - 34;
            var textWidth = Math.Max(200, available);

            AppPaths.Log($"[banner] panel={panel.Width}x{panel.Height} start={x} total={total}");

            for (var i = 0; i < created.Length; i++)
            {
                created[i].Location = new Point(x, 18);
                created[i].BringToFront();
                x += widths[i] + gap;
            }

            titleLabel.Width = Math.Min(620, textWidth);
            subtitleLabel.Width = Math.Min(720, textWidth);
        }

        panel.SizeChanged += (_, _) => Reflow();
        Reflow();
    }

    // ---------- Contêineres ----------

    /// <summary>Grupo Krypton com o conteudo dentro.</summary>
    public static KryptonGroupBox Group(string title, Control content)
    {
        var group = new KryptonGroupBox
        {
            Text = title,
            Dock = DockStyle.Fill,
            Font = BodyFont,
            Padding = new Padding(8),
            Margin = new Padding(0, 2, 0, 2)
        };

        content.Dock = DockStyle.Fill;
        group.Panel.Controls.Add(content);
        return group;
    }

    // ---------- Mensagens ----------

    private static WaitForm? _wait;

    /// <summary>
    /// Publica uma mensagem que tambem aparece na barra de status. As mensagens de
    /// progresso (cinza) atualizam a janela de espera; os avisos (sucesso/erro)
    /// abrem uma janela propria, para nao ficarem apenas no rodape.
    /// </summary>
    public static void Notice(IWin32Window? owner, string message, Color color)
    {
        if (color == Muted)
        {
            UpdateWait(message);
            return;
        }

        EndWait();
        NoticeForm.Alert(owner, message, KindOf(color));
    }

    /// <summary>Abre a janela de espera (wait) sobre a janela informada.</summary>
    public static void BeginWait(IWin32Window? owner, string message)
    {
        if (owner is not Control control || !control.IsHandleCreated)
            return;

        if (_wait is null || _wait.IsDisposed)
            _wait = new WaitForm();

        if (!_wait.Visible)
            _wait.Show(control);

        _wait.Report(message);
        _wait.Update();

        // Processa as mensagens pendentes para que a janela de espera seja DESENHADA
        // antes de a operacao comecar. Sem isso ela so aparecia depois que a thread
        // da interface fosse liberada (ou seja, quando o trabalho ja tinha terminado).
        Application.DoEvents();
    }

    /// <summary>
    /// Executa um trabalho demorado em segundo plano, mostrando a janela de espera
    /// desde o inicio. O trabalho roda fora da thread da interface; ao terminar, o
    /// controle volta para a thread da interface (o resultado e descartado).
    /// </summary>
    public static async Task RunBusyAsync(IWin32Window? owner, string message, Action work)
    {
        BeginWait(owner, message);

        try
        {
            await Task.Run(work).ConfigureAwait(true);
        }
        finally
        {
            EndWait();
        }
    }

    /// <summary>Igual a <see cref="RunBusyAsync(IWin32Window?, string, Action)"/>, devolvendo o resultado.</summary>
    public static async Task<T> RunBusyAsync<T>(IWin32Window? owner, string message, Func<T> work)
    {
        BeginWait(owner, message);

        try
        {
            return await Task.Run(work).ConfigureAwait(true);
        }
        finally
        {
            EndWait();
        }
    }

    /// <summary>Atualiza o texto da janela de espera, quando ela estiver aberta.</summary>
    public static void UpdateWait(string message)
    {
        if (_wait is not { IsDisposed: false, Visible: true })
            return;

        _wait.Report(message);
        _wait.Update();
    }

    /// <summary>Fecha a janela de espera.</summary>
    public static void EndWait()
    {
        if (_wait is { IsDisposed: false, Visible: true })
            _wait.Hide();
    }

    private static NoticeKind KindOf(Color color)
        => color == Success ? NoticeKind.Success
            : color == Danger ? NoticeKind.Error
            : NoticeKind.Info;

    public static void Info(IWin32Window? owner, string message, string title = AppConstants.AppName)
        => NoticeForm.Alert(owner, message, NoticeKind.Info, title);

    public static void Warn(IWin32Window? owner, string message, string title = AppConstants.AppName)
        => NoticeForm.Alert(owner, message, NoticeKind.Warning, title);

    public static void Error(IWin32Window? owner, string message, string title = AppConstants.AppName)
        => NoticeForm.Alert(owner, message, NoticeKind.Error, title);

    public static bool Confirm(IWin32Window? owner, string message, string title = AppConstants.AppName)
        => NoticeForm.Ask(owner, message, NoticeKind.Warning, title);
}
