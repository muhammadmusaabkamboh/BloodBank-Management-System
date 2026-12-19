namespace BloodBankMS;

partial class DonationsPanel
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        root = new TableLayoutPanel();
        formCard = new Card();
        formTable = new TableLayoutPanel();
        lblDonor = new Label();
        cmbDonor = new ComboBox();
        bannerEligibility = new Banner();
        lblUnits = new Label();
        numUnits = new NumericUpDown();
        lblDate = new Label();
        dtDonation = new DateTimePicker();
        lblSummary = new Label();
        lblExpiryInfo = new Label();
        buttonsPanel = new Panel();
        btnRecord = new RoundedButton();
        lblFormSub = new Label();
        lblFormTitle = new Label();
        listCard = new Card();
        gridDonations = new DataGridView();
        toolbar = new Panel();
        txtSearch = new TextBox();
        chipCount = new Chip();
        lblListSub = new Label();
        lblListTitle = new Label();
        root.SuspendLayout();
        formCard.SuspendLayout();
        formTable.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numUnits).BeginInit();
        buttonsPanel.SuspendLayout();
        listCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridDonations).BeginInit();
        toolbar.SuspendLayout();
        SuspendLayout();
        // 
        // root
        // 
        root.ColumnCount = 2;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 552F));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.Controls.Add(formCard, 0, 0);
        root.Controls.Add(listCard, 1, 0);
        root.Dock = DockStyle.Fill;
        root.Location = new Point(36, 36);
        root.Name = "root";
        root.RowCount = 1;
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.Size = new Size(1536, 1014);
        root.TabIndex = 0;
        // 
        // formCard
        // 
        formCard.BackColor = Color.White;
        formCard.BorderColor = Color.FromArgb(237, 228, 231);
        formCard.Controls.Add(formTable);
        formCard.Controls.Add(buttonsPanel);
        formCard.Controls.Add(lblFormSub);
        formCard.Controls.Add(lblFormTitle);
        formCard.Dock = DockStyle.Fill;
        formCard.FillColor = Color.White;
        formCard.Location = new Point(0, 0);
        formCard.Margin = new Padding(0, 0, 24, 0);
        formCard.Name = "formCard";
        formCard.Padding = new Padding(30, 21, 30, 24);
        formCard.Radius = 14;
        formCard.ShowShadow = true;
        formCard.Size = new Size(528, 1014);
        formCard.TabIndex = 0;
        // 
        // formTable
        // 
        formTable.AutoScroll = true;
        formTable.ColumnCount = 2;
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        formTable.Controls.Add(lblDonor, 0, 0);
        formTable.Controls.Add(cmbDonor, 0, 1);
        formTable.Controls.Add(bannerEligibility, 0, 2);
        formTable.Controls.Add(lblUnits, 0, 3);
        formTable.Controls.Add(numUnits, 0, 4);
        formTable.Controls.Add(lblDate, 1, 3);
        formTable.Controls.Add(dtDonation, 1, 4);
        formTable.Controls.Add(lblSummary, 0, 5);
        formTable.Controls.Add(lblExpiryInfo, 0, 6);
        formTable.Dock = DockStyle.Fill;
        formTable.Location = new Point(30, 84);
        formTable.Name = "formTable";
        formTable.RowCount = 7;
        formTable.RowStyles.Add(new RowStyle());
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 51F));
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 144F));
        formTable.RowStyles.Add(new RowStyle());
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 117F));
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        formTable.Size = new Size(468, 798);
        formTable.TabIndex = 0;
        // 
        // lblDonor
        // 
        lblDonor.AutoSize = true;
        formTable.SetColumnSpan(lblDonor, 2);
        lblDonor.Font = new Font("Segoe UI", 9F);
        lblDonor.ForeColor = Color.FromArgb(102, 112, 133);
        lblDonor.Location = new Point(0, 9);
        lblDonor.Margin = new Padding(0, 9, 0, 3);
        lblDonor.Name = "lblDonor";
        lblDonor.Size = new Size(112, 25);
        lblDonor.TabIndex = 0;
        lblDonor.Text = "Select donor";
        // 
        // cmbDonor
        // 
        formTable.SetColumnSpan(cmbDonor, 2);
        cmbDonor.Dock = DockStyle.Fill;
        cmbDonor.DropDownHeight = 260;
        cmbDonor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDonor.Font = new Font("Segoe UI", 10F);
        cmbDonor.IntegralHeight = false;
        cmbDonor.Location = new Point(0, 37);
        cmbDonor.Margin = new Padding(0, 0, 0, 3);
        cmbDonor.Name = "cmbDonor";
        cmbDonor.Size = new Size(468, 36);
        cmbDonor.TabIndex = 0;
        // 
        // bannerEligibility
        // 
        bannerEligibility.BackColor = Color.Transparent;
        bannerEligibility.Body = "Select a donor to check eligibility.";
        formTable.SetColumnSpan(bannerEligibility, 2);
        bannerEligibility.Dock = DockStyle.Fill;
        bannerEligibility.Font = new Font("Segoe UI", 9F);
        bannerEligibility.ForeColor = Color.FromArgb(16, 24, 40);
        bannerEligibility.Kind = BannerKind.Info;
        bannerEligibility.Location = new Point(0, 88);
        bannerEligibility.Margin = new Padding(0);
        bannerEligibility.Name = "bannerEligibility";
        bannerEligibility.Size = new Size(468, 144);
        bannerEligibility.TabIndex = 2;
        bannerEligibility.Title = "Eligibility check";
        // 
        // lblUnits
        // 
        lblUnits.AutoSize = true;
        lblUnits.Font = new Font("Segoe UI", 9F);
        lblUnits.ForeColor = Color.FromArgb(102, 112, 133);
        lblUnits.Location = new Point(0, 244);
        lblUnits.Margin = new Padding(0, 12, 0, 3);
        lblUnits.Name = "lblUnits";
        lblUnits.Size = new Size(127, 25);
        lblUnits.TabIndex = 3;
        lblUnits.Text = "Units collected (max 2 = 900 ml)";
        // 
        // numUnits
        // 
        numUnits.BorderStyle = BorderStyle.FixedSingle;
        numUnits.Dock = DockStyle.Fill;
        numUnits.Font = new Font("Segoe UI", 10F);
        numUnits.Location = new Point(0, 272);
        numUnits.Margin = new Padding(0, 0, 9, 3);
        numUnits.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
        numUnits.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numUnits.Name = "numUnits";
        numUnits.Size = new Size(225, 34);
        numUnits.TabIndex = 1;
        numUnits.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Font = new Font("Segoe UI", 9F);
        lblDate.ForeColor = Color.FromArgb(102, 112, 133);
        lblDate.Location = new Point(234, 244);
        lblDate.Margin = new Padding(0, 12, 0, 3);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(126, 25);
        lblDate.TabIndex = 4;
        lblDate.Text = "Donation date";
        // 
        // dtDonation
        // 
        dtDonation.Dock = DockStyle.Fill;
        dtDonation.Font = new Font("Segoe UI", 10F);
        dtDonation.Format = DateTimePickerFormat.Short;
        dtDonation.Location = new Point(234, 272);
        dtDonation.Margin = new Padding(0, 0, 0, 3);
        dtDonation.Name = "dtDonation";
        dtDonation.Size = new Size(234, 34);
        dtDonation.TabIndex = 2;
        // 
        // lblSummary
        // 
        formTable.SetColumnSpan(lblSummary, 2);
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Segoe UI", 9F);
        lblSummary.ForeColor = Color.FromArgb(102, 112, 133);
        lblSummary.Location = new Point(0, 335);
        lblSummary.Margin = new Padding(0, 9, 0, 0);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(468, 108);
        lblSummary.TabIndex = 5;
        lblSummary.Text = "Donor details appear here.";
        // 
        // lblExpiryInfo
        // 
        formTable.SetColumnSpan(lblExpiryInfo, 2);
        lblExpiryInfo.Dock = DockStyle.Fill;
        lblExpiryInfo.Font = new Font("Segoe UI Semibold", 9F);
        lblExpiryInfo.ForeColor = Color.FromArgb(200, 30, 60);
        lblExpiryInfo.Location = new Point(0, 443);
        lblExpiryInfo.Margin = new Padding(0);
        lblExpiryInfo.Name = "lblExpiryInfo";
        lblExpiryInfo.Size = new Size(468, 355);
        lblExpiryInfo.TabIndex = 6;
        lblExpiryInfo.Text = "Bags expire 35 days after collection.";
        // 
        // buttonsPanel
        // 
        buttonsPanel.Controls.Add(btnRecord);
        buttonsPanel.Dock = DockStyle.Bottom;
        buttonsPanel.Location = new Point(30, 882);
        buttonsPanel.Name = "buttonsPanel";
        buttonsPanel.Padding = new Padding(0, 12, 0, 0);
        buttonsPanel.Size = new Size(468, 108);
        buttonsPanel.TabIndex = 3;
        // 
        // btnRecord
        // 
        btnRecord.BackColor = Color.Transparent;
        btnRecord.Cursor = Cursors.Hand;
        btnRecord.Dock = DockStyle.Fill;
        btnRecord.FlatStyle = FlatStyle.Flat;
        btnRecord.Font = new Font("Segoe UI Semibold", 10F);
        btnRecord.ForeColor = Color.White;
        btnRecord.Glyph = "";
        btnRecord.Hover = Color.FromArgb(142, 16, 38);
        btnRecord.Location = new Point(0, 12);
        btnRecord.Name = "btnRecord";
        btnRecord.Normal = Color.FromArgb(200, 30, 60);
        btnRecord.Radius = 10;
        btnRecord.Size = new Size(468, 96);
        btnRecord.TabIndex = 0;
        btnRecord.Text = "Record donation";
        btnRecord.UseVisualStyleBackColor = false;
        // 
        // lblFormSub
        // 
        lblFormSub.AutoSize = true;
        lblFormSub.Dock = DockStyle.Top;
        lblFormSub.Font = new Font("Segoe UI", 9F);
        lblFormSub.ForeColor = Color.FromArgb(102, 112, 133);
        lblFormSub.Location = new Point(30, 59);
        lblFormSub.Name = "lblFormSub";
        lblFormSub.Size = new Size(305, 25);
        lblFormSub.TabIndex = 1;
        lblFormSub.Text = "Only eligible donors can be recorded";
        // 
        // lblFormTitle
        // 
        lblFormTitle.AutoSize = true;
        lblFormTitle.Dock = DockStyle.Top;
        lblFormTitle.Font = new Font("Segoe UI Semibold", 14F);
        lblFormTitle.ForeColor = Color.FromArgb(16, 24, 40);
        lblFormTitle.Location = new Point(30, 21);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Size = new Size(197, 38);
        lblFormTitle.TabIndex = 0;
        lblFormTitle.Text = "New donation";
        // 
        // listCard
        // 
        listCard.BackColor = Color.White;
        listCard.BorderColor = Color.FromArgb(237, 228, 231);
        listCard.Controls.Add(gridDonations);
        listCard.Controls.Add(toolbar);
        listCard.Controls.Add(lblListSub);
        listCard.Controls.Add(lblListTitle);
        listCard.Dock = DockStyle.Fill;
        listCard.FillColor = Color.White;
        listCard.Location = new Point(552, 0);
        listCard.Margin = new Padding(0);
        listCard.Name = "listCard";
        listCard.Padding = new Padding(30, 21, 30, 24);
        listCard.Radius = 14;
        listCard.ShowShadow = true;
        listCard.Size = new Size(984, 1014);
        listCard.TabIndex = 1;
        // 
        // gridDonations
        // 
        gridDonations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridDonations.Dock = DockStyle.Fill;
        gridDonations.Location = new Point(30, 171);
        gridDonations.Name = "gridDonations";
        gridDonations.RowHeadersWidth = 62;
        gridDonations.Size = new Size(924, 819);
        gridDonations.TabIndex = 2;
        // 
        // toolbar
        // 
        toolbar.Controls.Add(txtSearch);
        toolbar.Controls.Add(chipCount);
        toolbar.Dock = DockStyle.Top;
        toolbar.Location = new Point(30, 84);
        toolbar.Name = "toolbar";
        toolbar.Size = new Size(924, 87);
        toolbar.TabIndex = 1;
        // 
        // txtSearch
        // 
        txtSearch.BorderStyle = BorderStyle.FixedSingle;
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.Location = new Point(0, 15);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search collections by donor, group or date…";
        txtSearch.Size = new Size(495, 34);
        txtSearch.TabIndex = 0;
        // 
        // chipCount
        // 
        chipCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        chipCount.BackColor = Color.Transparent;
        chipCount.Fill = Color.FromArgb(231, 248, 238);
        chipCount.Fore = Color.FromArgb(11, 122, 59);
        chipCount.Location = new Point(744, 18);
        chipCount.Name = "chipCount";
        chipCount.Radius = 999;
        chipCount.Size = new Size(180, 39);
        chipCount.TabIndex = 1;
        chipCount.Text = "0 bags";
        // 
        // lblListSub
        // 
        lblListSub.AutoSize = true;
        lblListSub.Dock = DockStyle.Top;
        lblListSub.Font = new Font("Segoe UI", 9F);
        lblListSub.ForeColor = Color.FromArgb(102, 112, 133);
        lblListSub.Location = new Point(30, 59);
        lblListSub.Name = "lblListSub";
        lblListSub.Size = new Size(398, 25);
        lblListSub.TabIndex = 1;
        lblListSub.Text = "Every bag collected, with live units left and expiry";
        // 
        // lblListTitle
        // 
        lblListTitle.AutoSize = true;
        lblListTitle.Dock = DockStyle.Top;
        lblListTitle.Font = new Font("Segoe UI Semibold", 14F);
        lblListTitle.ForeColor = Color.FromArgb(16, 24, 40);
        lblListTitle.Location = new Point(30, 21);
        lblListTitle.Name = "lblListTitle";
        lblListTitle.Size = new Size(230, 38);
        lblListTitle.TabIndex = 0;
        lblListTitle.Text = "Donation history";
        // 
        // DonationsPanel
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(247, 244, 245);
        Controls.Add(root);
        Name = "DonationsPanel";
        Padding = new Padding(36);
        Size = new Size(1608, 1086);
        root.ResumeLayout(false);
        formCard.ResumeLayout(false);
        formCard.PerformLayout();
        formTable.ResumeLayout(false);
        formTable.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numUnits).EndInit();
        buttonsPanel.ResumeLayout(false);
        listCard.ResumeLayout(false);
        listCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridDonations).EndInit();
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel root;
    private BloodBankMS.Card formCard;
    private System.Windows.Forms.TableLayoutPanel formTable;
    private System.Windows.Forms.Label lblDonor;
    private System.Windows.Forms.ComboBox cmbDonor;
    private BloodBankMS.Banner bannerEligibility;
    private System.Windows.Forms.Label lblUnits;
    private System.Windows.Forms.NumericUpDown numUnits;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.DateTimePicker dtDonation;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.Label lblExpiryInfo;
    private System.Windows.Forms.Panel buttonsPanel;
    private BloodBankMS.RoundedButton btnRecord;
    private System.Windows.Forms.Label lblFormSub;
    private System.Windows.Forms.Label lblFormTitle;
    private BloodBankMS.Card listCard;
    private System.Windows.Forms.DataGridView gridDonations;
    private System.Windows.Forms.Panel toolbar;
    private System.Windows.Forms.TextBox txtSearch;
    private BloodBankMS.Chip chipCount;
    private System.Windows.Forms.Label lblListSub;
    private System.Windows.Forms.Label lblListTitle;
}
