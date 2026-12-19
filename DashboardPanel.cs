using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BloodBankMS;

public partial class DashboardPanel : UserControl
{
    public DashboardPanel()
    {
        InitializeComponent();
        ConfigureDashboardLayout();
        UI.StyleGrid(gridRecent);
        gridRecent.ColumnHeadersHeight = UI.Px(40);

        btnRecordDonation.Click += (s, e) => (FindForm() as MainForm)?.NavigateTo("Donations");
        btnReviewRequests.Click += (s, e) => (FindForm() as MainForm)?.NavigateTo("Blood Requests");
        gridRecent.DataBindingComplete += (s, e) => FormatRecent();

        Db.DataChanged += OnDataChanged;
        Disposed += (s, e) => Db.DataChanged -= OnDataChanged;
    }


    void ConfigureDashboardLayout()
    {
        // Scrolling is intentionally limited to the Dashboard. Other forms
        // retain their original layout and behaviour.
        root.AutoScroll = true;
        root.AutoScrollMinSize = new Size(0, UI.Px(800));

        // Give the stock section enough vertical space for two complete rows.
        root.RowStyles[0].SizeType = SizeType.Absolute;
        root.RowStyles[0].Height = UI.Px(112);
        root.RowStyles[1].SizeType = SizeType.Absolute;
        root.RowStyles[1].Height = UI.Px(330);
        root.RowStyles[2].SizeType = SizeType.Absolute;
        root.RowStyles[2].Height = UI.Px(320);

        stockTiles.SuspendLayout();
        stockTiles.Controls.Clear();
        stockTiles.ColumnStyles.Clear();
        stockTiles.RowStyles.Clear();
        stockTiles.ColumnCount = 4;
        stockTiles.RowCount = 2;

        for (int col = 0; col < 4; col++)
            stockTiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        for (int row = 0; row < 2; row++)
            stockTiles.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        var tiles = new[]
        {
            tileApos, tileAneg, tileBpos, tileBneg,
            tileABpos, tileABneg, tileOpos, tileOneg
        };

        for (int i = 0; i < tiles.Length; i++)
        {
            var tile = tiles[i];
            tile.MinimumSize = UI.Sz(140, 108);
            tile.Dock = DockStyle.Fill;
            tile.Margin = new Padding(
                0, 0,
                i % 4 == 3 ? 0 : UI.Px(10),
                i < 4 ? UI.Px(10) : 0);
            stockTiles.Controls.Add(tile, i % 4, i / 4);
        }
        stockTiles.ResumeLayout(true);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (UI.InDesignMode) return;
        LoadDashboard();
    }

    void OnDataChanged()
    {
        if (IsDisposed || !IsHandleCreated) return;
        if (InvokeRequired) { BeginInvoke(new Action(LoadDashboard)); return; }
        LoadDashboard();
    }

    void LoadDashboard()
    {
        if (IsDisposed) return;
        try
        {
            int donors = Db.Int("SELECT COUNT(*) FROM Donors WHERE Eligible=1 AND IFNULL(LastDonation,'')=''");
            int receivers = Db.Int("SELECT COUNT(*) FROM Receivers");
            int units = Db.Int("SELECT IFNULL(SUM(UnitsLeft),0) FROM Donations WHERE UnitsLeft>0 AND ExpiryDate>=@t", ("@t", Db.Today));
            int pending = Db.PendingCount;

            cardDonors.Value = donors.ToString();
            cardReceivers.Value = receivers.ToString();
            cardUnits.Value = units.ToString();
            cardPending.Value = pending.ToString();
            cardDonors.Invalidate();
            cardReceivers.Invalidate();
            cardUnits.Invalidate();
            cardPending.Invalidate();

            var stock = Db.StockByGroup();
            foreach (var tile in new[] { tileApos, tileAneg, tileBpos, tileBneg, tileABpos, tileABneg, tileOpos, tileOneg })
            {
                tile.Units = stock.TryGetValue(tile.Group, out var u) ? u : 0;
                tile.Invalidate();
            }

            BuildAlerts();
            LoadRecent();
            lblStockSub.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
        }
        catch (Exception ex)
        {
            lblStockSub.Text = "Data unavailable: " + ex.Message;
        }
    }

