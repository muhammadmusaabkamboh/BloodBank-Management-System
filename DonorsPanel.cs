using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BloodBankMS;

public partial class DonorsPanel : UserControl
{
    int _selectedId;
    bool _syncingChecks;

    public DonorsPanel()
    {
        InitializeComponent();
        UI.StyleGrid(gridDonors);

        chkDiseases.Items.AddRange(UI.Diseases);
        chkDiseases.ItemCheck += ChkDiseases_ItemCheck;
        numWeight.ValueChanged += (s, e) => UpdateEligibility();
        numHemoglobin.ValueChanged += (s, e) => UpdateEligibility();
        numAge.ValueChanged += (s, e) => UpdateEligibility();
        chkDiseases.SelectedIndexChanged += (s, e) => UpdateEligibility();

        txtSearch.TextChanged += (s, e) => Reload();
        gridDonors.DataBindingComplete += (s, e) => FormatGrid();
        gridDonors.CellClick += (s, e) =>
        {
            if (e.RowIndex < 0) return;
            FillForm(gridDonors.Rows[e.RowIndex]);
        };

        btnSave.Click += (s, e) => { if (Persist(false)) { Reload(); ClearForm(); } };
        btnUpdate.Click += (s, e) => { if (_selectedId > 0 && Persist(true)) { Reload(); ClearForm(); } };
        btnClear.Click += (s, e) => ClearForm();
        btnDelete.Click += (s, e) => DeleteDonor();

        ToggleButtons();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (UI.InDesignMode) return;
        ClearForm();
        Reload();
    }

    void ChkDiseases_ItemCheck(object sender, ItemCheckEventArgs e)
    {
        if (_syncingChecks) return;
        _syncingChecks = true;
        try
        {
            string item = chkDiseases.Items[e.Index]?.ToString() ?? "";
            if (e.NewValue == CheckState.Checked)
            {
                for (int i = 0; i < chkDiseases.Items.Count; i++)
                {
                    if (i == e.Index) continue;
                    if (item == "None" || chkDiseases.Items[i]?.ToString() == "None")
                        chkDiseases.SetItemChecked(i, false);
                }
            }
        }
        finally { _syncingChecks = false; }

        BeginInvoke(new Action(UpdateEligibility));
    }

    List<string> SelectedDiseases() =>
        chkDiseases.CheckedItems.Cast<object>()
            .Select(x => x?.ToString() ?? "")
            .Where(x => !string.IsNullOrWhiteSpace(x) && x != "None")
            .ToList();

    void UpdateEligibility()
    {
        if (UI.InDesignMode) return;
        int weight = (int)numWeight.Value;
        double hemoglobin = (double)numHemoglobin.Value;
        int age = (int)numAge.Value;
        var diseases = SelectedDiseases();

        if (weight < 50)
            bannerEligibility.Set(BannerKind.Danger, "Not eligible — underweight",
                "A donor must weigh at least 50 kg. This person cannot be added.");
        else if (hemoglobin < 12.5)
            bannerEligibility.Set(BannerKind.Danger, "Not eligible — low hemoglobin",
                "Hemoglobin must be at least 12.5 g/dL. This person cannot be added.");
        else if (diseases.Count > 0)
            bannerEligibility.Set(BannerKind.Danger, "Not eligible — medical condition",
                string.Join(", ", diseases) + " is a disqualifying condition. This person cannot be added.");
        else if (age < 18 || age > 65)
            bannerEligibility.Set(BannerKind.Danger, "Not eligible — age",
                "Donors must be between 18 and 65 years old.");
        else
            bannerEligibility.Set(BannerKind.Success, "Eligible to donate",
                "Weight and health screening passed. This donor can be registered.");
    }

