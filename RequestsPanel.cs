using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BloodBankMS;

public partial class RequestsPanel : UserControl
{
    DataTable _receivers = new();

    public RequestsPanel()
    {
        InitializeComponent();
        UI.StyleGrid(gridRequests);

        cmbFilter.SelectedIndex = 0;
        cmbPriority.SelectedIndex = 0;

        cmbReceiver.SelectedIndexChanged += (s, e) => UpdateStockBanner();
        numUnits.ValueChanged += (s, e) => UpdateStockBanner();
        txtSearch.TextChanged += (s, e) => Reload();
        cmbFilter.SelectedIndexChanged += (s, e) => Reload();
        gridRequests.DataBindingComplete += (s, e) => FormatGrid();
        gridRequests.SelectionChanged += (s, e) => ToggleButtons();

        btnCreate.Click += (s, e) => CreateRequest();
        btnApprove.Click += (s, e) => ApproveSelected();
        btnReject.Click += (s, e) => RejectSelected();

        ToggleButtons();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (UI.InDesignMode) return;
        LoadReceivers();
        Reload();
    }

    void LoadReceivers()
    {
        try
        {
            _receivers = Db.Query(
                @"SELECT Id, Name, BloodGroup, IFNULL(AltGroup,'') AS AltGroup,
                         Name || '   ·   needs ' || BloodGroup ||
                         CASE WHEN IFNULL(AltGroup,'')<>'' THEN '  (reserved as ' || AltGroup || ')' ELSE '' END AS Display
                  FROM Receivers
                  ORDER BY Name COLLATE NOCASE");

            cmbReceiver.DataSource = null;
            cmbReceiver.DisplayMember = "Display";
            cmbReceiver.ValueMember = "Id";
            cmbReceiver.DataSource = _receivers;
            cmbReceiver.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            UI.Error("Could not load receivers:\n" + ex.Message);
        }
    }

    DataRow SelectedReceiver()
    {
        if (cmbReceiver.SelectedValue == null) return null;
        int id = Convert.ToInt32(cmbReceiver.SelectedValue);
        return _receivers.Rows.Cast<DataRow>().FirstOrDefault(r => Convert.ToInt32(r["Id"]) == id);
    }

    void UpdateStockBanner()
    {
        if (UI.InDesignMode) return;
        var row = SelectedReceiver();
        if (row == null)
        {
            bannerStock.Set(BannerKind.Info, "Stock check",
                "Pick a receiver to see whether the needed group is available.");
            return;
        }

        string g = row["BloodGroup"]?.ToString() ?? "";
        int units = (int)numUnits.Value;
        int exact = Db.ExactStock(g);
        int compatible = Db.CompatibleStock(g);

        if (exact >= units)
        {
            bannerStock.Set(BannerKind.Success, $"{g} available",
                $"{exact} unit(s) in stock. This request can be issued right away.");
        }
        else if (compatible >= units)
        {
            string alt = Db.AlternativeGroup(g, units);
            bannerStock.Set(BannerKind.Warning, $"{g} short — compatible stock available",
                alt == null
                    ? $"Only {exact} unit(s) of {g}. Compatible groups together cover the request."
                    : $"Only {exact} unit(s) of {g}. The request can be covered with {alt} and other compatible groups.");
        }
        else
        {
            bannerStock.Set(BannerKind.Danger, "Insufficient stock",
                $"Only {compatible} compatible unit(s) available for {units} needed. The request will stay Pending until stock arrives.");
        }
    }

    void CreateRequest()
    {
        var row = SelectedReceiver();
        if (row == null) { UI.Warn("Please select a receiver."); return; }

        int units = (int)numUnits.Value;
        string g = row["BloodGroup"]?.ToString() ?? "";

        if (Db.CompatibleStock(g) < units &&
            !UI.Ask($"Only {Db.CompatibleStock(g)} compatible unit(s) are available for this {units}-unit request.\n\n" +
                    "Create the request now as Pending?"))
            return;

        try
        {
            Db.Exec(@"INSERT INTO Requests(ReceiverId,BloodGroup,Units,RequestDate,Status,Priority)
                      VALUES(@r,@g,@u,@d,'Pending',@p)",
                ("@r", Convert.ToInt32(row["Id"])), ("@g", g), ("@u", units),
                ("@d", Db.Today), ("@p", cmbPriority.Text));

            UI.Info("Request created. It is waiting in the list for approval.");
            numUnits.Value = 1;
            cmbPriority.SelectedIndex = 0;
            Reload();
        }
        catch (Exception ex)
        {
            UI.Error("Could not create the request:\n" + ex.Message);
        }
    }

    int SelectedRequestId()
    {
        if (gridRequests.CurrentRow == null || gridRequests.CurrentRow.Index < 0) return 0;
        var cell = gridRequests.CurrentRow.Cells["Id"].Value;
        return cell == null ? 0 : Convert.ToInt32(cell);
    }

    string SelectedStatus()
    {
        if (gridRequests.CurrentRow == null || gridRequests.CurrentRow.Index < 0) return "";
        return gridRequests.CurrentRow.Cells["Status"].Value?.ToString() ?? "";
    }

    void ToggleButtons()
    {
        bool pending = SelectedRequestId() > 0 && SelectedStatus() == "Pending";
        btnApprove.Enabled = pending;
        btnReject.Enabled = pending;
    }

    void ApproveSelected()
    {
        int id = SelectedRequestId();
        if (id <= 0) { UI.Warn("Select a pending request first."); return; }
        if (SelectedStatus() != "Pending") { UI.Warn("Only pending requests can be approved."); return; }

        if (!UI.Ask("Approve this request and issue the blood now?\n\n" +
                    "Stock is deducted automatically (earliest expiry first, compatible groups if needed)."))
            return;

        if (Db.Approve(id, out string result))
        {
            UI.Info("Request approved and issued.\n\n" + result +
                    "\n\nThe request has moved to Reports.");
            Reload();
            if (gridRequests.Rows.Count > 0) gridRequests.Rows[0].Selected = true;
        }
        else
        {
            UI.Warn("Could not approve the request.\n\n" + result);
        }
    }

    void RejectSelected()
    {
        int id = SelectedRequestId();
        if (id <= 0) { UI.Warn("Select a pending request first."); return; }
        if (SelectedStatus() != "Pending") { UI.Warn("Only pending requests can be rejected."); return; }

        if (!UI.Ask("Reject this request? It will stay visible in the list as Rejected.")) return;

        try
        {
            Db.Exec("UPDATE Requests SET Status='Rejected' WHERE Id=@i AND Status='Pending'", ("@i", id));
            Reload();
            UI.Info("Request rejected. It remains visible for follow-up.");
        }
        catch (Exception ex)
        {
            UI.Error("Could not reject the request:\n" + ex.Message);
        }
    }

    void Reload()
    {
        if (UI.InDesignMode) return;
        try
        {
            string where = "q.Status <> 'Approved'";
            var p = new List<(string, object)> { ("@s", "%" + txtSearch.Text.Trim() + "%") };

            switch (cmbFilter.SelectedIndex)
            {
                case 1: where += " AND q.Status='Pending'"; break;
                case 2: where += " AND q.Status='Pending' AND q.Priority='Urgent'"; break;
                case 3: where += " AND q.Status='Rejected'"; break;
            }

            gridRequests.DataSource = Db.Query(
                $@"SELECT q.Id, r.Name AS Receiver, q.BloodGroup,
                          IFNULL(r.AltGroup,'-') AS AltGroup,
                          q.Units, q.Priority, q.Status, q.RequestDate
                   FROM Requests q
                   JOIN Receivers r ON r.Id = q.ReceiverId
                   WHERE {where}
                     AND (r.Name LIKE @s OR q.BloodGroup LIKE @s OR q.Status LIKE @s OR q.Priority LIKE @s)
                   ORDER BY CASE q.Status WHEN 'Pending' THEN 0 ELSE 1 END,
                            CASE q.Priority WHEN 'Urgent' THEN 0 ELSE 1 END,
                            q.Id DESC",
                p.ToArray());
        }
        catch (Exception ex)
        {
            UI.Error("Could not load requests:\n" + ex.Message);
        }
    }

    void FormatGrid()
    {
        if (!gridRequests.Columns.Contains("Receiver")) return;

        gridRequests.Columns["Id"].HeaderText = "Req #";
        gridRequests.Columns["Id"].FillWeight = 55;
        gridRequests.Columns["Receiver"].HeaderText = "Receiver";
        gridRequests.Columns["Receiver"].FillWeight = 135;
        gridRequests.Columns["BloodGroup"].HeaderText = "Needs";
        gridRequests.Columns["BloodGroup"].FillWeight = 65;
        gridRequests.Columns["AltGroup"].HeaderText = "Reserve as";
        gridRequests.Columns["AltGroup"].FillWeight = 75;
        gridRequests.Columns["Units"].HeaderText = "Units";
        gridRequests.Columns["Units"].FillWeight = 50;
        gridRequests.Columns["Priority"].HeaderText = "Priority";
        gridRequests.Columns["Priority"].FillWeight = 75;
        gridRequests.Columns["Status"].HeaderText = "Status";
        gridRequests.Columns["Status"].FillWeight = 80;
        gridRequests.Columns["RequestDate"].HeaderText = "Requested";
        gridRequests.Columns["RequestDate"].FillWeight = 90;

        UI.FillAllColumns(gridRequests, "Receiver");
        gridRequests.ClearSelection();
        ToggleButtons();

        chipCount.Text = gridRequests.Rows.Count +
                         (gridRequests.Rows.Count == 1 ? " request" : " requests");
        chipCount.Fit();
    }

    /// <summary>Called from the notification bell so pending requests are ready for approval.</summary>
    public void FocusPending()
    {
        if (UI.InDesignMode) return;
        cmbFilter.SelectedIndex = 1;
        txtSearch.Clear();
        Reload();

        if (gridRequests.Rows.Count > 0)
        {
            gridRequests.Focus();
            gridRequests.Rows[0].Selected = true;
            gridRequests.CurrentCell = gridRequests.Rows[0].Cells["Receiver"];
        }
        else
        {
            UI.Info("There are no pending blood requests right now.");
        }
    }
}
