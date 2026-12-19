using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace BloodBankMS;

public partial class ReportsPanel : UserControl
{
    static readonly Color[] GroupColors =
    {
        Color.FromArgb(200, 30, 60), Color.FromArgb(247, 168, 184),
        Color.FromArgb(37, 99, 235), Color.FromArgb(147, 197, 253),
        Color.FromArgb(18, 161, 80), Color.FromArgb(134, 239, 172),
        Color.FromArgb(217, 119, 6), Color.FromArgb(253, 186, 116)
    };

    public ReportsPanel()
    {
        InitializeComponent();
        UI.StyleGrid(gridReport);

        // detailed report headers are compact, so allow two-line headings
        gridReport.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        gridReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        gridReport.ColumnHeadersHeight = UI.Px(48);
        gridReport.ColumnHeadersDefaultCellStyle.Padding = UI.Pad(6, 0, 6, 0);
        gridReport.DefaultCellStyle.Padding = UI.Pad(4, 0, 4, 0);
        gridReport.DefaultCellStyle.Font = Theme.Small;

        cmbType.SelectedIndex = 0;
        cmbGroup.SelectedIndex = 0;

        cmbType.SelectedIndexChanged += (s, e) => LoadReport();
        cmbGroup.SelectedIndexChanged += (s, e) => LoadReport();
        fromDate.ValueChanged += (s, e) => LoadReport();
        toDate.ValueChanged += (s, e) => LoadReport();
        btnExport.Click += (s, e) => ExportCsv();

        Db.DataChanged += OnDataChanged;
        Disposed += (s, e) => Db.DataChanged -= OnDataChanged;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (UI.InDesignMode) return;

        fromDate.Value = DateTime.Today.AddMonths(-6);
        toDate.Value = DateTime.Today;
        LoadStats();
        LoadCharts();
        LoadReport();
    }

    void OnDataChanged()
    {
        if (IsDisposed || !IsHandleCreated) return;
        if (InvokeRequired) { BeginInvoke(new Action(LoadStats)); return; }
        LoadStats();
        LoadCharts();
    }

    void LoadStats()
    {
        try
        {
            cardDonors.Value = Db.Int("SELECT COUNT(*) FROM Donors").ToString();
            cardReceivers.Value = Db.Int("SELECT COUNT(*) FROM Receivers").ToString();
            cardIssued.Value = Db.Int("SELECT IFNULL(SUM(Units),0) FROM Requests WHERE Status='Approved'").ToString();
            cardApproved.Value = Db.Int("SELECT COUNT(*) FROM Requests WHERE Status='Approved'").ToString();

            cardDonors.Invalidate();
            cardReceivers.Invalidate();
            cardIssued.Invalidate();
            cardApproved.Invalidate();
        }
        catch { /* best effort */ }
    }

    void LoadCharts()
    {
        try
        {
            var monthly = Db.MonthlyActivity(6);
            var labels = monthly.Rows.Cast<DataRow>().Select(r => r["Month"]?.ToString() ?? "").ToArray();
            var collected = monthly.Rows.Cast<DataRow>().Select(r => Convert.ToDouble(r["Collected"])).ToArray();
            var issued = monthly.Rows.Cast<DataRow>().Select(r => Convert.ToDouble(r["Issued"])).ToArray();
            barChart.SetData(labels, collected, issued);

            var stock = Db.StockByGroup();
            var slices = new List<ChartSlice>();
            int i = 0;
            foreach (var g in UI.Groups)
            {
                int units = stock.TryGetValue(g, out var u) ? u : 0;
                slices.Add(new ChartSlice { Label = g, Value = units, Color = GroupColors[i % GroupColors.Length] });
                i++;
            }
            donutChart.SetData(slices);
        }
        catch { /* best effort */ }
    }

