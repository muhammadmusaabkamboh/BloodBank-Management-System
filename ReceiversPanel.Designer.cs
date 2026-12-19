namespace BloodBankMS;

partial class ReceiversPanel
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
        this.formCard = new BloodBankMS.Card();
        this.formTable = new System.Windows.Forms.TableLayoutPanel();
        this.lblName = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.lblAge = new System.Windows.Forms.Label();
        this.numAge = new System.Windows.Forms.NumericUpDown();
        this.lblGender = new System.Windows.Forms.Label();
        this.cmbGender = new System.Windows.Forms.ComboBox();
        this.lblGroup = new System.Windows.Forms.Label();
        this.cmbGroup = new System.Windows.Forms.ComboBox();
        this.lblPhone = new System.Windows.Forms.Label();
        this.txtPhone = new System.Windows.Forms.TextBox();
        this.lblCity = new System.Windows.Forms.Label();
        this.txtCity = new System.Windows.Forms.TextBox();
        this.lblHospital = new System.Windows.Forms.Label();
        this.txtHospital = new System.Windows.Forms.TextBox();
        this.lblReason = new System.Windows.Forms.Label();
        this.txtReason = new System.Windows.Forms.TextBox();
        this.bannerStock = new BloodBankMS.Banner();
        this.buttonsPanel = new System.Windows.Forms.TableLayoutPanel();
        this.btnSave = new BloodBankMS.RoundedButton();
        this.btnUpdate = new BloodBankMS.RoundedButton();
        this.btnDelete = new BloodBankMS.RoundedButton();
        this.btnClear = new BloodBankMS.RoundedButton();
        this.lblFormSub = new System.Windows.Forms.Label();
        this.lblFormTitle = new System.Windows.Forms.Label();
        this.listCard = new BloodBankMS.Card();
        this.gridReceivers = new System.Windows.Forms.DataGridView();
        this.toolbar = new System.Windows.Forms.Panel();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.chipCount = new BloodBankMS.Chip();
        this.lblListSub = new System.Windows.Forms.Label();
        this.lblListTitle = new System.Windows.Forms.Label();
        this.root.SuspendLayout();
        this.formCard.SuspendLayout();
        this.formTable.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numAge)).BeginInit();
        this.buttonsPanel.SuspendLayout();
        this.listCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridReceivers)).BeginInit();
        this.toolbar.SuspendLayout();
        this.SuspendLayout();
        // 
        // root
        // 
        this.root.ColumnCount = 2;
        this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(368)));
        this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.root.Controls.Add(this.formCard, 0, 0);
        this.root.Controls.Add(this.listCard, 1, 0);
        this.root.Dock = System.Windows.Forms.DockStyle.Fill;
        this.root.Location = new System.Drawing.Point(UI.Px(24), UI.Px(24));
        this.root.Name = "root";
        this.root.RowCount = 1;
        this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.root.TabIndex = 0;
        // 
        // formCard
        // 
        this.formCard.Controls.Add(this.formTable);
        this.formCard.Controls.Add(this.buttonsPanel);
        this.formCard.Controls.Add(this.lblFormSub);
        this.formCard.Controls.Add(this.lblFormTitle);
        this.formCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.formCard.Location = new System.Drawing.Point(0, 0);
        this.formCard.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(16), 0);
        this.formCard.Name = "formCard";
        this.formCard.Padding = new System.Windows.Forms.Padding(UI.Px(20), UI.Px(14), UI.Px(20), UI.Px(16));
        this.formCard.Size = new System.Drawing.Size(UI.Px(352), UI.Px(676));
        this.formCard.TabIndex = 0;
        // 
        // formTable
        // 
        this.formTable.AutoScroll = true;
        this.formTable.ColumnCount = 2;
        this.formTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.formTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.formTable.Controls.Add(this.lblName, 0, 0);
        this.formTable.Controls.Add(this.txtName, 0, 1);
        this.formTable.Controls.Add(this.lblAge, 0, 2);
        this.formTable.Controls.Add(this.numAge, 0, 3);
        this.formTable.Controls.Add(this.lblGender, 1, 2);
        this.formTable.Controls.Add(this.cmbGender, 1, 3);
        this.formTable.Controls.Add(this.lblGroup, 0, 4);
        this.formTable.Controls.Add(this.cmbGroup, 0, 5);
        this.formTable.Controls.Add(this.lblPhone, 1, 4);
        this.formTable.Controls.Add(this.txtPhone, 1, 5);
        this.formTable.Controls.Add(this.lblCity, 0, 6);
        this.formTable.Controls.Add(this.txtCity, 0, 7);
        this.formTable.Controls.Add(this.lblHospital, 1, 6);
        this.formTable.Controls.Add(this.txtHospital, 1, 7);
        this.formTable.Controls.Add(this.lblReason, 0, 8);
        this.formTable.Controls.Add(this.txtReason, 0, 9);
        this.formTable.Controls.Add(this.bannerStock, 0, 10);
        this.formTable.Dock = System.Windows.Forms.DockStyle.Fill;
        this.formTable.Location = new System.Drawing.Point(UI.Px(20), UI.Px(64));
        this.formTable.Name = "formTable";
        this.formTable.RowCount = 11;
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(36)));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(36)));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(36)));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(36)));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(36)));
        this.formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, UI.Px(102)));
        this.formTable.Size = new System.Drawing.Size(UI.Px(312), UI.Px(500));
        this.formTable.TabIndex = 0;
        // 
        // lblName
        // 
        this.lblName.AutoSize = true;
        this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblName.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblName.Margin = new System.Windows.Forms.Padding(0, UI.Px(6), 0, UI.Px(2));
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(UI.Px(90), UI.Px(18));
        this.lblName.TabIndex = 0;
        this.lblName.Text = "Patient name";
        this.formTable.SetColumnSpan(this.lblName, 2);
        // 
        // txtName
        // 
        this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtName.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(2));
        this.txtName.Name = "txtName";
        this.txtName.PlaceholderText = "Patient full name";
        this.txtName.Size = new System.Drawing.Size(UI.Px(310), UI.Px(30));
        this.txtName.TabIndex = 0;
        this.formTable.SetColumnSpan(this.txtName, 2);
        // 
        // lblAge
        // 
        this.lblAge.AutoSize = true;
        this.lblAge.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblAge.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblAge.Margin = new System.Windows.Forms.Padding(0, UI.Px(4), 0, UI.Px(2));
        this.lblAge.Name = "lblAge";
        this.lblAge.Size = new System.Drawing.Size(UI.Px(40), UI.Px(18));
        this.lblAge.TabIndex = 2;
        this.lblAge.Text = "Age";
        // 
        // numAge
        // 
        this.numAge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.numAge.Dock = System.Windows.Forms.DockStyle.Fill;
        this.numAge.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.numAge.Location = new System.Drawing.Point(0, UI.Px(0));
        this.numAge.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(6), UI.Px(2));
        this.numAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
        this.numAge.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numAge.Name = "numAge";
        this.numAge.Size = new System.Drawing.Size(UI.Px(150), UI.Px(28));
        this.numAge.TabIndex = 1;
        this.numAge.Value = new decimal(new int[] { 30, 0, 0, 0 });
        // 
        // lblGender
        // 
        this.lblGender.AutoSize = true;
        this.lblGender.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblGender.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblGender.Margin = new System.Windows.Forms.Padding(0, UI.Px(4), 0, UI.Px(2));
        this.lblGender.Name = "lblGender";
        this.lblGender.Size = new System.Drawing.Size(UI.Px(50), UI.Px(18));
        this.lblGender.TabIndex = 4;
        this.lblGender.Text = "Gender";
        // 
        // cmbGender
        // 
        this.cmbGender.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbGender.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
        this.cmbGender.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
        this.cmbGender.Location = new System.Drawing.Point(UI.Px(156), UI.Px(0));
        this.cmbGender.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(2));
        this.cmbGender.Name = "cmbGender";
        this.cmbGender.Size = new System.Drawing.Size(UI.Px(156), UI.Px(28));
        this.cmbGender.TabIndex = 2;
        // 
        // lblGroup
        // 
        this.lblGroup.AutoSize = true;
        this.lblGroup.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblGroup.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblGroup.Margin = new System.Windows.Forms.Padding(0, UI.Px(4), 0, UI.Px(2));
        this.lblGroup.Name = "lblGroup";
        this.lblGroup.Size = new System.Drawing.Size(UI.Px(90), UI.Px(18));
        this.lblGroup.TabIndex = 6;
        this.lblGroup.Text = "Blood needed";
        // 
        // cmbGroup
        // 
        this.cmbGroup.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbGroup.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
        this.cmbGroup.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbGroup.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        this.cmbGroup.Location = new System.Drawing.Point(0, UI.Px(0));
        this.cmbGroup.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(6), UI.Px(2));
        this.cmbGroup.Name = "cmbGroup";
        this.cmbGroup.Size = new System.Drawing.Size(UI.Px(150), UI.Px(28));
        this.cmbGroup.TabIndex = 3;
        // 
        // lblPhone
        // 
        this.lblPhone.AutoSize = true;
        this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblPhone.Margin = new System.Windows.Forms.Padding(0, UI.Px(4), 0, UI.Px(2));
        this.lblPhone.Name = "lblPhone";
        this.lblPhone.Size = new System.Drawing.Size(UI.Px(50), UI.Px(18));
        this.lblPhone.TabIndex = 8;
        this.lblPhone.Text = "Phone";
        // 
        // txtPhone
        // 
        this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtPhone.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtPhone.Location = new System.Drawing.Point(UI.Px(156), UI.Px(0));
        this.txtPhone.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(2));
        this.txtPhone.Name = "txtPhone";
        this.txtPhone.PlaceholderText = "03XX-XXXXXXX";
        this.txtPhone.Size = new System.Drawing.Size(UI.Px(156), UI.Px(30));
        this.txtPhone.TabIndex = 4;
        // 
        // lblCity
        // 
        this.lblCity.AutoSize = true;
        this.lblCity.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblCity.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblCity.Margin = new System.Windows.Forms.Padding(0, UI.Px(4), 0, UI.Px(2));
        this.lblCity.Name = "lblCity";
        this.lblCity.Size = new System.Drawing.Size(UI.Px(40), UI.Px(18));
        this.lblCity.TabIndex = 10;
        this.lblCity.Text = "City";
        // 
        // txtCity
        // 
        this.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtCity.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtCity.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtCity.Location = new System.Drawing.Point(0, UI.Px(0));
        this.txtCity.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(6), UI.Px(2));
        this.txtCity.Name = "txtCity";
        this.txtCity.PlaceholderText = "City";
        this.txtCity.Size = new System.Drawing.Size(UI.Px(150), UI.Px(30));
        this.txtCity.TabIndex = 5;
        // 
        // lblHospital
        // 
        this.lblHospital.AutoSize = true;
        this.lblHospital.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblHospital.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblHospital.Margin = new System.Windows.Forms.Padding(0, UI.Px(4), 0, UI.Px(2));
        this.lblHospital.Name = "lblHospital";
        this.lblHospital.Size = new System.Drawing.Size(UI.Px(60), UI.Px(18));
        this.lblHospital.TabIndex = 12;
        this.lblHospital.Text = "Hospital";
        // 
        // txtHospital
        // 
        this.txtHospital.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtHospital.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtHospital.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtHospital.Location = new System.Drawing.Point(UI.Px(156), UI.Px(0));
        this.txtHospital.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(2));
        this.txtHospital.Name = "txtHospital";
        this.txtHospital.PlaceholderText = "Hospital / ward";
        this.txtHospital.Size = new System.Drawing.Size(UI.Px(156), UI.Px(30));
        this.txtHospital.TabIndex = 6;
        // 
        // lblReason
        // 
        this.lblReason.AutoSize = true;
        this.lblReason.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblReason.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblReason.Margin = new System.Windows.Forms.Padding(0, UI.Px(4), 0, UI.Px(2));
        this.lblReason.Name = "lblReason";
        this.lblReason.Size = new System.Drawing.Size(UI.Px(120), UI.Px(18));
        this.lblReason.TabIndex = 14;
        this.lblReason.Text = "Reason / diagnosis";
        this.formTable.SetColumnSpan(this.lblReason, 2);
        // 
        // txtReason
        // 
        this.txtReason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtReason.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtReason.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtReason.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(2));
        this.txtReason.Name = "txtReason";
        this.txtReason.PlaceholderText = "e.g. Surgery, Thalassemia, Accident";
        this.txtReason.Size = new System.Drawing.Size(UI.Px(310), UI.Px(30));
        this.txtReason.TabIndex = 7;
        this.formTable.SetColumnSpan(this.txtReason, 2);
        // 
        // bannerStock
        // 
        this.bannerStock.BackColor = System.Drawing.Color.Transparent;
        this.bannerStock.Body = "Select a blood group to check compatibility.";
        this.bannerStock.Dock = System.Windows.Forms.DockStyle.Fill;
        this.bannerStock.Location = new System.Drawing.Point(0, UI.Px(0));
        this.bannerStock.Margin = new System.Windows.Forms.Padding(0);
        this.bannerStock.Name = "bannerStock";
        this.bannerStock.Size = new System.Drawing.Size(UI.Px(312), UI.Px(98));
        this.bannerStock.TabIndex = 16;
        this.bannerStock.Title = "Stock & compatibility";
        this.formTable.SetColumnSpan(this.bannerStock, 2);
        // 
        // buttonsPanel
        // 
        this.buttonsPanel.ColumnCount = 2;
        this.buttonsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.buttonsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.buttonsPanel.Controls.Add(this.btnSave, 0, 0);
        this.buttonsPanel.Controls.Add(this.btnUpdate, 1, 0);
        this.buttonsPanel.Controls.Add(this.btnDelete, 0, 1);
        this.buttonsPanel.Controls.Add(this.btnClear, 1, 1);
        this.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.buttonsPanel.Location = new System.Drawing.Point(UI.Px(20), UI.Px(564));
        this.buttonsPanel.Name = "buttonsPanel";
        this.buttonsPanel.Padding = new System.Windows.Forms.Padding(0, UI.Px(8), 0, 0);
        this.buttonsPanel.RowCount = 2;
        this.buttonsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.buttonsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.buttonsPanel.Size = new System.Drawing.Size(UI.Px(312), UI.Px(96));
        this.buttonsPanel.TabIndex = 3;
        // 
        // btnSave
        // 
        this.btnSave.BackColor = System.Drawing.Color.Transparent;
        this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.Location = new System.Drawing.Point(0, UI.Px(8));
        this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(6), UI.Px(6));
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(UI.Px(150), UI.Px(38));
        this.btnSave.TabIndex = 0;
        this.btnSave.Text = "Add receiver";
        // 
        // btnUpdate
        // 
        this.btnUpdate.BackColor = System.Drawing.Color.Transparent;
        this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnUpdate.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnUpdate.ForeColor = System.Drawing.Color.White;
        this.btnUpdate.Hover = System.Drawing.Color.FromArgb(29, 78, 216);
        this.btnUpdate.Location = new System.Drawing.Point(UI.Px(156), UI.Px(8));
        this.btnUpdate.Margin = new System.Windows.Forms.Padding(0, 0, 0, UI.Px(6));
        this.btnUpdate.Name = "btnUpdate";
        this.btnUpdate.Normal = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnUpdate.Size = new System.Drawing.Size(UI.Px(156), UI.Px(38));
        this.btnUpdate.TabIndex = 1;
        this.btnUpdate.Text = "Update";
        // 
        // btnDelete
        // 
        this.btnDelete.BackColor = System.Drawing.Color.Transparent;
        this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnDelete.ForeColor = System.Drawing.Color.White;
        this.btnDelete.Hover = System.Drawing.Color.FromArgb(75, 85, 99);
        this.btnDelete.Location = new System.Drawing.Point(0, UI.Px(52));
        this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, UI.Px(6), 0);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Normal = System.Drawing.Color.FromArgb(107, 114, 128);
        this.btnDelete.Size = new System.Drawing.Size(UI.Px(150), UI.Px(44));
        this.btnDelete.TabIndex = 2;
        this.btnDelete.Text = "Delete";
        // 
        // btnClear
        // 
        this.btnClear.BackColor = System.Drawing.Color.Transparent;
        this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnClear.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnClear.ForeColor = System.Drawing.Color.White;
        this.btnClear.Hover = System.Drawing.Color.FromArgb(107, 114, 128);
        this.btnClear.Location = new System.Drawing.Point(UI.Px(156), UI.Px(52));
        this.btnClear.Margin = new System.Windows.Forms.Padding(0);
        this.btnClear.Name = "btnClear";
        this.btnClear.Normal = System.Drawing.Color.FromArgb(156, 163, 175);
        this.btnClear.Size = new System.Drawing.Size(UI.Px(156), UI.Px(44));
        this.btnClear.TabIndex = 3;
        this.btnClear.Text = "Clear";
        // 
        // lblFormSub
        // 
        this.lblFormSub.AutoSize = true;
        this.lblFormSub.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblFormSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblFormSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblFormSub.Location = new System.Drawing.Point(UI.Px(20), UI.Px(40));
        this.lblFormSub.Name = "lblFormSub";
        this.lblFormSub.Size = new System.Drawing.Size(UI.Px(312), UI.Px(24));
        this.lblFormSub.TabIndex = 1;
        this.lblFormSub.Text = "Checked against live stock before adding";
        // 
        // lblFormTitle
        // 
        this.lblFormTitle.AutoSize = true;
        this.lblFormTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblFormTitle.Location = new System.Drawing.Point(UI.Px(20), UI.Px(14));
        this.lblFormTitle.Name = "lblFormTitle";
        this.lblFormTitle.Size = new System.Drawing.Size(UI.Px(200), UI.Px(26));
        this.lblFormTitle.TabIndex = 0;
        this.lblFormTitle.Text = "Register receiver";
        // 
        // listCard
        // 
        this.listCard.Controls.Add(this.gridReceivers);
        this.listCard.Controls.Add(this.toolbar);
        this.listCard.Controls.Add(this.lblListSub);
        this.listCard.Controls.Add(this.lblListTitle);
        this.listCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.listCard.Location = new System.Drawing.Point(UI.Px(368), 0);
        this.listCard.Margin = new System.Windows.Forms.Padding(0);
        this.listCard.Name = "listCard";
        this.listCard.Padding = new System.Windows.Forms.Padding(UI.Px(20), UI.Px(14), UI.Px(20), UI.Px(16));
        this.listCard.Size = new System.Drawing.Size(UI.Px(660), UI.Px(676));
        this.listCard.TabIndex = 1;
        // 
        // gridReceivers
        // 
        this.gridReceivers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.gridReceivers.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridReceivers.Location = new System.Drawing.Point(UI.Px(20), UI.Px(122));
        this.gridReceivers.Name = "gridReceivers";
        this.gridReceivers.Size = new System.Drawing.Size(UI.Px(620), UI.Px(538));
        this.gridReceivers.TabIndex = 2;
        // 
        // toolbar
        // 
        this.toolbar.Controls.Add(this.txtSearch);
        this.toolbar.Controls.Add(this.chipCount);
        this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this.toolbar.Location = new System.Drawing.Point(UI.Px(20), UI.Px(64));
        this.toolbar.Name = "toolbar";
        this.toolbar.Size = new System.Drawing.Size(UI.Px(620), UI.Px(58));
        this.toolbar.TabIndex = 1;
        // 
        // txtSearch
        // 
        this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtSearch.Location = new System.Drawing.Point(0, UI.Px(10));
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.PlaceholderText = "Search by name, group, phone or hospital…";
        this.txtSearch.Size = new System.Drawing.Size(UI.Px(330), UI.Px(30));
        this.txtSearch.TabIndex = 0;
        // 
        // chipCount
        // 
        this.chipCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.chipCount.BackColor = System.Drawing.Color.Transparent;
        this.chipCount.Fill = System.Drawing.Color.FromArgb(232, 240, 254);
        this.chipCount.Fore = System.Drawing.Color.FromArgb(29, 78, 216);
        this.chipCount.Location = new System.Drawing.Point(UI.Px(500), UI.Px(12));
        this.chipCount.Name = "chipCount";
        this.chipCount.Size = new System.Drawing.Size(UI.Px(120), UI.Px(26));
        this.chipCount.TabIndex = 1;
        this.chipCount.Text = "0 receivers";
        // 
        // lblListSub
        // 
        this.lblListSub.AutoSize = true;
        this.lblListSub.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblListSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblListSub.ForeColor = System.Drawing.Color.FromArgb(102, 112, 133);
        this.lblListSub.Location = new System.Drawing.Point(UI.Px(20), UI.Px(40));
        this.lblListSub.Name = "lblListSub";
        this.lblListSub.Size = new System.Drawing.Size(UI.Px(400), UI.Px(24));
        this.lblListSub.TabIndex = 1;
        this.lblListSub.Text = "Click a row to edit a patient record";
        // 
        // lblListTitle
        // 
        this.lblListTitle.AutoSize = true;
        this.lblListTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblListTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(16, 24, 40);
        this.lblListTitle.Location = new System.Drawing.Point(UI.Px(20), UI.Px(14));
        this.lblListTitle.Name = "lblListTitle";
        this.lblListTitle.Size = new System.Drawing.Size(UI.Px(230), UI.Px(26));
        this.lblListTitle.TabIndex = 0;
        this.lblListTitle.Text = "Registered receivers";
        // 
        // ReceiversPanel
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.Color.FromArgb(247, 244, 245);
        this.Controls.Add(this.root);
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.Name = "ReceiversPanel";
        this.Padding = new System.Windows.Forms.Padding(UI.Px(24));
        this.Size = new System.Drawing.Size(UI.Px(1072), UI.Px(724));
        this.root.ResumeLayout(false);
        this.formCard.ResumeLayout(false);
        this.formCard.PerformLayout();
        this.formTable.ResumeLayout(false);
        this.formTable.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numAge)).EndInit();
        this.buttonsPanel.ResumeLayout(false);
        this.listCard.ResumeLayout(false);
        this.listCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridReceivers)).EndInit();
        this.toolbar.ResumeLayout(false);
        this.toolbar.PerformLayout();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel root;
    private BloodBankMS.Card formCard;
    private System.Windows.Forms.TableLayoutPanel formTable;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblAge;
    private System.Windows.Forms.NumericUpDown numAge;
    private System.Windows.Forms.Label lblGender;
    private System.Windows.Forms.ComboBox cmbGender;
    private System.Windows.Forms.Label lblGroup;
    private System.Windows.Forms.ComboBox cmbGroup;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox txtPhone;
    private System.Windows.Forms.Label lblCity;
    private System.Windows.Forms.TextBox txtCity;
    private System.Windows.Forms.Label lblHospital;
    private System.Windows.Forms.TextBox txtHospital;
    private System.Windows.Forms.Label lblReason;
    private System.Windows.Forms.TextBox txtReason;
    private BloodBankMS.Banner bannerStock;
    private System.Windows.Forms.TableLayoutPanel buttonsPanel;
    private BloodBankMS.RoundedButton btnSave;
    private BloodBankMS.RoundedButton btnUpdate;
    private BloodBankMS.RoundedButton btnDelete;
    private BloodBankMS.RoundedButton btnClear;
    private System.Windows.Forms.Label lblFormSub;
    private System.Windows.Forms.Label lblFormTitle;
    private BloodBankMS.Card listCard;
    private System.Windows.Forms.DataGridView gridReceivers;
    private System.Windows.Forms.Panel toolbar;
    private System.Windows.Forms.TextBox txtSearch;
    private BloodBankMS.Chip chipCount;
    private System.Windows.Forms.Label lblListSub;
    private System.Windows.Forms.Label lblListTitle;
}
