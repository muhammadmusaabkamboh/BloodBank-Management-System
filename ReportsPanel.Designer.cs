namespace BloodBankMS;

partial class ReportsPanel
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
        this.stats = new System.Windows.Forms.TableLayoutPanel();
        this.cardDonors = new BloodBankMS.StatCard();
        this.cardReceivers = new BloodBankMS.StatCard();
        this.cardIssued = new BloodBankMS.StatCard();
        this.cardApproved = new BloodBankMS.StatCard();
        this.main = new System.Windows.Forms.TableLayoutPanel();
        this.leftCharts = new System.Windows.Forms.TableLayoutPanel();
        this.barCard = new BloodBankMS.Card();
        this.barChart = new BloodBankMS.BarChart();
        this.lblBarSub = new System.Windows.Forms.Label();
        this.lblBarTitle = new System.Windows.Forms.Label();
        this.donutCard = new BloodBankMS.Card();
        this.donutChart = new BloodBankMS.DonutChart();
        this.lblDonutSub = new System.Windows.Forms.Label();
        this.lblDonutTitle = new System.Windows.Forms.Label();
        this.reportCard = new BloodBankMS.Card();
        this.gridReport = new System.Windows.Forms.DataGridView();
        this.lblSummary = new System.Windows.Forms.Label();
        this.filterPanel = new System.Windows.Forms.Panel();
        this.btnExport = new BloodBankMS.RoundedButton();
        this.toDate = new System.Windows.Forms.DateTimePicker();
        this.lblTo = new System.Windows.Forms.Label();
        this.fromDate = new System.Windows.Forms.DateTimePicker();
        this.lblFrom = new System.Windows.Forms.Label();
        this.cmbGroup = new System.Windows.Forms.ComboBox();
        this.cmbType = new System.Windows.Forms.ComboBox();
        this.lblReportSub = new System.Windows.Forms.Label();
        this.lblReportTitle = new System.Windows.Forms.Label();
        this.root.SuspendLayout();
        this.stats.SuspendLayout();
        this.main.SuspendLayout();
        this.leftCharts.SuspendLayout();
        this.barCard.SuspendLayout();
        this.donutCard.SuspendLayout();
        this.reportCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridReport)).BeginInit();
        this.filterPanel.SuspendLayout();
        this.SuspendLayout();
        // 
        // root
        // 
        this.root.ColumnCount = 1;
        this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.root.Controls.Add(this.stats, 0, 0);
        this.root.Controls.Add(this.main, 0, 1);
        this.root.Dock = System.Windows.Forms.DockStyle.Fill;
        this.root.Location = new System.Drawing.Point(UI.Px(24), UI.Px(24));
        this.root.Name = "root";
        this.root.RowCount = 2;
        this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(108)));
        this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.root.TabIndex = 0;
        // 
        // stats
        // 
        this.stats.ColumnCount = 4;
        this.stats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.stats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.stats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.stats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.stats.Controls.Add(this.cardDonors, 0, 0);
        this.stats.Controls.Add(this.cardReceivers, 1, 0);
        this.stats.Controls.Add(this.cardIssued, 2, 0);
        this.stats.Controls.Add(this.cardApproved, 3, 0);
        this.stats.Dock = System.Windows.Forms.DockStyle.Fill;
        this.stats.Location = new System.Drawing.Point(0, 0);
        this.stats.Name = "stats";
        this.stats.RowCount = 1;
        this.stats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.stats.Size = new System.Drawing.Size(UI.Px(1024), UI.Px(108));
        this.stats.TabIndex = 0;
        // 
        // cardDonors
        // 
        this.cardDonors.Accent = System.Drawing.Color.FromArgb(200, 30, 60);
        this.cardDonors.Caption = "All registered donors";
        this.cardDonors.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardDonors.Location = new System.Drawing.Point(0, 0);
        this.cardDonors.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(14), UI.Px(14));
        this.cardDonors.Name = "cardDonors";
        this.cardDonors.Size = new System.Drawing.Size(UI.Px(242), UI.Px(94));
        this.cardDonors.TabIndex = 0;
        this.cardDonors.Title = "DONORS";
        this.cardDonors.Value = "0";
        // 
        // cardReceivers
        // 
        this.cardReceivers.Accent = System.Drawing.Color.FromArgb(37, 99, 235);
        this.cardReceivers.Caption = "All registered receivers";
        this.cardReceivers.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardReceivers.Location = new System.Drawing.Point(UI.Px(256), 0);
        this.cardReceivers.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(14), UI.Px(14));
        this.cardReceivers.Name = "cardReceivers";
        this.cardReceivers.Size = new System.Drawing.Size(UI.Px(242), UI.Px(94));
        this.cardReceivers.TabIndex = 1;
        this.cardReceivers.Title = "RECEIVERS";
        this.cardReceivers.Value = "0";
        // 
        // cardIssued
        // 
        this.cardIssued.Accent = System.Drawing.Color.FromArgb(18, 161, 80);
        this.cardIssued.Caption = "Units issued to patients";
        this.cardIssued.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardIssued.Location = new System.Drawing.Point(UI.Px(512), 0);
        this.cardIssued.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(14), UI.Px(14));
        this.cardIssued.Name = "cardIssued";
        this.cardIssued.Size = new System.Drawing.Size(UI.Px(242), UI.Px(94));
        this.cardIssued.TabIndex = 2;
        this.cardIssued.Title = "UNITS ISSUED";
        this.cardIssued.Value = "0";
        // 
        // cardApproved
        // 
        this.cardApproved.Accent = System.Drawing.Color.FromArgb(217, 119, 6);
        this.cardApproved.Caption = "Requests approved so far";
        this.cardApproved.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardApproved.Location = new System.Drawing.Point(UI.Px(768), 0);
        this.cardApproved.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(14));
        this.cardApproved.Name = "cardApproved";
        this.cardApproved.Size = new System.Drawing.Size(UI.Px(256), UI.Px(94));
        this.cardApproved.TabIndex = 3;
        this.cardApproved.Title = "APPROVED";
        this.cardApproved.Value = "0";
        // 
        // main
        // 
        this.main.ColumnCount = 2;
        this.main.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
        this.main.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
        this.main.Controls.Add(this.leftCharts, 0, 0);
        this.main.Controls.Add(this.reportCard, 1, 0);
        this.main.Dock = System.Windows.Forms.DockStyle.Fill;
        this.main.Location = new System.Drawing.Point(0, UI.Px(108));
        this.main.Name = "main";
        this.main.RowCount = 1;
        this.main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.main.Size = new System.Drawing.Size(UI.Px(1024), UI.Px(568));
        this.main.TabIndex = 1;
        // 
        // leftCharts
        // 
        this.leftCharts.ColumnCount = 1;
        this.leftCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.leftCharts.Controls.Add(this.barCard, 0, 0);
        this.leftCharts.Controls.Add(this.donutCard, 0, 1);
        this.leftCharts.Dock = System.Windows.Forms.DockStyle.Fill;
        this.leftCharts.Location = new System.Drawing.Point(0, 0);
        this.leftCharts.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(16), 0);
        this.leftCharts.Name = "leftCharts";
        this.leftCharts.RowCount = 2;
        this.leftCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.leftCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.leftCharts.Size = new System.Drawing.Size(UI.Px(478), UI.Px(568));
        this.leftCharts.TabIndex = 0;
        // 
        // barCard
        // 
        this.barCard.Controls.Add(this.barChart);
        this.barCard.Controls.Add(this.lblBarSub);
        this.barCard.Controls.Add(this.lblBarTitle);
        this.barCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.barCard.Location = new System.Drawing.Point(0, 0);
        this.barCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(14));
        this.barCard.Name = "barCard";
        this.barCard.Padding = new System.Windows.Forms.Padding(UI.Px(18), UI.Px(14), UI.Px(18), UI.Px(12));
        this.barCard.Size = new System.Drawing.Size(UI.Px(478), UI.Px(277));
        this.barCard.TabIndex = 0;
        // 
        // barChart
        // 
        this.barChart.BackColor = System.Drawing.Color.Transparent;
        this.barChart.Dock = System.Windows.Forms.DockStyle.Fill;
        this.barChart.Location = new System.Drawing.Point(UI.Px(18), UI.Px(58));
        this.barChart.Name = "barChart";
        this.barChart.Size = new System.Drawing.Size(UI.Px(442), UI.Px(207));
        this.barChart.TabIndex = 2;
        // 
        // lblBarSub
        // 
        this.lblBarSub.AutoSize = true;
        this.lblBarSub.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblBarSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblBarSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblBarSub.Location = new System.Drawing.Point(UI.Px(18), UI.Px(38));
        this.lblBarSub.Name = "lblBarSub";
        this.lblBarSub.Size = new System.Drawing.Size(UI.Px(400), UI.Px(20));
        this.lblBarSub.TabIndex = 1;
        this.lblBarSub.Text = "Collected vs issued units, last six months";
        // 
        // lblBarTitle
        // 
        this.lblBarTitle.AutoSize = true;
        this.lblBarTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblBarTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblBarTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblBarTitle.Location = new System.Drawing.Point(UI.Px(18), UI.Px(12));
        this.lblBarTitle.Name = "lblBarTitle";
        this.lblBarTitle.Size = new System.Drawing.Size(UI.Px(280), UI.Px(26));
        this.lblBarTitle.TabIndex = 0;
        this.lblBarTitle.Text = "Monthly blood activity";
        // 
        // donutCard
        // 
        this.donutCard.Controls.Add(this.donutChart);
        this.donutCard.Controls.Add(this.lblDonutSub);
        this.donutCard.Controls.Add(this.lblDonutTitle);
        this.donutCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.donutCard.Location = new System.Drawing.Point(0, UI.Px(291));
        this.donutCard.Margin = new System.Windows.Forms.Padding(0);
        this.donutCard.Name = "donutCard";
        this.donutCard.Padding = new System.Windows.Forms.Padding(UI.Px(18), UI.Px(14), UI.Px(18), UI.Px(12));
        this.donutCard.Size = new System.Drawing.Size(UI.Px(478), UI.Px(277));
        this.donutCard.TabIndex = 1;
        // 
        // donutChart
        // 
        this.donutChart.BackColor = System.Drawing.Color.Transparent;
        this.donutChart.CenterCaption = "units";
        this.donutChart.Dock = System.Windows.Forms.DockStyle.Fill;
        this.donutChart.Location = new System.Drawing.Point(UI.Px(18), UI.Px(58));
        this.donutChart.Name = "donutChart";
        this.donutChart.Size = new System.Drawing.Size(UI.Px(442), UI.Px(207));
        this.donutChart.TabIndex = 2;
        // 
        // lblDonutSub
        // 
        this.lblDonutSub.AutoSize = true;
        this.lblDonutSub.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblDonutSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblDonutSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblDonutSub.Location = new System.Drawing.Point(UI.Px(18), UI.Px(38));
        this.lblDonutSub.Name = "lblDonutSub";
        this.lblDonutSub.Size = new System.Drawing.Size(UI.Px(300), UI.Px(20));
        this.lblDonutSub.TabIndex = 1;
        this.lblDonutSub.Text = "Share of usable units by blood group";
        // 
        // lblDonutTitle
        // 
        this.lblDonutTitle.AutoSize = true;
        this.lblDonutTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblDonutTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblDonutTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblDonutTitle.Location = new System.Drawing.Point(UI.Px(18), UI.Px(12));
        this.lblDonutTitle.Name = "lblDonutTitle";
        this.lblDonutTitle.Size = new System.Drawing.Size(UI.Px(280), UI.Px(26));
        this.lblDonutTitle.TabIndex = 0;
        this.lblDonutTitle.Text = "Stock distribution";
        // 
        // reportCard
        // 
        this.reportCard.Controls.Add(this.gridReport);
        this.reportCard.Controls.Add(this.lblSummary);
        this.reportCard.Controls.Add(this.filterPanel);
        this.reportCard.Controls.Add(this.lblReportSub);
        this.reportCard.Controls.Add(this.lblReportTitle);
        this.reportCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.reportCard.Location = new System.Drawing.Point(UI.Px(563), 0);
        this.reportCard.Margin = new System.Windows.Forms.Padding(0);
        this.reportCard.Name = "reportCard";
        this.reportCard.Padding = new System.Windows.Forms.Padding(UI.Px(18), UI.Px(14), UI.Px(18), UI.Px(12));
        this.reportCard.Size = new System.Drawing.Size(UI.Px(546), UI.Px(568));
        this.reportCard.TabIndex = 1;
        // 
        // gridReport
        // 
        this.gridReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.gridReport.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridReport.Location = new System.Drawing.Point(UI.Px(18), UI.Px(188));
        this.gridReport.Name = "gridReport";
        this.gridReport.Size = new System.Drawing.Size(UI.Px(510), UI.Px(334));
        this.gridReport.TabIndex = 4;
        // 
        // lblSummary
        // 
        this.lblSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblSummary.Location = new System.Drawing.Point(UI.Px(18), UI.Px(522));
        this.lblSummary.Name = "lblSummary";
        this.lblSummary.Size = new System.Drawing.Size(UI.Px(510), UI.Px(34));
        this.lblSummary.TabIndex = 3;
        this.lblSummary.Text = "Choose a report and press Refresh.";
        this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // filterPanel
        // 
        this.filterPanel.Controls.Add(this.btnExport);
        this.filterPanel.Controls.Add(this.toDate);
        this.filterPanel.Controls.Add(this.lblTo);
        this.filterPanel.Controls.Add(this.fromDate);
        this.filterPanel.Controls.Add(this.lblFrom);
        this.filterPanel.Controls.Add(this.cmbGroup);
        this.filterPanel.Controls.Add(this.cmbType);
        this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.filterPanel.Location = new System.Drawing.Point(UI.Px(18), UI.Px(64));
        this.filterPanel.Name = "filterPanel";
        this.filterPanel.Size = new System.Drawing.Size(UI.Px(510), UI.Px(124));
        this.filterPanel.TabIndex = 2;
        // 
        // btnExport
        // 
        this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnExport.BackColor = System.Drawing.Color.Transparent;
        this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnExport.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
        this.btnExport.ForeColor = System.Drawing.Color.White;
        this.btnExport.Location = new System.Drawing.Point(UI.Px(295), UI.Px(80));
        this.btnExport.Name = "btnExport";
        this.btnExport.Size = new System.Drawing.Size(UI.Px(130), UI.Px(36));
        this.btnExport.TabIndex = 6;
        this.btnExport.Text = "Export CSV";
        // 
        // toDate
        // 
        this.toDate.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.toDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.toDate.Location = new System.Drawing.Point(UI.Px(202), UI.Px(42));
        this.toDate.Name = "toDate";
        this.toDate.ShowCheckBox = true;
        this.toDate.Size = new System.Drawing.Size(UI.Px(132), UI.Px(28));
        this.toDate.TabIndex = 5;
        // 
        // lblTo
        // 
        this.lblTo.AutoSize = true;
        this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblTo.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblTo.Location = new System.Drawing.Point(UI.Px(180), UI.Px(46));
        this.lblTo.Name = "lblTo";
        this.lblTo.Size = new System.Drawing.Size(UI.Px(14), UI.Px(18));
        this.lblTo.TabIndex = 4;
        this.lblTo.Text = "to";
        // 
        // fromDate
        // 
        this.fromDate.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.fromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.fromDate.Location = new System.Drawing.Point(UI.Px(40), UI.Px(42));
        this.fromDate.Name = "fromDate";
        this.fromDate.ShowCheckBox = true;
        this.fromDate.Size = new System.Drawing.Size(UI.Px(132), UI.Px(28));
        this.fromDate.TabIndex = 3;
        // 
        // lblFrom
        // 
        this.lblFrom.AutoSize = true;
        this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblFrom.Location = new System.Drawing.Point(0, UI.Px(46));
        this.lblFrom.Name = "lblFrom";
        this.lblFrom.Size = new System.Drawing.Size(UI.Px(34), UI.Px(18));
        this.lblFrom.TabIndex = 2;
        this.lblFrom.Text = "From";
        // 
        // cmbGroup
        // 
        this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbGroup.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
        this.cmbGroup.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbGroup.Items.AddRange(new object[] { "All groups", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        this.cmbGroup.Location = new System.Drawing.Point(UI.Px(248), UI.Px(6));
        this.cmbGroup.Name = "cmbGroup";
        this.cmbGroup.Size = new System.Drawing.Size(UI.Px(177), UI.Px(28));
        this.cmbGroup.TabIndex = 1;
        // 
        // cmbType
        // 
        this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
        this.cmbType.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbType.Items.AddRange(new object[] { "Donors report", "Receivers report", "Blood issued report", "Donation batches" });
        this.cmbType.Location = new System.Drawing.Point(UI.Px(0), UI.Px(6));
        this.cmbType.Name = "cmbType";
        this.cmbType.Size = new System.Drawing.Size(UI.Px(240), UI.Px(28));
        this.cmbType.TabIndex = 0;
        // 
        // lblReportSub
        // 
        this.lblReportSub.AutoSize = true;
        this.lblReportSub.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblReportSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblReportSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblReportSub.Location = new System.Drawing.Point(UI.Px(18), UI.Px(40));
        this.lblReportSub.Name = "lblReportSub";
        this.lblReportSub.Size = new System.Drawing.Size(UI.Px(400), UI.Px(24));
        this.lblReportSub.TabIndex = 1;
        this.lblReportSub.Text = "Filter records and export them to Excel (CSV)";
        // 
        // lblReportTitle
        // 
        this.lblReportTitle.AutoSize = true;
        this.lblReportTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblReportTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblReportTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblReportTitle.Location = new System.Drawing.Point(UI.Px(18), UI.Px(14));
        this.lblReportTitle.Name = "lblReportTitle";
        this.lblReportTitle.Size = new System.Drawing.Size(UI.Px(260), UI.Px(26));
        this.lblReportTitle.TabIndex = 0;
        this.lblReportTitle.Text = "Detailed records";
        // 
        // ReportsPanel
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.Color.FromArgb(247, 244, 245);
        this.Controls.Add(this.root);
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.Name = "ReportsPanel";
        this.Padding = new System.Windows.Forms.Padding(UI.Px(24));
        this.Size = new System.Drawing.Size(UI.Px(1072), UI.Px(724));
        this.root.ResumeLayout(false);
        this.stats.ResumeLayout(false);
        this.main.ResumeLayout(false);
        this.leftCharts.ResumeLayout(false);
        this.barCard.ResumeLayout(false);
        this.barCard.PerformLayout();
        this.donutCard.ResumeLayout(false);
        this.donutCard.PerformLayout();
        this.reportCard.ResumeLayout(false);
        this.reportCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridReport)).EndInit();
        this.filterPanel.ResumeLayout(false);
        this.filterPanel.PerformLayout();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel root;
    private System.Windows.Forms.TableLayoutPanel stats;
    private BloodBankMS.StatCard cardDonors;
    private BloodBankMS.StatCard cardReceivers;
    private BloodBankMS.StatCard cardIssued;
    private BloodBankMS.StatCard cardApproved;
    private System.Windows.Forms.TableLayoutPanel main;
    private System.Windows.Forms.TableLayoutPanel leftCharts;
    private BloodBankMS.Card barCard;
    private BloodBankMS.BarChart barChart;
    private System.Windows.Forms.Label lblBarSub;
    private System.Windows.Forms.Label lblBarTitle;
    private BloodBankMS.Card donutCard;
    private BloodBankMS.DonutChart donutChart;
    private System.Windows.Forms.Label lblDonutSub;
    private System.Windows.Forms.Label lblDonutTitle;
    private BloodBankMS.Card reportCard;
    private System.Windows.Forms.DataGridView gridReport;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.Panel filterPanel;
    private BloodBankMS.RoundedButton btnExport;
    private System.Windows.Forms.DateTimePicker toDate;
    private System.Windows.Forms.Label lblTo;
    private System.Windows.Forms.DateTimePicker fromDate;
    private System.Windows.Forms.Label lblFrom;
    private System.Windows.Forms.ComboBox cmbGroup;
    private System.Windows.Forms.ComboBox cmbType;
    private System.Windows.Forms.Label lblReportSub;
    private System.Windows.Forms.Label lblReportTitle;
}
