namespace BloodBankMS;

partial class RequestsPanel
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
        lblReceiver = new Label();
        cmbReceiver = new ComboBox();
        bannerStock = new Banner();
        lblUnits = new Label();
        numUnits = new NumericUpDown();
        lblPriority = new Label();
        cmbPriority = new ComboBox();
        lblNote = new Label();
        buttonsPanel = new Panel();
        btnCreate = new RoundedButton();
        lblFormSub = new Label();
        lblFormTitle = new Label();
        listCard = new Card();
        gridRequests = new DataGridView();
        footer = new Panel();
        btnApprove = new RoundedButton();
        btnReject = new RoundedButton();
        chipCount = new Chip();
        filterPanel = new Panel();
        txtSearch = new TextBox();
        cmbFilter = new ComboBox();
        lblListSub = new Label();
        lblListTitle = new Label();
        root.SuspendLayout();
        formCard.SuspendLayout();
        formTable.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numUnits).BeginInit();
        buttonsPanel.SuspendLayout();
        listCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridRequests).BeginInit();
        footer.SuspendLayout();
        filterPanel.SuspendLayout();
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
        formTable.Controls.Add(lblReceiver, 0, 0);
        formTable.Controls.Add(cmbReceiver, 0, 1);
        formTable.Controls.Add(bannerStock, 0, 2);
        formTable.Controls.Add(lblUnits, 0, 3);
        formTable.Controls.Add(numUnits, 0, 4);
        formTable.Controls.Add(lblPriority, 1, 3);
        formTable.Controls.Add(cmbPriority, 1, 4);
        formTable.Controls.Add(lblNote, 0, 5);
        formTable.Dock = DockStyle.Fill;
        formTable.Location = new Point(30, 84);
        formTable.Name = "formTable";
        formTable.RowCount = 6;
        formTable.RowStyles.Add(new RowStyle());
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 51F));
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 156F));
        formTable.RowStyles.Add(new RowStyle());
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 225F));
        formTable.Size = new Size(468, 798);
        formTable.TabIndex = 0;
        // 
        // lblReceiver
        // 
        lblReceiver.AutoSize = true;
        formTable.SetColumnSpan(lblReceiver, 2);
        lblReceiver.Font = new Font("Segoe UI", 9F);
        lblReceiver.ForeColor = Color.FromArgb(102, 112, 133);
        lblReceiver.Location = new Point(0, 9);
        lblReceiver.Margin = new Padding(0, 9, 0, 3);
        lblReceiver.Name = "lblReceiver";
        lblReceiver.Size = new Size(123, 25);
        lblReceiver.TabIndex = 0;
        lblReceiver.Text = "Select receiver";
        // 
        // cmbReceiver
        // 
        formTable.SetColumnSpan(cmbReceiver, 2);
        cmbReceiver.Dock = DockStyle.Fill;
        cmbReceiver.DropDownHeight = 260;
        cmbReceiver.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbReceiver.Font = new Font("Segoe UI", 10F);
        cmbReceiver.IntegralHeight = false;
        cmbReceiver.Location = new Point(0, 37);
        cmbReceiver.Margin = new Padding(0, 0, 0, 3);
        cmbReceiver.Name = "cmbReceiver";
        cmbReceiver.Size = new Size(468, 36);
        cmbReceiver.TabIndex = 0;
        // 
        // bannerStock
        // 
        bannerStock.BackColor = Color.Transparent;
        bannerStock.Body = "Pick a receiver to see stock and compatibility.";
        formTable.SetColumnSpan(bannerStock, 2);
        bannerStock.Dock = DockStyle.Fill;
        bannerStock.Font = new Font("Segoe UI", 9F);
        bannerStock.ForeColor = Color.FromArgb(16, 24, 40);
        bannerStock.Kind = BannerKind.Info;
        bannerStock.Location = new Point(0, 88);
        bannerStock.Margin = new Padding(0);
        bannerStock.Name = "bannerStock";
        bannerStock.Size = new Size(468, 156);
        bannerStock.TabIndex = 2;
        bannerStock.Title = "Stock check";
        // 
        // lblUnits
        // 
        lblUnits.AutoSize = true;
        lblUnits.Font = new Font("Segoe UI", 9F);
        lblUnits.ForeColor = Color.FromArgb(102, 112, 133);
        lblUnits.Location = new Point(0, 256);
        lblUnits.Margin = new Padding(0, 12, 0, 3);
        lblUnits.Name = "lblUnits";
        lblUnits.Size = new Size(116, 25);
        lblUnits.TabIndex = 3;
        lblUnits.Text = "Units needed";
        // 
        // numUnits
        // 
        numUnits.BorderStyle = BorderStyle.FixedSingle;
        numUnits.Dock = DockStyle.Fill;
        numUnits.Font = new Font("Segoe UI", 10F);
        numUnits.Location = new Point(0, 284);
        numUnits.Margin = new Padding(0, 0, 9, 3);
        numUnits.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
        numUnits.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numUnits.Name = "numUnits";
        numUnits.Size = new Size(225, 34);
        numUnits.TabIndex = 1;
        numUnits.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblPriority
        // 
        lblPriority.AutoSize = true;
        lblPriority.Font = new Font("Segoe UI", 9F);
        lblPriority.ForeColor = Color.FromArgb(102, 112, 133);
        lblPriority.Location = new Point(234, 256);
        lblPriority.Margin = new Padding(0, 12, 0, 3);
        lblPriority.Name = "lblPriority";
        lblPriority.Size = new Size(68, 25);
        lblPriority.TabIndex = 4;
        lblPriority.Text = "Priority";
        // 
        // cmbPriority
        // 
        cmbPriority.Dock = DockStyle.Fill;
        cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPriority.Font = new Font("Segoe UI", 10F);
        cmbPriority.Items.AddRange(new object[] { "Normal", "Urgent" });
        cmbPriority.Location = new Point(234, 284);
        cmbPriority.Margin = new Padding(0, 0, 0, 3);
        cmbPriority.Name = "cmbPriority";
        cmbPriority.Size = new Size(234, 36);
        cmbPriority.TabIndex = 2;
        // 
        // lblNote
        // 
        formTable.SetColumnSpan(lblNote, 2);
        lblNote.Dock = DockStyle.Fill;
        lblNote.Font = new Font("Segoe UI", 9F);
        lblNote.ForeColor = Color.FromArgb(102, 112, 133);
        lblNote.Location = new Point(0, 350);
        lblNote.Margin = new Padding(0, 12, 0, 0);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(468, 448);
        lblNote.TabIndex = 5;
        lblNote.Text = "New requests are logged as Pending. Approve them from the list to issue blood.\r\n\r\nApproved requests leave this screen and are kept in Reports.";
        // 
        // buttonsPanel
        // 
        buttonsPanel.Controls.Add(btnCreate);
        buttonsPanel.Dock = DockStyle.Bottom;
        buttonsPanel.Location = new Point(30, 882);
        buttonsPanel.Name = "buttonsPanel";
        buttonsPanel.Padding = new Padding(0, 12, 0, 0);
        buttonsPanel.Size = new Size(468, 108);
        buttonsPanel.TabIndex = 3;
        // 
        // btnCreate
        // 
        btnCreate.BackColor = Color.Transparent;
        btnCreate.Cursor = Cursors.Hand;
        btnCreate.Dock = DockStyle.Fill;
        btnCreate.FlatStyle = FlatStyle.Flat;
        btnCreate.Font = new Font("Segoe UI Semibold", 10F);
        btnCreate.ForeColor = Color.White;
        btnCreate.Glyph = "";
        btnCreate.Hover = Color.FromArgb(142, 16, 38);
        btnCreate.Location = new Point(0, 12);
        btnCreate.Name = "btnCreate";
        btnCreate.Normal = Color.FromArgb(200, 30, 60);
        btnCreate.Radius = 10;
        btnCreate.Size = new Size(468, 96);
        btnCreate.TabIndex = 0;
        btnCreate.Text = "Create request";
        btnCreate.UseVisualStyleBackColor = false;
        // 
        // lblFormSub
        // 
        lblFormSub.AutoSize = true;
        lblFormSub.Dock = DockStyle.Top;
        lblFormSub.Font = new Font("Segoe UI", 9F);
        lblFormSub.ForeColor = Color.FromArgb(102, 112, 133);
        lblFormSub.Location = new Point(30, 59);
        lblFormSub.Name = "lblFormSub";
        lblFormSub.Size = new Size(302, 25);
        lblFormSub.TabIndex = 1;
        lblFormSub.Text = "New request for a registered receiver";
        // 
        // lblFormTitle
        // 
        lblFormTitle.AutoSize = true;
        lblFormTitle.Dock = DockStyle.Top;
        lblFormTitle.Font = new Font("Segoe UI Semibold", 14F);
        lblFormTitle.ForeColor = Color.FromArgb(16, 24, 40);
        lblFormTitle.Location = new Point(30, 21);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Size = new Size(195, 38);
        lblFormTitle.TabIndex = 0;
        lblFormTitle.Text = "Blood request";
        // 
        // listCard
        // 
        listCard.BackColor = Color.White;
        listCard.BorderColor = Color.FromArgb(237, 228, 231);
        listCard.Controls.Add(gridRequests);
        listCard.Controls.Add(footer);
        listCard.Controls.Add(filterPanel);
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
        // gridRequests
        // 
        gridRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridRequests.Dock = DockStyle.Fill;
        gridRequests.Location = new Point(30, 177);
        gridRequests.Name = "gridRequests";
        gridRequests.RowHeadersWidth = 62;
        gridRequests.Size = new Size(924, 717);
        gridRequests.TabIndex = 4;
        // 
        // footer
        // 
        footer.Controls.Add(btnApprove);
        footer.Controls.Add(btnReject);
        footer.Controls.Add(chipCount);
        footer.Dock = DockStyle.Bottom;
        footer.Location = new Point(30, 894);
        footer.Name = "footer";
        footer.Size = new Size(924, 96);
        footer.TabIndex = 3;
        // 
        // btnApprove
        // 
        btnApprove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnApprove.BackColor = Color.Transparent;
        btnApprove.Cursor = Cursors.Hand;
        btnApprove.FlatStyle = FlatStyle.Flat;
        btnApprove.Font = new Font("Segoe UI Semibold", 9.5F);
        btnApprove.ForeColor = Color.White;
        btnApprove.Glyph = "";
        btnApprove.Hover = Color.FromArgb(11, 122, 59);
        btnApprove.Location = new Point(618, 18);
        btnApprove.Name = "btnApprove";
        btnApprove.Normal = Color.FromArgb(18, 161, 80);
        btnApprove.Radius = 10;
        btnApprove.Size = new Size(306, 60);
        btnApprove.TabIndex = 0;
        btnApprove.Text = "Approve & issue";
        btnApprove.UseVisualStyleBackColor = false;
        // 
        // btnReject
        // 
        btnReject.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnReject.BackColor = Color.Transparent;
        btnReject.Cursor = Cursors.Hand;
        btnReject.FlatStyle = FlatStyle.Flat;
        btnReject.Font = new Font("Segoe UI Semibold", 9.5F);
        btnReject.ForeColor = Color.White;
        btnReject.Glyph = "";
        btnReject.Hover = Color.FromArgb(142, 16, 38);
        btnReject.Location = new Point(453, 18);
        btnReject.Name = "btnReject";
        btnReject.Normal = Color.FromArgb(200, 30, 60);
        btnReject.Radius = 10;
        btnReject.Size = new Size(150, 60);
        btnReject.TabIndex = 1;
        btnReject.Text = "Reject";
        btnReject.UseVisualStyleBackColor = false;
        // 
        // chipCount
        // 
        chipCount.BackColor = Color.Transparent;
        chipCount.Fill = Color.FromArgb(254, 243, 199);
        chipCount.Fore = Color.FromArgb(180, 83, 9);
        chipCount.Location = new Point(0, 27);
        chipCount.Name = "chipCount";
        chipCount.Radius = 999;
        chipCount.Size = new Size(225, 39);
        chipCount.TabIndex = 2;
        chipCount.Text = "0 requests";
        // 
        // filterPanel
        // 
        filterPanel.Controls.Add(txtSearch);
        filterPanel.Controls.Add(cmbFilter);
        filterPanel.Dock = DockStyle.Top;
        filterPanel.Location = new Point(30, 84);
        filterPanel.Name = "filterPanel";
        filterPanel.Size = new Size(924, 93);
        filterPanel.TabIndex = 2;
        // 
        // txtSearch
        // 
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.BorderStyle = BorderStyle.FixedSingle;
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.Location = new Point(300, 21);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search receiver, group or status…";
        txtSearch.Size = new Size(624, 34);
        txtSearch.TabIndex = 1;
        // 
        // cmbFilter
        // 
        cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilter.Font = new Font("Segoe UI", 10F);
        cmbFilter.Items.AddRange(new object[] { "All open", "Pending", "Urgent", "Rejected" });
        cmbFilter.Location = new Point(0, 21);
        cmbFilter.Name = "cmbFilter";
        cmbFilter.Size = new Size(279, 36);
        cmbFilter.TabIndex = 0;
        // 
        // lblListSub
        // 
        lblListSub.AutoSize = true;
        lblListSub.Dock = DockStyle.Top;
        lblListSub.Font = new Font("Segoe UI", 9F);
        lblListSub.ForeColor = Color.FromArgb(102, 112, 133);
        lblListSub.Location = new Point(30, 59);
        lblListSub.Name = "lblListSub";
        lblListSub.Size = new Size(555, 25);
        lblListSub.TabIndex = 1;
        lblListSub.Text = "Approved requests move to Reports — rejected requests stay visible";
        // 
        // lblListTitle
        // 
        lblListTitle.AutoSize = true;
        lblListTitle.Dock = DockStyle.Top;
        lblListTitle.Font = new Font("Segoe UI Semibold", 14F);
        lblListTitle.ForeColor = Color.FromArgb(16, 24, 40);
        lblListTitle.Location = new Point(30, 21);
        lblListTitle.Name = "lblListTitle";
        lblListTitle.Size = new Size(362, 38);
        lblListTitle.TabIndex = 0;
        lblListTitle.Text = "Requests waiting for action";
        // 
        // RequestsPanel
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(247, 244, 245);
        Controls.Add(root);
        Name = "RequestsPanel";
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
        ((System.ComponentModel.ISupportInitialize)gridRequests).EndInit();
        footer.ResumeLayout(false);
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel root;
    private BloodBankMS.Card formCard;
    private System.Windows.Forms.TableLayoutPanel formTable;
    private System.Windows.Forms.Label lblReceiver;
    private System.Windows.Forms.ComboBox cmbReceiver;
    private BloodBankMS.Banner bannerStock;
    private System.Windows.Forms.Label lblUnits;
    private System.Windows.Forms.NumericUpDown numUnits;
    private System.Windows.Forms.Label lblPriority;
    private System.Windows.Forms.ComboBox cmbPriority;
    private System.Windows.Forms.Label lblNote;
    private System.Windows.Forms.Panel buttonsPanel;
    private BloodBankMS.RoundedButton btnCreate;
    private System.Windows.Forms.Label lblFormSub;
    private System.Windows.Forms.Label lblFormTitle;
    private BloodBankMS.Card listCard;
    private System.Windows.Forms.DataGridView gridRequests;
    private System.Windows.Forms.Panel footer;
    private BloodBankMS.RoundedButton btnApprove;
    private BloodBankMS.RoundedButton btnReject;
    private BloodBankMS.Chip chipCount;
    private System.Windows.Forms.Panel filterPanel;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.ComboBox cmbFilter;
    private System.Windows.Forms.Label lblListSub;
    private System.Windows.Forms.Label lblListTitle;
}
