namespace BloodBankMS;

partial class DashboardPanel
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
        this.cardUnits = new BloodBankMS.StatCard();
        this.cardPending = new BloodBankMS.StatCard();
        this.stockCard = new BloodBankMS.Card();
        this.stockTiles = new System.Windows.Forms.TableLayoutPanel();
        this.tileApos = new BloodBankMS.BloodGroupTile();
        this.tileAneg = new BloodBankMS.BloodGroupTile();
        this.tileBpos = new BloodBankMS.BloodGroupTile();
        this.tileBneg = new BloodBankMS.BloodGroupTile();
        this.tileABpos = new BloodBankMS.BloodGroupTile();
        this.tileABneg = new BloodBankMS.BloodGroupTile();
        this.tileOpos = new BloodBankMS.BloodGroupTile();
        this.tileOneg = new BloodBankMS.BloodGroupTile();
        this.lblStockTitle = new System.Windows.Forms.Label();
        this.lblStockSub = new System.Windows.Forms.Label();
        this.bottom = new System.Windows.Forms.TableLayoutPanel();
        this.recentCard = new BloodBankMS.Card();
        this.gridRecent = new System.Windows.Forms.DataGridView();
        this.lblRecentTitle = new System.Windows.Forms.Label();
        this.lblRecentSub = new System.Windows.Forms.Label();
        this.alertsCard = new BloodBankMS.Card();
        this.alertsFlow = new System.Windows.Forms.FlowLayoutPanel();
        this.lblAlertsTitle = new System.Windows.Forms.Label();
        this.lblAlertsSub = new System.Windows.Forms.Label();
        this.alertsButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.btnRecordDonation = new BloodBankMS.RoundedButton();
        this.btnReviewRequests = new BloodBankMS.RoundedButton();
        this.root.SuspendLayout();
        this.stats.SuspendLayout();
        this.stockCard.SuspendLayout();
        this.stockTiles.SuspendLayout();
        this.bottom.SuspendLayout();
        this.recentCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridRecent)).BeginInit();
        this.alertsCard.SuspendLayout();
        this.alertsButtons.SuspendLayout();
        this.SuspendLayout();
        // 
        // root
        // 
        this.root.ColumnCount = 1;
        this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.root.Controls.Add(this.stats, 0, 0);
        this.root.Controls.Add(this.stockCard, 0, 1);
        this.root.Controls.Add(this.bottom, 0, 2);
        this.root.Dock = System.Windows.Forms.DockStyle.Fill;
        this.root.Location = new System.Drawing.Point(0, 0);
        this.root.Name = "root";
        this.root.Padding = new System.Windows.Forms.Padding(UI.Px(20), UI.Px(16), UI.Px(20), UI.Px(18));
        this.root.RowCount = 3;
        this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(112)));
        this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(214)));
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
        this.stats.Controls.Add(this.cardUnits, 2, 0);
        this.stats.Controls.Add(this.cardPending, 3, 0);
        this.stats.Dock = System.Windows.Forms.DockStyle.Fill;
        this.stats.Location = new System.Drawing.Point(UI.Px(20), UI.Px(16));
        this.stats.Name = "stats";
        this.stats.RowCount = 1;
        this.stats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.stats.Size = new System.Drawing.Size(UI.Px(1000), UI.Px(112));
        this.stats.TabIndex = 0;
        // 
        // cardDonors
        // 
        this.cardDonors.Accent = System.Drawing.Color.FromArgb(200, 30, 60);
        this.cardDonors.Caption = "Eligible donors ready to give";
        this.cardDonors.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardDonors.Location = new System.Drawing.Point(0, 0);
        this.cardDonors.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(14), UI.Px(12));
        this.cardDonors.Name = "cardDonors";
        this.cardDonors.Size = new System.Drawing.Size(UI.Px(236), UI.Px(88));
        this.cardDonors.TabIndex = 0;
        this.cardDonors.Title = "DONORS";
        this.cardDonors.Value = "0";
        // 
        // cardReceivers
        // 
        this.cardReceivers.Accent = System.Drawing.Color.FromArgb(37, 99, 235);
        this.cardReceivers.Caption = "Patients waiting for support";
        this.cardReceivers.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardReceivers.Location = new System.Drawing.Point(UI.Px(250), 0);
        this.cardReceivers.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(14), UI.Px(12));
        this.cardReceivers.Name = "cardReceivers";
        this.cardReceivers.Size = new System.Drawing.Size(UI.Px(236), UI.Px(88));
        this.cardReceivers.TabIndex = 1;
        this.cardReceivers.Title = "RECEIVERS";
        this.cardReceivers.Value = "0";
        // 
        // cardUnits
        // 
        this.cardUnits.Accent = System.Drawing.Color.FromArgb(18, 161, 80);
        this.cardUnits.Caption = "Usable units in stock";
        this.cardUnits.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardUnits.Location = new System.Drawing.Point(UI.Px(500), 0);
        this.cardUnits.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(14), UI.Px(12));
        this.cardUnits.Name = "cardUnits";
        this.cardUnits.Size = new System.Drawing.Size(UI.Px(236), UI.Px(88));
        this.cardUnits.TabIndex = 2;
        this.cardUnits.Title = "UNITS IN STOCK";
        this.cardUnits.Value = "0";
        // 
        // cardPending
        // 
        this.cardPending.Accent = System.Drawing.Color.FromArgb(217, 119, 6);
        this.cardPending.Caption = "Requests waiting for approval";
        this.cardPending.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardPending.Location = new System.Drawing.Point(UI.Px(750), 0);
        this.cardPending.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(12));
        this.cardPending.Name = "cardPending";
        this.cardPending.Size = new System.Drawing.Size(UI.Px(250), UI.Px(88));
        this.cardPending.TabIndex = 3;
        this.cardPending.Title = "PENDING REQUESTS";
        this.cardPending.Value = "0";
        // 
        // stockCard
        // 
        this.stockCard.Controls.Add(this.stockTiles);
        this.stockCard.Controls.Add(this.lblStockTitle);
        this.stockCard.Controls.Add(this.lblStockSub);
        this.stockCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.stockCard.Location = new System.Drawing.Point(UI.Px(20), UI.Px(116));
        this.stockCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(14));
        this.stockCard.Name = "stockCard";
        this.stockCard.Padding = new System.Windows.Forms.Padding(UI.Px(18), UI.Px(58), UI.Px(18), UI.Px(14));
        this.stockCard.Size = new System.Drawing.Size(UI.Px(1000), UI.Px(214));
        this.stockCard.TabIndex = 1;
        // 
        // stockTiles
        // 
        this.stockTiles.ColumnCount = 8;
        this.stockTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
        this.stockTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
        this.stockTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
        this.stockTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
        this.stockTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
        this.stockTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
        this.stockTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
        this.stockTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
        this.stockTiles.Controls.Add(this.tileApos, 0, 0);
        this.stockTiles.Controls.Add(this.tileAneg, 1, 0);
        this.stockTiles.Controls.Add(this.tileBpos, 2, 0);
        this.stockTiles.Controls.Add(this.tileBneg, 3, 0);
        this.stockTiles.Controls.Add(this.tileABpos, 4, 0);
        this.stockTiles.Controls.Add(this.tileABneg, 5, 0);
        this.stockTiles.Controls.Add(this.tileOpos, 6, 0);
        this.stockTiles.Controls.Add(this.tileOneg, 7, 0);
        this.stockTiles.Dock = System.Windows.Forms.DockStyle.Fill;
        this.stockTiles.Location = new System.Drawing.Point(UI.Px(18), UI.Px(60));
        this.stockTiles.Name = "stockTiles";
        this.stockTiles.RowCount = 1;
        this.stockTiles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.stockTiles.Size = new System.Drawing.Size(UI.Px(964), UI.Px(138));
        this.stockTiles.TabIndex = 2;
        // 
        // tileApos
        // 
        this.tileApos.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileApos.Group = "A+";
        this.tileApos.Location = new System.Drawing.Point(0, 0);
        this.tileApos.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(8), 0);
        this.tileApos.Name = "tileApos";
        this.tileApos.Size = new System.Drawing.Size(UI.Px(116), UI.Px(138));
        this.tileApos.TabIndex = 0;
        this.tileApos.Units = 0;
        // 
        // tileAneg
        // 
        this.tileAneg.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileAneg.Group = "A-";
        this.tileAneg.Location = new System.Drawing.Point(UI.Px(124), 0);
        this.tileAneg.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(8), 0);
        this.tileAneg.Name = "tileAneg";
        this.tileAneg.Size = new System.Drawing.Size(UI.Px(116), UI.Px(138));
        this.tileAneg.TabIndex = 1;
        this.tileAneg.Units = 0;
        // 
        // tileBpos
        // 
        this.tileBpos.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileBpos.Group = "B+";
        this.tileBpos.Location = new System.Drawing.Point(UI.Px(248), 0);
        this.tileBpos.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(8), 0);
        this.tileBpos.Name = "tileBpos";
        this.tileBpos.Size = new System.Drawing.Size(UI.Px(116), UI.Px(138));
        this.tileBpos.TabIndex = 2;
        this.tileBpos.Units = 0;
        // 
        // tileBneg
        // 
        this.tileBneg.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileBneg.Group = "B-";
        this.tileBneg.Location = new System.Drawing.Point(UI.Px(372), 0);
        this.tileBneg.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(8), 0);
        this.tileBneg.Name = "tileBneg";
        this.tileBneg.Size = new System.Drawing.Size(UI.Px(116), UI.Px(138));
        this.tileBneg.TabIndex = 3;
        this.tileBneg.Units = 0;
        // 
        // tileABpos
        // 
        this.tileABpos.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileABpos.Group = "AB+";
        this.tileABpos.Location = new System.Drawing.Point(UI.Px(496), 0);
        this.tileABpos.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(8), 0);
        this.tileABpos.Name = "tileABpos";
        this.tileABpos.Size = new System.Drawing.Size(UI.Px(116), UI.Px(138));
        this.tileABpos.TabIndex = 4;
        this.tileABpos.Units = 0;
        // 
        // tileABneg
        // 
        this.tileABneg.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileABneg.Group = "AB-";
        this.tileABneg.Location = new System.Drawing.Point(UI.Px(620), 0);
        this.tileABneg.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(8), 0);
        this.tileABneg.Name = "tileABneg";
        this.tileABneg.Size = new System.Drawing.Size(UI.Px(116), UI.Px(138));
        this.tileABneg.TabIndex = 5;
        this.tileABneg.Units = 0;
        // 
        // tileOpos
        // 
        this.tileOpos.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileOpos.Group = "O+";
        this.tileOpos.Location = new System.Drawing.Point(UI.Px(744), 0);
        this.tileOpos.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(8), 0);
        this.tileOpos.Name = "tileOpos";
        this.tileOpos.Size = new System.Drawing.Size(UI.Px(116), UI.Px(138));
        this.tileOpos.TabIndex = 6;
        this.tileOpos.Units = 0;
        // 
        // tileOneg
        // 
        this.tileOneg.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileOneg.Group = "O-";
        this.tileOneg.Location = new System.Drawing.Point(UI.Px(868), 0);
        this.tileOneg.Margin = new System.Windows.Forms.Padding(0);
        this.tileOneg.Name = "tileOneg";
        this.tileOneg.Size = new System.Drawing.Size(UI.Px(116), UI.Px(138));
        this.tileOneg.TabIndex = 7;
        this.tileOneg.Units = 0;
        // 
        // lblStockTitle
        // 
        this.lblStockTitle.AutoSize = true;
        this.lblStockTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblStockTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblStockTitle.Location = new System.Drawing.Point(UI.Px(18), UI.Px(12));
        this.lblStockTitle.Name = "lblStockTitle";
        this.lblStockTitle.Size = new System.Drawing.Size(UI.Px(200), UI.Px(26));
        this.lblStockTitle.TabIndex = 0;
        this.lblStockTitle.Text = "Blood stock by group";
        // 
        // lblStockSub
        // 
        this.lblStockSub.AutoSize = true;
        this.lblStockSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblStockSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblStockSub.Location = new System.Drawing.Point(UI.Px(19), UI.Px(38));
        this.lblStockSub.Name = "lblStockSub";
        this.lblStockSub.Size = new System.Drawing.Size(UI.Px(240), UI.Px(18));
        this.lblStockSub.TabIndex = 1;
        this.lblStockSub.Text = "Usable units, updated in real time";
        // 
        // bottom
        // 
        this.bottom.ColumnCount = 2;
        this.bottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
        this.bottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
        this.bottom.Controls.Add(this.recentCard, 0, 0);
        this.bottom.Controls.Add(this.alertsCard, 1, 0);
        this.bottom.Dock = System.Windows.Forms.DockStyle.Fill;
        this.bottom.Location = new System.Drawing.Point(UI.Px(20), UI.Px(342));
        this.bottom.Name = "bottom";
        this.bottom.RowCount = 1;
        this.bottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.bottom.Size = new System.Drawing.Size(UI.Px(1000), UI.Px(300));
        this.bottom.TabIndex = 2;
        // 
        // recentCard
        // 
        this.recentCard.Controls.Add(this.gridRecent);
        this.recentCard.Controls.Add(this.lblRecentTitle);
        this.recentCard.Controls.Add(this.lblRecentSub);
        this.recentCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.recentCard.Location = new System.Drawing.Point(0, 0);
        this.recentCard.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(14), 0);
        this.recentCard.Name = "recentCard";
        this.recentCard.Padding = new System.Windows.Forms.Padding(UI.Px(18), UI.Px(58), UI.Px(18), UI.Px(14));
        this.recentCard.Size = new System.Drawing.Size(UI.Px(626), UI.Px(300));
        this.recentCard.TabIndex = 0;
        // 
        // gridRecent
        // 
        this.gridRecent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.gridRecent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridRecent.Location = new System.Drawing.Point(UI.Px(18), UI.Px(62));
        this.gridRecent.Name = "gridRecent";
        this.gridRecent.Size = new System.Drawing.Size(UI.Px(590), UI.Px(224));
        this.gridRecent.TabIndex = 2;
        // 
        // lblRecentTitle
        // 
        this.lblRecentTitle.AutoSize = true;
        this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblRecentTitle.Location = new System.Drawing.Point(UI.Px(18), UI.Px(12));
        this.lblRecentTitle.Name = "lblRecentTitle";
        this.lblRecentTitle.Size = new System.Drawing.Size(UI.Px(220), UI.Px(26));
        this.lblRecentTitle.TabIndex = 0;
        this.lblRecentTitle.Text = "Open blood requests";
        // 
        // lblRecentSub
        // 
        this.lblRecentSub.AutoSize = true;
        this.lblRecentSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblRecentSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblRecentSub.Location = new System.Drawing.Point(UI.Px(19), UI.Px(38));
        this.lblRecentSub.Name = "lblRecentSub";
        this.lblRecentSub.Size = new System.Drawing.Size(UI.Px(300), UI.Px(18));
        this.lblRecentSub.TabIndex = 1;
        this.lblRecentSub.Text = "Pending and rejected requests — approved ones move to Reports";
        // 
        // alertsCard
        // 
        this.alertsCard.Controls.Add(this.alertsFlow);
        this.alertsCard.Controls.Add(this.lblAlertsTitle);
        this.alertsCard.Controls.Add(this.lblAlertsSub);
        this.alertsCard.Controls.Add(this.alertsButtons);
        this.alertsCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.alertsCard.Location = new System.Drawing.Point(UI.Px(640), 0);
        this.alertsCard.Margin = new System.Windows.Forms.Padding(0);
        this.alertsCard.Name = "alertsCard";
        this.alertsCard.Padding = new System.Windows.Forms.Padding(UI.Px(18), UI.Px(58), UI.Px(18), UI.Px(14));
        this.alertsCard.Size = new System.Drawing.Size(UI.Px(360), UI.Px(300));
        this.alertsCard.TabIndex = 1;
        // 
        // alertsFlow
        // 
        this.alertsFlow.AutoScroll = false;
        this.alertsFlow.Dock = System.Windows.Forms.DockStyle.Fill;
        this.alertsFlow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.alertsFlow.Location = new System.Drawing.Point(UI.Px(18), UI.Px(60));
        this.alertsFlow.Name = "alertsFlow";
        this.alertsFlow.Size = new System.Drawing.Size(UI.Px(324), UI.Px(172));
        this.alertsFlow.TabIndex = 2;
        this.alertsFlow.WrapContents = true;
        // 
        // lblAlertsTitle
        // 
        this.lblAlertsTitle.AutoSize = true;
        this.lblAlertsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblAlertsTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblAlertsTitle.Location = new System.Drawing.Point(UI.Px(18), UI.Px(12));
        this.lblAlertsTitle.Name = "lblAlertsTitle";
        this.lblAlertsTitle.Size = new System.Drawing.Size(UI.Px(160), UI.Px(26));
        this.lblAlertsTitle.TabIndex = 0;
        this.lblAlertsTitle.Text = "Alerts & reminders";
        // 
        // lblAlertsSub
        // 
        this.lblAlertsSub.AutoSize = true;
        this.lblAlertsSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblAlertsSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblAlertsSub.Location = new System.Drawing.Point(UI.Px(19), UI.Px(38));
        this.lblAlertsSub.Name = "lblAlertsSub";
        this.lblAlertsSub.Size = new System.Drawing.Size(UI.Px(190), UI.Px(18));
        this.lblAlertsSub.TabIndex = 1;
        this.lblAlertsSub.Text = "Things that need attention";
        // 
        // alertsButtons
        // 
        this.alertsButtons.Controls.Add(this.btnRecordDonation);
        this.alertsButtons.Controls.Add(this.btnReviewRequests);
        this.alertsButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.alertsButtons.Location = new System.Drawing.Point(UI.Px(18), UI.Px(232));
        this.alertsButtons.Name = "alertsButtons";
        this.alertsButtons.Size = new System.Drawing.Size(UI.Px(324), UI.Px(54));
        this.alertsButtons.TabIndex = 3;
        this.alertsButtons.WrapContents = false;
        // 
        // btnRecordDonation
        // 
        this.btnRecordDonation.BackColor = System.Drawing.Color.Transparent;
        this.btnRecordDonation.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnRecordDonation.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnRecordDonation.ForeColor = System.Drawing.Color.White;
        this.btnRecordDonation.Location = new System.Drawing.Point(0, UI.Px(8));
        this.btnRecordDonation.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(8), 0);
        this.btnRecordDonation.Name = "btnRecordDonation";
        this.btnRecordDonation.Size = new System.Drawing.Size(UI.Px(130), UI.Px(38));
        this.btnRecordDonation.TabIndex = 0;
        this.btnRecordDonation.Text = "Record donation";
        // 
        // btnReviewRequests
        // 
        this.btnReviewRequests.BackColor = System.Drawing.Color.Transparent;
        this.btnReviewRequests.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnReviewRequests.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnReviewRequests.ForeColor = System.Drawing.Color.White;
        this.btnReviewRequests.Hover = System.Drawing.Color.FromArgb(29, 78, 216);
        this.btnReviewRequests.Location = new System.Drawing.Point(UI.Px(148), UI.Px(8));
        this.btnReviewRequests.Margin = new System.Windows.Forms.Padding(0);
        this.btnReviewRequests.Name = "btnReviewRequests";
        this.btnReviewRequests.Normal = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnReviewRequests.Size = new System.Drawing.Size(UI.Px(130), UI.Px(38));
        this.btnReviewRequests.TabIndex = 1;
        this.btnReviewRequests.Text = "View requests";
        // 
        // DashboardPanel
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.Color.FromArgb(247, 244, 245);
        this.Controls.Add(this.root);
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.Name = "DashboardPanel";
        this.Padding = new System.Windows.Forms.Padding(0);
        this.Size = new System.Drawing.Size(UI.Px(1072), UI.Px(724));
        this.root.ResumeLayout(false);
        this.stats.ResumeLayout(false);
        this.stockCard.ResumeLayout(false);
        this.stockCard.PerformLayout();
        this.stockTiles.ResumeLayout(false);
        this.bottom.ResumeLayout(false);
        this.recentCard.ResumeLayout(false);
        this.recentCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridRecent)).EndInit();
        this.alertsCard.ResumeLayout(false);
        this.alertsCard.PerformLayout();
        this.alertsButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel root;
    private System.Windows.Forms.TableLayoutPanel stats;
    private BloodBankMS.StatCard cardDonors;
    private BloodBankMS.StatCard cardReceivers;
    private BloodBankMS.StatCard cardUnits;
    private BloodBankMS.StatCard cardPending;
    private BloodBankMS.Card stockCard;
    private System.Windows.Forms.TableLayoutPanel stockTiles;
    private BloodBankMS.BloodGroupTile tileApos;
    private BloodBankMS.BloodGroupTile tileAneg;
    private BloodBankMS.BloodGroupTile tileBpos;
    private BloodBankMS.BloodGroupTile tileBneg;
    private BloodBankMS.BloodGroupTile tileABpos;
    private BloodBankMS.BloodGroupTile tileABneg;
    private BloodBankMS.BloodGroupTile tileOpos;
    private BloodBankMS.BloodGroupTile tileOneg;
    private System.Windows.Forms.Label lblStockTitle;
    private System.Windows.Forms.Label lblStockSub;
    private System.Windows.Forms.TableLayoutPanel bottom;
    private BloodBankMS.Card recentCard;
    private System.Windows.Forms.DataGridView gridRecent;
    private System.Windows.Forms.Label lblRecentTitle;
    private System.Windows.Forms.Label lblRecentSub;
    private BloodBankMS.Card alertsCard;
    private System.Windows.Forms.FlowLayoutPanel alertsFlow;
    private System.Windows.Forms.Label lblAlertsTitle;
    private System.Windows.Forms.Label lblAlertsSub;
    private System.Windows.Forms.FlowLayoutPanel alertsButtons;
    private BloodBankMS.RoundedButton btnRecordDonation;
    private BloodBankMS.RoundedButton btnReviewRequests;
}
