using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BloodBankMS;

/// <summary>Central design tokens (colours + fonts) for the whole application.</summary>
public static class Theme
{
    static Color H(string hex) => ColorTranslator.FromHtml(hex);

    // brand
    public static readonly Color Primary = H("#C81E3C");
    public static readonly Color PrimaryDark = H("#8E1026");
    public static readonly Color PrimarySoft = H("#FCE7EB");
    public static readonly Color PrimaryLight = H("#F7A8B8");

    // dark navigation
    public static readonly Color Sidebar = H("#1B1216");
    public static readonly Color SidebarHover = H("#2B1B21");
    public static readonly Color SidebarText = H("#E6D8DD");
    public static readonly Color SidebarMuted = H("#9A8089");

    // surfaces
    public static readonly Color Bg = H("#F7F4F5");
    public static readonly Color Surface = Color.White;
    public static readonly Color SurfaceAlt = H("#FBF9FA");
    public static readonly Color Border = H("#EDE4E7");
    public static readonly Color Text = H("#101828");
    public static readonly Color Muted = H("#667085");

    // states
    public static readonly Color Success = H("#12A150");
    public static readonly Color SuccessDark = H("#0B7A3B");
    public static readonly Color SuccessSoft = H("#E7F8EE");
    public static readonly Color Warning = H("#D97706");
    public static readonly Color WarningSoft = H("#FEF3C7");
    public static readonly Color Danger = H("#DC2626");
    public static readonly Color DangerSoft = H("#FEE4E2");
    public static readonly Color Info = H("#2563EB");
    public static readonly Color InfoDark = H("#1D4ED8");
    public static readonly Color InfoSoft = H("#E8F0FE");
    public static readonly Color Neutral = H("#6B7280");
    public static readonly Color NeutralDark = H("#4B5563");
    public static readonly Color NeutralSoft = H("#F2F4F7");

    // typography
    public static readonly Font Body = new("Segoe UI", 10f);
    public static readonly Font Small = new("Segoe UI", 9f);
    public static readonly Font SmallBold = new("Segoe UI Semibold", 9f);
    public static readonly Font Bold = new("Segoe UI Semibold", 10f);
    public static readonly Font H1 = new("Segoe UI Semibold", 22f);
    public static readonly Font H2 = new("Segoe UI Semibold", 14f);
    public static readonly Font H3 = new("Segoe UI Semibold", 11.5f);
    public static readonly Font Big = new("Segoe UI Semibold", 26f);
    public static readonly Font Stat = new("Segoe UI Semibold", 20f);
    public static readonly Font Giant = new("Segoe UI Semibold", 32f);
}

public static class UI
{
    public static readonly string[] Groups = { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };

    /// <summary>Medical conditions that disqualify a person from donating blood.</summary>
    public static readonly string[] Diseases =
    {
        "None", "Hepatitis B", "Hepatitis C", "HIV / AIDS", "Diabetes (insulin)",
        "Heart disease", "Cancer", "Kidney disease", "Severe anemia",
        "Malaria (last 3 months)", "Tuberculosis", "Other condition"
    };

    // ---------- DPI-safe sizing ----------
    public static readonly float Scale = ComputeScale();

    static float ComputeScale()
    {
        try
        {
            using var g = Graphics.FromHwnd(IntPtr.Zero);
            return Math.Max(1f, g.DpiX / 96f);
        }
        catch { return 1f; }
    }

    public static int Px(int v) => (int)Math.Round(v * Scale);
    public static Size Sz(int w, int h) => new(Px(w), Px(h));
    public static Point Pt(int x, int y) => new(Px(x), Px(y));
    public static Padding Pad(int all) => new(Px(all));
    public static Padding Pad(int l, int t, int r, int b) => new(Px(l), Px(t), Px(r), Px(b));

