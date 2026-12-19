using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BloodBankMS;

public partial class ReceiversPanel : UserControl
{
    int _selectedId;
    string _altGroup;

    public ReceiversPanel()
    {
        InitializeComponent();
        UI.StyleGrid(gridReceivers);

        txtSearch.TextChanged += (s, e) => Reload();
        gridReceivers.DataBindingComplete += (s, e) => FormatGrid();
        gridReceivers.CellClick += (s, e) =>
        {
            if (e.RowIndex < 0) return;
            FillForm(gridReceivers.Rows[e.RowIndex]);
        };

        cmbGroup.SelectedIndexChanged += (s, e) => UpdateStockBanner();

        btnSave.Click += (s, e) => { if (Persist(false)) { Reload(); ClearForm(); } };
        btnUpdate.Click += (s, e) => { if (_selectedId > 0 && Persist(true)) { Reload(); ClearForm(); } };
        btnClear.Click += (s, e) => ClearForm();
        btnDelete.Click += (s, e) => DeleteReceiver();

        ToggleButtons();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (UI.InDesignMode) return;
        ClearForm();
        Reload();
    }

    void UpdateStockBanner()
    {
        if (UI.InDesignMode) return;
        string g = cmbGroup.Text;
        int exact = Db.ExactStock(g);
        int compatible = Db.CompatibleStock(g);
        string alt = Db.AlternativeGroup(g, 1);

        _altGroup = null;

        if (exact > 0)
        {
            bannerStock.Set(BannerKind.Success, g + " is in stock",
                $"{exact} unit(s) of {g} available. This patient can be added and served directly.");
        }
        else if (compatible > 0)
        {
            _altGroup = alt;
            bannerStock.Set(BannerKind.Warning, g + " not available — compatible alternative found",
                $"No {g} in stock, but {alt} is compatible and can be issued to this patient. It will be linked automatically.");
        }
        else
        {
            bannerStock.Set(BannerKind.Danger, g + " not available",
                $"There is no {g} or compatible stock right now. A receiver cannot be added until this group is available.");
        }
    }

    void Reload()
    {
        if (UI.InDesignMode) return;
        try
        {
            string s = txtSearch.Text.Trim();
            gridReceivers.DataSource = Db.Query(
                @"SELECT Id, Name, Age, Gender, BloodGroup, Phone, City, Hospital, Reason,
                         IFNULL(AltGroup,'-') AS AltGroup, RegDate
                  FROM Receivers
                  WHERE Name LIKE @s OR BloodGroup LIKE @s OR Phone LIKE @s
                        OR City LIKE @s OR Hospital LIKE @s
                  ORDER BY Name COLLATE NOCASE",
                ("@s", "%" + s + "%"));
        }
        catch (Exception ex)
        {
            UI.Error("Could not load receivers:\n" + ex.Message);
        }
    }

    void FormatGrid()
    {
        if (!gridReceivers.Columns.Contains("Name")) return;

        gridReceivers.Columns["Id"].Visible = false;
        gridReceivers.Columns["Age"].Visible = false;
        gridReceivers.Columns["RegDate"].Visible = false;

        gridReceivers.Columns["Name"].HeaderText = "Patient";
        gridReceivers.Columns["Name"].FillWeight = 130;
        gridReceivers.Columns["Gender"].HeaderText = "Gender";
        gridReceivers.Columns["Gender"].FillWeight = 70;
        gridReceivers.Columns["BloodGroup"].HeaderText = "Needs";
        gridReceivers.Columns["BloodGroup"].FillWeight = 65;
        gridReceivers.Columns["AltGroup"].HeaderText = "Issued as";
        gridReceivers.Columns["AltGroup"].FillWeight = 75;
        gridReceivers.Columns["Phone"].HeaderText = "Phone";
        gridReceivers.Columns["Phone"].FillWeight = 105;
        gridReceivers.Columns["City"].HeaderText = "City";
        gridReceivers.Columns["City"].FillWeight = 75;
        gridReceivers.Columns["Hospital"].HeaderText = "Hospital";
        gridReceivers.Columns["Hospital"].FillWeight = 130;
        gridReceivers.Columns["Reason"].HeaderText = "Reason";
        gridReceivers.Columns["Reason"].FillWeight = 165;

        UI.FillAllColumns(gridReceivers, "Name", "Phone", "Hospital", "Reason");
        gridReceivers.ClearSelection();

        chipCount.Text = gridReceivers.Rows.Count + (gridReceivers.Rows.Count == 1 ? " receiver" : " receivers");
        chipCount.Fit();
    }

