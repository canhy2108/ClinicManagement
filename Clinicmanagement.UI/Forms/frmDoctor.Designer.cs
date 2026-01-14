namespace ClinicManagement.UI.Forms
{
    partial class frmDoctor
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.DataGridView dgvDoctors;
        private System.Windows.Forms.GroupBox gbFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbSpecialty;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblSpecialty;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.GroupBox gbActions;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.GroupBox gbStatistics;
        private System.Windows.Forms.Label lblTotalDoctorsValue;
        private System.Windows.Forms.Label lblActiveDoctorsValue;
        private System.Windows.Forms.Label lblTotalExaminationsValue;
        private System.Windows.Forms.Label lblTotalRevenueValue;
        private System.Windows.Forms.Label lblAvgExperienceValue;
        private System.Windows.Forms.Label lblTotalDoctors;
        private System.Windows.Forms.Label lblActiveDoctors;
        private System.Windows.Forms.Label lblTotalExaminations;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblAvgExperience;
        private System.Windows.Forms.Panel panelPagination;
        private System.Windows.Forms.Button btnFirstPage;
        private System.Windows.Forms.Button btnPrevPage;
        private System.Windows.Forms.TextBox txtPageNumber;
        private System.Windows.Forms.Button btnNextPage;
        private System.Windows.Forms.Button btnLastPage;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Label lblTotalRecords;
        private System.Windows.Forms.ComboBox cmbPageSize;
        private System.Windows.Forms.Label lblPageSize;
        private System.Windows.Forms.TextBox txtPageSize;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.CheckBox chkFilterActive;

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
            panelHeader = new Panel();
            lblTitle = new Label();
            panelContent = new Panel();
            panelRight = new Panel();
            dgvDoctors = new DataGridView();
            panelLeft = new Panel();
            gbStatistics = new GroupBox();
            lblAvgExperienceValue = new Label();
            lblTotalRevenueValue = new Label();
            lblTotalExaminationsValue = new Label();
            gbActions = new GroupBox();
            btnPrint = new Button();
            btnExport = new Button();
            btnRefresh = new Button();
            btnViewDetails = new Button();
            btnSearch = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            lblActiveDoctorsValue = new Label();
            gbFilter = new GroupBox();
            chkFilterActive = new CheckBox();
            cmbStatus = new ComboBox();
            lblStatus = new Label();
            btnClearFilter = new Button();
            cmbSpecialty = new ComboBox();
            lblSpecialty = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            lblTotalDoctorsValue = new Label();
            lblTotalDoctors = new Label();
            lblAvgExperience = new Label();
            lblActiveDoctors = new Label();
            lblTotalRevenue = new Label();
            lblTotalExaminations = new Label();
            panelFooter = new Panel();
            panelPagination = new Panel();
            txtPageSize = new TextBox();
            lblPageSize = new Label();
            cmbPageSize = new ComboBox();
            lblTotalRecords = new Label();
            lblPageInfo = new Label();
            btnLastPage = new Button();
            btnNextPage = new Button();
            txtPageNumber = new TextBox();
            btnPrevPage = new Button();
            btnFirstPage = new Button();
            panelHeader.SuspendLayout();
            panelContent.SuspendLayout();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
            panelLeft.SuspendLayout();
            gbStatistics.SuspendLayout();
            gbActions.SuspendLayout();
            gbFilter.SuspendLayout();
            panelFooter.SuspendLayout();
            panelPagination.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(0, 123, 255);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(4, 5, 4, 5);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1714, 100);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(29, 25);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(267, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ BÁC SĨ";
            // 
            // panelContent
            // 
            panelContent.Controls.Add(panelRight);
            panelContent.Controls.Add(panelLeft);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 100);
            panelContent.Margin = new Padding(4, 5, 4, 5);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1714, 883);
            panelContent.TabIndex = 1;
            // 
            // panelRight
            // 
            panelRight.Controls.Add(dgvDoctors);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(453, 0);
            panelRight.Margin = new Padding(4, 5, 4, 5);
            panelRight.Name = "panelRight";
            panelRight.Padding = new Padding(14, 17, 14, 17);
            panelRight.Size = new Size(1261, 883);
            panelRight.TabIndex = 1;
            // 
            // dgvDoctors
            // 
            dgvDoctors.AllowUserToAddRows = false;
            dgvDoctors.AllowUserToDeleteRows = false;
            dgvDoctors.AllowUserToOrderColumns = true;
            dgvDoctors.BackgroundColor = Color.White;
            dgvDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoctors.Dock = DockStyle.Fill;
            dgvDoctors.Location = new Point(14, 17);
            dgvDoctors.Margin = new Padding(4, 5, 4, 5);
            dgvDoctors.Name = "dgvDoctors";
            dgvDoctors.ReadOnly = true;
            dgvDoctors.RowHeadersWidth = 62;
            dgvDoctors.RowTemplate.Height = 25;
            dgvDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoctors.Size = new Size(1233, 849);
            dgvDoctors.TabIndex = 0;
            dgvDoctors.CellDoubleClick += dgvDoctors_CellDoubleClick;
            dgvDoctors.KeyDown += dgvDoctors_KeyDown;
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(gbStatistics);
            panelLeft.Controls.Add(gbActions);
            panelLeft.Controls.Add(gbFilter);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Margin = new Padding(4, 5, 4, 5);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(14, 17, 14, 17);
            panelLeft.Size = new Size(453, 883);
            panelLeft.TabIndex = 0;
            // 
            // gbStatistics
            // 
            gbStatistics.Controls.Add(lblActiveDoctors);
            gbStatistics.Controls.Add(lblAvgExperienceValue);
            gbStatistics.Controls.Add(lblTotalExaminations);
            gbStatistics.Controls.Add(lblTotalRevenueValue);
            gbStatistics.Controls.Add(lblTotalDoctors);
            gbStatistics.Controls.Add(lblAvgExperience);
            gbStatistics.Controls.Add(lblTotalExaminationsValue);
            gbStatistics.Controls.Add(lblTotalDoctorsValue);
            gbStatistics.Controls.Add(lblActiveDoctorsValue);
            gbStatistics.Controls.Add(lblTotalRevenue);
            gbStatistics.Dock = DockStyle.Top;
            gbStatistics.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbStatistics.Location = new Point(14, 601);
            gbStatistics.Margin = new Padding(4, 5, 4, 5);
            gbStatistics.Name = "gbStatistics";
            gbStatistics.Padding = new Padding(4, 5, 4, 5);
            gbStatistics.Size = new Size(425, 349);
            gbStatistics.TabIndex = 2;
            gbStatistics.TabStop = false;
            gbStatistics.Text = "THỐNG KÊ";
            // 
            // lblAvgExperienceValue
            // 
            lblAvgExperienceValue.AutoSize = true;
            lblAvgExperienceValue.Font = new Font("Segoe UI", 9F);
            lblAvgExperienceValue.Location = new Point(230, 187);
            lblAvgExperienceValue.Margin = new Padding(4, 0, 4, 0);
            lblAvgExperienceValue.Name = "lblAvgExperienceValue";
            lblAvgExperienceValue.Size = new Size(62, 25);
            lblAvgExperienceValue.TabIndex = 9;
            lblAvgExperienceValue.Text = "0 năm";
            // 
            // lblTotalRevenueValue
            // 
            lblTotalRevenueValue.AutoSize = true;
            lblTotalRevenueValue.Font = new Font("Segoe UI", 9F);
            lblTotalRevenueValue.Location = new Point(230, 145);
            lblTotalRevenueValue.Margin = new Padding(4, 0, 4, 0);
            lblTotalRevenueValue.Name = "lblTotalRevenueValue";
            lblTotalRevenueValue.Size = new Size(38, 25);
            lblTotalRevenueValue.TabIndex = 8;
            lblTotalRevenueValue.Text = "0 đ";
            // 
            // lblTotalExaminationsValue
            // 
            lblTotalExaminationsValue.AutoSize = true;
            lblTotalExaminationsValue.Font = new Font("Segoe UI", 9F);
            lblTotalExaminationsValue.Location = new Point(230, 112);
            lblTotalExaminationsValue.Margin = new Padding(4, 0, 4, 0);
            lblTotalExaminationsValue.Name = "lblTotalExaminationsValue";
            lblTotalExaminationsValue.Size = new Size(22, 25);
            lblTotalExaminationsValue.TabIndex = 7;
            lblTotalExaminationsValue.Text = "0";
            // 
            // gbActions
            // 
            gbActions.Controls.Add(btnPrint);
            gbActions.Controls.Add(btnExport);
            gbActions.Controls.Add(btnRefresh);
            gbActions.Controls.Add(btnViewDetails);
            gbActions.Controls.Add(btnSearch);
            gbActions.Controls.Add(btnDelete);
            gbActions.Controls.Add(btnEdit);
            gbActions.Controls.Add(btnAdd);
            gbActions.Dock = DockStyle.Top;
            gbActions.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbActions.Location = new Point(14, 298);
            gbActions.Margin = new Padding(4, 5, 4, 5);
            gbActions.Name = "gbActions";
            gbActions.Padding = new Padding(4, 5, 4, 5);
            gbActions.Size = new Size(425, 303);
            gbActions.TabIndex = 1;
            gbActions.TabStop = false;
            gbActions.Text = "THAO TÁC";
            // 
            // btnPrint
            // 
            btnPrint.ImageAlign = ContentAlignment.MiddleLeft;
            btnPrint.Location = new Point(29, 197);
            btnPrint.Margin = new Padding(4, 5, 4, 5);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(171, 47);
            btnPrint.TabIndex = 6;
            btnPrint.Text = "In danh sách";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnExport
            // 
            btnExport.ImageAlign = ContentAlignment.MiddleLeft;
            btnExport.Location = new Point(234, 140);
            btnExport.Margin = new Padding(4, 5, 4, 5);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(170, 47);
            btnExport.TabIndex = 5;
            btnExport.Text = "Xuất Excel";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.ImageAlign = ContentAlignment.MiddleLeft;
            btnRefresh.Location = new Point(233, 197);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(171, 47);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnViewDetails
            // 
            btnViewDetails.ImageAlign = ContentAlignment.MiddleLeft;
            btnViewDetails.Location = new Point(29, 140);
            btnViewDetails.Margin = new Padding(4, 5, 4, 5);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(171, 47);
            btnViewDetails.TabIndex = 3;
            btnViewDetails.Text = "Xem chi tiết";
            btnViewDetails.UseVisualStyleBackColor = true;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 8F);
            btnSearch.Location = new Point(29, 38);
            btnSearch.Margin = new Padding(4, 5, 4, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(375, 42);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDelete
            // 
            btnDelete.ImageAlign = ContentAlignment.MiddleLeft;
            btnDelete.Location = new Point(234, 90);
            btnDelete.Margin = new Padding(4, 5, 4, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(170, 40);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.ImageAlign = ContentAlignment.MiddleLeft;
            btnEdit.Location = new Point(115, 90);
            btnEdit.Margin = new Padding(4, 5, 4, 5);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(85, 40);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(29, 90);
            btnAdd.Margin = new Padding(4, 5, 4, 5);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(88, 40);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblActiveDoctorsValue
            // 
            lblActiveDoctorsValue.AutoSize = true;
            lblActiveDoctorsValue.Font = new Font("Segoe UI", 9F);
            lblActiveDoctorsValue.Location = new Point(230, 67);
            lblActiveDoctorsValue.Margin = new Padding(4, 0, 4, 0);
            lblActiveDoctorsValue.Name = "lblActiveDoctorsValue";
            lblActiveDoctorsValue.Size = new Size(22, 25);
            lblActiveDoctorsValue.TabIndex = 6;
            lblActiveDoctorsValue.Text = "0";
            // 
            // gbFilter
            // 
            gbFilter.Controls.Add(chkFilterActive);
            gbFilter.Controls.Add(cmbStatus);
            gbFilter.Controls.Add(lblStatus);
            gbFilter.Controls.Add(btnClearFilter);
            gbFilter.Controls.Add(cmbSpecialty);
            gbFilter.Controls.Add(lblSpecialty);
            gbFilter.Controls.Add(txtSearch);
            gbFilter.Controls.Add(lblSearch);
            gbFilter.Dock = DockStyle.Top;
            gbFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbFilter.Location = new Point(14, 17);
            gbFilter.Margin = new Padding(4, 5, 4, 5);
            gbFilter.Name = "gbFilter";
            gbFilter.Padding = new Padding(4, 5, 4, 5);
            gbFilter.Size = new Size(425, 281);
            gbFilter.TabIndex = 0;
            gbFilter.TabStop = false;
            gbFilter.Text = "TÌM KIẾM & LỌC";
            // 
            // chkFilterActive
            // 
            chkFilterActive.AutoSize = true;
            chkFilterActive.Font = new Font("Segoe UI", 8F);
            chkFilterActive.Location = new Point(15, 166);
            chkFilterActive.Margin = new Padding(4, 5, 4, 5);
            chkFilterActive.Name = "chkFilterActive";
            chkFilterActive.Size = new Size(131, 25);
            chkFilterActive.TabIndex = 8;
            chkFilterActive.Text = "Lọc trạng thái";
            chkFilterActive.UseVisualStyleBackColor = true;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 8F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Tất cả", "Đang hoạt động", "Ngừng hoạt động" });
            cmbStatus.Location = new Point(247, 162);
            cmbStatus.Margin = new Padding(4, 5, 4, 5);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(170, 29);
            cmbStatus.TabIndex = 7;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 8F);
            lblStatus.Location = new Point(157, 167);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(82, 21);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Trạng thái:";
            // 
            // btnClearFilter
            // 
            btnClearFilter.Font = new Font("Segoe UI", 8F);
            btnClearFilter.Location = new Point(111, 213);
            btnClearFilter.Margin = new Padding(4, 5, 4, 5);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(171, 42);
            btnClearFilter.TabIndex = 5;
            btnClearFilter.Text = "Xóa bộ lọc";
            btnClearFilter.UseVisualStyleBackColor = true;
            btnClearFilter.Click += btnClearFilter_Click;
            // 
            // cmbSpecialty
            // 
            cmbSpecialty.Font = new Font("Segoe UI", 8F);
            cmbSpecialty.FormattingEnabled = true;
            cmbSpecialty.Location = new Point(123, 108);
            cmbSpecialty.Margin = new Padding(4, 5, 4, 5);
            cmbSpecialty.Name = "cmbSpecialty";
            cmbSpecialty.Size = new Size(294, 29);
            cmbSpecialty.TabIndex = 3;
            // 
            // lblSpecialty
            // 
            lblSpecialty.AutoSize = true;
            lblSpecialty.Font = new Font("Segoe UI", 8F);
            lblSpecialty.Location = new Point(15, 116);
            lblSpecialty.Margin = new Padding(4, 0, 4, 0);
            lblSpecialty.Name = "lblSpecialty";
            lblSpecialty.Size = new Size(104, 21);
            lblSpecialty.TabIndex = 2;
            lblSpecialty.Text = "Chuyên khoa:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 8F);
            txtSearch.Location = new Point(123, 58);
            txtSearch.Margin = new Padding(4, 5, 4, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập từ khóa tìm kiếm...";
            txtSearch.Size = new Size(294, 29);
            txtSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 8F);
            lblSearch.Location = new Point(15, 66);
            lblSearch.Margin = new Padding(4, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(68, 21);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Từ khóa:";
            // 
            // lblTotalDoctorsValue
            // 
            lblTotalDoctorsValue.AutoSize = true;
            lblTotalDoctorsValue.Font = new Font("Segoe UI", 9F);
            lblTotalDoctorsValue.Location = new Point(230, 29);
            lblTotalDoctorsValue.Margin = new Padding(4, 0, 4, 0);
            lblTotalDoctorsValue.Name = "lblTotalDoctorsValue";
            lblTotalDoctorsValue.Size = new Size(22, 25);
            lblTotalDoctorsValue.TabIndex = 5;
            lblTotalDoctorsValue.Text = "0";
            // 
            // lblTotalDoctors
            // 
            lblTotalDoctors.AutoSize = true;
            lblTotalDoctors.Font = new Font("Segoe UI", 9F);
            lblTotalDoctors.Location = new Point(29, 29);
            lblTotalDoctors.Margin = new Padding(4, 0, 4, 0);
            lblTotalDoctors.Name = "lblTotalDoctors";
            lblTotalDoctors.Size = new Size(131, 25);
            lblTotalDoctors.TabIndex = 0;
            lblTotalDoctors.Text = "Tổng số bác sĩ:";
            // 
            // lblAvgExperience
            // 
            lblAvgExperience.AutoSize = true;
            lblAvgExperience.Font = new Font("Segoe UI", 9F);
            lblAvgExperience.Location = new Point(29, 187);
            lblAvgExperience.Margin = new Padding(4, 0, 4, 0);
            lblAvgExperience.Name = "lblAvgExperience";
            lblAvgExperience.Size = new Size(203, 25);
            lblAvgExperience.TabIndex = 4;
            lblAvgExperience.Text = "Kinh nghiệm trung bình:";
            // 
            // lblActiveDoctors
            // 
            lblActiveDoctors.AutoSize = true;
            lblActiveDoctors.Font = new Font("Segoe UI", 9F);
            lblActiveDoctors.Location = new Point(29, 67);
            lblActiveDoctors.Margin = new Padding(4, 0, 4, 0);
            lblActiveDoctors.Name = "lblActiveDoctors";
            lblActiveDoctors.Size = new Size(195, 25);
            lblActiveDoctors.TabIndex = 1;
            lblActiveDoctors.Text = "Bác sĩ đang hoạt động:";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Font = new Font("Segoe UI", 9F);
            lblTotalRevenue.Location = new Point(29, 145);
            lblTotalRevenue.Margin = new Padding(4, 0, 4, 0);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(100, 25);
            lblTotalRevenue.TabIndex = 3;
            lblTotalRevenue.Text = "Doanh thu:";
            // 
            // lblTotalExaminations
            // 
            lblTotalExaminations.AutoSize = true;
            lblTotalExaminations.Font = new Font("Segoe UI", 9F);
            lblTotalExaminations.Location = new Point(29, 107);
            lblTotalExaminations.Margin = new Padding(4, 0, 4, 0);
            lblTotalExaminations.Name = "lblTotalExaminations";
            lblTotalExaminations.Size = new Size(143, 25);
            lblTotalExaminations.TabIndex = 2;
            lblTotalExaminations.Text = "Tổng lượt khám:";
            // 
            // panelFooter
            // 
            panelFooter.BackColor = SystemColors.Control;
            panelFooter.Controls.Add(panelPagination);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 983);
            panelFooter.Margin = new Padding(4, 5, 4, 5);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(1714, 67);
            panelFooter.TabIndex = 2;
            // 
            // panelPagination
            // 
            panelPagination.Controls.Add(txtPageSize);
            panelPagination.Controls.Add(lblPageSize);
            panelPagination.Controls.Add(cmbPageSize);
            panelPagination.Controls.Add(lblTotalRecords);
            panelPagination.Controls.Add(lblPageInfo);
            panelPagination.Controls.Add(btnLastPage);
            panelPagination.Controls.Add(btnNextPage);
            panelPagination.Controls.Add(txtPageNumber);
            panelPagination.Controls.Add(btnPrevPage);
            panelPagination.Controls.Add(btnFirstPage);
            panelPagination.Dock = DockStyle.Fill;
            panelPagination.Location = new Point(0, 0);
            panelPagination.Margin = new Padding(4, 5, 4, 5);
            panelPagination.Name = "panelPagination";
            panelPagination.Size = new Size(1714, 67);
            panelPagination.TabIndex = 0;
            // 
            // txtPageSize
            // 
            txtPageSize.Location = new Point(1571, 17);
            txtPageSize.Margin = new Padding(4, 5, 4, 5);
            txtPageSize.Name = "txtPageSize";
            txtPageSize.Size = new Size(70, 31);
            txtPageSize.TabIndex = 9;
            txtPageSize.Text = "20";
            txtPageSize.Visible = false;
            // 
            // lblPageSize
            // 
            lblPageSize.AutoSize = true;
            lblPageSize.Location = new Point(1500, 22);
            lblPageSize.Margin = new Padding(4, 0, 4, 0);
            lblPageSize.Name = "lblPageSize";
            lblPageSize.Size = new Size(85, 25);
            lblPageSize.TabIndex = 8;
            lblPageSize.Text = "Số dòng:";
            // 
            // cmbPageSize
            // 
            cmbPageSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPageSize.FormattingEnabled = true;
            cmbPageSize.Items.AddRange(new object[] { "10", "20", "50", "100", "200" });
            cmbPageSize.Location = new Point(1571, 17);
            cmbPageSize.Margin = new Padding(4, 5, 4, 5);
            cmbPageSize.Name = "cmbPageSize";
            cmbPageSize.Size = new Size(84, 33);
            cmbPageSize.TabIndex = 7;
            cmbPageSize.SelectedIndexChanged += cmbPageSize_SelectedIndexChanged;
            // 
            // lblTotalRecords
            // 
            lblTotalRecords.AutoSize = true;
            lblTotalRecords.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalRecords.Location = new Point(29, 22);
            lblTotalRecords.Margin = new Padding(4, 0, 4, 0);
            lblTotalRecords.Name = "lblTotalRecords";
            lblTotalRecords.Size = new Size(153, 25);
            lblTotalRecords.TabIndex = 6;
            lblTotalRecords.Text = "Tổng số: 0 bác sĩ";
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Location = new Point(857, 22);
            lblPageInfo.Margin = new Padding(4, 0, 4, 0);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(87, 25);
            lblPageInfo.TabIndex = 5;
            lblPageInfo.Text = "Trang 1/1";
            // 
            // btnLastPage
            // 
            btnLastPage.Location = new Point(1143, 17);
            btnLastPage.Margin = new Padding(4, 5, 4, 5);
            btnLastPage.Name = "btnLastPage";
            btnLastPage.Size = new Size(57, 38);
            btnLastPage.TabIndex = 4;
            btnLastPage.Text = ">>";
            btnLastPage.UseVisualStyleBackColor = true;
            // 
            // btnNextPage
            // 
            btnNextPage.Location = new Point(1071, 17);
            btnNextPage.Margin = new Padding(4, 5, 4, 5);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(57, 38);
            btnNextPage.TabIndex = 3;
            btnNextPage.Text = ">";
            btnNextPage.UseVisualStyleBackColor = true;
            // 
            // txtPageNumber
            // 
            txtPageNumber.Location = new Point(929, 17);
            txtPageNumber.Margin = new Padding(4, 5, 4, 5);
            txtPageNumber.Name = "txtPageNumber";
            txtPageNumber.Size = new Size(70, 31);
            txtPageNumber.TabIndex = 2;
            txtPageNumber.Text = "1";
            txtPageNumber.TextAlign = HorizontalAlignment.Center;
            // 
            // btnPrevPage
            // 
            btnPrevPage.Location = new Point(786, 17);
            btnPrevPage.Margin = new Padding(4, 5, 4, 5);
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Size = new Size(57, 38);
            btnPrevPage.TabIndex = 1;
            btnPrevPage.Text = "<";
            btnPrevPage.UseVisualStyleBackColor = true;
            // 
            // btnFirstPage
            // 
            btnFirstPage.Location = new Point(714, 17);
            btnFirstPage.Margin = new Padding(4, 5, 4, 5);
            btnFirstPage.Name = "btnFirstPage";
            btnFirstPage.Size = new Size(57, 38);
            btnFirstPage.TabIndex = 0;
            btnFirstPage.Text = "<<";
            btnFirstPage.UseVisualStyleBackColor = true;
            // 
            // frmDoctor
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1714, 1050);
            Controls.Add(panelContent);
            Controls.Add(panelFooter);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmDoctor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Bác sĩ";
            Load += frmDoctor_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelContent.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
            panelLeft.ResumeLayout(false);
            gbStatistics.ResumeLayout(false);
            gbStatistics.PerformLayout();
            gbActions.ResumeLayout(false);
            gbFilter.ResumeLayout(false);
            gbFilter.PerformLayout();
            panelFooter.ResumeLayout(false);
            panelPagination.ResumeLayout(false);
            panelPagination.PerformLayout();
            ResumeLayout(false);

        }
    }
}