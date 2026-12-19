using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BloodBankMS;

public partial class InventoryPanel : UserControl
{
    public InventoryPanel()
    {
        InitializeComponent();
        ConfigureInventoryLayout();
        UI.StyleGrid(gridBatches);

        cmbGroup.SelectedIndexChanged += (s, e) => Reload();
        cmbStatus.SelectedIndexChanged += (s, e) => Reload();
        txtSearch.TextChanged += (s, e) => Reload();
        gridBatches.DataBindingComplete += (s, e) => FormatGrid();
        btnDiscard.Click += (s, e) => DiscardExpired();
    }


    void ConfigureInventoryLayout()
    {
        // Keep scrolling limited to Inventory. The full page scrolls as one
        // surface, so the stock tiles and batch table remain aligned together.
        root.AutoScroll = true;
        root.AutoScrollMinSize = new Size(0, UI.Px(788));

        // The four stock rows need more height than the original fixed viewport
        // provided (especially on high-DPI laptop displays).
        root.RowStyles[0].SizeType = SizeType.Absolute;
        root.RowStyles[0].Height = UI.Px(108);
        root.RowStyles[1].SizeType = SizeType.Absolute;
        root.RowStyles[1].Height = UI.Px(680);

        // Start at the top whenever Inventory is opened.
        root.AutoScrollPosition = Point.Empty;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (UI.InDesignMode) return;
        Reload();
    }

    void Reload()
    {
        if (UI.InDesignMode) return;
        try
        {
            string t = Db.Today;
            string w = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd");

            string caseSql =
                "CASE WHEN d.UnitsLeft=0 THEN 'Used' " +
                "WHEN d.ExpiryDate < @t THEN 'Expired' " +
                "WHEN d.ExpiryDate <= @w THEN 'Expiring soon' " +
                "ELSE 'Good' END";

            var where = new List<string> { "(dn.Name LIKE @s OR d.BloodGroup LIKE @s)" };
            var p = new List<(string, object)>
            {
                ("@t", t), ("@w", w), ("@s", "%" + txtSearch.Text.Trim() + "%")
            };

            if (cmbGroup.SelectedIndex > 0)
            {
                where.Add("d.BloodGroup=@g");
                p.Add(("@g", cmbGroup.Text));
            }

            if (cmbStatus.SelectedIndex > 0)
            {
                where.Add("(" + caseSql + ")=@st");
                p.Add(("@st", cmbStatus.Text));
            }

            gridBatches.DataSource = Db.Query(
                $@"SELECT d.Id, dn.Name AS Donor, d.BloodGroup, d.Units, d.UnitsLeft,
                          d.DonationDate, d.ExpiryDate, {caseSql} AS Status
                   FROM Donations d
                   JOIN Donors dn ON dn.Id = d.DonorId
                   WHERE {string.Join(" AND ", where)}
                   ORDER BY CASE {caseSql}
                                WHEN 'Good' THEN 0 WHEN 'Expiring soon' THEN 1
                                WHEN 'Expired' THEN 2 ELSE 3 END,
                            d.ExpiryDate, d.Id",
                p.ToArray());
        }
        catch (Exception ex)
        {
            UI.Error("Could not load inventory:\n" + ex.Message);
        }

        LoadSummary();
    }

    void LoadSummary()
    {
        try
        {
            string t = Db.Today;
            string w = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd");

            int units = Db.Int(
                "SELECT IFNULL(SUM(UnitsLeft),0) FROM Donations WHERE UnitsLeft>0 AND ExpiryDate>=@t", ("@t", t));
            int expiring = Db.Int(
                "SELECT IFNULL(SUM(UnitsLeft),0) FROM Donations WHERE UnitsLeft>0 AND ExpiryDate>=@t AND ExpiryDate<=@w",
                ("@t", t), ("@w", w));
            int expired = Db.Int(
                "SELECT IFNULL(SUM(UnitsLeft),0) FROM Donations WHERE UnitsLeft>0 AND ExpiryDate<@t", ("@t", t));

            cardUnits.Value = units.ToString();
            cardExpiring.Value = expiring.ToString();
            cardExpired.Value = expired.ToString();
            cardUnits.Invalidate();
            cardExpiring.Invalidate();
            cardExpired.Invalidate();

            var stock = Db.StockByGroup();
            foreach (var tile in new[] { tileApos, tileAneg, tileBpos, tileBneg, tileABpos, tileABneg, tileOpos, tileOneg })
            {
                tile.Units = stock.TryGetValue(tile.Group, out var u) ? u : 0;
                tile.Invalidate();
            }

            int batches = Db.Int(
                "SELECT COUNT(*) FROM Donations WHERE UnitsLeft>0 AND ExpiryDate>=@t", ("@t", t));
            chipCount.Text = batches + (batches == 1 ? " usable batch" : " usable batches");
            chipCount.Fit();
        }
        catch { /* summary is best-effort */ }
    }

    void FormatGrid()
    {
        if (!gridBatches.Columns.Contains("Donor")) return;

        gridBatches.Columns["Id"].Visible = true;
        gridBatches.Columns["Id"].HeaderText = "Batch";
        gridBatches.Columns["Id"].FillWeight = 55;
        gridBatches.Columns["Donor"].HeaderText = "Donor";
        gridBatches.Columns["Donor"].FillWeight = 120;
        gridBatches.Columns["BloodGroup"].HeaderText = "Group";
        gridBatches.Columns["BloodGroup"].FillWeight = 60;
        gridBatches.Columns["Units"].HeaderText = "Units";
        gridBatches.Columns["Units"].FillWeight = 50;
        gridBatches.Columns["UnitsLeft"].HeaderText = "Left";
        gridBatches.Columns["UnitsLeft"].FillWeight = 45;
        gridBatches.Columns["DonationDate"].HeaderText = "Collected";
        gridBatches.Columns["DonationDate"].FillWeight = 90;
        gridBatches.Columns["ExpiryDate"].HeaderText = "Expires";
        gridBatches.Columns["ExpiryDate"].FillWeight = 90;
        gridBatches.Columns["Status"].HeaderText = "Status";
        gridBatches.Columns["Status"].FillWeight = 95;

        UI.FillAllColumns(gridBatches, "Donor");
        gridBatches.ClearSelection();
    }

    void DiscardExpired()
    {
        int expired = Db.Int(
            "SELECT IFNULL(SUM(UnitsLeft),0) FROM Donations WHERE UnitsLeft>0 AND ExpiryDate<@t", ("@t", Db.Today));
        if (expired == 0) { UI.Info("There are no expired bags to discard."); return; }

        if (!UI.Ask($"Discard {expired} expired unit(s)?\n\nThe batches stay in history but are removed from usable stock."))
            return;

        try
        {
            Db.Exec("UPDATE Donations SET UnitsLeft=0 WHERE UnitsLeft>0 AND ExpiryDate<@t", ("@t", Db.Today));
            Reload();
            UI.Info("Expired bags were discarded from usable stock.");
        }
        catch (Exception ex)
        {
            UI.Error("Could not discard expired bags:\n" + ex.Message);
        }
    }
}
