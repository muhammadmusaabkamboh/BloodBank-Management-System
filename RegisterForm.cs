using System.Windows.Forms;

namespace BloodBankMS;

public partial class RegisterForm : Form
{
    public string CreatedUsername { get; private set; }

    public RegisterForm()
    {
        InitializeComponent();
        Icon = AppIcon.Value;

        btnCreate.Click += (s, e) => Create();
        linkBack.LinkClicked += (s, e) => DialogResult = DialogResult.Cancel;
        Shown += (s, e) => txtUser.Focus();
    }

    void Create()
    {
        string user = txtUser.Text.Trim();
        string pass = txtPass.Text;

        if (pass != txtConfirm.Text)
        {
            lblError.Text = "Passwords do not match.";
            txtConfirm.Focus();
            return;
        }

        if (!Db.CreateUser(user, pass, "Staff", out string error))
        {
            lblError.Text = error;
            return;
        }

        CreatedUsername = user;
        DialogResult = DialogResult.OK;
    }
}
