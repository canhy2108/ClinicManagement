namespace ClinicManagement.UI.Forms
{
    partial class frmDoctorEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabBasicInfo;
        private System.Windows.Forms.TabPage tabContactInfo;
        private System.Windows.Forms.TabPage tabAdditionalInfo;
        private System.Windows.Forms.TextBox txtDoctorCode;
        private System.Windows.Forms.Label lblDoctorCode;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.ComboBox cmbSpecialty;
        private System.Windows.Forms.Label lblSpecialty;
        private System.Windows.Forms.TextBox txtLicenseNumber;
        private System.Windows.Forms.Label lblLicenseNumber;
        private System.Windows.Forms.NumericUpDown numYearsOfExperience;
        private System.Windows.Forms.Label lblYearsOfExperience;
        private System.Windows.Forms.TextBox txtDegree;
        private System.Windows.Forms.Label lblDegree;
        private System.Windows.Forms.TextBox txtQualification;
        private System.Windows.Forms.Label lblQualification;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.DateTimePicker dtpDateOfBirth;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.TextBox txtIdentityNumber;
        private System.Windows.Forms.Label lblIdentityNumber;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.Label lblCreatedInfo;
        private System.Windows.Forms.Label lblUpdatedInfo;
        private System.Windows.Forms.ErrorProvider errorProvider;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDoctorEdit));
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabBasicInfo = new System.Windows.Forms.TabPage();
            this.txtIdentityNumber = new System.Windows.Forms.TextBox();
            this.lblIdentityNumber = new System.Windows.Forms.Label();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.dtpDateOfBirth = new System.Windows.Forms.DateTimePicker();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.txtQualification = new System.Windows.Forms.TextBox();
            this.lblQualification = new System.Windows.Forms.Label();
            this.txtDegree = new System.Windows.Forms.TextBox();
            this.lblDegree = new System.Windows.Forms.Label();
            this.numYearsOfExperience = new System.Windows.Forms.NumericUpDown();
            this.lblYearsOfExperience = new System.Windows.Forms.Label();
            this.txtLicenseNumber = new System.Windows.Forms.TextBox();
            this.lblLicenseNumber = new System.Windows.Forms.Label();
            this.cmbSpecialty = new System.Windows.Forms.ComboBox();
            this.lblSpecialty = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtDoctorCode = new System.Windows.Forms.TextBox();
            this.lblDoctorCode = new System.Windows.Forms.Label();
            this.tabContactInfo = new System.Windows.Forms.TabPage();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.tabAdditionalInfo = new System.Windows.Forms.TabPage();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lblUpdatedInfo = new System.Windows.Forms.Label();
            this.lblCreatedInfo = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabBasicInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numYearsOfExperience)).BeginInit();
            this.tabContactInfo.SuspendLayout();
            this.tabAdditionalInfo.SuspendLayout();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(600, 50);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "THÔNG TIN BÁC SĨ";
            // 
            // panelContent
            // 
            this.panelContent.Controls.Add(this.tabControl);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 50);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelContent.Size = new System.Drawing.Size(600, 400);
            this.panelContent.TabIndex = 1;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabBasicInfo);
            this.tabControl.Controls.Add(this.tabContactInfo);
            this.tabControl.Controls.Add(this.tabAdditionalInfo);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(20, 20);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(560, 360);
            this.tabControl.TabIndex = 0;
            // 
            // tabBasicInfo
            // 
            this.tabBasicInfo.Controls.Add(this.txtIdentityNumber);
            this.tabBasicInfo.Controls.Add(this.lblIdentityNumber);
            this.tabBasicInfo.Controls.Add(this.cmbGender);
            this.tabBasicInfo.Controls.Add(this.lblGender);
            this.tabBasicInfo.Controls.Add(this.dtpDateOfBirth);
            this.tabBasicInfo.Controls.Add(this.lblDateOfBirth);
            this.tabBasicInfo.Controls.Add(this.txtQualification);
            this.tabBasicInfo.Controls.Add(this.lblQualification);
            this.tabBasicInfo.Controls.Add(this.txtDegree);
            this.tabBasicInfo.Controls.Add(this.lblDegree);
            this.tabBasicInfo.Controls.Add(this.numYearsOfExperience);
            this.tabBasicInfo.Controls.Add(this.lblYearsOfExperience);
            this.tabBasicInfo.Controls.Add(this.txtLicenseNumber);
            this.tabBasicInfo.Controls.Add(this.lblLicenseNumber);
            this.tabBasicInfo.Controls.Add(this.cmbSpecialty);
            this.tabBasicInfo.Controls.Add(this.lblSpecialty);
            this.tabBasicInfo.Controls.Add(this.txtFullName);
            this.tabBasicInfo.Controls.Add(this.lblFullName);
            this.tabBasicInfo.Controls.Add(this.txtDoctorCode);
            this.tabBasicInfo.Controls.Add(this.lblDoctorCode);
            this.tabBasicInfo.Location = new System.Drawing.Point(4, 24);
            this.tabBasicInfo.Name = "tabBasicInfo";
            this.tabBasicInfo.Padding = new System.Windows.Forms.Padding(10);
            this.tabBasicInfo.Size = new System.Drawing.Size(552, 332);
            this.tabBasicInfo.TabIndex = 0;
            this.tabBasicInfo.Text = "Thông tin cơ bản";
            this.tabBasicInfo.UseVisualStyleBackColor = true;
            // 
            // txtIdentityNumber
            // 
            this.txtIdentityNumber.Location = new System.Drawing.Point(130, 270);
            this.txtIdentityNumber.MaxLength = 20;
            this.txtIdentityNumber.Name = "txtIdentityNumber";
            this.txtIdentityNumber.Size = new System.Drawing.Size(200, 23);
            this.txtIdentityNumber.TabIndex = 9;
            // 
            // lblIdentityNumber
            // 
            this.lblIdentityNumber.AutoSize = true;
            this.lblIdentityNumber.Location = new System.Drawing.Point(20, 273);
            this.lblIdentityNumber.Name = "lblIdentityNumber";
            this.lblIdentityNumber.Size = new System.Drawing.Size(85, 15);
            this.lblIdentityNumber.TabIndex = 18;
            this.lblIdentityNumber.Text = "Số CCCD/CMND:";
            // 
            // cmbGender
            // 
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.FormattingEnabled = true;
            this.cmbGender.Location = new System.Drawing.Point(130, 240);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(120, 23);
            this.cmbGender.TabIndex = 8;
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(20, 243);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(55, 15);
            this.lblGender.TabIndex = 16;
            this.lblGender.Text = "Giới tính:";
            // 
            // dtpDateOfBirth
            // 
            this.dtpDateOfBirth.CustomFormat = "dd/MM/yyyy";
            this.dtpDateOfBirth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateOfBirth.Location = new System.Drawing.Point(130, 210);
            this.dtpDateOfBirth.Name = "dtpDateOfBirth";
            this.dtpDateOfBirth.Size = new System.Drawing.Size(120, 23);
            this.dtpDateOfBirth.TabIndex = 7;
            // 
            // lblDateOfBirth
            // 
            this.lblDateOfBirth.AutoSize = true;
            this.lblDateOfBirth.Location = new System.Drawing.Point(20, 213);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Size = new System.Drawing.Size(64, 15);
            this.lblDateOfBirth.TabIndex = 14;
            this.lblDateOfBirth.Text = "Ngày sinh:";
            // 
            // txtQualification
            // 
            this.txtQualification.Location = new System.Drawing.Point(130, 150);
            this.txtQualification.MaxLength = 500;
            this.txtQualification.Multiline = true;
            this.txtQualification.Name = "txtQualification";
            this.txtQualification.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtQualification.Size = new System.Drawing.Size(400, 50);
            this.txtQualification.TabIndex = 5;
            // 
            // lblQualification
            // 
            this.lblQualification.AutoSize = true;
            this.lblQualification.Location = new System.Drawing.Point(20, 153);
            this.lblQualification.Name = "lblQualification";
            this.lblQualification.Size = new System.Drawing.Size(109, 15);
            this.lblQualification.TabIndex = 12;
            this.lblQualification.Text = "Trình độ chuyên môn:";
            // 
            // txtDegree
            // 
            this.txtDegree.Location = new System.Drawing.Point(130, 120);
            this.txtDegree.MaxLength = 100;
            this.txtDegree.Name = "txtDegree";
            this.txtDegree.Size = new System.Drawing.Size(200, 23);
            this.txtDegree.TabIndex = 4;
            // 
            // lblDegree
            // 
            this.lblDegree.AutoSize = true;
            this.lblDegree.Location = new System.Drawing.Point(20, 123);
            this.lblDegree.Name = "lblDegree";
            this.lblDegree.Size = new System.Drawing.Size(49, 15);
            this.lblDegree.TabIndex = 10;
            this.lblDegree.Text = "Học vị:";
            // 
            // numYearsOfExperience
            // 
            this.numYearsOfExperience.Location = new System.Drawing.Point(130, 90);
            this.numYearsOfExperience.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numYearsOfExperience.Name = "numYearsOfExperience";
            this.numYearsOfExperience.Size = new System.Drawing.Size(80, 23);
            this.numYearsOfExperience.TabIndex = 3;
            // 
            // lblYearsOfExperience
            // 
            this.lblYearsOfExperience.AutoSize = true;
            this.lblYearsOfExperience.Location = new System.Drawing.Point(20, 92);
            this.lblYearsOfExperience.Name = "lblYearsOfExperience";
            this.lblYearsOfExperience.Size = new System.Drawing.Size(107, 15);
            this.lblYearsOfExperience.TabIndex = 8;
            this.lblYearsOfExperience.Text = "Số năm kinh nghiệm:";
            // 
            // cmbSpecialty
            // 
            this.cmbSpecialty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSpecialty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSpecialty.FormattingEnabled = true;
            this.cmbSpecialty.Location = new System.Drawing.Point(130, 60);
            this.cmbSpecialty.Name = "cmbSpecialty";
            this.cmbSpecialty.Size = new System.Drawing.Size(120, 23);
            this.cmbSpecialty.TabIndex = 1;
            // 
            // lblSpecialty
            // 
            this.lblSpecialty.AutoSize = true;
            this.lblSpecialty.Location = new System.Drawing.Point(20, 63);
            this.lblSpecialty.Name = "lblSpecialty";
            this.lblSpecialty.Size = new System.Drawing.Size(71, 15);
            this.lblSpecialty.TabIndex = 4;
            this.lblSpecialty.Text = "Chuyên khoa:";
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(130, 30);
            this.txtFullName.MaxLength = 100;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(400, 23);
            this.txtFullName.TabIndex = 0;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(20, 33);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(63, 15);
            this.lblFullName.TabIndex = 2;
            this.lblFullName.Text = "Họ và tên (*):";
            // 
            // txtDoctorCode
            // 
            this.txtDoctorCode.BackColor = System.Drawing.SystemColors.Control;
            this.txtDoctorCode.Location = new System.Drawing.Point(380, 0);
            this.txtDoctorCode.MaxLength = 20;
            this.txtDoctorCode.Name = "txtDoctorCode";
            this.txtDoctorCode.ReadOnly = true;
            this.txtDoctorCode.Size = new System.Drawing.Size(150, 23);
            this.txtDoctorCode.TabIndex = 99;
            this.txtDoctorCode.TabStop = false;
            // 
            // lblDoctorCode
            // 
            this.lblDoctorCode.AutoSize = true;
            this.lblDoctorCode.Location = new System.Drawing.Point(270, 3);
            this.lblDoctorCode.Name = "lblDoctorCode";
            this.lblDoctorCode.Size = new System.Drawing.Size(67, 15);
            this.lblDoctorCode.TabIndex = 0;
            this.lblDoctorCode.Text = "Mã bác sĩ:";
            // 
            // tabContactInfo
            // 
            this.tabContactInfo.Controls.Add(this.txtAddress);
            this.tabContactInfo.Controls.Add(this.lblAddress);
            this.tabContactInfo.Controls.Add(this.txtEmail);
            this.tabContactInfo.Controls.Add(this.lblEmail);
            this.tabContactInfo.Controls.Add(this.txtPhone);
            this.tabContactInfo.Controls.Add(this.lblPhone);
            this.tabContactInfo.Location = new System.Drawing.Point(4, 24);
            this.tabContactInfo.Name = "tabContactInfo";
            this.tabContactInfo.Padding = new System.Windows.Forms.Padding(10);
            this.tabContactInfo.Size = new System.Drawing.Size(552, 332);
            this.tabContactInfo.TabIndex = 1;
            this.tabContactInfo.Text = "Thông tin liên hệ";
            this.tabContactInfo.UseVisualStyleBackColor = true;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(130, 90);
            this.txtAddress.MaxLength = 500;
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAddress.Size = new System.Drawing.Size(400, 200);
            this.txtAddress.TabIndex = 2;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(20, 93);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(46, 15);
            this.lblAddress.TabIndex = 4;
            this.lblAddress.Text = "Địa chỉ:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(130, 60);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(250, 23);
            this.txtEmail.TabIndex = 1;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(20, 63);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(42, 15);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email:";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(130, 30);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(150, 23);
            this.txtPhone.TabIndex = 0;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(20, 33);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(79, 15);
            this.lblPhone.TabIndex = 0;
            this.lblPhone.Text = "Số điện thoại:";
            // 
            // tabAdditionalInfo
            // 
            this.tabAdditionalInfo.Controls.Add(this.chkIsActive);
            this.tabAdditionalInfo.Controls.Add(this.txtNotes);
            this.tabAdditionalInfo.Controls.Add(this.lblNotes);
            this.tabAdditionalInfo.Location = new System.Drawing.Point(4, 24);
            this.tabAdditionalInfo.Name = "tabAdditionalInfo";
            this.tabAdditionalInfo.Padding = new System.Windows.Forms.Padding(10);
            this.tabAdditionalInfo.Size = new System.Drawing.Size(552, 332);
            this.tabAdditionalInfo.TabIndex = 2;
            this.tabAdditionalInfo.Text = "Thông tin bổ sung";
            this.tabAdditionalInfo.UseVisualStyleBackColor = true;
            // 
            // chkIsActive
            // 
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Checked = true;
            this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsActive.Location = new System.Drawing.Point(20, 300);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(104, 19);
            this.chkIsActive.TabIndex = 1;
            this.chkIsActive.Text = "Đang hoạt động";
            this.chkIsActive.UseVisualStyleBackColor = true;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(20, 30);
            this.txtNotes.MaxLength = 500;
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(510, 250);
            this.txtNotes.TabIndex = 0;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(20, 10);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(49, 15);
            this.lblNotes.TabIndex = 0;
            this.lblNotes.Text = "Ghi chú:";
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.SystemColors.Control;
            this.panelFooter.Controls.Add(this.lblUpdatedInfo);
            this.panelFooter.Controls.Add(this.lblCreatedInfo);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 450);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(600, 50);
            this.panelFooter.TabIndex = 2;
            // 
            // lblUpdatedInfo
            // 
            this.lblUpdatedInfo.AutoSize = true;
            this.lblUpdatedInfo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
            this.lblUpdatedInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblUpdatedInfo.Location = new System.Drawing.Point(200, 15);
            this.lblUpdatedInfo.Name = "lblUpdatedInfo";
            this.lblUpdatedInfo.Size = new System.Drawing.Size(0, 13);
            this.lblUpdatedInfo.TabIndex = 3;
            this.lblUpdatedInfo.Visible = false;
            // 
            // lblCreatedInfo
            // 
            this.lblCreatedInfo.AutoSize = true;
            this.lblCreatedInfo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
            this.lblCreatedInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblCreatedInfo.Location = new System.Drawing.Point(20, 15);
            this.lblCreatedInfo.Name = "lblCreatedInfo";
            this.lblCreatedInfo.Size = new System.Drawing.Size(0, 13);
            this.lblCreatedInfo.TabIndex = 2;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(480, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(370, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // frmDoctorEdit
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(600, 500);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDoctorEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.frmDoctorEdit_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabBasicInfo.ResumeLayout(false);
            this.tabBasicInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numYearsOfExperience)).EndInit();
            this.tabContactInfo.ResumeLayout(false);
            this.tabContactInfo.PerformLayout();
            this.tabAdditionalInfo.ResumeLayout(false);
            this.tabAdditionalInfo.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }
    }
}