    public static bool InDesignMode => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    public static GraphicsPath Round(RectangleF r, float radius)
    {
        float d = Math.Max(1f, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    // ---------- small factories ----------
    public static Label Lbl(string text, Font font = null, Color? color = null) => new()
    {
        Text = text, AutoSize = true, Font = font ?? Theme.Body, ForeColor = color ?? Theme.Text,
        BackColor = Color.Transparent
    };

    public static TextBox Txt(string placeholder = "", bool password = false) => new()
    {
        Font = Theme.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White,
        PlaceholderText = placeholder, UseSystemPasswordChar = password, Margin = Padding.Empty
    };

    public static ComboBox Combo(params string[] items)
    {
        var c = new ComboBox
        {
            Font = Theme.Body, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Standard,
            BackColor = Color.White, IntegralHeight = false, MaxDropDownItems = 10
        };
        c.Items.AddRange(items);
        if (items.Length > 0) c.SelectedIndex = 0;
        return c;
    }

    public static NumericUpDown Num(int min, int max, int value) => new()
    {
        Font = Theme.Body, Minimum = min, Maximum = max, Value = Math.Clamp(value, min, max),
        BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, TextAlign = HorizontalAlignment.Left
    };

    /// <summary>When true, dialogs are written to the console instead of blocking (used by automated smoke tests).</summary>
    public static bool Silent { get; set; }

    public static void Info(string m)
    {
        if (Silent) { Console.WriteLine("[info] " + m); return; }
        MessageBox.Show(m, "Blood Bank", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static void Warn(string m)
    {
        if (Silent) { Console.WriteLine("[warn] " + m); return; }
        MessageBox.Show(m, "Blood Bank", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void Error(string m)
    {
        if (Silent) { Console.WriteLine("[error] " + m); return; }
        MessageBox.Show(m, "Blood Bank", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static bool Ask(string m)
    {
        if (Silent) { Console.WriteLine("[ask->yes] " + m); return true; }
        return MessageBox.Show(m, "Please confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    public static bool IsPhone(string s) => Regex.IsMatch(s ?? "", @"^\+?[0-9\s\-]{10,15}$");

    public static string Initials(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "A";
        var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => "A",
            1 => parts[0][..1].ToUpperInvariant(),
            _ => (parts[0][..1] + parts[^1][..1]).ToUpperInvariant()
        };
    }

    // ---------- grid styling ----------
    public static void StyleGrid(DataGridView g)
    {
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.None;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = Px(46);
        g.RowHeadersVisible = false;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.AllowUserToOrderColumns = true;
        g.ReadOnly = true;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.MultiSelect = false;
        g.ScrollBars = ScrollBars.Both;
        g.RowTemplate.Height = Px(44);
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Theme.Border;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

        var hs = g.ColumnHeadersDefaultCellStyle;
        hs.BackColor = Color.FromArgb(250, 248, 249);
        hs.ForeColor = Theme.Muted;
        hs.Font = Theme.SmallBold;
        hs.SelectionBackColor = hs.BackColor;
        hs.SelectionForeColor = hs.ForeColor;
        hs.Padding = Pad(10, 0, 10, 0);
        hs.Alignment = DataGridViewContentAlignment.MiddleLeft;
        hs.WrapMode = DataGridViewTriState.True;

        var ds = g.DefaultCellStyle;
        ds.Font = Theme.Body;
        ds.ForeColor = Theme.Text;
        ds.BackColor = Color.White;
        ds.SelectionBackColor = Color.FromArgb(253, 236, 239);
        ds.SelectionForeColor = Theme.Text;
        ds.Padding = Pad(10, 0, 10, 0);
        ds.Alignment = DataGridViewContentAlignment.MiddleLeft;
        ds.WrapMode = DataGridViewTriState.False;

        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 251, 251);
        g.AlternatingRowsDefaultCellStyle.SelectionBackColor = ds.SelectionBackColor;
        g.AlternatingRowsDefaultCellStyle.SelectionForeColor = Theme.Text;

        g.DataError += (s, e) => e.ThrowException = false;
        g.CellPainting += PaintPills;
        g.SizeChanged += (s, e) => FitGrid(g);

        // smoother scrolling / painting
        try
        {
            typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(g, true);
        }
        catch { /* ignored */ }
    }

    /// <summary>
    /// Sizes every visible column to its content, then shares any leftover width between columns
    /// so that no column is ever clipped (a horizontal scrollbar appears only when needed).
    /// </summary>
    public static void FitGrid(DataGridView g)
    {
        if (g == null || g.IsDisposed || g.Columns.Count == 0) return;
        if (g.AutoSizeColumnsMode == DataGridViewAutoSizeColumnsMode.Fill) return;
        if (g.Tag is string s && s == "fitting") return;
        g.Tag = "fitting";
        try
        {
            var cols = g.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
            if (cols.Count == 0) return;

            int avail = g.ClientSize.Width - (g.RowHeadersVisible ? g.RowHeadersWidth : 0) - Px(4);
            if (avail < Px(80)) return;

            var widths = new List<int>(cols.Count);
            foreach (var c in cols)
            {
                int w = TextRenderer.MeasureText(c.HeaderText ?? "", Theme.SmallBold).Width + Px(36);
                foreach (DataGridViewRow row in g.Rows)
                {
                    if (row.IsNewRow) continue;
                    var v = row.Cells[c.Index].FormattedValue?.ToString();
                    if (string.IsNullOrEmpty(v)) continue;
                    w = Math.Max(w, TextRenderer.MeasureText(v, Theme.Body).Width + Px(30));
                }
                w = Math.Clamp(w, Px(62), Px(300));
                widths.Add(w);
            }

            int total = widths.Sum();
            if (total < avail)
            {
                double extra = avail - total;
                double weightSum = cols.Sum(c => Math.Max(1d, c.FillWeight));
                for (int i = 0; i < cols.Count; i++)
                    widths[i] += (int)Math.Round(extra * Math.Max(1d, cols[i].FillWeight) / weightSum);
            }

            for (int i = 0; i < cols.Count; i++)
                cols[i].Width = Math.Max(Px(62), widths[i]);
        }
        finally { g.Tag = null; }
    }

    /// <summary>
    /// Makes every visible column share the full grid width so nothing is pushed out of view.
    /// Used for the working tables (donors, receivers, donations, requests).
    /// </summary>
    public static void FillAllColumns(DataGridView g, params string[] widerColumns)
    {
        if (g == null || g.IsDisposed || g.Columns.Count == 0) return;

        // Do not force every column into the available width. That makes wide fields
        // (names, hospitals, reasons, dates) visually clip their contents. Instead,
        // calculate a useful width from the actual content and let the grid scroll
        // horizontally when a report/table genuinely has more columns than can fit.
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        var wide = new HashSet<string>(widerColumns ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);

        foreach (DataGridViewColumn c in g.Columns)
        {
            if (!c.Visible) continue;
            c.MinimumWidth = Px(wide.Contains(c.Name) ? 110 : 62);
            c.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        }

        FitGrid(g);
        g.HorizontalScrollingOffset = 0;
    }

    /// <summary>Draws blood groups, statuses and priorities as rounded colour pills inside grid cells.</summary>
    static void PaintPills(object sender, DataGridViewCellPaintingEventArgs e)
    {
        if (sender is not DataGridView g || e.RowIndex < 0 || e.ColumnIndex < 0) return;
        string col = (g.Columns[e.ColumnIndex].Name ?? "").Replace(" ", "");
        bool isGroup = col is "BloodGroup" or "Group" or "AltGroup" or "Alternative";
        bool isStatus = col is "Status" or "Eligibility" or "Priority";
        if (!isGroup && !isStatus) return;

        string text = e.FormattedValue?.ToString() ?? "";
        if (text.Length == 0 || text == "-") return;

        Color fill, fore;
        if (isGroup)
        {
            bool neg = text.EndsWith("-");
            fill = neg ? Theme.Primary : Theme.PrimarySoft;
            fore = neg ? Color.White : Theme.PrimaryDark;
        }
        else if (text == "Approved" || text == "Eligible" || text == "Good") { fill = Theme.SuccessSoft; fore = Theme.SuccessDark; }
        else if (text == "Rejected" || text == "Not eligible" || text == "Expired") { fill = Theme.DangerSoft; fore = Theme.Danger; }
        else if (text == "Pending" || text == "Expiring soon" || text == "Low stock") { fill = Theme.WarningSoft; fore = ColorTranslator.FromHtml("#B45309"); }
        else if (text == "Urgent") { fill = Theme.DangerSoft; fore = Theme.Danger; }
        else if (text == "Normal") { fill = Theme.NeutralSoft; fore = Theme.Muted; }
        else return;

        e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border | DataGridViewPaintParts.SelectionBackground);

        var flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
        int h = Px(26);
        int w = Math.Min(TextRenderer.MeasureText(text, Theme.SmallBold, new Size(int.MaxValue, h), flags).Width + Px(24), e.CellBounds.Width - Px(14));
        var r = new Rectangle(e.CellBounds.X + Px(10), e.CellBounds.Y + (e.CellBounds.Height - h) / 2, Math.Max(w, Px(32)), h);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using (var path = Round(r, h / 2f))
        using (var b = new SolidBrush(fill))
            e.Graphics.FillPath(b, path);
        TextRenderer.DrawText(e.Graphics, text, Theme.SmallBold, r, fore,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        e.Handled = true;
    }

    /// <summary>Blood-drop outline inside the given box (used by the logo and backgrounds).</summary>
    public static GraphicsPath DropPath(float x, float y, float width, float height)
    {
        float w = width - 2, h = height - 2, cx = x + w / 2 + 1;
        var path = new GraphicsPath();
        path.AddBezier(cx, y + 1, cx + w * 0.12f, y + h * 0.22f, x + w, y + h * 0.40f, x + w, y + h - w / 2 + 1);
        path.AddArc(x + 1, y + h - w + 2, w - 1, w - 1, 0, 180);
        path.AddBezier(x + 1, y + h - w / 2 + 1, x + 1, y + h * 0.40f, cx - w * 0.12f, y + h * 0.22f, cx, y + 1);
        path.CloseFigure();
        return path;
    }
}

/// <summary>Application icon loaded from the embedded .ico (also used by every window).</summary>
public static class AppIcon
{
    static Icon _icon;

    public static Icon Value
    {
        get
        {
            if (_icon != null) return _icon;
            try
            {
                using var stream = typeof(AppIcon).Assembly.GetManifestResourceStream("BloodBankMS.app.ico");
                if (stream != null) _icon = new Icon(stream);
            }
            catch { /* fall through */ }
            if (_icon == null)
            {
                try { _icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            }
            return _icon;
        }
    }
}

/// <summary>Flat button with rounded corners, hover colour and optional icon glyph.</summary>
public class RoundedButton : Button
{
    public int Radius { get; set; } = 10;
    public Color Normal { get; set; } = Theme.Primary;
    public Color Hover { get; set; } = Theme.PrimaryDark;
    public string Glyph { get; set; } = "";
    bool _hover;

    public RoundedButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        ForeColor = Color.White;
        Font = Theme.Bold;
        Cursor = Cursors.Hand;
        Height = UI.Px(42);
        UseVisualStyleBackColor = false;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? BackColor);

        using var path = UI.Round(new RectangleF(0, 0, Width - 1, Height - 1), UI.Px(Radius));
        var fill = Enabled ? (_hover ? Hover : Normal) : Color.FromArgb(220, 224, 228);
        using (var b = new SolidBrush(fill)) g.FillPath(b, path);

        string text = string.IsNullOrEmpty(Glyph) ? Text : Glyph + "  " + Text;
        TextRenderer.DrawText(g, text, Font, ClientRectangle, Enabled ? ForeColor : Color.FromArgb(107, 114, 128),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
    }
}

/// <summary>White rounded card container.</summary>
public class Card : Panel
{
    public Color FillColor { get => BackColor; set => BackColor = value; }
    public Color BorderColor { get; set; } = Theme.Border;
    public int Radius { get; set; } = 14;
    public bool ShowShadow { get; set; } = true;

    public Card()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    protected override void OnPaintBackground(PaintEventArgs e) =>
        e.Graphics.Clear(Parent?.BackColor ?? Theme.Bg);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 6 || Height < 6) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var body = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 2f);
        if (ShowShadow)
        {
            using var shadow = UI.Round(new RectangleF(1.5f, 3f, Width - 3f, Height - 3f), UI.Px(Radius));
            using var sb = new SolidBrush(Color.FromArgb(12, 70, 25, 32));
            g.FillPath(sb, shadow);
        }
        using var path = UI.Round(body, UI.Px(Radius));
        using var b = new SolidBrush(BackColor);
        using var p = new Pen(BorderColor);
        g.FillPath(b, path);
        g.DrawPath(p, path);
    }
}

/// <summary>Small rounded label used for counts, filters and states.</summary>
public class Chip : Control
{
    public Color Fill { get; set; } = Theme.PrimarySoft;
    public Color Fore { get; set; } = Theme.PrimaryDark;
    public int Radius { get; set; } = 999;

    public Chip()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Height = UI.Px(26);
        Width = UI.Px(70);
    }

    public void Fit()
    {
        Width = TextRenderer.MeasureText(Text, Theme.SmallBold).Width + UI.Px(22);
        Height = Math.Max(UI.Px(24), Height);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Surface);
        using var path = UI.Round(new RectangleF(0, 0, Width - 1, Height - 1), Height / 2f);
        using (var b = new SolidBrush(Fill)) g.FillPath(b, path);
        TextRenderer.DrawText(g, Text, Theme.SmallBold, ClientRectangle, Fore,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
    }
}

public enum BannerKind { Info, Success, Warning, Danger }

/// <summary>Rounded information banner with a coloured icon and wrapped text.</summary>
public class Banner : Control
{
    BannerKind _kind = BannerKind.Info;
    public BannerKind Kind
    {
        get => _kind;
        set { _kind = value; Invalidate(); }
    }

    public string Title { get; set; } = "";
    public string Body { get; set; } = "";

    public Banner()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = Theme.Small;
        ForeColor = Theme.Text;
        Height = UI.Px(76);
    }

    public void Set(BannerKind kind, string title, string body)
    {
        Kind = kind;
        Title = title ?? "";
        Body = body ?? "";
        Invalidate();
    }

    (Color fill, Color fore) Palette() => Kind switch
    {
        BannerKind.Success => (Theme.SuccessSoft, Theme.SuccessDark),
        BannerKind.Warning => (Theme.WarningSoft, ColorTranslator.FromHtml("#B45309")),
        BannerKind.Danger => (Theme.DangerSoft, Theme.Danger),
        _ => (Theme.InfoSoft, Theme.InfoDark)
    };

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Surface);

        var (fill, fore) = Palette();
        using var path = UI.Round(new RectangleF(0, 0, Width - 1, Height - 1), UI.Px(10));
        using (var b = new SolidBrush(fill)) g.FillPath(b, path);

        int pad = UI.Px(12), ic = UI.Px(20);
        using (var ib = new SolidBrush(fore))
            g.FillEllipse(ib, pad, (Height - ic) / 2, ic, ic);
        string mark = Kind == BannerKind.Success ? "✓" : Kind == BannerKind.Danger ? "!" : Kind == BannerKind.Warning ? "!" : "i";
        TextRenderer.DrawText(g, mark, Theme.SmallBold, new Rectangle(pad, (Height - ic) / 2, ic, ic), fill,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        int textX = pad + ic + UI.Px(10);
        int textW = Math.Max(UI.Px(20), Width - textX - pad);
        int y = UI.Px(10);
        if (!string.IsNullOrEmpty(Title))
        {
            TextRenderer.DrawText(g, Title, Theme.SmallBold, new Point(textX, y), fore);
            y += UI.Px(18);
        }
        if (!string.IsNullOrEmpty(Body))
        {
            var r = new Rectangle(textX, y, textW, Math.Max(UI.Px(16), Height - y - UI.Px(6)));
            TextRenderer.DrawText(g, Body, Theme.Small, r, fore,
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.Top);
        }
    }
}

/// <summary>Summary card: title, big value, caption and a tinted accent.</summary>
public class StatCard : Card
{
    public string Title { get; set; } = "Title";
    public string Value { get; set; } = "0";
    public string Caption { get; set; } = "";
    public Color Accent { get; set; } = Theme.Primary;
    public string Icon { get; set; } = "";

    public StatCard()
    {
        DoubleBuffered = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var clip = UI.Round(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), UI.Px(Radius)))
        {
            var old = g.Clip;
            g.SetClip(clip, CombineMode.Intersect);
            using (var b1 = new SolidBrush(Color.FromArgb(24, Accent)))
                g.FillEllipse(b1, Width - UI.Px(92), -UI.Px(46), UI.Px(132), UI.Px(132));
            using (var b2 = new SolidBrush(Color.FromArgb(38, Accent)))
                g.FillEllipse(b2, Width - UI.Px(56), -UI.Px(28), UI.Px(78), UI.Px(78));
            g.Clip = old;
        }

        int pad = UI.Px(18);
        TextRenderer.DrawText(g, Title, Theme.SmallBold, new Point(pad, UI.Px(11)), Theme.Muted,
            TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

        int titleH = UI.Px(18);
        int capH = UI.Px(18);
        int valueTop = UI.Px(11) + titleH + UI.Px(2);
        int captionTop = Height - capH - UI.Px(8);
        int valueH = Math.Max(UI.Px(24), captionTop - valueTop - UI.Px(2));

        TextRenderer.DrawText(g, Value, Theme.Stat,
            new Rectangle(pad - UI.Px(2), valueTop, Width - pad * 2, valueH), Accent,
            TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

        TextRenderer.DrawText(g, Caption, Theme.Small,
            new Rectangle(pad, captionTop, Width - pad * 2, capH), Theme.Muted,
            TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
    }
}

/// <summary>Blood group stock tile with a drop, unit count and a level bar.</summary>
public class BloodGroupTile : Card
{
    const int FullBar = 10;
    static readonly Font GroupFont = new("Segoe UI Semibold", 17f);

    public string Group { get; set; } = "O+";
    public int Units { get; set; }
    public int WarnBelow { get; set; } = 5;

    public BloodGroupTile()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        MinimumSize = UI.Sz(140, 108);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < UI.Px(80) || Height < UI.Px(90)) return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color accent, soft;
        string note;
        if (Units <= 0)
        {
            accent = Theme.Danger;
            soft = Theme.DangerSoft;
            note = "Out of stock";
        }
        else if (Units < WarnBelow)
        {
            accent = Theme.Warning;
            soft = Theme.WarningSoft;
            note = "Low stock";
        }
        else
        {
            accent = Theme.Success;
            soft = Theme.SuccessSoft;
            note = "Good stock";
        }

        int pad = UI.Px(12);
        int icon = UI.Px(32);
        int gap = UI.Px(8);

        // Top row: icon + blood group.
        using (var b = new SolidBrush(soft))
            g.FillEllipse(b, pad, pad, icon, icon);

        using (var drop = UI.DropPath(
            pad + icon * 0.30f,
            pad + icon * 0.18f,
            icon * 0.42f,
            icon * 0.58f))
        using (var b = new SolidBrush(accent))
            g.FillPath(b, drop);

        int groupX = pad + icon + gap;
        int groupW = Math.Max(UI.Px(45), Width - groupX - pad);
        TextRenderer.DrawText(
            g,
            Group,
            GroupFont,
            new Rectangle(groupX, pad - UI.Px(1), groupW, UI.Px(29)),
            Theme.Text,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

        // Bottom area is deliberately laid out from the bottom upward.
        // This guarantees that status, units and progress bar can never overlap
        // or push text outside the tile when DPI/resize changes.
        int barH = UI.Px(8);
        int barY = Height - pad - barH;

        int unitsH = UI.Px(20);
        int unitsY = barY - UI.Px(5) - unitsH;

        int statusH = UI.Px(19);
        int statusY = unitsY - UI.Px(2) - statusH;

        // Keep the status row below the group row. If a very small tile is ever
        // rendered, compress the vertical gaps rather than allowing clipping.
        int minStatusY = pad + icon + UI.Px(3);
        if (statusY < minStatusY)
        {
            statusY = minStatusY;
            unitsY = statusY + statusH + UI.Px(2);
            barY = unitsY + unitsH + UI.Px(5);

            if (barY + barH > Height - pad)
                barY = Height - pad - barH;
        }

        TextRenderer.DrawText(
            g,
            note,
            Theme.Small,
            new Rectangle(pad, statusY, Math.Max(UI.Px(60), Width - 2 * pad), statusH),
            accent,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

        TextRenderer.DrawText(
            g,
            Units + (Units == 1 ? " unit" : " units"),
            Theme.Bold,
            new Rectangle(pad, unitsY, Math.Max(UI.Px(70), Width - 2 * pad), unitsH),
            Theme.Text,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

        int barW = Math.Max(UI.Px(24), Width - 2 * pad);
        using (var track = UI.Round(
            new RectangleF(pad, barY, barW, barH), barH / 2f))
        using (var tb = new SolidBrush(Color.FromArgb(243, 239, 241)))
            g.FillPath(tb, track);

        float fraction = Math.Min(1f, Math.Max(0f, Units / (float)FullBar));
        if (fraction > 0f)
        {
            float fillW = Math.Max(barH, barW * fraction);
            using var fill = UI.Round(
                new RectangleF(pad, barY, fillW, barH), barH / 2f);
            using var fb = new SolidBrush(accent);
            g.FillPath(fb, fill);
        }
    }
}

/// <summary>Vertical form: label above each input, auto-resizes to width.</summary>
public class FormPanel : FlowLayoutPanel
{
    public FormPanel()
    {
        FlowDirection = FlowDirection.TopDown;
        WrapContents = false;
        AutoScroll = true;
        BackColor = Color.White;
    }

    int FieldWidth => Math.Max(UI.Px(100), ClientSize.Width - UI.Px(6));

    public void AddField(string label, Control input)
    {
        var p = new Panel { Height = UI.Px(66), Width = FieldWidth, Margin = new Padding(0, 0, 0, UI.Px(2)), BackColor = Color.White };
        p.Controls.Add(new Label { Text = label, Font = Theme.Small, ForeColor = Theme.Muted, AutoSize = true, Location = new Point(1, 0) });
        input.Location = new Point(0, UI.Px(24));
        input.Width = p.Width;
        p.Controls.Add(input);
        Controls.Add(p);
    }

    public void AddRaw(Control c, int height, int topGap = 0)
    {
        var p = new Panel { Height = UI.Px(height), Width = FieldWidth, Margin = new Padding(0, UI.Px(topGap), 0, UI.Px(6)), BackColor = Color.White };
        c.Dock = DockStyle.Fill;
        p.Controls.Add(c);
        Controls.Add(p);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        foreach (Control p in Controls)
        {
            p.Width = FieldWidth;
            foreach (Control k in p.Controls)
                if (k is not Label && k.Dock == DockStyle.None) k.Width = p.Width;
        }
    }
}

/// <summary>Blood-drop logo drawn with GDI+.</summary>
public class DropLogo : Control
{
    public Color Fill { get; set; } = Color.White;

    public DropLogo()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.Transparent;
        Size = UI.Sz(64, 80);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = UI.DropPath(0, 0, Width, Height);
        using var b = new SolidBrush(Fill);
        g.FillPath(b, path);
    }
}

/// <summary>Sidebar navigation item with a rounded active pill.</summary>
public class NavButton : Button
{
    public bool Active { get; set; }
    public int Badge { get; set; }
    bool _hover;

    public NavButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = Theme.Body;
        TabStop = false;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.Sidebar);

        var pill = new RectangleF(UI.Px(12), UI.Px(2), Width - UI.Px(24), Height - UI.Px(4));
        if (Active || _hover)
        {
            using var path = UI.Round(pill, UI.Px(9));
            using var b = new SolidBrush(Active ? Theme.Primary : Theme.SidebarHover);
            g.FillPath(b, path);
        }

        if (Active)
        {
            using var bar = UI.Round(new RectangleF(0, UI.Px(10), UI.Px(4), Height - UI.Px(20)), UI.Px(2));
            using var barBrush = new SolidBrush(Color.FromArgb(255, 190, 190));
            g.FillPath(barBrush, bar);
        }

        int dot = UI.Px(6);
        using (var db = new SolidBrush(Active ? Color.White : Theme.SidebarMuted))
            g.FillEllipse(db, UI.Px(26), (Height - dot) / 2f, dot, dot);

        int badgeW = 0;
        if (Badge > 0)
        {
            badgeW = Math.Max(UI.Px(20), TextRenderer.MeasureText(Badge.ToString(), Theme.SmallBold).Width + UI.Px(12));
            var br = new Rectangle(Width - UI.Px(26) - badgeW, (Height - UI.Px(20)) / 2, badgeW, UI.Px(20));
            using var bp = UI.Round(br, UI.Px(10));
            using var bb = new SolidBrush(Active ? Color.White : Theme.Primary);
            g.FillPath(bb, bp);
            TextRenderer.DrawText(g, Badge.ToString(), Theme.SmallBold, br, Active ? Theme.Primary : Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        var textRect = new Rectangle(UI.Px(44), 0, Width - UI.Px(62) - badgeW, Height);
        TextRenderer.DrawText(g, Text, Active ? Theme.Bold : Theme.Body, textRect,
            Active || _hover ? Color.White : Theme.SidebarText,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
    }
}

/// <summary>Round avatar with the user's initials.</summary>
public class Avatar : Control
{
    public string Letter { get; set; } = "A";

    public Avatar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = UI.Sz(40, 40);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Color.White);
        using var b = new SolidBrush(Theme.Primary);
        g.FillEllipse(b, 0, 0, Width - 1, Height - 1);
        TextRenderer.DrawText(g, Letter, Theme.Bold, ClientRectangle, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}

/// <summary>Notification bell with a red badge; clicking it opens pending requests.</summary>
public class NotificationButton : Control
{
    public int Count { get; set; }
    public int UrgentCount { get; set; }
    bool _hover;

    public NotificationButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = UI.Sz(44, 44);
        Cursor = Cursors.Hand;
        TabStop = true;
    }

    public void SetCounts(int count, int urgent)
    {
        Count = count;
        UrgentCount = urgent;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Color.White);

        int pad = UI.Px(4);
        using (var path = UI.Round(new RectangleF(pad, pad, Width - pad * 2 - 1, Height - pad * 2 - 1), UI.Px(10)))
        using (var b = new SolidBrush(_hover ? Theme.PrimarySoft : Color.FromArgb(250, 248, 249)))
            g.FillPath(b, path);

        // bell body
        float cx = Width / 2f, cy = Height / 2f;
        float bw = UI.Px(19), bh = UI.Px(19);
        var bell = new GraphicsPath();
        bell.AddArc(cx - bw / 2, cy - bh / 2 - bh * 0.08f, bw, bh * 0.78f, 180, 180);
        bell.AddLine(cx + bw / 2, cy + bh * 0.30f, cx + bw / 2 + UI.Px(2), cy + bh * 0.44f);
        bell.AddLine(cx + bw / 2 + UI.Px(2), cy + bh * 0.44f, cx - bw / 2 - UI.Px(2), cy + bh * 0.44f);
        bell.AddLine(cx - bw / 2 - UI.Px(2), cy + bh * 0.44f, cx - bw / 2, cy + bh * 0.30f);
        bell.CloseFigure();
        using (var bp = new Pen(Theme.Muted, Math.Max(1.6f, UI.Px(2))))
        {
            bp.LineJoin = LineJoin.Round;
            g.DrawPath(bp, bell);
        }
        using (var bb = new SolidBrush(Theme.Muted))
            g.FillEllipse(bb, cx - UI.Px(3), cy + bh * 0.52f, UI.Px(6), UI.Px(6));
        bell.Dispose();

        if (Count > 0)
        {
            string text = Count > 99 ? "99+" : Count.ToString();
            int w = Math.Max(UI.Px(18), TextRenderer.MeasureText(text, Theme.SmallBold).Width + UI.Px(10));
            var r = new Rectangle(Width - w - UI.Px(1), UI.Px(1), w, UI.Px(18));
            using var path = UI.Round(r, UI.Px(9));
            using var b = new SolidBrush(UrgentCount > 0 ? Theme.Danger : Theme.Primary);
            g.FillPath(b, path);
            TextRenderer.DrawText(g, text, Theme.SmallBold, r, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}

/// <summary>Red gradient brand panel used on the auth screens.</summary>
public class BrandPanel : Panel
{
    public BrandPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (Width < 2 || Height < 2) return;
        var g = e.Graphics;
        using (var br = new LinearGradientBrush(ClientRectangle, Color.FromArgb(200, 30, 60), Color.FromArgb(66, 9, 24), 65f))
            g.FillRectangle(br, ClientRectangle);

        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var soft = new SolidBrush(Color.FromArgb(18, 255, 255, 255));
        g.FillEllipse(soft, -Width / 3, Height - Height / 4, Width, Width);
        g.FillEllipse(soft, Width - Width / 3, -Width / 4, Width / 2 + Width / 4, Width / 2 + Width / 4);

        using var dropBrush = new SolidBrush(Color.FromArgb(14, 255, 255, 255));
        foreach (var (fx, fy, fs) in new[] { (0.10f, 0.08f, 0.16f), (0.72f, 0.60f, 0.24f), (0.18f, 0.74f, 0.11f) })
        {
            float dw = Width * fs, dh = dw * 1.25f;
            using var dp = UI.DropPath(Width * fx, Height * fy, dw, dh);
            g.FillPath(dropBrush, dp);
        }
    }
}