    void FillForm(DataGridViewRow row)
    {
        _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
        txtName.Text = Str(row, "Name");
        numAge.Value = Clamp(Str(row, "Age"), numAge.Minimum, numAge.Maximum, 30);
        cmbGender.SelectedItem = Str(row, "Gender");
        cmbGroup.SelectedItem = Str(row, "BloodGroup");
        txtPhone.Text = Str(row, "Phone");
        txtCity.Text = Str(row, "City");
        txtHospital.Text = Str(row, "Hospital");
        txtReason.Text = Str(row, "Reason");

        lblFormTitle.Text = "Edit receiver #" + _selectedId;
        lblFormSub.Text = "Update the record, then press Update";
        btnUpdate.Enabled = btnDelete.Enabled = true;
        btnSave.Enabled = false;
        UpdateStockBanner();
    }

    void ClearForm()
    {
        _selectedId = 0;
        _altGroup = null;
        txtName.Clear();
        txtPhone.Clear();
        txtCity.Clear();
        txtHospital.Clear();
        txtReason.Clear();
        numAge.Value = 30;
        cmbGender.SelectedIndex = 0;
        cmbGroup.SelectedIndex = 0;
        gridReceivers.ClearSelection();
        lblFormTitle.Text = "Register receiver";
        lblFormSub.Text = "Checked against live stock before adding";
        ToggleButtons();
        UpdateStockBanner();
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
        string g = cmbGroup.Text;

        if (n.Length < 3) { UI.Warn("Please enter the patient's full name."); txtName.Focus(); return false; }
        if (!UI.IsPhone(ph)) { UI.Warn("Please enter a valid phone number (10–15 digits)."); txtPhone.Focus(); return false; }
        if (string.IsNullOrWhiteSpace(g)) { UI.Warn("Please select the blood group this patient needs."); cmbGroup.Focus(); return false; }

        int exact = Db.ExactStock(g);
        int compatible = Db.CompatibleStock(g);
        string alt = null;

        if (exact == 0)
        {
            if (compatible == 0)
            {
                UpdateStockBanner();
                UI.Warn($"{g} is not available and no compatible blood group has stock.\n\n" +
                        "This receiver cannot be added right now. Record a donation first.");
                return false;
            }

            alt = Db.AlternativeGroup(g, 1);
            string message = $"{g} is not in stock.\n\n" +
                             $"Compatible alternative {alt} is available. Link this patient to {alt}?";
            if (!UI.Ask(message))
            {
                UpdateStockBanner();
                return false;
            }
        }

        if (Db.Int("SELECT COUNT(*) FROM Receivers WHERE Phone=@p AND Id<>@i", ("@p", ph), ("@i", _selectedId)) > 0)
        {
            UI.Warn("A receiver with this phone number is already registered.");
            return false;
        }

        var p = new (string, object)[]
        {
            ("@n", n), ("@a", (int)numAge.Value), ("@g", cmbGender.Text), ("@b", g),
            ("@ph", ph), ("@c", txtCity.Text.Trim()), ("@h", txtHospital.Text.Trim()),
            ("@rs", txtReason.Text.Trim()), ("@alt", alt), ("@i", _selectedId), ("@r", Db.Today)
        };

        try
        {
            if (update)
                Db.Exec(@"UPDATE Receivers SET Name=@n, Age=@a, Gender=@g, BloodGroup=@b, Phone=@ph,
                          City=@c, Hospital=@h, Reason=@rs, AltGroup=@alt WHERE Id=@i", p);
            else
                Db.Exec(@"INSERT INTO Receivers(Name,Age,Gender,BloodGroup,Phone,City,Hospital,Reason,AltGroup,RegDate)
                          VALUES(@n,@a,@g,@b,@ph,@c,@h,@rs,@alt,@r)", p);

            UI.Info(update
                ? "Receiver details updated."
                : alt == null
                    ? "Receiver registered and matched with stock."
                    : $"Receiver registered. Compatible group {alt} reserved for this patient.");
            return true;
        }
        catch (Exception ex)
        {
            UI.Error("Could not save the receiver:\n" + ex.Message);
            return false;
        }
    }

    void DeleteReceiver()
    {
        if (_selectedId <= 0) return;
        if (!UI.Ask("Delete this receiver? Receivers with request history cannot be deleted.")) return;

        try
        {
            Db.Exec("DELETE FROM Receivers WHERE Id=@i", ("@i", _selectedId));
            Reload();
            ClearForm();
            UI.Info("Receiver deleted.");
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            UI.Warn("This receiver has request history and cannot be deleted.\n" +
                    "The record is kept for blood safety and reporting.");
        }
    }

    static string Str(DataGridViewRow r, string col) => r.Cells[col].Value?.ToString() ?? "";

    static decimal Clamp(string raw, decimal min, decimal max, decimal fallback)
    {
        return decimal.TryParse(raw, out var v) ? Math.Clamp(v, min, max) : fallback;
    }
}
