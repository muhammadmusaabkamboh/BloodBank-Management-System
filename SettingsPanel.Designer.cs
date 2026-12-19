namespace BloodBankMS;

partial class SettingsPanel
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.root = new System.Windows.Forms.TableLayoutPanel();
        this.credCard = new BloodBankMS.Card();
        this.formTable = new System.Windows.Forms.TableLayoutPanel();
        this.lblCurrent = new System.Windows.Forms.Label();
        this.txtCurrent = new System.Windows.Forms.TextBox();
        this.lblUser = new System.Windows.Forms.Label();
        this.txtUser = new System.Windows.Forms.TextBox();
        this.lblPass = new System.Windows.Forms.Label();
        this.txtPass = new System.Windows.Forms.TextBox();
        this.lblConfirm = new System.Windows.Forms.Label();
        this.txtConfirm = new System.Windows.Forms.TextBox();
        this.bannerSecurity = new BloodBankMS.Banner();
        this.buttonsPanel = new System.Windows.Forms.Panel();
        this.btnSave = new BloodBankMS.RoundedButton();
        this.lblCredSub = new System.Windows.Forms.Label();
        this.lblCredTitle = new System.Windows.Forms.Label();
        this.right = new System.Windows.Forms.TableLayoutPanel();
        this.infoCard = new BloodBankMS.Card();
        this.lblDbPath = new System.Windows.Forms.Label();
        this.lblRoleValue = new System.Windows.Forms.Label();
        this.lblUsersValue = new System.Windows.Forms.Label();
        this.lblInfoSub = new System.Windows.Forms.Label();
        this.lblInfoTitle = new System.Windows.Forms.Label();
        this.usersCard = new BloodBankMS.Card();
        this.gridUsers = new System.Windows.Forms.DataGridView();
        this.lblUsersSub = new System.Windows.Forms.Label();
        this.lblUsersTitle = new System.Windows.Forms.Label();
        this.root.SuspendLayout();
        this.credCard.SuspendLayout();
        this.formTable.SuspendLayout();
        this.buttonsPanel.SuspendLayout();
        this.right.SuspendLayout();
        this.infoCard.SuspendLayout();
        this.usersCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).BeginInit();
        this.SuspendLayout();
        // 
        // root
        // 
        this.root.ColumnCount = 2;
        this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(440)));
        this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.root.Controls.Add(this.credCard, 0, 0);
        this.root.Controls.Add(this.right, 1, 0);
        this.root.Dock = System.Windows.Forms.DockStyle.Fill;
        this.root.Location = new System.Drawing.Point(UI.Px(24), UI.Px(24));
        this.root.Name = "root";
        this.root.RowCount = 1;
        this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.root.TabIndex = 0;
        // 
        // credCard
        // 
        this.credCard.Controls.Add(this.formTable);
        this.credCard.Controls.Add(this.buttonsPanel);
        this.credCard.Controls.Add(this.lblCredSub);
        this.credCard.Controls.Add(this.lblCredTitle);
        this.credCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.credCard.Location = new System.Drawing.Point(0, 0);
        this.credCard.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(16), 0);
        this.credCard.Name = "credCard";
        this.credCard.Padding = new System.Windows.Forms.Padding(UI.Px(22), UI.Px(16), UI.Px(22), UI.Px(18));
        this.credCard.Size = new System.Drawing.Size(UI.Px(424), UI.Px(676));
        this.credCard.TabIndex = 0;
        // 
        // formTable
        // 
        this.formTable.ColumnCount = 1;
        this.formTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.formTable.Controls.Add(this.lblCurrent, 0, 0);
        this.formTable.Controls.Add(this.txtCurrent, 0, 1);
        this.formTable.Controls.Add(this.lblUser, 0, 2);
        this.formTable.Controls.Add(this.txtUser, 0, 3);
        this.formTable.Controls.Add(this.lblPass, 0, 4);
        this.formTable.Controls.Add(this.txtPass, 0, 5);
        this.formTable.Controls.Add(this.lblConfirm, 0, 6);
        this.formTable.Controls.Add(this.txtConfirm, 0, 7);
        this.formTable.Controls.Add(this.bannerSecurity, 0, 8);
        this.formTable.Dock = System.Windows.Forms.DockStyle.Fill;
        this.formTable.Location = new System.Drawing.Point(UI.Px(22), UI.Px(70));
        this.formTable.Name = "formTable";
        this.formTable.RowCount = 9;
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(36)));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(36)));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(36)));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(36)));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(84)));
        this.formTable.Size = new System.Drawing.Size(UI.Px(380), UI.Px(400));
        this.formTable.TabIndex = 0;
        // 
        // lblCurrent
        // 
        this.lblCurrent.AutoSize = true;
        this.lblCurrent.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblCurrent.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblCurrent.Margin = new System.Windows.Forms.Padding(0, UI.Px(8), 0, UI.Px(2));
        this.lblCurrent.Name = "lblCurrent";
        this.lblCurrent.Size = new System.Drawing.Size(UI.Px(140), UI.Px(18));
        this.lblCurrent.TabIndex = 0;
        this.lblCurrent.Text = "Current password";
        // 
        // txtCurrent
        // 
        this.txtCurrent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtCurrent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtCurrent.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtCurrent.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(4));
        this.txtCurrent.Name = "txtCurrent";
        this.txtCurrent.PlaceholderText = "Enter your current password";
        this.txtCurrent.Size = new System.Drawing.Size(UI.Px(380), UI.Px(30));
        this.txtCurrent.TabIndex = 0;
        this.txtCurrent.UseSystemPasswordChar = true;
        // 
        // lblUser
        // 
        this.lblUser.AutoSize = true;
        this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblUser.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblUser.Margin = new System.Windows.Forms.Padding(0, UI.Px(8), 0, UI.Px(2));
        this.lblUser.Name = "lblUser";
        this.lblUser.Size = new System.Drawing.Size(UI.Px(120), UI.Px(18));
        this.lblUser.TabIndex = 2;
        this.lblUser.Text = "Username";
        // 
        // txtUser
        // 
        this.txtUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtUser.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtUser.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtUser.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(4));
        this.txtUser.Name = "txtUser";
        this.txtUser.PlaceholderText = "Username (min 3 characters, no spaces)";
        this.txtUser.Size = new System.Drawing.Size(UI.Px(380), UI.Px(30));
        this.txtUser.TabIndex = 1;
        // 
        // lblPass
        // 
        this.lblPass.AutoSize = true;
        this.lblPass.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblPass.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblPass.Margin = new System.Windows.Forms.Padding(0, UI.Px(8), 0, UI.Px(2));
        this.lblPass.Name = "lblPass";
        this.lblPass.Size = new System.Drawing.Size(UI.Px(160), UI.Px(18));
        this.lblPass.TabIndex = 4;
        this.lblPass.Text = "New password";
        // 
        // txtPass
        // 
        this.txtPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtPass.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtPass.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtPass.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(4));
        this.txtPass.Name = "txtPass";
        this.txtPass.PlaceholderText = "At least 6 characters";
        this.txtPass.Size = new System.Drawing.Size(UI.Px(380), UI.Px(30));
        this.txtPass.TabIndex = 2;
        this.txtPass.UseSystemPasswordChar = true;
        // 
        // lblConfirm
        // 
        this.lblConfirm.AutoSize = true;
        this.lblConfirm.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblConfirm.Margin = new System.Windows.Forms.Padding(0, UI.Px(8), 0, UI.Px(2));
        this.lblConfirm.Name = "lblConfirm";
        this.lblConfirm.Size = new System.Drawing.Size(UI.Px(160), UI.Px(18));
        this.lblConfirm.TabIndex = 6;
        this.lblConfirm.Text = "Confirm new password";
        // 
        // txtConfirm
        // 
        this.txtConfirm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtConfirm.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtConfirm.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtConfirm.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(4));
        this.txtConfirm.Name = "txtConfirm";
        this.txtConfirm.PlaceholderText = "Repeat the new password";
        this.txtConfirm.Size = new System.Drawing.Size(UI.Px(380), UI.Px(30));
        this.txtConfirm.TabIndex = 3;
        this.txtConfirm.UseSystemPasswordChar = true;
        // 
        // bannerSecurity
        // 
        this.bannerSecurity.BackColor = System.Drawing.Color.Transparent;
        this.bannerSecurity.Body = "Changing your credentials signs you out so the new details can be used.";
        this.bannerSecurity.Dock = System.Windows.Forms.DockStyle.Fill;
        this.bannerSecurity.Location = new System.Drawing.Point(0, UI.Px(0));
        this.bannerSecurity.Margin = new System.Windows.Forms.Padding(0, UI.Px(6), 0, 0);
        this.bannerSecurity.Name = "bannerSecurity";
        this.bannerSecurity.Size = new System.Drawing.Size(UI.Px(380), UI.Px(78));
        this.bannerSecurity.TabIndex = 8;
        this.bannerSecurity.Title = "Security";
        // 
        // buttonsPanel
        // 
        this.buttonsPanel.Controls.Add(this.btnSave);
        this.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.buttonsPanel.Location = new System.Drawing.Point(UI.Px(22), UI.Px(588));
        this.buttonsPanel.Name = "buttonsPanel";
        this.buttonsPanel.Padding = new System.Windows.Forms.Padding(0, UI.Px(8), 0, 0);
        this.buttonsPanel.Size = new System.Drawing.Size(UI.Px(380), UI.Px(70));
        this.buttonsPanel.TabIndex = 3;
        // 
        // btnSave
        // 
        this.btnSave.BackColor = System.Drawing.Color.Transparent;
        this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.Location = new System.Drawing.Point(0, UI.Px(8));
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(UI.Px(380), UI.Px(62));
        this.btnSave.TabIndex = 0;
        this.btnSave.Text = "Save credentials";
        // 
        // lblCredSub
        // 
        this.lblCredSub.AutoSize = true;
        this.lblCredSub.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblCredSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblCredSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblCredSub.Location = new System.Drawing.Point(UI.Px(22), UI.Px(42));
        this.lblCredSub.Name = "lblCredSub";
        this.lblCredSub.Size = new System.Drawing.Size(UI.Px(380), UI.Px(24));
        this.lblCredSub.TabIndex = 1;
        this.lblCredSub.Text = "Update the username or password for this account";
        // 
        // lblCredTitle
        // 
        this.lblCredTitle.AutoSize = true;
        this.lblCredTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblCredTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblCredTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblCredTitle.Location = new System.Drawing.Point(UI.Px(22), UI.Px(16));
        this.lblCredTitle.Name = "lblCredTitle";
        this.lblCredTitle.Size = new System.Drawing.Size(UI.Px(220), UI.Px(26));
        this.lblCredTitle.TabIndex = 0;
        this.lblCredTitle.Text = "Account credentials";
        // 
        // right
        // 
        this.right.ColumnCount = 1;
        this.right.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.right.Controls.Add(this.infoCard, 0, 0);
        this.right.Controls.Add(this.usersCard, 0, 1);
        this.right.Dock = System.Windows.Forms.DockStyle.Fill;
        this.right.Location = new System.Drawing.Point(UI.Px(440), 0);
        this.right.Name = "right";
        this.right.RowCount = 2;
        this.right.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(210)));
        this.right.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.right.Size = new System.Drawing.Size(UI.Px(584), UI.Px(676));
        this.right.TabIndex = 1;
        // 
        // infoCard
        // 
        this.infoCard.Controls.Add(this.lblDbPath);
        this.infoCard.Controls.Add(this.lblRoleValue);
        this.infoCard.Controls.Add(this.lblUsersValue);
        this.infoCard.Controls.Add(this.lblInfoSub);
        this.infoCard.Controls.Add(this.lblInfoTitle);
        this.infoCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.infoCard.Location = new System.Drawing.Point(0, 0);
        this.infoCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(16));
        this.infoCard.Name = "infoCard";
        this.infoCard.Padding = new System.Windows.Forms.Padding(UI.Px(20), UI.Px(14), UI.Px(20), UI.Px(14));
        this.infoCard.Size = new System.Drawing.Size(UI.Px(584), UI.Px(194));
        this.infoCard.TabIndex = 0;
        // 
        // lblDbPath
        // 
        this.lblDbPath.AutoEllipsis = true;
        this.lblDbPath.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblDbPath.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblDbPath.Location = new System.Drawing.Point(UI.Px(20), UI.Px(130));
        this.lblDbPath.Name = "lblDbPath";
        this.lblDbPath.Size = new System.Drawing.Size(UI.Px(544), UI.Px(20));
        this.lblDbPath.TabIndex = 4;
        this.lblDbPath.Text = "Database:";
        // 
        // lblRoleValue
        // 
        this.lblRoleValue.AutoSize = true;
        this.lblRoleValue.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
        this.lblRoleValue.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblRoleValue.Location = new System.Drawing.Point(UI.Px(20), UI.Px(100));
        this.lblRoleValue.Name = "lblRoleValue";
        this.lblRoleValue.Size = new System.Drawing.Size(UI.Px(200), UI.Px(20));
        this.lblRoleValue.TabIndex = 3;
        this.lblRoleValue.Text = "Signed in as: —";
        // 
        // lblUsersValue
        // 
        this.lblUsersValue.AutoSize = true;
        this.lblUsersValue.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
        this.lblUsersValue.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblUsersValue.Location = new System.Drawing.Point(UI.Px(20), UI.Px(72));
        this.lblUsersValue.Name = "lblUsersValue";
        this.lblUsersValue.Size = new System.Drawing.Size(UI.Px(200), UI.Px(20));
        this.lblUsersValue.TabIndex = 2;
        this.lblUsersValue.Text = "Accounts: —";
        // 
        // lblInfoSub
        // 
        this.lblInfoSub.AutoSize = true;
        this.lblInfoSub.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblInfoSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblInfoSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblInfoSub.Location = new System.Drawing.Point(UI.Px(20), UI.Px(44));
        this.lblInfoSub.Name = "lblInfoSub";
        this.lblInfoSub.Size = new System.Drawing.Size(UI.Px(480), UI.Px(24));
        this.lblInfoSub.TabIndex = 1;
        this.lblInfoSub.Text = "Every account works on the same records on this computer";
        // 
        // lblInfoTitle
        // 
        this.lblInfoTitle.AutoSize = true;
        this.lblInfoTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblInfoTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblInfoTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblInfoTitle.Location = new System.Drawing.Point(UI.Px(20), UI.Px(14));
        this.lblInfoTitle.Name = "lblInfoTitle";
        this.lblInfoTitle.Size = new System.Drawing.Size(UI.Px(240), UI.Px(26));
        this.lblInfoTitle.TabIndex = 0;
        this.lblInfoTitle.Text = "Shared workspace";
        // 
        // usersCard
        // 
        this.usersCard.Controls.Add(this.gridUsers);
        this.usersCard.Controls.Add(this.lblUsersSub);
        this.usersCard.Controls.Add(this.lblUsersTitle);
        this.usersCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.usersCard.Location = new System.Drawing.Point(0, UI.Px(210));
        this.usersCard.Margin = new System.Windows.Forms.Padding(0);
        this.usersCard.Name = "usersCard";
        this.usersCard.Padding = new System.Windows.Forms.Padding(UI.Px(20), UI.Px(14), UI.Px(20), UI.Px(16));
        this.usersCard.Size = new System.Drawing.Size(UI.Px(584), UI.Px(466));
        this.usersCard.TabIndex = 1;
        // 
        // gridUsers
        // 
        this.gridUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.gridUsers.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridUsers.Location = new System.Drawing.Point(UI.Px(20), UI.Px(70));
        this.gridUsers.Name = "gridUsers";
        this.gridUsers.Size = new System.Drawing.Size(UI.Px(544), UI.Px(380));
        this.gridUsers.TabIndex = 2;
        // 
        // lblUsersSub
        // 
        this.lblUsersSub.AutoSize = true;
        this.lblUsersSub.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblUsersSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblUsersSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblUsersSub.Location = new System.Drawing.Point(UI.Px(20), UI.Px(44));
        this.lblUsersSub.Name = "lblUsersSub";
        this.lblUsersSub.Size = new System.Drawing.Size(UI.Px(400), UI.Px(24));
        this.lblUsersSub.TabIndex = 1;
        this.lblUsersSub.Text = "People who can sign in and share this blood bank";
        // 
        // lblUsersTitle
        // 
        this.lblUsersTitle.AutoSize = true;
        this.lblUsersTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblUsersTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblUsersTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblUsersTitle.Location = new System.Drawing.Point(UI.Px(20), UI.Px(14));
        this.lblUsersTitle.Name = "lblUsersTitle";
        this.lblUsersTitle.Size = new System.Drawing.Size(UI.Px(200), UI.Px(26));
        this.lblUsersTitle.TabIndex = 0;
        this.lblUsersTitle.Text = "Accounts";
        // 
        // SettingsPanel
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.Color.FromArgb(247, 244, 245);
        this.Controls.Add(this.root);
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.Name = "SettingsPanel";
        this.Padding = new System.Windows.Forms.Padding(UI.Px(24));
        this.Size = new System.Drawing.Size(UI.Px(1072), UI.Px(724));
        this.root.ResumeLayout(false);
        this.credCard.ResumeLayout(false);
        this.credCard.PerformLayout();
        this.formTable.ResumeLayout(false);
        this.formTable.PerformLayout();
        this.buttonsPanel.ResumeLayout(false);
        this.right.ResumeLayout(false);
        this.infoCard.ResumeLayout(false);
        this.infoCard.PerformLayout();
        this.usersCard.ResumeLayout(false);
        this.usersCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).EndInit();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel root;
    private BloodBankMS.Card credCard;
    private System.Windows.Forms.TableLayoutPanel formTable;
    private System.Windows.Forms.Label lblCurrent;
    private System.Windows.Forms.TextBox txtCurrent;
    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.TextBox txtUser;
    private System.Windows.Forms.Label lblPass;
    private System.Windows.Forms.TextBox txtPass;
    private System.Windows.Forms.Label lblConfirm;
    private System.Windows.Forms.TextBox txtConfirm;
    private BloodBankMS.Banner bannerSecurity;
    private System.Windows.Forms.Panel buttonsPanel;
    private BloodBankMS.RoundedButton btnSave;
    private System.Windows.Forms.Label lblCredSub;
    private System.Windows.Forms.Label lblCredTitle;
    private System.Windows.Forms.TableLayoutPanel right;
    private BloodBankMS.Card infoCard;
    private System.Windows.Forms.Label lblDbPath;
    private System.Windows.Forms.Label lblRoleValue;
    private System.Windows.Forms.Label lblUsersValue;
    private System.Windows.Forms.Label lblInfoSub;
    private System.Windows.Forms.Label lblInfoTitle;
    private BloodBankMS.Card usersCard;
    private System.Windows.Forms.DataGridView gridUsers;
    private System.Windows.Forms.Label lblUsersSub;
    private System.Windows.Forms.Label lblUsersTitle;
}
