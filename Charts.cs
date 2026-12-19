using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BloodBankMS;

/// <summary>Simple, dependency-free grouped bar chart used on the reports screen.</summary>
public class BarChart : Control
{
    public string[] Categories { get; set; } = Array.Empty<string>();
    public double[] Collected { get; set; } = Array.Empty<double>();
    public double[] Issued { get; set; } = Array.Empty<double>();
    public string CollectedLabel { get; set; } = "Collected";
    public string IssuedLabel { get; set; } = "Issued";
    public Color CollectedColor { get; set; } = Theme.Primary;
    public Color IssuedColor { get; set; } = Theme.Info;

    public BarChart()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = Theme.Small;
    }

    public void SetData(string[] categories, double[] collected, double[] issued)
    {
        Categories = categories ?? Array.Empty<string>();
        Collected = collected ?? Array.Empty<double>();
        Issued = issued ?? Array.Empty<double>();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Surface);

        int left = UI.Px(40), right = UI.Px(14), top = UI.Px(34), bottom = UI.Px(28);
        var plot = new Rectangle(left, top, Math.Max(10, Width - left - right), Math.Max(10, Height - top - bottom));

        // legend
        int lx = left, ly = UI.Px(6);
        using (var b = new SolidBrush(CollectedColor)) { g.FillEllipse(b, lx, ly + UI.Px(4), UI.Px(8), UI.Px(8)); }
        TextRenderer.DrawText(g, CollectedLabel, Theme.Small, new Point(lx + UI.Px(14), ly), Theme.Muted);
        lx += TextRenderer.MeasureText(CollectedLabel, Theme.Small).Width + UI.Px(34);
        using (var b = new SolidBrush(IssuedColor)) { g.FillEllipse(b, lx, ly + UI.Px(4), UI.Px(8), UI.Px(8)); }
        TextRenderer.DrawText(g, IssuedLabel, Theme.Small, new Point(lx + UI.Px(14), ly), Theme.Muted);
        lx += TextRenderer.MeasureText(IssuedLabel, Theme.Small).Width + UI.Px(30);
        TextRenderer.DrawText(g, "Last 6 months", Theme.Small, new Point(Math.Max(lx, Width - UI.Px(92)), ly), Color.FromArgb(160, Theme.Muted));

        if (Categories.Length == 0)
        {
            TextRenderer.DrawText(g, "No data yet", Theme.Body, plot, Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        int n = Categories.Length;
        double max = 0;
        for (int i = 0; i < n; i++)
        {
            if (i < Collected.Length) max = Math.Max(max, Collected[i]);
            if (i < Issued.Length) max = Math.Max(max, Issued[i]);
        }
        if (max <= 0) max = 1;

        double step = NiceStep(max / 4);
        double topValue = step * 4;
        if (topValue < max) topValue = step * 5;

        // horizontal grid + y labels
        using var gridPen = new Pen(Color.FromArgb(240, 236, 238));
        for (int i = 0; i <= 4; i++)
        {
            double v = topValue * i / 4;
            int y = plot.Bottom - (int)(plot.Height * (v / topValue));
            g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
            string label = v >= 1000 ? (v / 1000d).ToString("0.#") + "k" : v.ToString("0");
            TextRenderer.DrawText(g, label, Theme.Small, new Rectangle(0, y - UI.Px(9), left - UI.Px(8), UI.Px(18)), Theme.Muted,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        float groupW = plot.Width / (float)n;
        float barW = Math.Min(UI.Px(18), Math.Max(UI.Px(6), groupW * 0.26f));
        float gap = Math.Max(UI.Px(2), barW * 0.22f);

        for (int i = 0; i < n; i++)
        {
            float centerX = plot.Left + groupW * i + groupW / 2f;
            double c = i < Collected.Length ? Collected[i] : 0;
            double s = i < Issued.Length ? Issued[i] : 0;

            DrawBar(g, centerX - barW - gap / 2f, plot, c, topValue, barW, CollectedColor);
            DrawBar(g, centerX + gap / 2f, plot, s, topValue, barW, IssuedColor);

            var lr = new Rectangle((int)(plot.Left + groupW * i), plot.Bottom + UI.Px(4), (int)groupW, UI.Px(20));
            TextRenderer.DrawText(g, Categories[i], Theme.Small, lr, Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }

    static void DrawBar(Graphics g, float x, Rectangle plot, double value, double max, float width, Color color)
    {
        if (value <= 0) return;
        float h = (float)(plot.Height * (value / max));
        if (h < 3) h = 3;
        var r = new RectangleF(x, plot.Bottom - h, width, h);
        using var path = UI.Round(r, Math.Min(UI.Px(5), width / 2f));
        using var b = new SolidBrush(Color.FromArgb(235, color));
        g.FillPath(b, path);
    }

    static double NiceStep(double raw)
    {
        if (raw <= 0) return 1;
        double mag = Math.Pow(10, Math.Floor(Math.Log10(raw)));
        double norm = raw / mag;
        double nice = norm <= 1 ? 1 : norm <= 2 ? 2 : norm <= 5 ? 5 : 10;
        return nice * mag;
    }
}

public class ChartSlice
{
    public string Label { get; set; } = "";
    public double Value { get; set; }
    public Color Color { get; set; } = Theme.Primary;
}

/// <summary>Donut chart with legend, used for stock distribution.</summary>
public class DonutChart : Control
{
    public List<ChartSlice> Slices { get; set; } = new();
    public string CenterCaption { get; set; } = "units";

    public DonutChart()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = Theme.Small;
    }

    public void SetData(IEnumerable<ChartSlice> slices)
    {
        Slices = slices?.ToList() ?? new List<ChartSlice>();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Surface);

        double total = Slices.Sum(s => Math.Max(0, s.Value));
        int legendW = Math.Min(UI.Px(150), Math.Max(UI.Px(90), Width / 2));
        int size = Math.Max(UI.Px(60), Math.Min(Height - UI.Px(16), Width - legendW - UI.Px(16)));
        int ox = UI.Px(8) + (Width - legendW - size) / 2;
        int oy = (Height - size) / 2;
        var square = new Rectangle(ox, oy, size, size);

        if (total <= 0)
        {
            using var ringPen = new Pen(Color.FromArgb(240, 236, 238), Math.Max(UI.Px(10), size * 0.14f));
            g.DrawEllipse(ringPen, square);
            TextRenderer.DrawText(g, "No stock", Theme.Small, square, Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        float thickness = Math.Max(UI.Px(10), size * 0.155f);
        var outer = new RectangleF(square.X, square.Y, square.Width, square.Height);
        float angle = -90;
        foreach (var s in Slices.Where(x => x.Value > 0))
        {
            float sweep = (float)(360 * s.Value / total);
            using var brush = new SolidBrush(s.Color);
            using var arcPath = new GraphicsPath();
            arcPath.AddArc(outer, angle, Math.Max(0.5f, sweep - 1.6f));
            using var pen = new Pen(brush, thickness) { StartCap = LineCap.Flat, EndCap = LineCap.Flat };
            g.DrawPath(pen, arcPath);
            angle += sweep;
        }

        int inner = (int)(size - thickness * 2 - UI.Px(8));
        var ir = new Rectangle(square.X + (size - inner) / 2, square.Y + (size - inner) / 2, inner, inner);
        TextRenderer.DrawText(g, total.ToString("0"), new Font("Segoe UI Semibold", Math.Max(12f, size / 90f * 7f)), ir, Theme.Text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);
        TextRenderer.DrawText(g, CenterCaption, Theme.Small, new Rectangle(ir.X, ir.Y + ir.Height / 2 + UI.Px(4), ir.Width, UI.Px(18)), Theme.Muted,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.SingleLine);

        // legend
        int lx = Width - legendW + UI.Px(4);
        int ly = Math.Max(UI.Px(6), (Height - Slices.Count * UI.Px(23)) / 2);
        foreach (var s in Slices)
        {
            using (var b = new SolidBrush(s.Color)) g.FillEllipse(b, lx, ly + UI.Px(6), UI.Px(8), UI.Px(8));
            TextRenderer.DrawText(g, s.Label, Theme.Small, new Point(lx + UI.Px(14), ly), Theme.Muted);
            TextRenderer.DrawText(g, s.Value.ToString("0"), Theme.SmallBold, new Rectangle(lx, ly, legendW - UI.Px(10), UI.Px(18)), Theme.Text,
                TextFormatFlags.Right | TextFormatFlags.Top | TextFormatFlags.SingleLine);
            ly += UI.Px(23);
        }
    }
}

/// <summary>Thin horizontal progress bar used in small "today" summaries.</summary>
public class MiniBar : Control
{
    public int Value { get; set; }
    public int Max { get; set; } = 10;
    public Color Fill { get; set; } = Theme.Primary;

    public MiniBar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Height = UI.Px(8);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Surface);
        using (var track = UI.Round(new RectangleF(0, 0, Width - 1, Height - 1), Height / 2f))
        using (var tb = new SolidBrush(Color.FromArgb(240, 236, 238)))
            g.FillPath(tb, track);
        float frac = Math.Clamp(Value / (float)Math.Max(1, Max), 0, 1);
        if (frac <= 0) return;
        using var path = UI.Round(new RectangleF(0, 0, Math.Max(Height, (Width - 1) * frac), Height - 1), Height / 2f);
        using var b = new SolidBrush(Fill);
        g.FillPath(b, path);
    }
}
