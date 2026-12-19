using System.Windows.Forms;

namespace BloodBankMS;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try { Db.Init(); }
        catch (Exception ex)
        {
            MessageBox.Show("Could not open the database:\n\n" + ex.Message, "Blood Bank",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Direct login (no setup / registration wall). A new account can be created from the login screen.
        while (true)
        {
            using var login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK) return;

            using var main = new MainForm();
            Application.Run(main);
            if (!main.LoggedOut) return;   // window closed = exit; sign out = back to login
        }
    }
}
