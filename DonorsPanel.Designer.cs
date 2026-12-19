namespace BloodBankMS;

partial class DonorsPanel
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
        lblName = new Label();
        txtName = new TextBox();
        lblAge = new Label();
        numAge = new NumericUpDown();
        lblGender = new Label();
        cmbGender = new ComboBox();
        lblGroup = new Label();
        cmbGroup = new ComboBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        lblCity = new Label();
        txtCity = new TextBox();
        lblWeight = new Label();
        numWeight = new NumericUpDown();
        lblHemoglobin = new Label();
        numHemoglobin = new NumericUpDown();
        lblAddress = new Label();
        txtAddress = new TextBox();
        lblDiseases = new Label();
        chkDiseases = new CheckedListBox();
        bannerEligibility = new Banner();
        buttonsPanel = new TableLayoutPanel();
        btnSave = new RoundedButton();
        btnUpdate = new RoundedButton();
        btnDelete = new RoundedButton();
        btnClear = new RoundedButton();
        lblFormSub = new Label();
        lblFormTitle = new Label();
        listCard = new Card();
        gridDonors = new DataGridView();
        toolbar = new Panel();
        txtSearch = new TextBox();
        chipCount = new Chip();
        lblListSub = new Label();
        lblListTitle = new Label();
        root.SuspendLayout();
        formCard.SuspendLayout();
        formTable.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numWeight).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numHemoglobin).BeginInit();
        buttonsPanel.SuspendLayout();
        listCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridDonors).BeginInit();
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
        formTable.Controls.Add(lblName, 0, 0);
        formTable.Controls.Add(txtName, 0, 1);
        formTable.Controls.Add(lblAge, 0, 2);
        formTable.Controls.Add(numAge, 0, 3);
        formTable.Controls.Add(lblGender, 1, 2);
        formTable.Controls.Add(cmbGender, 1, 3);
        formTable.Controls.Add(lblGroup, 0, 4);
        formTable.Controls.Add(cmbGroup, 0, 5);
        formTable.Controls.Add(lblPhone, 1, 4);
        formTable.Controls.Add(txtPhone, 1, 5);
        formTable.Controls.Add(lblCity, 0, 6);
        formTable.Controls.Add(txtCity, 0, 7);
        formTable.Controls.Add(lblWeight, 1, 6);
        formTable.Controls.Add(numWeight, 1, 7);
        formTable.Controls.Add(lblHemoglobin, 0, 8);
        formTable.Controls.Add(numHemoglobin, 0, 9);
        formTable.Controls.Add(lblAddress, 0, 10);
        formTable.Controls.Add(txtAddress, 0, 11);
        formTable.Controls.Add(lblDiseases, 0, 12);
        formTable.Controls.Add(chkDiseases, 0, 13);
        formTable.Controls.Add(bannerEligibility, 0, 14);
        formTable.Dock = DockStyle.Fill;
        formTable.Location = new Point(30, 84);
        formTable.Name = "formTable";
        formTable.RowCount = 15;
        formTable.RowStyles.Add(new RowStyle());
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        formTable.RowStyles.Add(new RowStyle());
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        formTable.RowStyles.Add(new RowStyle());
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        formTable.RowStyles.Add(new RowStyle());
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        formTable.RowStyles.Add(new RowStyle());
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        formTable.RowStyles.Add(new RowStyle());
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        formTable.RowStyles.Add(new RowStyle());
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 153F));
        formTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 132F));
        formTable.Size = new Size(468, 762);
        formTable.TabIndex = 0;
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        formTable.SetColumnSpan(lblName, 2);
        lblName.Font = new Font("Segoe UI", 9F);
        lblName.ForeColor = Color.FromArgb(102, 112, 133);
        lblName.Location = new Point(0, 9);
        lblName.Margin = new Padding(0, 9, 0, 3);
        lblName.Name = "lblName";
        lblName.Size = new Size(88, 25);
        lblName.TabIndex = 0;
        lblName.Text = "Full name";
        // 
        // txtName
        // 
        txtName.BorderStyle = BorderStyle.FixedSingle;
        formTable.SetColumnSpan(txtName, 2);
        txtName.Dock = DockStyle.Fill;
        txtName.Font = new Font("Segoe UI", 10F);
        txtName.Location = new Point(0, 37);
        txtName.Margin = new Padding(0, 0, 0, 3);
        txtName.Name = "txtName";
        txtName.PlaceholderText = "Full name";
        txtName.Size = new Size(468, 34);
        txtName.TabIndex = 0;
        // 
        // lblAge
        // 
        lblAge.AutoSize = true;
        lblAge.Font = new Font("Segoe UI", 9F);
        lblAge.ForeColor = Color.FromArgb(102, 112, 133);
        lblAge.Location = new Point(0, 97);
        lblAge.Margin = new Padding(0, 6, 0, 3);
        lblAge.Name = "lblAge";
        lblAge.Size = new Size(44, 25);
        lblAge.TabIndex = 2;
        lblAge.Text = "Age";
        // 
        // numAge
        // 
        numAge.BorderStyle = BorderStyle.FixedSingle;
        numAge.Dock = DockStyle.Fill;
        numAge.Font = new Font("Segoe UI", 10F);
        numAge.Location = new Point(0, 125);
        numAge.Margin = new Padding(0, 0, 9, 3);
        numAge.Maximum = new decimal(new int[] { 65, 0, 0, 0 });
        numAge.Minimum = new decimal(new int[] { 18, 0, 0, 0 });
        numAge.Name = "numAge";
        numAge.Size = new Size(225, 34);
        numAge.TabIndex = 1;
        numAge.Value = new decimal(new int[] { 25, 0, 0, 0 });
        // 
        // lblGender
        // 
        lblGender.AutoSize = true;
        lblGender.Font = new Font("Segoe UI", 9F);
        lblGender.ForeColor = Color.FromArgb(102, 112, 133);
        lblGender.Location = new Point(234, 97);
        lblGender.Margin = new Padding(0, 6, 0, 3);
        lblGender.Name = "lblGender";
        lblGender.Size = new Size(69, 25);
        lblGender.TabIndex = 4;
        lblGender.Text = "Gender";
        // 
        // cmbGender
        // 
        cmbGender.Dock = DockStyle.Fill;
        cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGender.Font = new Font("Segoe UI", 10F);
        cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
        cmbGender.Location = new Point(234, 125);
        cmbGender.Margin = new Padding(0, 0, 0, 3);
        cmbGender.Name = "cmbGender";
        cmbGender.Size = new Size(234, 36);
        cmbGender.TabIndex = 2;
        // 
        // lblGroup
        // 
        lblGroup.AutoSize = true;
        lblGroup.Font = new Font("Segoe UI", 9F);
        lblGroup.ForeColor = Color.FromArgb(102, 112, 133);
        lblGroup.Location = new Point(0, 185);
        lblGroup.Margin = new Padding(0, 6, 0, 3);
        lblGroup.Name = "lblGroup";
        lblGroup.Size = new Size(113, 25);
        lblGroup.TabIndex = 6;
        lblGroup.Text = "Blood group";
        // 
        // cmbGroup
        // 
        cmbGroup.Dock = DockStyle.Fill;
        cmbGroup.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGroup.Font = new Font("Segoe UI", 10F);
        cmbGroup.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        cmbGroup.Location = new Point(0, 213);
        cmbGroup.Margin = new Padding(0, 0, 9, 3);
        cmbGroup.Name = "cmbGroup";
        cmbGroup.Size = new Size(225, 36);
        cmbGroup.TabIndex = 3;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Font = new Font("Segoe UI", 9F);
        lblPhone.ForeColor = Color.FromArgb(102, 112, 133);
        lblPhone.Location = new Point(234, 185);
        lblPhone.Margin = new Padding(0, 6, 0, 3);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(62, 25);
        lblPhone.TabIndex = 8;
        lblPhone.Text = "Phone";
        // 
        // txtPhone
        // 
        txtPhone.BorderStyle = BorderStyle.FixedSingle;
        txtPhone.Dock = DockStyle.Fill;
        txtPhone.Font = new Font("Segoe UI", 10F);
        txtPhone.Location = new Point(234, 213);
        txtPhone.Margin = new Padding(0, 0, 0, 3);
        txtPhone.Name = "txtPhone";
        txtPhone.PlaceholderText = "03XX-XXXXXXX";
        txtPhone.Size = new Size(234, 34);
        txtPhone.TabIndex = 4;
        // 
        // lblCity
        // 
        lblCity.AutoSize = true;
        lblCity.Font = new Font("Segoe UI", 9F);
        lblCity.ForeColor = Color.FromArgb(102, 112, 133);
        lblCity.Location = new Point(0, 273);
        lblCity.Margin = new Padding(0, 6, 0, 3);
        lblCity.Name = "lblCity";
        lblCity.Size = new Size(42, 25);
        lblCity.TabIndex = 10;
        lblCity.Text = "City";
        // 
        // txtCity
        // 
        txtCity.BorderStyle = BorderStyle.FixedSingle;
        txtCity.Dock = DockStyle.Fill;
        txtCity.Font = new Font("Segoe UI", 10F);
        txtCity.Location = new Point(0, 301);
        txtCity.Margin = new Padding(0, 0, 9, 3);
        txtCity.Name = "txtCity";
        txtCity.PlaceholderText = "City";
        txtCity.Size = new Size(225, 34);
        txtCity.TabIndex = 5;
        // 
        // lblWeight
        // 
        lblWeight.AutoSize = true;
        lblWeight.Font = new Font("Segoe UI", 9F);
        lblWeight.ForeColor = Color.FromArgb(102, 112, 133);
        lblWeight.Location = new Point(234, 273);
        lblWeight.Margin = new Padding(0, 6, 0, 3);
        lblWeight.Name = "lblWeight";
        lblWeight.Size = new Size(103, 25);
        lblWeight.TabIndex = 12;
        lblWeight.Text = "Weight (kg)";
        // 
        // numWeight
        // 
        numWeight.BorderStyle = BorderStyle.FixedSingle;
        numWeight.Dock = DockStyle.Fill;
        numWeight.Font = new Font("Segoe UI", 10F);
        numWeight.Location = new Point(234, 301);
        numWeight.Margin = new Padding(0, 0, 0, 3);
        numWeight.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
        numWeight.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
        numWeight.Name = "numWeight";
        numWeight.Size = new Size(234, 34);
        numWeight.TabIndex = 6;
        numWeight.Value = new decimal(new int[] { 60, 0, 0, 0 });
        // 
        // lblHemoglobin
        // 
        lblHemoglobin.AutoSize = true;
        lblHemoglobin.Font = new Font("Segoe UI", 9F);
        lblHemoglobin.ForeColor = Color.FromArgb(102, 112, 133);
        lblHemoglobin.Location = new Point(0, 361);
        lblHemoglobin.Margin = new Padding(0, 6, 0, 3);
        lblHemoglobin.Name = "lblHemoglobin";
        lblHemoglobin.Size = new Size(175, 25);
        lblHemoglobin.TabIndex = 14;
        lblHemoglobin.Text = "Hemoglobin (g/dL)  *";
        // 
        // numHemoglobin
        // 
        numHemoglobin.BorderStyle = BorderStyle.FixedSingle;
        numHemoglobin.DecimalPlaces = 1;
        numHemoglobin.Dock = DockStyle.Fill;
        numHemoglobin.Font = new Font("Segoe UI", 10F);
        numHemoglobin.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numHemoglobin.Location = new Point(0, 389);
        numHemoglobin.Margin = new Padding(0, 0, 9, 3);
        numHemoglobin.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
        numHemoglobin.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
        numHemoglobin.Name = "numHemoglobin";
        numHemoglobin.Size = new Size(225, 34);
        numHemoglobin.TabIndex = 7;
        numHemoglobin.Value = new decimal(new int[] { 13, 0, 0, 0 });
        // 
        // 
        // lblAddress
        // 
        lblAddress.AutoSize = true;
        formTable.SetColumnSpan(lblAddress, 2);
        lblAddress.Font = new Font("Segoe UI", 9F);
        lblAddress.ForeColor = Color.FromArgb(102, 112, 133);
        lblAddress.Location = new Point(0, 449);
        lblAddress.Margin = new Padding(0, 6, 0, 3);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(77, 25);
        lblAddress.TabIndex = 14;
        lblAddress.Text = "Address";
        // 
        // txtAddress
        // 
        txtAddress.BorderStyle = BorderStyle.FixedSingle;
        formTable.SetColumnSpan(txtAddress, 2);
        txtAddress.Dock = DockStyle.Fill;
        txtAddress.Font = new Font("Segoe UI", 10F);
        txtAddress.Location = new Point(0, 477);
        txtAddress.Margin = new Padding(0, 0, 0, 3);
        txtAddress.Name = "txtAddress";
        txtAddress.PlaceholderText = "Street / area";
        txtAddress.Size = new Size(468, 34);
        txtAddress.TabIndex = 7;
        // 
        // lblDiseases
        // 
        lblDiseases.AutoSize = true;
        formTable.SetColumnSpan(lblDiseases, 2);
        lblDiseases.Font = new Font("Segoe UI", 9F);
        lblDiseases.ForeColor = Color.FromArgb(102, 112, 133);
        lblDiseases.Location = new Point(0, 537);
        lblDiseases.Margin = new Padding(0, 6, 0, 3);
        lblDiseases.Name = "lblDiseases";
        lblDiseases.Size = new Size(319, 25);
        lblDiseases.TabIndex = 16;
        lblDiseases.Text = "Medical conditions  (any = not eligible)";
        // 
        // chkDiseases
        // 
        chkDiseases.BorderStyle = BorderStyle.FixedSingle;
        chkDiseases.CheckOnClick = true;
        formTable.SetColumnSpan(chkDiseases, 2);
        chkDiseases.Dock = DockStyle.Fill;
        chkDiseases.Font = new Font("Segoe UI", 9F);
        chkDiseases.FormattingEnabled = true;
        chkDiseases.IntegralHeight = false;
        chkDiseases.Location = new Point(0, 565);
        chkDiseases.Margin = new Padding(0, 0, 0, 6);
        chkDiseases.Name = "chkDiseases";
        chkDiseases.Size = new Size(468, 147);
        chkDiseases.TabIndex = 8;
        // 
        // bannerEligibility
        // 
        bannerEligibility.BackColor = Color.Transparent;
        bannerEligibility.Body = "Weight must be at least 50 kg and hemoglobin at least 12.5 g/dL. Medical conditions are also screened.";
        formTable.SetColumnSpan(bannerEligibility, 2);
        bannerEligibility.Dock = DockStyle.Fill;
        bannerEligibility.Font = new Font("Segoe UI", 9F);
        bannerEligibility.ForeColor = Color.FromArgb(16, 24, 40);
        bannerEligibility.Kind = BannerKind.Info;
        bannerEligibility.Location = new Point(0, 718);
        bannerEligibility.Margin = new Padding(0);
        bannerEligibility.Name = "bannerEligibility";
        bannerEligibility.Size = new Size(468, 132);
        bannerEligibility.TabIndex = 18;
        bannerEligibility.Title = "Eligibility check";
        // 
        // buttonsPanel
        // 
        buttonsPanel.ColumnCount = 2;
        buttonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        buttonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        buttonsPanel.Controls.Add(btnSave, 0, 0);
        buttonsPanel.Controls.Add(btnUpdate, 1, 0);
        buttonsPanel.Controls.Add(btnDelete, 0, 1);
        buttonsPanel.Controls.Add(btnClear, 1, 1);
        buttonsPanel.Dock = DockStyle.Bottom;
        buttonsPanel.Location = new Point(30, 846);
        buttonsPanel.Name = "buttonsPanel";
        buttonsPanel.Padding = new Padding(0, 12, 0, 0);
        buttonsPanel.RowCount = 2;
        buttonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        buttonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        buttonsPanel.Size = new Size(468, 144);
        buttonsPanel.TabIndex = 3;
        // 
        // btnSave
        // 
        btnSave.BackColor = Color.Transparent;
        btnSave.Cursor = Cursors.Hand;
        btnSave.Dock = DockStyle.Fill;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI Semibold", 10F);
        btnSave.ForeColor = Color.White;
        btnSave.Glyph = "";
        btnSave.Hover = Color.FromArgb(142, 16, 38);
        btnSave.Location = new Point(0, 12);
        btnSave.Margin = new Padding(0, 0, 9, 9);
        btnSave.Name = "btnSave";
        btnSave.Normal = Color.FromArgb(200, 30, 60);
        btnSave.Radius = 10;
        btnSave.Size = new Size(225, 57);
        btnSave.TabIndex = 0;
        btnSave.Text = "Save donor";
        btnSave.UseVisualStyleBackColor = false;
        // 
        // btnUpdate
        // 
        btnUpdate.BackColor = Color.Transparent;
        btnUpdate.Cursor = Cursors.Hand;
        btnUpdate.Dock = DockStyle.Fill;
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.Font = new Font("Segoe UI Semibold", 10F);
        btnUpdate.ForeColor = Color.White;
        btnUpdate.Glyph = "";
        btnUpdate.Hover = Color.FromArgb(29, 78, 216);
        btnUpdate.Location = new Point(234, 12);
        btnUpdate.Margin = new Padding(0, 0, 0, 9);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Normal = Color.FromArgb(37, 99, 235);
        btnUpdate.Radius = 10;
        btnUpdate.Size = new Size(234, 57);
        btnUpdate.TabIndex = 1;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = false;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.Transparent;
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.Dock = DockStyle.Fill;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI Semibold", 10F);
        btnDelete.ForeColor = Color.White;
        btnDelete.Glyph = "";
        btnDelete.Hover = Color.FromArgb(75, 85, 99);
        btnDelete.Location = new Point(0, 78);
        btnDelete.Margin = new Padding(0, 0, 9, 0);
        btnDelete.Name = "btnDelete";
        btnDelete.Normal = Color.FromArgb(107, 114, 128);
        btnDelete.Radius = 10;
        btnDelete.Size = new Size(225, 66);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = false;
        // 
        // btnClear
        // 
        btnClear.BackColor = Color.Transparent;
        btnClear.Cursor = Cursors.Hand;
        btnClear.Dock = DockStyle.Fill;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI Semibold", 10F);
        btnClear.ForeColor = Color.White;
        btnClear.Glyph = "";
        btnClear.Hover = Color.FromArgb(107, 114, 128);
        btnClear.Location = new Point(234, 78);
        btnClear.Margin = new Padding(0);
        btnClear.Name = "btnClear";
        btnClear.Normal = Color.FromArgb(156, 163, 175);
        btnClear.Radius = 10;
        btnClear.Size = new Size(234, 66);
        btnClear.TabIndex = 3;
        btnClear.Text = "Clear";
        btnClear.UseVisualStyleBackColor = false;
        // 
        // lblFormSub
        // 
        lblFormSub.AutoSize = true;
        lblFormSub.Dock = DockStyle.Top;
        lblFormSub.Font = new Font("Segoe UI", 9F);
        lblFormSub.ForeColor = Color.FromArgb(102, 112, 133);
        lblFormSub.Location = new Point(30, 59);
        lblFormSub.Name = "lblFormSub";
        lblFormSub.Size = new Size(384, 25);
        lblFormSub.TabIndex = 1;
        lblFormSub.Text = "Donors are screened before they can be added";
        // 
        // lblFormTitle
        // 
        lblFormTitle.AutoSize = true;
        lblFormTitle.Dock = DockStyle.Top;
        lblFormTitle.Font = new Font("Segoe UI Semibold", 14F);
        lblFormTitle.ForeColor = Color.FromArgb(16, 24, 40);
        lblFormTitle.Location = new Point(30, 21);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Size = new Size(204, 38);
        lblFormTitle.TabIndex = 0;
        lblFormTitle.Text = "Register donor";
        // 
        // listCard
        // 
        listCard.BackColor = Color.White;
        listCard.BorderColor = Color.FromArgb(237, 228, 231);
        listCard.Controls.Add(gridDonors);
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
        // gridDonors
        // 
        gridDonors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridDonors.Dock = DockStyle.Fill;
        gridDonors.Location = new Point(30, 171);
        gridDonors.Name = "gridDonors";
        gridDonors.RowHeadersWidth = 62;
        gridDonors.Size = new Size(924, 819);
        gridDonors.TabIndex = 2;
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
        txtSearch.PlaceholderText = "Search by name, group, phone or city…";
        txtSearch.Size = new Size(495, 34);
        txtSearch.TabIndex = 0;
        // 
        // chipCount
        // 
        chipCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        chipCount.BackColor = Color.Transparent;
        chipCount.Fill = Color.FromArgb(252, 231, 235);
        chipCount.Fore = Color.FromArgb(142, 16, 38);
        chipCount.Location = new Point(744, 18);
        chipCount.Name = "chipCount";
        chipCount.Radius = 999;
        chipCount.Size = new Size(180, 39);
        chipCount.TabIndex = 1;
        chipCount.Text = "0 donors";
        // 
        // lblListSub
        // 
        lblListSub.AutoSize = true;
        lblListSub.Dock = DockStyle.Top;
        lblListSub.Font = new Font("Segoe UI", 9F);
        lblListSub.ForeColor = Color.FromArgb(102, 112, 133);
        lblListSub.Location = new Point(30, 59);
        lblListSub.Name = "lblListSub";
        lblListSub.Size = new Size(453, 25);
        lblListSub.TabIndex = 1;
        lblListSub.Text = "Click a row to edit, or use search to find a donor quickly";
        // 
        // lblListTitle
        // 
        lblListTitle.AutoSize = true;
        lblListTitle.Dock = DockStyle.Top;
        lblListTitle.Font = new Font("Segoe UI Semibold", 14F);
        lblListTitle.ForeColor = Color.FromArgb(16, 24, 40);
        lblListTitle.Location = new Point(30, 21);
        lblListTitle.Name = "lblListTitle";
        lblListTitle.Size = new Size(248, 38);
        lblListTitle.TabIndex = 0;
        lblListTitle.Text = "Registered donors";
        // 
        // DonorsPanel
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(247, 244, 245);
        Controls.Add(root);
        Name = "DonorsPanel";
        Padding = new Padding(36);
        Size = new Size(1608, 1086);
        root.ResumeLayout(false);
        formCard.ResumeLayout(false);
        formCard.PerformLayout();
        formTable.ResumeLayout(false);
        formTable.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
        ((System.ComponentModel.ISupportInitialize)numWeight).EndInit();
        ((System.ComponentModel.ISupportInitialize)numHemoglobin).EndInit();
        buttonsPanel.ResumeLayout(false);
        listCard.ResumeLayout(false);
        listCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridDonors).EndInit();
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        ResumeLayout(false);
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
    private System.Windows.Forms.Label lblWeight;
    private System.Windows.Forms.NumericUpDown numWeight;
    private System.Windows.Forms.Label lblHemoglobin;
    private System.Windows.Forms.NumericUpDown numHemoglobin;
    private System.Windows.Forms.Label lblAddress;
    private System.Windows.Forms.TextBox txtAddress;
    private System.Windows.Forms.Label lblDiseases;
    private System.Windows.Forms.CheckedListBox chkDiseases;
    private BloodBankMS.Banner bannerEligibility;
    private System.Windows.Forms.TableLayoutPanel buttonsPanel;
    private BloodBankMS.RoundedButton btnSave;
    private BloodBankMS.RoundedButton btnUpdate;
    private BloodBankMS.RoundedButton btnDelete;
    private BloodBankMS.RoundedButton btnClear;
    private System.Windows.Forms.Label lblFormSub;
    private System.Windows.Forms.Label lblFormTitle;
    private BloodBankMS.Card listCard;
    private System.Windows.Forms.DataGridView gridDonors;
    private System.Windows.Forms.Panel toolbar;
    private System.Windows.Forms.TextBox txtSearch;
    private BloodBankMS.Chip chipCount;
    private System.Windows.Forms.Label lblListSub;
    private System.Windows.Forms.Label lblListTitle;
}