    void Reload()
    {
        if (UI.InDesignMode) return;
        try
        {
            string s = txtSearch.Text.Trim();
            gridDonors.DataSource = Db.Query(
                @"SELECT Id, Name, Age, Gender, BloodGroup, Phone, City, Address,
                         Weight, Hemoglobin, IFNULL(Diseases,'None') AS Diseases,
                         IFNULL(LastDonation,'-') AS LastDonation, RegDate,
                         CASE WHEN Eligible=1 THEN 'Eligible' ELSE 'Not eligible' END AS Eligibility
                  FROM Donors
                  WHERE Name LIKE @s OR BloodGroup LIKE @s OR Phone LIKE @s OR City LIKE @s
                  ORDER BY Name COLLATE NOCASE",
                ("@s", "%" + s + "%"));
        }
        catch (Exception ex)
        {
            UI.Error("Could not load donors:\n" + ex.Message);
        }
    }

    void FormatGrid()
    {
        if (!gridDonors.Columns.Contains("Name")) return;

        gridDonors.Columns["Id"].Visible = false;
        gridDonors.Columns["Address"].Visible = false;
        gridDonors.Columns["RegDate"].Visible = false;
        gridDonors.Columns["Diseases"].Visible = false;
        gridDonors.Columns["Age"].Visible = false;

        gridDonors.Columns["Name"].HeaderText = "Donor";
        gridDonors.Columns["Name"].FillWeight = 130;
        gridDonors.Columns["Gender"].HeaderText = "Gender";
        gridDonors.Columns["Gender"].FillWeight = 70;
        gridDonors.Columns["BloodGroup"].HeaderText = "Group";
        gridDonors.Columns["BloodGroup"].FillWeight = 65;
        gridDonors.Columns["Phone"].HeaderText = "Phone";
        gridDonors.Columns["Phone"].FillWeight = 110;
        gridDonors.Columns["City"].HeaderText = "City";
        gridDonors.Columns["City"].FillWeight = 80;
        gridDonors.Columns["Weight"].HeaderText = "Weight";
        gridDonors.Columns["Weight"].FillWeight = 65;
        gridDonors.Columns["Hemoglobin"].HeaderText = "Hb";
        gridDonors.Columns["Hemoglobin"].FillWeight = 55;
        gridDonors.Columns["LastDonation"].HeaderText = "Last donation";
        gridDonors.Columns["LastDonation"].FillWeight = 100;
        gridDonors.Columns["Eligibility"].HeaderText = "Status";
        gridDonors.Columns["Eligibility"].FillWeight = 85;

        UI.FillAllColumns(gridDonors, "Name", "Phone");
        gridDonors.ClearSelection();

        chipCount.Text = gridDonors.Rows.Count + (gridDonors.Rows.Count == 1 ? " donor" : " donors");
        chipCount.Fit();
    }

    void FillForm(DataGridViewRow row)
    {
        _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
        txtName.Text = Str(row, "Name");
        numAge.Value = Clamp(Str(row, "Age"), numAge.Minimum, numAge.Maximum, 25);
        cmbGender.SelectedItem = Str(row, "Gender");
        cmbGroup.SelectedItem = Str(row, "BloodGroup");
        txtPhone.Text = Str(row, "Phone");
        txtCity.Text = Str(row, "City");
        txtAddress.Text = Str(row, "Address");
        numWeight.Value = Clamp(Str(row, "Weight"), numWeight.Minimum, numWeight.Maximum, 60);
        numHemoglobin.Value = Clamp(Str(row, "Hemoglobin"), numHemoglobin.Minimum, numHemoglobin.Maximum, 13.0m);

        SetCheckedDiseases(Str(row, "Diseases"));
        UpdateEligibility();

        lblFormTitle.Text = "Edit donor #" + _selectedId;
        lblFormSub.Text = "Update the record, then press Update";
        btnUpdate.Enabled = btnDelete.Enabled = true;
        btnSave.Enabled = false;
    }

