using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BloodBankMS;

public partial class DonationsPanel : UserControl
{
    DataTable _donors = new();

    public DonationsPanel()
    {
        InitializeComponent();
        UI.StyleGrid(gridDonations);

        dtDonation.MaxDate = DateTime.Today;
        dtDonation.Value = DateTime.Today;
        dtDonation.ValueChanged += (s, e) => UpdateExpiryInfo();
        numUnits.ValueChanged += (s, e) => UpdateExpiryInfo();
        cmbDonor.SelectedIndexChanged += (s, e) => UpdateEligibility();
        txtSearch.TextChanged += (s, e) => Reload();
        gridDonations.DataBindingComplete += (s, e) => FormatGrid();

        btnRecord.Click += (s, e) => RecordDonation();

        UpdateExpiryInfo();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (UI.InDesignMode) return;
        LoadDonors();
        Reload();
    }

    void LoadDonors()
    {
        try
        {
            _donors = Db.Query(
                @"SELECT Id, Name, BloodGroup, Weight, IFNULL(LastDonation,'') AS LastDonation,
                         Eligible,
                         Name || '   ·   ' || BloodGroup || '   ·   first-time donor' AS Display
                  FROM Donors
                  WHERE Eligible=1 AND IFNULL(LastDonation,'')=''
                  ORDER BY Name COLLATE NOCASE");

            cmbDonor.DataSource = null;
            cmbDonor.DisplayMember = "Display";
            cmbDonor.ValueMember = "Id";
            cmbDonor.DataSource = _donors;
            cmbDonor.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            UI.Error("Could not load donors:\n" + ex.Message);
        }
    }

    DataRow SelectedDonor()
    {
        if (cmbDonor.SelectedValue == null) return null;
        int id = Convert.ToInt32(cmbDonor.SelectedValue);
        return _donors.Rows.Cast<DataRow>().FirstOrDefault(r => Convert.ToInt32(r["Id"]) == id);
    }

    void UpdateEligibility()
    {
        if (UI.InDesignMode) return;
        var row = SelectedDonor();

        if (row == null)
        {
            bannerEligibility.Set(BannerKind.Info, "Select a donor",
                "Choose an eligible donor to check their screening and donation gap.");
            lblSummary.Text = "Donor details appear here.";
            btnRecord.Enabled = false;
            return;
        }

        string name = row["Name"]?.ToString() ?? "";
        string group = row["BloodGroup"]?.ToString() ?? "";
        string last = row["LastDonation"]?.ToString() ?? "";
        bool eligible = Convert.ToInt32(row["Eligible"]) == 1;
        int wait = Db.DaysUntilEligible(last);

        lblSummary.Text = $"{name}\nBlood group {group}   ·   weight {row["Weight"]} kg\n" +
                          (string.IsNullOrEmpty(last) ? "No previous donation" : "Last donated " + last);

        if (!eligible)
        {
            bannerEligibility.Set(BannerKind.Danger, "Not eligible",
                "This donor is flagged as not eligible. Update the donor record before collecting blood.");
            btnRecord.Enabled = false;
        }
        else if (wait > 0)
        {
            bannerEligibility.Set(BannerKind.Warning, "Not eligible yet",
                $"A 90-day gap is required between donations. This donor can give blood again in {wait} day(s).");
            btnRecord.Enabled = false;
        }
        else
        {
            bannerEligibility.Set(BannerKind.Success, "Eligible to donate",
                string.IsNullOrEmpty(last)
                    ? "First-time donor, screening passed. Ready to record the collection."
                    : "The donation gap has passed. Ready to record the collection.");
            btnRecord.Enabled = true;
        }
    }

    void UpdateExpiryInfo()
    {
        var expiry = dtDonation.Value.Date.AddDays(35);
        lblExpiryInfo.Text = $"Bags expire on {expiry:dd MMM yyyy}  (35 days)\n" +
                             $"{numUnits.Value} unit(s) ({(int)numUnits.Value * 450} ml) will be added to stock.";
    }

    void RecordDonation()
    {
        var row = SelectedDonor();
        if (row == null) { UI.Warn("Please select a donor first."); return; }

        if (!btnRecord.Enabled)
        {
            UI.Warn("This donor is not eligible to donate right now.");
            return;
        }

        int donorId = Convert.ToInt32(row["Id"]);
        string group = row["BloodGroup"]?.ToString() ?? "";
        int units = (int)numUnits.Value;

        // A whole-blood donation is limited to 2 units (900 ml total; 450 ml per unit).
        if (units < 1 || units > 2)
        {
            UI.Warn("A donor can donate a maximum of 2 units (900 ml) per donation.");
            numUnits.Value = Math.Clamp(units, 1, 2);
            return;
        }

        var date = dtDonation.Value.Date;
        var expiry = date.AddDays(35);

        try
        {
            Db.Exec(@"INSERT INTO Donations(DonorId,BloodGroup,Units,UnitsLeft,DonationDate,ExpiryDate)
                      VALUES(@d,@g,@u,@u,@dt,@ex)",
                ("@d", donorId), ("@g", group), ("@u", units),
                ("@dt", date.ToString("yyyy-MM-dd")), ("@ex", expiry.ToString("yyyy-MM-dd")));

            Db.Exec("UPDATE Donors SET LastDonation=@l WHERE Id=@i",
                ("@l", date.ToString("yyyy-MM-dd")), ("@i", donorId));

            UI.Info($"{units} unit(s) of {group} added to stock.\n" +
                    $"Expiry: {expiry:dd MMM yyyy}.");

            LoadDonors();
            Reload();
            numUnits.Value = 1;
            UpdateExpiryInfo();
        }
        catch (Exception ex)
        {
            UI.Error("Could not record the donation:\n" + ex.Message);
        }
    }

    void Reload()
    {
        if (UI.InDesignMode) return;
        try
        {
            string s = txtSearch.Text.Trim();
            gridDonations.DataSource = Db.Query(
                @"SELECT d.Id, dn.Name AS Donor, d.BloodGroup, d.Units, d.UnitsLeft,
                         d.DonationDate, d.ExpiryDate,
                         CASE WHEN d.UnitsLeft=0 THEN 'Used'
                              WHEN d.ExpiryDate < @t THEN 'Expired'
                              WHEN d.ExpiryDate <= @w THEN 'Expiring soon'
                              ELSE 'Good' END AS Status
                  FROM Donations d
                  JOIN Donors dn ON dn.Id = d.DonorId
                  WHERE dn.Name LIKE @s OR d.BloodGroup LIKE @s OR d.DonationDate LIKE @s
                  ORDER BY d.DonationDate DESC, d.Id DESC",
                ("@t", Db.Today),
                ("@w", DateTime.Today.AddDays(7).ToString("yyyy-MM-dd")),
                ("@s", "%" + s + "%"));
        }
        catch (Exception ex)
        {
            UI.Error("Could not load donation history:\n" + ex.Message);
        }
    }

    void FormatGrid()
    {
        if (!gridDonations.Columns.Contains("Donor")) return;

        gridDonations.Columns["Id"].Visible = false;
        gridDonations.Columns["Donor"].HeaderText = "Donor";
        gridDonations.Columns["Donor"].FillWeight = 120;
        gridDonations.Columns["BloodGroup"].HeaderText = "Group";
        gridDonations.Columns["BloodGroup"].FillWeight = 60;
        gridDonations.Columns["Units"].HeaderText = "Units";
        gridDonations.Columns["Units"].FillWeight = 50;
        gridDonations.Columns["UnitsLeft"].HeaderText = "Left";
        gridDonations.Columns["UnitsLeft"].FillWeight = 45;
        gridDonations.Columns["DonationDate"].HeaderText = "Donated";
        gridDonations.Columns["DonationDate"].FillWeight = 90;
        gridDonations.Columns["ExpiryDate"].HeaderText = "Expires";
        gridDonations.Columns["ExpiryDate"].FillWeight = 90;
        gridDonations.Columns["Status"].HeaderText = "Status";
        gridDonations.Columns["Status"].FillWeight = 90;

        UI.FillAllColumns(gridDonations, "Donor");
        gridDonations.ClearSelection();

        int bags = 0;
        foreach (DataGridViewRow r in gridDonations.Rows)
            bags += Convert.ToInt32(r.Cells["Units"].Value ?? 0);

        chipCount.Text = bags + (bags == 1 ? " bag" : " bags");
        chipCount.Fit();
    }
}
