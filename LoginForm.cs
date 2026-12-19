using System.Drawing;
using System.Windows.Forms;

namespace BloodBankMS;

public partial class LoginForm : Form
{
    int _tries;

    public LoginForm()
    {
        InitializeComponent();
        Icon = AppIcon.Value;

        btnSignIn.Click += (s, e) => DoLogin();
        chkShow.CheckedChanged += (s, e) => txtPass.UseSystemPasswordChar = !chkShow.Checked;
        linkRegister.LinkClicked += (s, e) => OpenRegister();
        Shown += (s, e) => txtUser.Focus();
    }

    void DoLogin()
    {
        if (Db.Verify(txtUser.Text, txtPass.Text))
        {
            DialogResult = DialogResult.OK;
            return;
        }

        _tries++;
        lblError.ForeColor = Theme.Primary;
        lblError.Text = $"Invalid username or password  ({_tries}/5)";
        txtPass.Clear();
        txtPass.Focus();

        if (_tries >= 5)
        {
            UI.Warn("Too many failed attempts. The application will close.");
            DialogResult = DialogResult.Cancel;
        }
    }

    void OpenRegister()
    {
        using var form = new RegisterForm();
        if (form.ShowDialog(this) != DialogResult.OK) return;

        txtUser.Text = form.CreatedUsername ?? "";
        txtPass.Clear();
        lblError.ForeColor = Theme.Success;
        lblError.Text = "Account created successfully. Please sign in.";
        txtPass.Focus();
    }
}
