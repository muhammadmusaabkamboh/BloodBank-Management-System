namespace BloodBankMS;

partial class RegisterForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.pnlBrand = new System.Windows.Forms.Panel();
        this.pnlRight = new System.Windows.Forms.Panel();
        this.lblBrand = new System.Windows.Forms.Label();
        this.lblTagline = new System.Windows.Forms.Label();
        this.lblQuote = new System.Windows.Forms.Label();
        this.pnlRule = new System.Windows.Forms.Panel();
        this.lblFeature1 = new System.Windows.Forms.Label();
        this.lblFeature2 = new System.Windows.Forms.Label();
        this.lblFeature3 = new System.Windows.Forms.Label();
        this.lblVersion = new System.Windows.Forms.Label();
        this.logo = new BloodBankMS.DropLogo();
        this.lblHeading = new System.Windows.Forms.Label();
        this.lblSub = new System.Windows.Forms.Label();
        this.lblUser = new System.Windows.Forms.Label();
        this.txtUser = new System.Windows.Forms.TextBox();
        this.lblPass = new System.Windows.Forms.Label();
        this.txtPass = new System.Windows.Forms.TextBox();
        this.lblConfirm = new System.Windows.Forms.Label();
        this.txtConfirm = new System.Windows.Forms.TextBox();
        this.lblError = new System.Windows.Forms.Label();
        this.btnCreate = new BloodBankMS.RoundedButton();
        this.linkBack = new System.Windows.Forms.LinkLabel();
        this.pnlHint = new BloodBankMS.Card();
        this.lblHintTitle = new System.Windows.Forms.Label();
        this.lblHintBody = new System.Windows.Forms.Label();
        this.pnlBrand.SuspendLayout();
        this.pnlRight.SuspendLayout();
        this.pnlHint.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlBrand
        // 
        this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(200, 30, 60);
        this.pnlBrand.Controls.Add(this.lblBrand);
        this.pnlBrand.Controls.Add(this.lblTagline);
        this.pnlBrand.Controls.Add(this.lblQuote);
        this.pnlBrand.Controls.Add(this.pnlRule);
        this.pnlBrand.Controls.Add(this.lblFeature1);
        this.pnlBrand.Controls.Add(this.lblFeature2);
        this.pnlBrand.Controls.Add(this.lblFeature3);
        this.pnlBrand.Controls.Add(this.lblVersion);
        this.pnlBrand.Controls.Add(this.logo);
        this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
        this.pnlBrand.Location = new System.Drawing.Point(0, 0);
        this.pnlBrand.Name = "pnlBrand";
        this.pnlBrand.Size = new System.Drawing.Size(UI.Px(408), UI.Px(640));
        this.pnlBrand.TabIndex = 0;
        // 
        // lblBrand
        // 
        this.lblBrand.AutoSize = true;
        this.lblBrand.BackColor = System.Drawing.Color.Transparent;
        this.lblBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 28F);
        this.lblBrand.ForeColor = System.Drawing.Color.White;
        this.lblBrand.Location = new System.Drawing.Point(UI.Px(48), UI.Px(190));
        this.lblBrand.Name = "lblBrand";
        this.lblBrand.Size = new System.Drawing.Size(UI.Px(220), UI.Px(52));
        this.lblBrand.TabIndex = 1;
        this.lblBrand.Text = "Blood Bank";
        // 
        // lblTagline
        // 
        this.lblTagline.AutoSize = true;
        this.lblTagline.BackColor = System.Drawing.Color.Transparent;
        this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 13F);
        this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(255, 214, 220);
        this.lblTagline.Location = new System.Drawing.Point(UI.Px(50), UI.Px(248));
        this.lblTagline.Name = "lblTagline";
        this.lblTagline.Size = new System.Drawing.Size(UI.Px(180), UI.Px(26));
        this.lblTagline.TabIndex = 2;
        this.lblTagline.Text = "Management System";
        // 
        // lblQuote
        // 
        this.lblQuote.AutoSize = true;
        this.lblQuote.BackColor = System.Drawing.Color.Transparent;
        this.lblQuote.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
        this.lblQuote.ForeColor = System.Drawing.Color.FromArgb(255, 214, 220);
        this.lblQuote.Location = new System.Drawing.Point(UI.Px(50), UI.Px(292));
        this.lblQuote.Name = "lblQuote";
        this.lblQuote.Size = new System.Drawing.Size(UI.Px(140), UI.Px(20));
        this.lblQuote.TabIndex = 3;
        this.lblQuote.Text = "Every drop counts.";
        // 
        // pnlRule
        // 
        this.pnlRule.BackColor = System.Drawing.Color.FromArgb(90, 255, 255, 255);
        this.pnlRule.Location = new System.Drawing.Point(UI.Px(50), UI.Px(342));
        this.pnlRule.Name = "pnlRule";
        this.pnlRule.Size = new System.Drawing.Size(UI.Px(52), UI.Px(3));
        this.pnlRule.TabIndex = 4;
        // 
        // lblFeature1
        // 
        this.lblFeature1.AutoSize = true;
        this.lblFeature1.BackColor = System.Drawing.Color.Transparent;
        this.lblFeature1.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblFeature1.ForeColor = System.Drawing.Color.FromArgb(255, 232, 236);
        this.lblFeature1.Location = new System.Drawing.Point(UI.Px(50), UI.Px(374));
        this.lblFeature1.Name = "lblFeature1";
        this.lblFeature1.Size = new System.Drawing.Size(UI.Px(290), UI.Px(22));
        this.lblFeature1.TabIndex = 5;
        this.lblFeature1.Text = "●  One shared blood bank, many users";
        // 
        // lblFeature2
        // 
        this.lblFeature2.AutoSize = true;
        this.lblFeature2.BackColor = System.Drawing.Color.Transparent;
        this.lblFeature2.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblFeature2.ForeColor = System.Drawing.Color.FromArgb(255, 232, 236);
        this.lblFeature2.Location = new System.Drawing.Point(UI.Px(50), UI.Px(408));
        this.lblFeature2.Name = "lblFeature2";
        this.lblFeature2.Size = new System.Drawing.Size(UI.Px(290), UI.Px(22));
        this.lblFeature2.TabIndex = 6;
        this.lblFeature2.Text = "●  Changes are visible to every account";
        // 
        // lblFeature3
        // 
        this.lblFeature3.AutoSize = true;
        this.lblFeature3.BackColor = System.Drawing.Color.Transparent;
        this.lblFeature3.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblFeature3.ForeColor = System.Drawing.Color.FromArgb(255, 232, 236);
        this.lblFeature3.Location = new System.Drawing.Point(UI.Px(50), UI.Px(442));
        this.lblFeature3.Name = "lblFeature3";
        this.lblFeature3.Size = new System.Drawing.Size(UI.Px(290), UI.Px(22));
        this.lblFeature3.TabIndex = 7;
        this.lblFeature3.Text = "●  Records stay safe on this computer";
        // 
        // lblVersion
        // 
        this.lblVersion.AutoSize = true;
        this.lblVersion.BackColor = System.Drawing.Color.Transparent;
        this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(150, 255, 220, 226);
        this.lblVersion.Location = new System.Drawing.Point(UI.Px(50), UI.Px(576));
        this.lblVersion.Name = "lblVersion";
        this.lblVersion.Size = new System.Drawing.Size(UI.Px(120), UI.Px(18));
        this.lblVersion.TabIndex = 8;
        this.lblVersion.Text = "Version 2.0  •  Secure";
        // 
        // logo
        // 
        this.logo.BackColor = System.Drawing.Color.Transparent;
        this.logo.Fill = System.Drawing.Color.White;
        this.logo.Location = new System.Drawing.Point(UI.Px(46), UI.Px(92));
        this.logo.Name = "logo";
        this.logo.Size = new System.Drawing.Size(UI.Px(62), UI.Px(78));
        this.logo.TabIndex = 0;
        // 
        // pnlRight
        // 
        this.pnlRight.BackColor = System.Drawing.Color.White;
        this.pnlRight.Controls.Add(this.lblHeading);
        this.pnlRight.Controls.Add(this.lblSub);
        this.pnlRight.Controls.Add(this.lblUser);
        this.pnlRight.Controls.Add(this.txtUser);
        this.pnlRight.Controls.Add(this.lblPass);
        this.pnlRight.Controls.Add(this.txtPass);
        this.pnlRight.Controls.Add(this.lblConfirm);
        this.pnlRight.Controls.Add(this.txtConfirm);
        this.pnlRight.Controls.Add(this.lblError);
        this.pnlRight.Controls.Add(this.btnCreate);
        this.pnlRight.Controls.Add(this.linkBack);
        this.pnlRight.Controls.Add(this.pnlHint);
        this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlRight.Location = new System.Drawing.Point(UI.Px(408), 0);
        this.pnlRight.Name = "pnlRight";
        this.pnlRight.Size = new System.Drawing.Size(UI.Px(572), UI.Px(640));
        this.pnlRight.TabIndex = 1;
        // 
        // lblHeading
        // 
        this.lblHeading.AutoSize = true;
        this.lblHeading.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
        this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblHeading.Location = new System.Drawing.Point(UI.Px(74), UI.Px(72));
        this.lblHeading.Name = "lblHeading";
        this.lblHeading.Size = new System.Drawing.Size(UI.Px(260), UI.Px(42));
        this.lblHeading.TabIndex = 0;
        this.lblHeading.Text = "Create account";
        // 
        // lblSub
        // 
        this.lblSub.AutoSize = true;
        this.lblSub.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblSub.Location = new System.Drawing.Point(UI.Px(76), UI.Px(120));
        this.lblSub.Name = "lblSub";
        this.lblSub.Size = new System.Drawing.Size(UI.Px(360), UI.Px(22));
        this.lblSub.TabIndex = 1;
        this.lblSub.Text = "Your account works on the same shared records.";
        // 
        // lblUser
        // 
        this.lblUser.AutoSize = true;
        this.lblUser.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.lblUser.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblUser.Location = new System.Drawing.Point(UI.Px(76), UI.Px(166));
        this.lblUser.Name = "lblUser";
        this.lblUser.Size = new System.Drawing.Size(UI.Px(80), UI.Px(18));
        this.lblUser.TabIndex = 2;
        this.lblUser.Text = "USERNAME";
        // 
        // txtUser
        // 
        this.txtUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtUser.Font = new System.Drawing.Font("Segoe UI", 11.5F);
        this.txtUser.Location = new System.Drawing.Point(UI.Px(76), UI.Px(190));
        this.txtUser.Name = "txtUser";
        this.txtUser.PlaceholderText = "At least 3 characters, no spaces";
        this.txtUser.Size = new System.Drawing.Size(UI.Px(420), UI.Px(34));
        this.txtUser.TabIndex = 0;
        // 
        // lblPass
        // 
        this.lblPass.AutoSize = true;
        this.lblPass.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.lblPass.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblPass.Location = new System.Drawing.Point(UI.Px(76), UI.Px(244));
        this.lblPass.Name = "lblPass";
        this.lblPass.Size = new System.Drawing.Size(UI.Px(100), UI.Px(18));
        this.lblPass.TabIndex = 4;
        this.lblPass.Text = "PASSWORD";
        // 
        // txtPass
        // 
        this.txtPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtPass.Font = new System.Drawing.Font("Segoe UI", 11.5F);
        this.txtPass.Location = new System.Drawing.Point(UI.Px(76), UI.Px(268));
        this.txtPass.Name = "txtPass";
        this.txtPass.PlaceholderText = "At least 6 characters";
        this.txtPass.Size = new System.Drawing.Size(UI.Px(420), UI.Px(34));
        this.txtPass.TabIndex = 1;
        this.txtPass.UseSystemPasswordChar = true;
        // 
        // lblConfirm
        // 
        this.lblConfirm.AutoSize = true;
        this.lblConfirm.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblConfirm.Location = new System.Drawing.Point(UI.Px(76), UI.Px(322));
        this.lblConfirm.Name = "lblConfirm";
        this.lblConfirm.Size = new System.Drawing.Size(UI.Px(140), UI.Px(18));
        this.lblConfirm.TabIndex = 6;
        this.lblConfirm.Text = "CONFIRM PASSWORD";
        // 
        // txtConfirm
        // 
        this.txtConfirm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtConfirm.Font = new System.Drawing.Font("Segoe UI", 11.5F);
        this.txtConfirm.Location = new System.Drawing.Point(UI.Px(76), UI.Px(346));
        this.txtConfirm.Name = "txtConfirm";
        this.txtConfirm.PlaceholderText = "Repeat your password";
        this.txtConfirm.Size = new System.Drawing.Size(UI.Px(420), UI.Px(34));
        this.txtConfirm.TabIndex = 2;
        this.txtConfirm.UseSystemPasswordChar = true;
        // 
        // lblError
        // 
        this.lblError.AutoSize = true;
        this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblError.ForeColor = System.Drawing.Color.FromArgb(200, 30, 60);
        this.lblError.Location = new System.Drawing.Point(UI.Px(78), UI.Px(394));
        this.lblError.Name = "lblError";
        this.lblError.Size = new System.Drawing.Size(UI.Px(10), UI.Px(18));
        this.lblError.TabIndex = 9;
        this.lblError.Text = " ";
        // 
        // btnCreate
        // 
        this.btnCreate.BackColor = System.Drawing.Color.Transparent;
        this.btnCreate.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnCreate.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
        this.btnCreate.ForeColor = System.Drawing.Color.White;
        this.btnCreate.Location = new System.Drawing.Point(UI.Px(76), UI.Px(424));
        this.btnCreate.Name = "btnCreate";
        this.btnCreate.Normal = System.Drawing.Color.FromArgb(200, 30, 60);
        this.btnCreate.Hover = System.Drawing.Color.FromArgb(142, 16, 38);
        this.btnCreate.Size = new System.Drawing.Size(UI.Px(420), UI.Px(46));
        this.btnCreate.TabIndex = 3;
        this.btnCreate.Text = "Create Account";
        // 
        // linkBack
        // 
        this.linkBack.ActiveLinkColor = System.Drawing.Color.FromArgb(142, 16, 38);
        this.linkBack.AutoSize = true;
        this.linkBack.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
        this.linkBack.LinkColor = System.Drawing.Color.FromArgb(200, 30, 60);
        this.linkBack.Location = new System.Drawing.Point(UI.Px(76), UI.Px(490));
        this.linkBack.Name = "linkBack";
        this.linkBack.Size = new System.Drawing.Size(UI.Px(190), UI.Px(20));
        this.linkBack.TabIndex = 4;
        this.linkBack.TabStop = true;
        this.linkBack.Text = "← Back to sign in";
        this.linkBack.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
        // 
        // pnlHint
        // 
        this.pnlHint.BackColor = System.Drawing.Color.FromArgb(251, 249, 250);
        this.pnlHint.BorderColor = System.Drawing.Color.FromArgb(237, 228, 231);
        this.pnlHint.Controls.Add(this.lblHintTitle);
        this.pnlHint.Controls.Add(this.lblHintBody);
        this.pnlHint.Location = new System.Drawing.Point(UI.Px(76), UI.Px(526));
        this.pnlHint.Name = "pnlHint";
        this.pnlHint.Size = new System.Drawing.Size(UI.Px(420), UI.Px(70));
        this.pnlHint.TabIndex = 11;
        // 
        // lblHintTitle
        // 
        this.lblHintTitle.AutoSize = true;
        this.lblHintTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.lblHintTitle.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblHintTitle.Location = new System.Drawing.Point(UI.Px(14), UI.Px(11));
        this.lblHintTitle.Name = "lblHintTitle";
        this.lblHintTitle.Size = new System.Drawing.Size(UI.Px(160), UI.Px(18));
        this.lblHintTitle.TabIndex = 0;
        this.lblHintTitle.Text = "HOW ACCOUNTS WORK";
        // 
        // lblHintBody
        // 
        this.lblHintBody.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblHintBody.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblHintBody.Location = new System.Drawing.Point(UI.Px(14), UI.Px(32));
        this.lblHintBody.Name = "lblHintBody";
        this.lblHintBody.Size = new System.Drawing.Size(UI.Px(392), UI.Px(30));
        this.lblHintBody.TabIndex = 1;
        this.lblHintBody.Text = "Every account opens the same inventory, donors, requests and reports.";
        // 
        // RegisterForm
        // 
        this.AcceptButton = this.btnCreate;
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(UI.Px(980), UI.Px(640));
        this.Controls.Add(this.pnlRight);
        this.Controls.Add(this.pnlBrand);
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "RegisterForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Create account — Blood Bank";
        this.pnlBrand.ResumeLayout(false);
        this.pnlBrand.PerformLayout();
        this.pnlRight.ResumeLayout(false);
        this.pnlRight.PerformLayout();
        this.pnlHint.ResumeLayout(false);
        this.pnlHint.PerformLayout();
        this.ResumeLayout(false);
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
    private System.Windows.Forms.Label lblConfirm;
    private System.Windows.Forms.TextBox txtConfirm;
    private System.Windows.Forms.Label lblError;
    private BloodBankMS.RoundedButton btnCreate;
    private System.Windows.Forms.LinkLabel linkBack;
    private BloodBankMS.Card pnlHint;
    private System.Windows.Forms.Label lblHintTitle;
    private System.Windows.Forms.Label lblHintBody;
}