    void SetCheckedDiseases(string raw)
    {
        _syncingChecks = true;
        try
        {
            for (int i = 0; i < chkDiseases.Items.Count; i++) chkDiseases.SetItemChecked(i, false);
            var parts = (raw ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            if (parts.Count == 0 || parts.Contains("None"))
            {
                int none = chkDiseases.Items.IndexOf("None");
                if (none >= 0) chkDiseases.SetItemChecked(none, true);
                return;
            }
            foreach (var p in parts)
            {
                int idx = chkDiseases.Items.IndexOf(p);
                if (idx >= 0) chkDiseases.SetItemChecked(idx, true);
            }
        }
        finally { _syncingChecks = false; }
    }

    void ClearForm()
    {
        _selectedId = 0;
        txtName.Clear();
        txtPhone.Clear();
        txtCity.Clear();
        txtAddress.Clear();
        numAge.Value = 25;
        numWeight.Value = 60;
        numHemoglobin.Value = 13.0m;
        cmbGender.SelectedIndex = 0;
        cmbGroup.SelectedIndex = 0;
        SetCheckedDiseases("None");
        gridDonors.ClearSelection();
        lblFormTitle.Text = "Register donor";
        lblFormSub.Text = "Donors are screened before they can be added";
        ToggleButtons();
        UpdateEligibility();
    }

    void ToggleButtons()
    {
        btnSave.Enabled = _selectedId == 0;
        btnUpdate.Enabled = btnDelete.Enabled = _selectedId > 0;
    }

    bool Persist(bool update)
    {
        string n = txtName.Text.Trim();
        string ph = txtPhone.Text.Trim();
        int weight = (int)numWeight.Value;
        double hemoglobin = (double)numHemoglobin.Value;
        var diseases = SelectedDiseases();

        if (n.Length < 3) { UI.Warn("Please enter the donor's full name."); txtName.Focus(); return false; }
        if (!UI.IsPhone(ph)) { UI.Warn("Please enter a valid phone number (10–15 digits)."); txtPhone.Focus(); return false; }

        string block = Db.DonorBlockReason((int)numAge.Value, weight, hemoglobin, diseases);
        if (block != null)
        {
            UpdateEligibility();
            UI.Warn(block + "\n\nThis person cannot be registered as a donor.");
            return false;
        }

        if (Db.Int("SELECT COUNT(*) FROM Donors WHERE Phone=@p AND Id<>@i", ("@p", ph), ("@i", _selectedId)) > 0)
        {
            UI.Warn("A donor with this phone number is already registered.");
            return false;
        }

        string diseaseText = diseases.Count == 0 ? "None" : string.Join(", ", diseases);
        var p = new (string, object)[]
        {
            ("@n", n), ("@a", (int)numAge.Value), ("@g", cmbGender.Text), ("@b", cmbGroup.Text),
            ("@ph", ph), ("@c", txtCity.Text.Trim()), ("@ad", txtAddress.Text.Trim()),
            ("@w", weight), ("@hb", hemoglobin), ("@ds", diseaseText), ("@i", _selectedId), ("@r", Db.Today)
        };

        try
        {
            if (update)
                Db.Exec(@"UPDATE Donors SET Name=@n, Age=@a, Gender=@g, BloodGroup=@b, Phone=@ph,
                          City=@c, Address=@ad, Weight=@w, Hemoglobin=@hb, Diseases=@ds, Eligible=1 WHERE Id=@i", p);
            else
                Db.Exec(@"INSERT INTO Donors(Name,Age,Gender,BloodGroup,Phone,City,Address,Weight,Hemoglobin,Diseases,Eligible,RegDate)
                          VALUES(@n,@a,@g,@b,@ph,@c,@ad,@w,@hb,@ds,1,@r)", p);

            UI.Info(update ? "Donor details updated." : "Donor registered successfully.");
            return true;
        }
        catch (Exception ex)
        {
            UI.Error("Could not save the donor:\n" + ex.Message);
            return false;
        }
    }

    void DeleteDonor()
    {
        if (_selectedId <= 0) return;
        if (!UI.Ask("Delete this donor? Donors with donations cannot be deleted.")) return;

        try
        {
            Db.Exec("DELETE FROM Donors WHERE Id=@i", ("@i", _selectedId));
            Reload();
            ClearForm();
            UI.Info("Donor deleted.");
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            UI.Warn("This donor has donation history and cannot be deleted.\n" +
                    "The record is kept for blood safety and reporting.");
        }
    }

    static string Str(DataGridViewRow r, string col) => r.Cells[col].Value?.ToString() ?? "";

    static decimal Clamp(string raw, decimal min, decimal max, decimal fallback)
    {
        return decimal.TryParse(raw, out var v) ? Math.Clamp(v, min, max) : fallback;
    }
}
