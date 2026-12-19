namespace BloodBankMS;

partial class InventoryPanel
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
        this.cardUnits = new BloodBankMS.StatCard();
        this.cardExpiring = new BloodBankMS.StatCard();
        this.cardExpired = new BloodBankMS.StatCard();
        this.main = new System.Windows.Forms.TableLayoutPanel();
        this.overviewCard = new BloodBankMS.Card();
        this.tiles = new System.Windows.Forms.TableLayoutPanel();
        this.tileApos = new BloodBankMS.BloodGroupTile();
        this.tileAneg = new BloodBankMS.BloodGroupTile();
        this.tileBpos = new BloodBankMS.BloodGroupTile();
        this.tileBneg = new BloodBankMS.BloodGroupTile();
        this.tileABpos = new BloodBankMS.BloodGroupTile();
        this.tileABneg = new BloodBankMS.BloodGroupTile();
        this.tileOpos = new BloodBankMS.BloodGroupTile();
        this.tileOneg = new BloodBankMS.BloodGroupTile();
        this.lblOverviewSub = new System.Windows.Forms.Label();
        this.lblOverviewTitle = new System.Windows.Forms.Label();
        this.batchesCard = new BloodBankMS.Card();
        this.gridBatches = new System.Windows.Forms.DataGridView();
        this.footer = new System.Windows.Forms.Panel();
        this.btnDiscard = new BloodBankMS.RoundedButton();
        this.chipCount = new BloodBankMS.Chip();
        this.filterPanel = new System.Windows.Forms.Panel();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.cmbStatus = new System.Windows.Forms.ComboBox();
        this.cmbGroup = new System.Windows.Forms.ComboBox();
        this.lblListSub = new System.Windows.Forms.Label();
        this.lblListTitle = new System.Windows.Forms.Label();
        this.root.SuspendLayout();
        this.stats.SuspendLayout();
        this.main.SuspendLayout();
        this.overviewCard.SuspendLayout();
        this.tiles.SuspendLayout();
        this.batchesCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridBatches)).BeginInit();
        this.footer.SuspendLayout();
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
        this.stats.ColumnCount = 3;
        this.stats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
        this.stats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
        this.stats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
        this.stats.Controls.Add(this.cardUnits, 0, 0);
        this.stats.Controls.Add(this.cardExpiring, 1, 0);
        this.stats.Controls.Add(this.cardExpired, 2, 0);
        this.stats.Dock = System.Windows.Forms.DockStyle.Fill;
        this.stats.Location = new System.Drawing.Point(0, 0);
        this.stats.Name = "stats";
        this.stats.RowCount = 1;
        this.stats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.stats.Size = new System.Drawing.Size(UI.Px(1024), UI.Px(108));
        this.stats.TabIndex = 0;
        // 
        // cardUnits
        // 
        this.cardUnits.Accent = System.Drawing.Color.FromArgb(200, 30, 60);
        this.cardUnits.Caption = "Usable units across all groups";
        this.cardUnits.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardUnits.Location = new System.Drawing.Point(0, 0);
        this.cardUnits.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(14), UI.Px(14));
        this.cardUnits.Name = "cardUnits";
        this.cardUnits.Size = new System.Drawing.Size(UI.Px(327), UI.Px(94));
        this.cardUnits.TabIndex = 0;
        this.cardUnits.Title = "UNITS IN STOCK";
        this.cardUnits.Value = "0";
        // 
        // cardExpiring
        // 
        this.cardExpiring.Accent = System.Drawing.Color.FromArgb(217, 119, 6);
        this.cardExpiring.Caption = "Use these before they expire";
        this.cardExpiring.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardExpiring.Location = new System.Drawing.Point(UI.Px(341), 0);
        this.cardExpiring.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(14), UI.Px(14));
        this.cardExpiring.Name = "cardExpiring";
        this.cardExpiring.Size = new System.Drawing.Size(UI.Px(327), UI.Px(94));
        this.cardExpiring.TabIndex = 1;
        this.cardExpiring.Title = "EXPIRING SOON";
        this.cardExpiring.Value = "0";
        // 
        // cardExpired
        // 
        this.cardExpired.Accent = System.Drawing.Color.FromArgb(220, 38, 38);
        this.cardExpired.Caption = "Remove these from usable stock";
        this.cardExpired.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardExpired.Location = new System.Drawing.Point(UI.Px(682), 0);
        this.cardExpired.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(14));
        this.cardExpired.Name = "cardExpired";
        this.cardExpired.Size = new System.Drawing.Size(UI.Px(342), UI.Px(94));
        this.cardExpired.TabIndex = 2;
        this.cardExpired.Title = "EXPIRED BAGS";
        this.cardExpired.Value = "0";
        // 
        // main
        // 
        this.main.ColumnCount = 2;
        this.main.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(400)));
        this.main.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.main.Controls.Add(this.overviewCard, 0, 0);
        this.main.Controls.Add(this.batchesCard, 1, 0);
        this.main.Dock = System.Windows.Forms.DockStyle.Fill;
        this.main.Location = new System.Drawing.Point(0, UI.Px(108));
        this.main.Name = "main";
        this.main.RowCount = 1;
        this.main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.main.Size = new System.Drawing.Size(UI.Px(1024), UI.Px(568));
        this.main.TabIndex = 1;
        // 
        // overviewCard
        // 
        this.overviewCard.Controls.Add(this.tiles);
        this.overviewCard.Controls.Add(this.lblOverviewSub);
        this.overviewCard.Controls.Add(this.lblOverviewTitle);
        this.overviewCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.overviewCard.Location = new System.Drawing.Point(0, 0);
        this.overviewCard.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(16), 0);
        this.overviewCard.Name = "overviewCard";
        this.overviewCard.Padding = new System.Windows.Forms.Padding(UI.Px(18), UI.Px(14), UI.Px(18), UI.Px(16));
        this.overviewCard.Size = new System.Drawing.Size(UI.Px(384), UI.Px(568));
        this.overviewCard.TabIndex = 0;
        // 
        // tiles
        // 
        this.tiles.ColumnCount = 2;
        this.tiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tiles.Controls.Add(this.tileApos, 0, 0);
        this.tiles.Controls.Add(this.tileAneg, 1, 0);
        this.tiles.Controls.Add(this.tileBpos, 0, 1);
        this.tiles.Controls.Add(this.tileBneg, 1, 1);
        this.tiles.Controls.Add(this.tileABpos, 0, 2);
        this.tiles.Controls.Add(this.tileABneg, 1, 2);
        this.tiles.Controls.Add(this.tileOpos, 0, 3);
        this.tiles.Controls.Add(this.tileOneg, 1, 3);
        this.tiles.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tiles.Location = new System.Drawing.Point(UI.Px(18), UI.Px(64));
        this.tiles.Name = "tiles";
        this.tiles.RowCount = 4;
        this.tiles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tiles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tiles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tiles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tiles.Size = new System.Drawing.Size(UI.Px(348), UI.Px(488));
        this.tiles.TabIndex = 2;
        // 
        // tileApos
        // 
        this.tileApos.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileApos.Group = "A+";
        this.tileApos.Location = new System.Drawing.Point(0, 0);
        this.tileApos.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(8), UI.Px(8));
        this.tileApos.Name = "tileApos";
        this.tileApos.Size = new System.Drawing.Size(UI.Px(166), UI.Px(114));
        this.tileApos.TabIndex = 0;
        this.tileApos.Units = 0;
        // 
        // tileAneg
        // 
        this.tileAneg.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileAneg.Group = "A-";
        this.tileAneg.Location = new System.Drawing.Point(UI.Px(174), 0);
        this.tileAneg.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(8));
        this.tileAneg.Name = "tileAneg";
        this.tileAneg.Size = new System.Drawing.Size(UI.Px(174), UI.Px(114));
        this.tileAneg.TabIndex = 1;
        this.tileAneg.Units = 0;
        // 
        // tileBpos
        // 
        this.tileBpos.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileBpos.Group = "B+";
        this.tileBpos.Location = new System.Drawing.Point(0, UI.Px(122));
        this.tileBpos.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(8), UI.Px(8));
        this.tileBpos.Name = "tileBpos";
        this.tileBpos.Size = new System.Drawing.Size(UI.Px(166), UI.Px(114));
        this.tileBpos.TabIndex = 2;
        this.tileBpos.Units = 0;
        // 
        // tileBneg
        // 
        this.tileBneg.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileBneg.Group = "B-";
        this.tileBneg.Location = new System.Drawing.Point(UI.Px(174), UI.Px(122));
        this.tileBneg.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(8));
        this.tileBneg.Name = "tileBneg";
        this.tileBneg.Size = new System.Drawing.Size(UI.Px(174), UI.Px(114));
        this.tileBneg.TabIndex = 3;
        this.tileBneg.Units = 0;
        // 
        // tileABpos
        // 
        this.tileABpos.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileABpos.Group = "AB+";
        this.tileABpos.Location = new System.Drawing.Point(0, UI.Px(244));
        this.tileABpos.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(8), UI.Px(8));
        this.tileABpos.Name = "tileABpos";
        this.tileABpos.Size = new System.Drawing.Size(UI.Px(166), UI.Px(114));
        this.tileABpos.TabIndex = 4;
        this.tileABpos.Units = 0;
        // 
        // tileABneg
        // 
        this.tileABneg.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileABneg.Group = "AB-";
        this.tileABneg.Location = new System.Drawing.Point(UI.Px(174), UI.Px(244));
        this.tileABneg.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(8));
        this.tileABneg.Name = "tileABneg";
        this.tileABneg.Size = new System.Drawing.Size(UI.Px(174), UI.Px(114));
        this.tileABneg.TabIndex = 5;
        this.tileABneg.Units = 0;
        // 
        // tileOpos
        // 
        this.tileOpos.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileOpos.Group = "O+";
        this.tileOpos.Location = new System.Drawing.Point(0, UI.Px(366));
        this.tileOpos.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(8), 0);
        this.tileOpos.Name = "tileOpos";
        this.tileOpos.Size = new System.Drawing.Size(UI.Px(166), UI.Px(122));
        this.tileOpos.TabIndex = 6;
        this.tileOpos.Units = 0;
        // 
        // tileOneg
        // 
        this.tileOneg.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tileOneg.Group = "O-";
        this.tileOneg.Location = new System.Drawing.Point(UI.Px(174), UI.Px(366));
        this.tileOneg.Margin = new System.Windows.Forms.Padding(0);
        this.tileOneg.Name = "tileOneg";
        this.tileOneg.Size = new System.Drawing.Size(UI.Px(174), UI.Px(122));
        this.tileOneg.TabIndex = 7;
        this.tileOneg.Units = 0;
        // 
        // lblOverviewSub
        // 
        this.lblOverviewSub.AutoSize = true;
        this.lblOverviewSub.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblOverviewSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblOverviewSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblOverviewSub.Location = new System.Drawing.Point(UI.Px(18), UI.Px(40));
        this.lblOverviewSub.Name = "lblOverviewSub";
        this.lblOverviewSub.Size = new System.Drawing.Size(UI.Px(348), UI.Px(24));
        this.lblOverviewSub.TabIndex = 1;
        this.lblOverviewSub.Text = "Live stock for every blood group";
        // 
        // lblOverviewTitle
        // 
        this.lblOverviewTitle.AutoSize = true;
        this.lblOverviewTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblOverviewTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblOverviewTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblOverviewTitle.Location = new System.Drawing.Point(UI.Px(18), UI.Px(14));
        this.lblOverviewTitle.Name = "lblOverviewTitle";
        this.lblOverviewTitle.Size = new System.Drawing.Size(UI.Px(230), UI.Px(26));
        this.lblOverviewTitle.TabIndex = 0;
        this.lblOverviewTitle.Text = "Stock by blood group";
        // 
        // batchesCard
        // 
        this.batchesCard.Controls.Add(this.gridBatches);
        this.batchesCard.Controls.Add(this.footer);
        this.batchesCard.Controls.Add(this.filterPanel);
        this.batchesCard.Controls.Add(this.lblListSub);
        this.batchesCard.Controls.Add(this.lblListTitle);
        this.batchesCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.batchesCard.Location = new System.Drawing.Point(UI.Px(400), 0);
        this.batchesCard.Margin = new System.Windows.Forms.Padding(0);
        this.batchesCard.Name = "batchesCard";
        this.batchesCard.Padding = new System.Windows.Forms.Padding(UI.Px(18), UI.Px(14), UI.Px(18), UI.Px(14));
        this.batchesCard.Size = new System.Drawing.Size(UI.Px(624), UI.Px(568));
        this.batchesCard.TabIndex = 1;
        // 
        // gridBatches
        // 
        this.gridBatches.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.gridBatches.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridBatches.Location = new System.Drawing.Point(UI.Px(18), UI.Px(126));
        this.gridBatches.Name = "gridBatches";
        this.gridBatches.Size = new System.Drawing.Size(UI.Px(588), UI.Px(378));
        this.gridBatches.TabIndex = 4;
        // 
        // footer
        // 
        this.footer.Controls.Add(this.btnDiscard);
        this.footer.Controls.Add(this.chipCount);
        this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.footer.Location = new System.Drawing.Point(UI.Px(18), UI.Px(504));
        this.footer.Name = "footer";
        this.footer.Size = new System.Drawing.Size(UI.Px(588), UI.Px(50));
        this.footer.TabIndex = 3;
        // 
        // btnDiscard
        // 
        this.btnDiscard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnDiscard.BackColor = System.Drawing.Color.Transparent;
        this.btnDiscard.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDiscard.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnDiscard.ForeColor = System.Drawing.Color.White;
        this.btnDiscard.Hover = System.Drawing.Color.FromArgb(142, 16, 38);
        this.btnDiscard.Location = new System.Drawing.Point(UI.Px(392), UI.Px(8));
        this.btnDiscard.Name = "btnDiscard";
        this.btnDiscard.Normal = System.Drawing.Color.FromArgb(200, 30, 60);
        this.btnDiscard.Size = new System.Drawing.Size(UI.Px(196), UI.Px(36));
        this.btnDiscard.TabIndex = 1;
        this.btnDiscard.Text = "Discard expired bags";
        // 
        // chipCount
        // 
        this.chipCount.BackColor = System.Drawing.Color.Transparent;
        this.chipCount.Fill = System.Drawing.Color.FromArgb(252, 231, 235);
        this.chipCount.Fore = System.Drawing.Color.FromArgb(142, 16, 38);
        this.chipCount.Location = new System.Drawing.Point(0, UI.Px(12));
        this.chipCount.Name = "chipCount";
        this.chipCount.Size = new System.Drawing.Size(UI.Px(150), UI.Px(26));
        this.chipCount.TabIndex = 0;
        this.chipCount.Text = "0 batches";
        // 
        // filterPanel
        // 
        this.filterPanel.Controls.Add(this.txtSearch);
        this.filterPanel.Controls.Add(this.cmbStatus);
        this.filterPanel.Controls.Add(this.cmbGroup);
        this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.filterPanel.Location = new System.Drawing.Point(UI.Px(18), UI.Px(64));
        this.filterPanel.Name = "filterPanel";
        this.filterPanel.Size = new System.Drawing.Size(UI.Px(588), UI.Px(62));
        this.filterPanel.TabIndex = 2;
        // 
        // txtSearch
        // 
        this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtSearch.Location = new System.Drawing.Point(UI.Px(274), UI.Px(14));
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.PlaceholderText = "Search batch or group…";
        this.txtSearch.Size = new System.Drawing.Size(UI.Px(314), UI.Px(30));
        this.txtSearch.TabIndex = 2;
        // 
        // cmbStatus
        // 
        this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
        this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbStatus.Items.AddRange(new object[] { "All statuses", "Good", "Expiring soon", "Expired", "Used" });
        this.cmbStatus.Location = new System.Drawing.Point(UI.Px(138), UI.Px(14));
        this.cmbStatus.Name = "cmbStatus";
        this.cmbStatus.Size = new System.Drawing.Size(UI.Px(126), UI.Px(28));
        this.cmbStatus.TabIndex = 1;
        // 
        // cmbGroup
        // 
        this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbGroup.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
        this.cmbGroup.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbGroup.Items.AddRange(new object[] { "All groups", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        this.cmbGroup.Location = new System.Drawing.Point(0, UI.Px(14));
        this.cmbGroup.Name = "cmbGroup";
        this.cmbGroup.Size = new System.Drawing.Size(UI.Px(126), UI.Px(28));
        this.cmbGroup.TabIndex = 0;
        // 
        // lblListSub
        // 
        this.lblListSub.AutoSize = true;
        this.lblListSub.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblListSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblListSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblListSub.Location = new System.Drawing.Point(UI.Px(18), UI.Px(40));
        this.lblListSub.Name = "lblListSub";
        this.lblListSub.Size = new System.Drawing.Size(UI.Px(420), UI.Px(24));
        this.lblListSub.TabIndex = 1;
        this.lblListSub.Text = "Batch-wise view with expiry tracking";
        // 
        // lblListTitle
        // 
        this.lblListTitle.AutoSize = true;
        this.lblListTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblListTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblListTitle.Location = new System.Drawing.Point(UI.Px(18), UI.Px(14));
        this.lblListTitle.Name = "lblListTitle";
        this.lblListTitle.Size = new System.Drawing.Size(UI.Px(240), UI.Px(26));
        this.lblListTitle.TabIndex = 0;
        this.lblListTitle.Text = "Inventory batches";
        // 
        // InventoryPanel
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.Color.FromArgb(247, 244, 245);
        this.Controls.Add(this.root);
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.Name = "InventoryPanel";
        this.Padding = new System.Windows.Forms.Padding(UI.Px(24));
        this.Size = new System.Drawing.Size(UI.Px(1072), UI.Px(724));
        this.root.ResumeLayout(false);
        this.stats.ResumeLayout(false);
        this.main.ResumeLayout(false);
        this.overviewCard.ResumeLayout(false);
        this.overviewCard.PerformLayout();
        this.tiles.ResumeLayout(false);
        this.batchesCard.ResumeLayout(false);
        this.batchesCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridBatches)).EndInit();
        this.footer.ResumeLayout(false);
        this.filterPanel.ResumeLayout(false);
        this.filterPanel.PerformLayout();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel root;
    private System.Windows.Forms.TableLayoutPanel stats;
    private BloodBankMS.StatCard cardUnits;
    private BloodBankMS.StatCard cardExpiring;
    private BloodBankMS.StatCard cardExpired;
    private System.Windows.Forms.TableLayoutPanel main;
    private BloodBankMS.Card overviewCard;
    private System.Windows.Forms.TableLayoutPanel tiles;
    private BloodBankMS.BloodGroupTile tileApos;
    private BloodBankMS.BloodGroupTile tileAneg;
    private BloodBankMS.BloodGroupTile tileBpos;
    private BloodBankMS.BloodGroupTile tileBneg;
    private BloodBankMS.BloodGroupTile tileABpos;
    private BloodBankMS.BloodGroupTile tileABneg;
    private BloodBankMS.BloodGroupTile tileOpos;
    private BloodBankMS.BloodGroupTile tileOneg;
    private System.Windows.Forms.Label lblOverviewSub;
    private System.Windows.Forms.Label lblOverviewTitle;
    private BloodBankMS.Card batchesCard;
    private System.Windows.Forms.DataGridView gridBatches;
    private System.Windows.Forms.Panel footer;
    private BloodBankMS.RoundedButton btnDiscard;
    private BloodBankMS.Chip chipCount;
    private System.Windows.Forms.Panel filterPanel;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.ComboBox cmbStatus;
    private System.Windows.Forms.ComboBox cmbGroup;
    private System.Windows.Forms.Label lblListSub;
    private System.Windows.Forms.Label lblListTitle;
}