    void LoadReport()
    {
        if (UI.InDesignMode) return;

        try
        {
            string group = cmbGroup.SelectedIndex > 0 ? cmbGroup.Text : null;
            bool hasFrom = fromDate.Checked;
            bool hasTo = toDate.Checked;
            string from = fromDate.Value.ToString("yyyy-MM-dd");
            string to = toDate.Value.ToString("yyyy-MM-dd");

            var where = new List<string>();
            var p = new List<(string, object)>();

            void AddGroup(string column)
            {
                if (group == null) return;
                where.Add(column + "=@g");
                p.Add(("@g", group));
            }

            void AddRange(string dateExpr)
            {
                if (hasFrom) { where.Add(dateExpr + " >= @f"); p.Add(("@f", from)); }
                if (hasTo) { where.Add(dateExpr + " <= @t"); p.Add(("@t", to)); }
            }

            string sql;
            switch (cmbType.SelectedIndex)
            {
                case 1:
                    AddGroup("r.BloodGroup");
                    AddRange("r.RegDate");
                    sql = @"SELECT r.Name AS Receiver, r.BloodGroup, IFNULL(r.AltGroup,'-') AS AltGroup,
                                   r.Phone, r.Hospital, r.Reason
                            FROM Receivers r
                            WHERE " + Where(where) + " ORDER BY r.Name COLLATE NOCASE";
                    break;

                case 2:
                    AddGroup("q.BloodGroup");
                    if (hasFrom) { where.Add("DATE(q.ApprovedAt) >= @f"); p.Add(("@f", from)); }
                    if (hasTo) { where.Add("DATE(q.ApprovedAt) <= @t"); p.Add(("@t", to)); }
                    sql = @"SELECT q.Id AS [Request #], r.Name AS Receiver, q.BloodGroup, q.Units,
                                   q.Priority, IFNULL(strftime('%d/%m/', q.Issued) || substr(strftime('%Y', q.Issued), 3, 2), '-') AS Issued,
                                   IFNULL(strftime('%d/%m/', q.ApprovedAt) || substr(strftime('%Y', q.ApprovedAt), 3, 2), '-') AS Approved
                            FROM Requests q JOIN Receivers r ON r.Id = q.ReceiverId
                            WHERE q.Status='Approved' AND " + Where(where) + " ORDER BY q.ApprovedAt DESC";
                    break;

                case 3:
                    AddGroup("d.BloodGroup");
                    AddRange("d.DonationDate");
                    sql = @"SELECT d.Id AS [Batch #], dn.Name AS Donor, d.BloodGroup, d.Units,
                                   d.UnitsLeft,
                                   strftime('%d/%m/', d.DonationDate) || substr(strftime('%Y', d.DonationDate), 3, 2) AS DonationDate,
                                   strftime('%d/%m/', d.ExpiryDate) || substr(strftime('%Y', d.ExpiryDate), 3, 2) AS ExpiryDate
                            FROM Donations d JOIN Donors dn ON dn.Id = d.DonorId
                            WHERE " + Where(where) + " ORDER BY d.DonationDate DESC";
                    break;

                default:
                    AddGroup("d.BloodGroup");
                    AddRange("d.RegDate");
                    sql = @"SELECT d.Name, d.BloodGroup, d.Age, d.Weight, d.Phone, d.City,
                                   IFNULL(strftime('%d/%m/', d.LastDonation) || substr(strftime('%Y', d.LastDonation), 3, 2), '-') AS LastDonation,
                                   CASE WHEN d.Eligible=1 THEN 'Eligible' ELSE 'Not eligible' END AS Eligibility
                            FROM Donors d
                            WHERE " + Where(where) + " ORDER BY d.Name COLLATE NOCASE";
                    break;
            }

            gridReport.DataSource = Db.Query(sql, p.ToArray());
            FormatGrid();

            var parts = new List<string> { gridReport.Rows.Count + " record(s)" };
            parts.Add(cmbType.Text);
            if (group != null) parts.Add("group " + group);
            if (hasFrom || hasTo)
                parts.Add((hasFrom ? from : "start") + " → " + (hasTo ? to : "today"));
            lblSummary.Text = string.Join("   ·   ", parts);
        }
        catch (Exception ex)
        {
            lblSummary.Text = "Report unavailable: " + ex.Message;
            gridReport.DataSource = new DataTable();
        }
    }

    static string Where(List<string> where) => where.Count == 0 ? "1=1" : string.Join(" AND ", where);

    void FormatGrid()
    {
        if (gridReport.Columns.Count > 0)
        {
            foreach (DataGridViewColumn c in gridReport.Columns)
            {
                if (!c.Visible) continue;
                c.MinimumWidth = UI.Px(IsWideReportColumn(c.Name) ? 110 : 64);
                c.FillWeight = ReportWeight(c.Name);
                c.HeaderText = ReportHeader(c.Name);
            }

            // Keep every field readable. If a report has more columns than the card can
            // display at once, the grid gets a horizontal scrollbar instead of squeezing
            // values into unreadable/clipped cells.
            UI.FitGrid(gridReport);
            gridReport.HorizontalScrollingOffset = 0;
        }
        gridReport.ClearSelection();
    }

    static bool IsWideReportColumn(string name) =>
        name is "Name" or "Receiver" or "Donor" or "Hospital" or "Reason";

    static string ReportHeader(string name) => name switch
    {
        "Name" => "Donor",
        "BloodGroup" => "Blood group",
        "AltGroup" => "Issued as",
        "LastDonation" => "Last donation",
        "RegDate" => "Registered",
        "DonationDate" => "Donated",
        "ExpiryDate" => "Expires",
        "UnitsLeft" => "Left",
        "Eligibility" => "Eligibility",
        _ => name
    };

    static int ReportWeight(string name) => name switch
    {
        "Name" or "Receiver" or "Donor" or "Hospital" => 150,
        "Reason" => 170,
        "Phone" => 135,
        "City" => 115,
        "BloodGroup" or "AltGroup" => 85,
        "Gender" or "Priority" => 95,
        "Age" => 65,
        "Weight" => 95,
        "Units" or "UnitsLeft" => 75,
        "Eligibility" => 100,
        "LastDonation" or "RegDate" or "DonationDate" or "ExpiryDate"
            or "Approved" or "Issued" => 105,
        "Request #" or "Batch #" => 80,
        _ => 85
    };

    void ExportCsv()
    {
        if (gridReport.Rows.Count == 0)
        {
            UI.Warn("There is nothing to export for this report.");
            return;
        }

        using var dlg = new SaveFileDialog
        {
            Filter = "CSV file (*.csv)|*.csv",
            FileName = cmbType.Text.Replace(" ", "-") + "-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".csv",
            Title = "Export report"
        };
        if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

        try
        {
            var sb = new StringBuilder();
            var headers = gridReport.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();

            sb.AppendLine(string.Join(",", headers.Select(h => Csv(h.HeaderText))));
            foreach (DataGridViewRow row in gridReport.Rows)
            {
                if (row.IsNewRow) continue;
                sb.AppendLine(string.Join(",", headers.Select(h => Csv(row.Cells[h.Index].FormattedValue?.ToString() ?? ""))));
            }

            File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
            UI.Info("Report saved to:\n" + dlg.FileName);
        }
        catch (Exception ex)
        {
            UI.Error("Could not save the report:\n" + ex.Message);
        }
    }

    static string Csv(string value)
    {
        value ??= "";
        if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }
}