    void BuildAlerts()
    {
        alertsFlow.Controls.Clear();
        string t = Db.Today, in7 = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd");

        int expiring = Db.Int("SELECT IFNULL(SUM(UnitsLeft),0) FROM Donations WHERE UnitsLeft>0 AND ExpiryDate>=@t AND ExpiryDate<=@e",
            ("@t", t), ("@e", in7));
        int expired = Db.Int("SELECT IFNULL(SUM(UnitsLeft),0) FROM Donations WHERE UnitsLeft>0 AND ExpiryDate<@t", ("@t", t));
        int urgent = Db.UrgentPendingCount;
        int bags = Db.Int("SELECT IFNULL(SUM(Units),0) FROM Donations");

        AddAlert("Expiring in 7 days", expiring, expiring > 0 ? Theme.Warning : Theme.Success);
        AddAlert("Expired units", expired, expired > 0 ? Theme.Danger : Theme.Success);
        AddAlert("Urgent pending", urgent, urgent > 0 ? Theme.Danger : Theme.Success);
        AddAlert("Bags collected", bags, Theme.Info);
    }

    void AddAlert(string title, int value, Color color)
    {
        // two compact columns so all four reminders fit without scrolling
        int w = Math.Max(UI.Px(150), (alertsFlow.ClientSize.Width - UI.Px(14)) / 2);
        var row = new Panel { Width = w, Height = UI.Px(34), Margin = new Padding(0, 0, UI.Px(10), UI.Px(4)), BackColor = Color.White };

        var dot = new Panel { BackColor = color, Size = new Size(UI.Px(7), UI.Px(7)), Location = new Point(0, UI.Px(13)) };
        var lbl = new Label
        {
            Text = title,
            AutoSize = true,
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            Location = new Point(UI.Px(15), UI.Px(8))
        };
        var val = new Label
        {
            Text = value.ToString(),
            AutoSize = true,
            Font = Theme.Bold,
            ForeColor = color,
            Location = new Point(w - UI.Px(6), UI.Px(6)),
            TextAlign = ContentAlignment.TopRight
        };
        val.Location = new Point(Math.Max(UI.Px(110), w - val.PreferredWidth - UI.Px(4)), UI.Px(6));

        row.Controls.Add(dot);
        row.Controls.Add(lbl);
        row.Controls.Add(val);
        alertsFlow.Controls.Add(row);
    }

    void LoadRecent()
    {
        try
        {
            gridRecent.DataSource = Db.Query(
                @"SELECT r.Name AS Receiver, q.BloodGroup, q.Units, q.Priority, q.Status, q.RequestDate AS [Date]
                  FROM Requests q JOIN Receivers r ON r.Id = q.ReceiverId
                  WHERE q.Status <> 'Approved'
                  ORDER BY CASE q.Status WHEN 'Pending' THEN 0 ELSE 1 END,
                           CASE q.Priority WHEN 'Urgent' THEN 0 ELSE 1 END, q.Id DESC
                  LIMIT 6");
        }
        catch { gridRecent.DataSource = new DataTable(); }
    }

    void FormatRecent()
    {
        if (!gridRecent.Columns.Contains("Receiver")) return;
        gridRecent.Columns["BloodGroup"].HeaderText = "Group";
        gridRecent.Columns["BloodGroup"].FillWeight = 55;
        gridRecent.Columns["Units"].HeaderText = "Units";
        gridRecent.Columns["Units"].FillWeight = 45;
        gridRecent.Columns["Date"].HeaderText = "Requested";
        gridRecent.Columns["Date"].FillWeight = 80;
        gridRecent.Columns["Status"].FillWeight = 70;
        gridRecent.Columns["Priority"].FillWeight = 70;
        UI.FillAllColumns(gridRecent, "Receiver");
        gridRecent.ClearSelection();
    }

    private void cardUnits_Paint(object sender, PaintEventArgs e)
    {

    }
}
