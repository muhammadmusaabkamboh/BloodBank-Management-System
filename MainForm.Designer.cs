namespace BloodBankMS;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlSidebar = new Panel();
        navPanel = new FlowLayoutPanel();
        lblMenu = new Label();
        pnlSidebarFooter = new Panel();
        lblFooterTitle = new Label();
        lblFooterSub = new Label();
        btnSignOut = new Button();
        pnlBrand = new Panel();
        logo = new DropLogo();
        lblBrandName = new Label();
        lblBrandSub = new Label();
        pnlHeader = new Panel();
        lblPageTitle = new Label();
        lblPageSub = new Label();
        pnlHeaderRight = new Panel();
        avatar = new Avatar();
        lblUserName = new Label();
        lblUserRole = new Label();
        pnlDivider = new Panel();
        notif = new NotificationButton();
        contentHost = new Panel();
        pnlSidebar.SuspendLayout();
        pnlSidebarFooter.SuspendLayout();
        pnlBrand.SuspendLayout();
        pnlHeader.SuspendLayout();
        pnlHeaderRight.SuspendLayout();
        SuspendLayout();
        // 
        // pnlSidebar
        // 
        pnlSidebar.BackColor = Color.FromArgb(27, 18, 22);
        pnlSidebar.Controls.Add(navPanel);
        pnlSidebar.Controls.Add(lblMenu);
        pnlSidebar.Controls.Add(pnlSidebarFooter);
        pnlSidebar.Controls.Add(pnlBrand);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Location = new Point(0, 0);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new Size(372, 1050);
        pnlSidebar.TabIndex = 0;
        // 
        // navPanel
        // 
        navPanel.AutoScroll = true;
        navPanel.BackColor = Color.FromArgb(27, 18, 22);
        navPanel.Dock = DockStyle.Fill;
        navPanel.FlowDirection = FlowDirection.TopDown;
        navPanel.Location = new Point(0, 185);
        navPanel.Name = "navPanel";
        navPanel.Padding = new Padding(0, 3, 0, 0);
        navPanel.Size = new Size(372, 721);
        navPanel.TabIndex = 2;
        navPanel.WrapContents = false;
        // 
        // lblMenu
        // 
        lblMenu.AutoSize = true;
        lblMenu.BackColor = Color.FromArgb(27, 18, 22);
        lblMenu.Dock = DockStyle.Top;
        lblMenu.Font = new Font("Segoe UI Semibold", 8.5F);
        lblMenu.ForeColor = Color.FromArgb(154, 128, 137);
        lblMenu.Location = new Point(0, 138);
        lblMenu.Name = "lblMenu";
        lblMenu.Padding = new Padding(39, 18, 0, 6);
        lblMenu.Size = new Size(99, 47);
        lblMenu.TabIndex = 1;
        lblMenu.Text = "MENU";
        // 
        // pnlSidebarFooter
        // 
        pnlSidebarFooter.BackColor = Color.FromArgb(27, 18, 22);
        pnlSidebarFooter.Controls.Add(lblFooterTitle);
        pnlSidebarFooter.Controls.Add(lblFooterSub);
        pnlSidebarFooter.Controls.Add(btnSignOut);
        pnlSidebarFooter.Dock = DockStyle.Bottom;
        pnlSidebarFooter.Location = new Point(0, 906);
        pnlSidebarFooter.Name = "pnlSidebarFooter";
        pnlSidebarFooter.Size = new Size(372, 144);
        pnlSidebarFooter.TabIndex = 3;
        // 
        // lblFooterTitle
        // 
        lblFooterTitle.AutoSize = true;
        lblFooterTitle.BackColor = Color.Transparent;
        lblFooterTitle.Font = new Font("Segoe UI Semibold", 9F);
        lblFooterTitle.ForeColor = Color.FromArgb(230, 216, 221);
        lblFooterTitle.Location = new Point(39, 21);
        lblFooterTitle.Name = "lblFooterTitle";
        lblFooterTitle.Size = new Size(161, 25);
        lblFooterTitle.TabIndex = 0;
        lblFooterTitle.Text = "Shared workspace";
        // 
        // lblFooterSub
        // 
        lblFooterSub.AutoSize = true;
        lblFooterSub.BackColor = Color.Transparent;
        lblFooterSub.Font = new Font("Segoe UI", 8.5F);
        lblFooterSub.ForeColor = Color.FromArgb(154, 128, 137);
        lblFooterSub.Location = new Point(39, 51);
        lblFooterSub.Name = "lblFooterSub";
        lblFooterSub.Size = new Size(246, 23);
        lblFooterSub.TabIndex = 1;
        lblFooterSub.Text = "All accounts see the same data";
        // 
        // btnSignOut
        // 
        btnSignOut.BackColor = Color.FromArgb(27, 18, 22);
        btnSignOut.Cursor = Cursors.Hand;
        btnSignOut.FlatAppearance.BorderSize = 0;
        btnSignOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 27, 33);
        btnSignOut.FlatStyle = FlatStyle.Flat;
        btnSignOut.Font = new Font("Segoe UI", 9.5F);
        btnSignOut.ForeColor = Color.FromArgb(255, 170, 170);
        btnSignOut.Location = new Point(18, 87);
        btnSignOut.Name = "btnSignOut";
        btnSignOut.Size = new Size(336, 51);
        btnSignOut.TabIndex = 2;
        btnSignOut.Text = "↪   Sign out";
        btnSignOut.TextAlign = ContentAlignment.MiddleLeft;
        btnSignOut.UseVisualStyleBackColor = false;
        // 
        // pnlBrand
        // 
        pnlBrand.BackColor = Color.FromArgb(27, 18, 22);
        pnlBrand.Controls.Add(logo);
        pnlBrand.Controls.Add(lblBrandName);
        pnlBrand.Controls.Add(lblBrandSub);
        pnlBrand.Dock = DockStyle.Top;
        pnlBrand.Location = new Point(0, 0);
        pnlBrand.Name = "pnlBrand";
        pnlBrand.Size = new Size(372, 138);
        pnlBrand.TabIndex = 0;
        // 
        // logo
        // 
        logo.BackColor = Color.Transparent;
        logo.Fill = Color.FromArgb(200, 30, 60);
        logo.Location = new Point(33, 39);
        logo.Name = "logo";
        logo.Size = new Size(39, 51);
        logo.TabIndex = 0;
        // 
        // lblBrandName
        // 
        lblBrandName.AutoSize = true;
        lblBrandName.BackColor = Color.Transparent;
        lblBrandName.Font = new Font("Segoe UI Semibold", 15F);
        lblBrandName.ForeColor = Color.White;
        lblBrandName.Location = new Point(87, 33);
        lblBrandName.Name = "lblBrandName";
        lblBrandName.Size = new Size(174, 41);
        lblBrandName.TabIndex = 1;
        lblBrandName.Text = "Blood Bank";
        // 
        // lblBrandSub
        // 
        lblBrandSub.AutoSize = true;
        lblBrandSub.BackColor = Color.Transparent;
        lblBrandSub.Font = new Font("Segoe UI", 9F);
        lblBrandSub.ForeColor = Color.FromArgb(154, 128, 137);
        lblBrandSub.Location = new Point(90, 78);
        lblBrandSub.Name = "lblBrandSub";
        lblBrandSub.Size = new Size(179, 25);
        lblBrandSub.TabIndex = 2;
        lblBrandSub.Text = "Management System";
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.White;
        pnlHeader.Controls.Add(lblPageTitle);
        pnlHeader.Controls.Add(lblPageSub);
        pnlHeader.Controls.Add(pnlHeaderRight);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(372, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1552, 114);
        pnlHeader.TabIndex = 1;
        // 
        // lblPageTitle
        // 
        lblPageTitle.AutoSize = true;
        lblPageTitle.BackColor = Color.Transparent;
        lblPageTitle.Font = new Font("Segoe UI Semibold", 15F);
        lblPageTitle.ForeColor = Color.FromArgb(16, 24, 40);
        lblPageTitle.Location = new Point(42, 18);
        lblPageTitle.Name = "lblPageTitle";
        lblPageTitle.Size = new Size(167, 41);
        lblPageTitle.TabIndex = 0;
        lblPageTitle.Text = "Dashboard";
        // 
        // lblPageSub
        // 
        lblPageSub.AutoSize = true;
        lblPageSub.BackColor = Color.Transparent;
        lblPageSub.Font = new Font("Segoe UI", 9F);
        lblPageSub.ForeColor = Color.FromArgb(102, 112, 133);
        lblPageSub.Location = new Point(44, 63);
        lblPageSub.Name = "lblPageSub";
        lblPageSub.Size = new Size(245, 25);
        lblPageSub.TabIndex = 1;
        lblPageSub.Text = "Overview of your blood bank";
        // 
        // pnlHeaderRight
        // 
        pnlHeaderRight.BackColor = Color.White;
        pnlHeaderRight.Controls.Add(avatar);
        pnlHeaderRight.Controls.Add(lblUserName);
        pnlHeaderRight.Controls.Add(lblUserRole);
        pnlHeaderRight.Controls.Add(pnlDivider);
        pnlHeaderRight.Controls.Add(notif);
        pnlHeaderRight.Dock = DockStyle.Right;
        pnlHeaderRight.Location = new Point(1102, 0);
        pnlHeaderRight.Name = "pnlHeaderRight";
        pnlHeaderRight.Size = new Size(450, 114);
        pnlHeaderRight.TabIndex = 2;
        // 
        // avatar
        // 
        avatar.BackColor = Color.Transparent;
        avatar.Letter = "A";
        avatar.Location = new Point(15, 27);
        avatar.Name = "avatar";
        avatar.Size = new Size(60, 60);
        avatar.TabIndex = 0;
        // 
        // lblUserName
        // 
        lblUserName.AutoSize = true;
        lblUserName.BackColor = Color.Transparent;
        lblUserName.Font = new Font("Segoe UI Semibold", 9.5F);
        lblUserName.ForeColor = Color.FromArgb(16, 24, 40);
        lblUserName.Location = new Point(90, 24);
        lblUserName.Name = "lblUserName";
        lblUserName.Size = new Size(66, 25);
        lblUserName.TabIndex = 1;
        lblUserName.Text = "admin";
        // 
        // lblUserRole
        // 
        lblUserRole.AutoSize = true;
        lblUserRole.BackColor = Color.Transparent;
        lblUserRole.Font = new Font("Segoe UI", 8.5F);
        lblUserRole.ForeColor = Color.FromArgb(102, 112, 133);
        lblUserRole.Location = new Point(92, 57);
        lblUserRole.Name = "lblUserRole";
        lblUserRole.Size = new Size(114, 23);
        lblUserRole.TabIndex = 2;
        lblUserRole.Text = "Administrator";
        // 
        // pnlDivider
        // 
        pnlDivider.BackColor = Color.FromArgb(237, 228, 231);
        pnlDivider.Location = new Point(312, 27);
        pnlDivider.Name = "pnlDivider";
        pnlDivider.Size = new Size(2, 60);
        pnlDivider.TabIndex = 3;
        // 
        // notif
        // 
        notif.BackColor = Color.Transparent;
        notif.Count = 0;
        notif.Cursor = Cursors.Hand;
        notif.Location = new Point(339, 21);
        notif.Name = "notif";
        notif.Size = new Size(69, 69);
        notif.TabIndex = 4;
        notif.UrgentCount = 0;
        // 
        // contentHost
        // 
        contentHost.BackColor = Color.FromArgb(247, 244, 245);
        contentHost.Dock = DockStyle.Fill;
        contentHost.Location = new Point(372, 114);
        contentHost.Name = "contentHost";
        contentHost.Size = new Size(1552, 936);
        contentHost.TabIndex = 2;
        // 
        // MainForm
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(247, 244, 245);
        ClientSize = new Size(1924, 1050);
        Controls.Add(contentHost);
        Controls.Add(pnlHeader);
        Controls.Add(pnlSidebar);
        MinimumSize = new Size(1680, 1006);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Blood Bank Management System--- | Developed by: Dev and Edithub |";
        pnlSidebar.ResumeLayout(false);
        pnlSidebar.PerformLayout();
        pnlSidebarFooter.ResumeLayout(false);
        pnlSidebarFooter.PerformLayout();
        pnlBrand.ResumeLayout(false);
        pnlBrand.PerformLayout();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlHeaderRight.ResumeLayout(false);
        pnlHeaderRight.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlSidebar;
    private System.Windows.Forms.Panel pnlBrand;
    private BloodBankMS.DropLogo logo = null;
    private System.Windows.Forms.Label lblBrandName;
    private System.Windows.Forms.Label lblBrandSub;
    private System.Windows.Forms.FlowLayoutPanel navPanel;
    private System.Windows.Forms.Label lblMenu;
    private System.Windows.Forms.Panel pnlSidebarFooter;
    private System.Windows.Forms.Label lblFooterTitle;
    private System.Windows.Forms.Label lblFooterSub;
    private System.Windows.Forms.Button btnSignOut;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblPageTitle;
    private System.Windows.Forms.Label lblPageSub;
    private System.Windows.Forms.Panel pnlHeaderRight;
    private BloodBankMS.Avatar avatar = null;
    private System.Windows.Forms.Label lblUserName;
    private System.Windows.Forms.Label lblUserRole;
    private System.Windows.Forms.Panel pnlDivider;
    private BloodBankMS.NotificationButton notif = null;
    private System.Windows.Forms.Panel contentHost;
}
