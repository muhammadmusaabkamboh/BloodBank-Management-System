using System.Drawing;
using System.Windows.Forms;

namespace BloodBankMS;

public partial class SettingsPanel : UserControl
{
    public SettingsPanel()
    {
        InitializeComponent();
        UI.StyleGrid(gridUsers);
        gridUsers.DataBindingComplete += (s, e) => FormatUsers();

        btnSave.Click += (s, e) => SaveCredentials();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (UI.InDesignMode) return;

        txtUser.Text = Db.CurrentUser;
        LoadInfo();
    }

    void LoadInfo()
    {
        try
        {
            int users = Db.Int("SELECT COUNT(*) FROM Users");
            lblUsersValue.Text = "Accounts: " + users;
            lblRoleValue.Text = $"Signed in as: {Db.CurrentUser}  ({Db.CurrentRole})";
            lblDbPath.Text = "Database: " + Db.DbPath;

            gridUsers.DataSource = Db.Query("SELECT Id, Username, Role, CreatedAt AS [Created] FROM Users ORDER BY Id");
        }
        catch (Exception ex)
        {
            lblDbPath.Text = "Database unavailable: " + ex.Message;
        }
    }

    void FormatUsers()
    {
        if (!gridUsers.Columns.Contains("Username")) return;
        gridUsers.Columns["Id"].Visible = false;
        gridUsers.Columns["Username"].HeaderText = "Username";
        gridUsers.Columns["Username"].FillWeight = 130;
        gridUsers.Columns["Role"].HeaderText = "Role";
        gridUsers.Columns["Role"].FillWeight = 100;
        gridUsers.Columns["Created"].HeaderText = "Created";
        gridUsers.Columns["Created"].FillWeight = 110;

        UI.FitGrid(gridUsers);
        gridUsers.ClearSelection();
    }

    void SaveCredentials()
    {
        string current = txtCurrent.Text;
        string user = txtUser.Text.Trim();
        string pass = txtPass.Text;
        string confirm = txtConfirm.Text;

        if (current.Length == 0)
        {
            bannerSecurity.Set(BannerKind.Warning, "Current password required",
                "Enter your existing password to confirm this change.");
            txtCurrent.Focus();
            return;
        }

        if (pass != confirm)
        {
            bannerSecurity.Set(BannerKind.Danger, "Passwords do not match",
                "The new password and confirmation must be identical.");
            txtConfirm.Focus();
            return;
        }

        if (!Db.ChangeCredentials(current, user, pass, out string error))
        {
            bannerSecurity.Set(BannerKind.Danger, "Could not update credentials", error);
            return;
        }

        bannerSecurity.Set(BannerKind.Success, "Credentials updated",
            "You will be signed out so you can sign in with the new details.");

        UI.Info("Your credentials were updated.\n\nYou will now be signed out.");
        (FindForm() as MainForm)?.ForceSignOut();
    }
}
