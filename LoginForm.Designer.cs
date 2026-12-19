namespace BloodBankMS;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlBrand = new Panel();
        lblBrand = new Label();
        lblTagline = new Label();
        lblQuote = new Label();
        pnlRule = new Panel();
        lblFeature1 = new Label();
        lblFeature2 = new Label();
        lblFeature3 = new Label();
        lblVersion = new Label();
        logo = new DropLogo();
        pnlRight = new Panel();
        lblHeading = new Label();
        lblSub = new Label();
        lblUser = new Label();
        txtUser = new TextBox();
        lblPass = new Label();
        txtPass = new TextBox();
        chkShow = new CheckBox();
        lblError = new Label();
        btnSignIn = new RoundedButton();
        lblNew = new Label();
        linkRegister = new LinkLabel();
        pnlHint = new Card();
        lblHintTitle = new Label();
        lblHintBody = new Label();
        pnlBrand.SuspendLayout();
        pnlRight.SuspendLayout();
        pnlHint.SuspendLayout();
        SuspendLayout();
        // 
        // pnlBrand
        // 
        pnlBrand.BackColor = Color.FromArgb(200, 30, 60);
        pnlBrand.Controls.Add(lblBrand);
        pnlBrand.Controls.Add(lblTagline);
        pnlBrand.Controls.Add(lblQuote);
        pnlBrand.Controls.Add(pnlRule);
        pnlBrand.Controls.Add(lblFeature1);
        pnlBrand.Controls.Add(lblFeature2);
        pnlBrand.Controls.Add(lblFeature3);
        pnlBrand.Controls.Add(lblVersion);
        pnlBrand.Controls.Add(logo);
        pnlBrand.Dock = DockStyle.Left;
        pnlBrand.Location = new Point(0, 0);
        pnlBrand.Name = "pnlBrand";
        pnlBrand.Size = new Size(612, 960);
        pnlBrand.TabIndex = 0;
        // 
        // lblBrand
        // 
        lblBrand.AutoSize = true;
        lblBrand.BackColor = Color.Transparent;
        lblBrand.Font = new Font("Segoe UI Semibold", 28F);
        lblBrand.ForeColor = Color.White;
        lblBrand.Location = new Point(72, 285);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(321, 74);
        lblBrand.TabIndex = 1;
        lblBrand.Text = "Blood Bank";
        // 
        // lblTagline
        // 
        lblTagline.AutoSize = true;
        lblTagline.BackColor = Color.Transparent;
        lblTagline.Font = new Font("Segoe UI", 13F);
        lblTagline.ForeColor = Color.FromArgb(255, 214, 220);
        lblTagline.Location = new Point(75, 372);
        lblTagline.Name = "lblTagline";
        lblTagline.Size = new Size(257, 36);
        lblTagline.TabIndex = 2;
        lblTagline.Text = "Management System";
        // 
        // lblQuote
        // 
        lblQuote.AutoSize = true;
        lblQuote.BackColor = Color.Transparent;
        lblQuote.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
        lblQuote.ForeColor = Color.FromArgb(255, 214, 220);
        lblQuote.Location = new Point(75, 438);
        lblQuote.Name = "lblQuote";
        lblQuote.Size = new Size(170, 28);
        lblQuote.TabIndex = 3;
        lblQuote.Text = "Every drop counts.";
        // 
        // pnlRule
        // 
        pnlRule.BackColor = Color.FromArgb(90, 255, 255, 255);
        pnlRule.Location = new Point(75, 513);
        pnlRule.Name = "pnlRule";
        pnlRule.Size = new Size(78, 4);
        pnlRule.TabIndex = 4;
        // 
        // lblFeature1
        // 
        lblFeature1.AutoSize = true;
        lblFeature1.BackColor = Color.Transparent;
        lblFeature1.Font = new Font("Segoe UI", 10F);
        lblFeature1.ForeColor = Color.FromArgb(255, 232, 236);
        lblFeature1.Location = new Point(75, 561);
        lblFeature1.Name = "lblFeature1";
        lblFeature1.Size = new Size(375, 28);
        lblFeature1.TabIndex = 5;
        lblFeature1.Text = "●  Shared records for every signed-in user";
        // 
        // lblFeature2
        // 
        lblFeature2.AutoSize = true;
        lblFeature2.BackColor = Color.Transparent;
        lblFeature2.Font = new Font("Segoe UI", 10F);
        lblFeature2.ForeColor = Color.FromArgb(255, 232, 236);
        lblFeature2.Location = new Point(75, 612);
        lblFeature2.Name = "lblFeature2";
        lblFeature2.Size = new Size(357, 28);
        lblFeature2.TabIndex = 6;
        lblFeature2.Text = "●  Smart donor screening and eligibility";
        // 
        // lblFeature3
        // 
        lblFeature3.AutoSize = true;
        lblFeature3.BackColor = Color.Transparent;
        lblFeature3.Font = new Font("Segoe UI", 10F);
        lblFeature3.ForeColor = Color.FromArgb(255, 232, 236);
        lblFeature3.Location = new Point(75, 663);
        lblFeature3.Name = "lblFeature3";
        lblFeature3.Size = new Size(369, 28);
        lblFeature3.TabIndex = 7;
        lblFeature3.Text = "●  Safe issue with compatible alternatives";
        // 
        // lblVersion
        // 
        lblVersion.AutoSize = true;
        lblVersion.BackColor = Color.Transparent;
        lblVersion.Font = new Font("Segoe UI", 9F);
        lblVersion.ForeColor = Color.FromArgb(150, 255, 220, 226);
        lblVersion.Location = new Point(75, 864);
        lblVersion.Name = "lblVersion";
        lblVersion.Size = new Size(325, 25);
        lblVersion.TabIndex = 8;
        lblVersion.Text = "BBMS Developed by M.Musaab & G.Nabi";
        // 
        // logo
        // 
        logo.BackColor = Color.Transparent;
        logo.Fill = Color.White;
        logo.Location = new Point(69, 138);
        logo.Name = "logo";
        logo.Size = new Size(93, 117);
        logo.TabIndex = 0;
        // 
        // pnlRight
        // 
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(lblHeading);
        pnlRight.Controls.Add(lblSub);
        pnlRight.Controls.Add(lblUser);
        pnlRight.Controls.Add(txtUser);
        pnlRight.Controls.Add(lblPass);
        pnlRight.Controls.Add(txtPass);
        pnlRight.Controls.Add(chkShow);
        pnlRight.Controls.Add(lblError);
        pnlRight.Controls.Add(btnSignIn);
        pnlRight.Controls.Add(lblNew);
        pnlRight.Controls.Add(linkRegister);
        pnlRight.Controls.Add(pnlHint);
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.Location = new Point(612, 0);
        pnlRight.Name = "pnlRight";
        pnlRight.Size = new Size(858, 960);
        pnlRight.TabIndex = 1;
        // 
        // lblHeading
        // 
        lblHeading.AutoSize = true;
        lblHeading.Font = new Font("Segoe UI Semibold", 22F);
        lblHeading.ForeColor = Color.FromArgb(16, 24, 40);
        lblHeading.Location = new Point(111, 144);
        lblHeading.Name = "lblHeading";
        lblHeading.Size = new Size(316, 60);
        lblHeading.TabIndex = 0;
        lblHeading.Text = "Welcome back";
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new Font("Segoe UI", 10F);
        lblSub.ForeColor = Color.FromArgb(102, 112, 133);
        lblSub.Location = new Point(114, 216);
        lblSub.Name = "lblSub";
        lblSub.Size = new Size(314, 28);
        lblSub.TabIndex = 1;
        lblSub.Text = "Sign in to manage the blood bank.";
        // 
        // lblUser
        // 
        lblUser.AutoSize = true;
        lblUser.Font = new Font("Segoe UI Semibold", 9F);
        lblUser.ForeColor = Color.FromArgb(102, 112, 133);
        lblUser.Location = new Point(114, 300);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(107, 25);
        lblUser.TabIndex = 2;
        lblUser.Text = "USERNAME";
        // 
        // txtUser
        // 
        txtUser.BorderStyle = BorderStyle.FixedSingle;
        txtUser.Font = new Font("Segoe UI", 11.5F);
        txtUser.Location = new Point(114, 336);
        txtUser.Name = "txtUser";
        txtUser.PlaceholderText = "Enter your username";
        txtUser.Size = new Size(630, 38);
        txtUser.TabIndex = 0;
        // 
        // lblPass
        // 
        lblPass.AutoSize = true;
        lblPass.Font = new Font("Segoe UI Semibold", 9F);
        lblPass.ForeColor = Color.FromArgb(102, 112, 133);
        lblPass.Location = new Point(114, 420);
        lblPass.Name = "lblPass";
        lblPass.Size = new Size(109, 25);
        lblPass.TabIndex = 4;
        lblPass.Text = "PASSWORD";
        // 
        // txtPass
        // 
        txtPass.BorderStyle = BorderStyle.FixedSingle;
        txtPass.Font = new Font("Segoe UI", 11.5F);
        txtPass.Location = new Point(114, 456);
        txtPass.Name = "txtPass";
        txtPass.PlaceholderText = "Enter your password";
        txtPass.Size = new Size(630, 38);
        txtPass.TabIndex = 1;
        txtPass.UseSystemPasswordChar = true;
        // 
        // chkShow
        // 
        chkShow.AutoSize = true;
        chkShow.Font = new Font("Segoe UI", 9F);
        chkShow.ForeColor = Color.FromArgb(102, 112, 133);
        chkShow.Location = new Point(117, 528);
        chkShow.Name = "chkShow";
        chkShow.Size = new Size(164, 29);
        chkShow.TabIndex = 2;
        chkShow.Text = "Show password";
        // 
        // lblError
        // 
        lblError.AutoSize = true;
        lblError.Font = new Font("Segoe UI", 9F);
        lblError.ForeColor = Color.FromArgb(200, 30, 60);
        lblError.Location = new Point(117, 576);
        lblError.Name = "lblError";
        lblError.Size = new Size(17, 25);
        lblError.TabIndex = 9;
        lblError.Text = " ";
        // 
        // btnSignIn
        // 
        btnSignIn.BackColor = Color.Transparent;
        btnSignIn.Cursor = Cursors.Hand;
        btnSignIn.FlatStyle = FlatStyle.Flat;
        btnSignIn.Font = new Font("Segoe UI Semibold", 10.5F);
        btnSignIn.ForeColor = Color.White;
        btnSignIn.Glyph = "";
        btnSignIn.Hover = Color.FromArgb(142, 16, 38);
        btnSignIn.Location = new Point(114, 621);
        btnSignIn.Name = "btnSignIn";
        btnSignIn.Normal = Color.FromArgb(200, 30, 60);
        btnSignIn.Radius = 10;
        btnSignIn.Size = new Size(630, 69);
        btnSignIn.TabIndex = 3;
        btnSignIn.Text = "Sign In";
        btnSignIn.UseVisualStyleBackColor = false;
        // 
        // lblNew
        // 
        lblNew.AutoSize = true;
        lblNew.Font = new Font("Segoe UI", 9.5F);
        lblNew.ForeColor = Color.FromArgb(102, 112, 133);
        lblNew.Location = new Point(114, 729);
        lblNew.Name = "lblNew";
        lblNew.Size = new Size(102, 25);
        lblNew.TabIndex = 10;
        lblNew.Text = "New here?";
        // 
        // linkRegister
        // 
        linkRegister.ActiveLinkColor = Color.FromArgb(142, 16, 38);
        linkRegister.AutoSize = true;
        linkRegister.Font = new Font("Segoe UI Semibold", 9.5F);
        linkRegister.LinkBehavior = LinkBehavior.HoverUnderline;
        linkRegister.LinkColor = Color.FromArgb(200, 30, 60);
        linkRegister.Location = new Point(237, 728);
        linkRegister.Name = "linkRegister";
        linkRegister.Size = new Size(196, 25);
        linkRegister.TabIndex = 4;
        linkRegister.TabStop = true;
        linkRegister.Text = "Create a new account";
        // 
        // pnlHint
        // 
        pnlHint.BackColor = Color.FromArgb(251, 249, 250);
        pnlHint.BorderColor = Color.FromArgb(237, 228, 231);
        pnlHint.Controls.Add(lblHintTitle);
        pnlHint.Controls.Add(lblHintBody);
        pnlHint.FillColor = Color.FromArgb(251, 249, 250);
        pnlHint.Location = new Point(114, 786);
        pnlHint.Name = "pnlHint";
        pnlHint.Radius = 14;
        pnlHint.ShowShadow = true;
        pnlHint.Size = new Size(630, 108);
        pnlHint.TabIndex = 11;
        // 
        // lblHintTitle
        // 
        lblHintTitle.AutoSize = true;
        lblHintTitle.Font = new Font("Segoe UI Semibold", 9F);
        lblHintTitle.ForeColor = Color.FromArgb(102, 112, 133);
        lblHintTitle.Location = new Point(21, 16);
        lblHintTitle.Name = "lblHintTitle";
        lblHintTitle.Size = new Size(158, 25);
        lblHintTitle.TabIndex = 0;
        lblHintTitle.Text = "FIRST TIME HERE?";
        // 
        // lblHintBody
        // 
        lblHintBody.AutoSize = true;
        lblHintBody.Font = new Font("Segoe UI", 9F);
        lblHintBody.ForeColor = Color.FromArgb(102, 112, 133);
        lblHintBody.Location = new Point(21, 51);
        lblHintBody.Name = "lblHintBody";
        lblHintBody.Size = new Size(364, 25);
        lblHintBody.TabIndex = 1;
        lblHintBody.Text = "Sign in with your registered account";
        // 
        // LoginForm
        // 
        AcceptButton = btnSignIn;
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.White;
        ClientSize = new Size(1470, 960);
        Controls.Add(pnlRight);
        Controls.Add(pnlBrand);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Blood Bank Management System — Sign in";
        pnlBrand.ResumeLayout(false);
        pnlBrand.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        pnlHint.ResumeLayout(false);
        pnlHint.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlBrand;
    private System.Windows.Forms.Panel pnlRight;
    private System.Windows.Forms.Label lblBrand;
    private System.Windows.Forms.Label lblTagline;
    private System.Windows.Forms.Label lblQuote;
    private System.Windows.Forms.Panel pnlRule;
    private System.Windows.Forms.Label lblFeature1;
    private System.Windows.Forms.Label lblFeature2;
    private System.Windows.Forms.Label lblFeature3;
    private System.Windows.Forms.Label lblVersion;
    private BloodBankMS.DropLogo logo;
    private System.Windows.Forms.Label lblHeading;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.TextBox txtUser;
    private System.Windows.Forms.Label lblPass;
    private System.Windows.Forms.TextBox txtPass;
    private System.Windows.Forms.CheckBox chkShow;
    private System.Windows.Forms.Label lblError;
    private BloodBankMS.RoundedButton btnSignIn;
    private System.Windows.Forms.Label lblNew;
    private System.Windows.Forms.LinkLabel linkRegister;
    private BloodBankMS.Card pnlHint;
    private System.Windows.Forms.Label lblHintTitle;
    private System.Windows.Forms.Label lblHintBody;
}
