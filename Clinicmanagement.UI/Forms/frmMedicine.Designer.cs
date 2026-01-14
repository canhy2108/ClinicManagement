namespace ClinicManagement.UI
{
    partial class frmMedicine
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            btnRefresh = new Button();
            btnFilterExpired = new Button();
            btnFilterNearExpiry = new Button();
            btnFilterLowStock = new Button();
            cmbSortBy = new ComboBox();
            label4 = new Label();
            cmbStatus = new ComboBox();
            label3 = new Label();
            cmbCategory = new ComboBox();
            label2 = new Label();
            btnSearch = new Button();
            txtSearch = new TextBox();
            label1 = new Label();
            panel2 = new Panel();
            btnExpiryReport = new Button();
            btnLowStockReport = new Button();
            btnAdjustStock = new Button();
            btnImportStock = new Button();
            btnViewDetail = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            panel3 = new Panel();
            lblStatus = new Label();
            btnNextPage = new Button();
            lblPageInfo = new Label();
            btnPrevPage = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(15, 125);
            dataGridView1.Margin = new Padding(4, 4, 4, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 24;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1125, 500);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnRefresh);
            panel1.Controls.Add(btnFilterExpired);
            panel1.Controls.Add(btnFilterNearExpiry);
            panel1.Controls.Add(btnFilterLowStock);
            panel1.Controls.Add(cmbSortBy);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cmbStatus);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(cmbCategory);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(15, 15);
            panel1.Margin = new Padding(4, 4, 4, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1124, 181);
            panel1.TabIndex = 1;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Gray;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(1000, 62);
            btnRefresh.Margin = new Padding(4, 4, 4, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 31);
            btnRefresh.TabIndex = 12;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnFilterExpired
            // 
            btnFilterExpired.FlatStyle = FlatStyle.Flat;
            btnFilterExpired.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnFilterExpired.Location = new Point(162, 138);
            btnFilterExpired.Margin = new Padding(4, 4, 4, 4);
            btnFilterExpired.Name = "btnFilterExpired";
            btnFilterExpired.Size = new Size(150, 31);
            btnFilterExpired.TabIndex = 11;
            btnFilterExpired.Text = "Đã hết hạn";
            btnFilterExpired.UseVisualStyleBackColor = true;
            btnFilterExpired.Click += btnFilterExpired_Click;
            // 
            // btnFilterNearExpiry
            // 
            btnFilterNearExpiry.FlatStyle = FlatStyle.Flat;
            btnFilterNearExpiry.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnFilterNearExpiry.Location = new Point(162, 99);
            btnFilterNearExpiry.Margin = new Padding(4, 4, 4, 4);
            btnFilterNearExpiry.Name = "btnFilterNearExpiry";
            btnFilterNearExpiry.Size = new Size(150, 31);
            btnFilterNearExpiry.TabIndex = 10;
            btnFilterNearExpiry.Text = "Sắp hết hạn";
            btnFilterNearExpiry.UseVisualStyleBackColor = true;
            btnFilterNearExpiry.Click += btnFilterNearExpiry_Click;
            // 
            // btnFilterLowStock
            // 
            btnFilterLowStock.FlatStyle = FlatStyle.Flat;
            btnFilterLowStock.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnFilterLowStock.Location = new Point(162, 60);
            btnFilterLowStock.Margin = new Padding(4, 4, 4, 4);
            btnFilterLowStock.Name = "btnFilterLowStock";
            btnFilterLowStock.Size = new Size(150, 31);
            btnFilterLowStock.TabIndex = 9;
            btnFilterLowStock.Text = "Tồn kho thấp";
            btnFilterLowStock.UseVisualStyleBackColor = true;
            btnFilterLowStock.Click += btnFilterLowStock_Click;
            // 
            // cmbSortBy
            // 
            cmbSortBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSortBy.FormattingEnabled = true;
            cmbSortBy.Location = new Point(594, 61);
            cmbSortBy.Margin = new Padding(4, 4, 4, 4);
            cmbSortBy.Name = "cmbSortBy";
            cmbSortBy.Size = new Size(186, 33);
            cmbSortBy.TabIndex = 8;
            cmbSortBy.SelectedIndexChanged += cmbSortBy_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(488, 62);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(84, 25);
            label4.TabIndex = 7;
            label4.Text = "Sắp xếp:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(906, 21);
            cmbStatus.Margin = new Padding(4, 4, 4, 4);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(186, 33);
            cmbStatus.TabIndex = 6;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(800, 25);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(104, 25);
            label3.TabIndex = 5;
            label3.Text = "Trạng thái:";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(594, 21);
            cmbCategory.Margin = new Padding(4, 4, 4, 4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(186, 33);
            cmbCategory.TabIndex = 4;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(488, 25);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(103, 25);
            label2.TabIndex = 3;
            label2.Text = "Danh mục:";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.SteelBlue;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(362, 20);
            btnSearch.Margin = new Padding(4, 4, 4, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 38);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(106, 21);
            txtSearch.Margin = new Padding(4, 4, 4, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(249, 31);
            txtSearch.TabIndex = 1;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(12, 25);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(95, 25);
            label1.TabIndex = 0;
            label1.Text = "Tìm kiếm:";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.WhiteSmoke;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(btnExpiryReport);
            panel2.Controls.Add(btnLowStockReport);
            panel2.Controls.Add(btnAdjustStock);
            panel2.Controls.Add(btnImportStock);
            panel2.Controls.Add(btnViewDetail);
            panel2.Controls.Add(btnDelete);
            panel2.Controls.Add(btnEdit);
            panel2.Controls.Add(btnAdd);
            panel2.Location = new Point(15, 632);
            panel2.Margin = new Padding(4, 4, 4, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1124, 74);
            panel2.TabIndex = 2;
            // 
            // btnExpiryReport
            // 
            btnExpiryReport.BackColor = Color.IndianRed;
            btnExpiryReport.FlatStyle = FlatStyle.Flat;
            btnExpiryReport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExpiryReport.ForeColor = Color.White;
            btnExpiryReport.Location = new Point(1050, 12);
            btnExpiryReport.Margin = new Padding(4, 4, 4, 4);
            btnExpiryReport.Name = "btnExpiryReport";
            btnExpiryReport.Size = new Size(150, 44);
            btnExpiryReport.TabIndex = 7;
            btnExpiryReport.Text = "Báo cáo hạn";
            btnExpiryReport.UseVisualStyleBackColor = false;
            btnExpiryReport.Click += btnExpiryReport_Click;
            // 
            // btnLowStockReport
            // 
            btnLowStockReport.BackColor = Color.SlateBlue;
            btnLowStockReport.FlatStyle = FlatStyle.Flat;
            btnLowStockReport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLowStockReport.ForeColor = Color.White;
            btnLowStockReport.Location = new Point(888, 12);
            btnLowStockReport.Margin = new Padding(4, 4, 4, 4);
            btnLowStockReport.Name = "btnLowStockReport";
            btnLowStockReport.Size = new Size(150, 44);
            btnLowStockReport.TabIndex = 6;
            btnLowStockReport.Text = "Báo cáo tồn";
            btnLowStockReport.UseVisualStyleBackColor = false;
            btnLowStockReport.Click += btnLowStockReport_Click;
            // 
            // btnAdjustStock
            // 
            btnAdjustStock.BackColor = Color.Purple;
            btnAdjustStock.FlatStyle = FlatStyle.Flat;
            btnAdjustStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdjustStock.ForeColor = Color.White;
            btnAdjustStock.Location = new Point(725, 12);
            btnAdjustStock.Margin = new Padding(4, 4, 4, 4);
            btnAdjustStock.Name = "btnAdjustStock";
            btnAdjustStock.Size = new Size(150, 44);
            btnAdjustStock.TabIndex = 5;
            btnAdjustStock.Text = "Điều chỉnh kho";
            btnAdjustStock.UseVisualStyleBackColor = false;
            btnAdjustStock.Click += btnAdjustStock_Click;
            // 
            // btnImportStock
            // 
            btnImportStock.BackColor = Color.DarkOrange;
            btnImportStock.FlatStyle = FlatStyle.Flat;
            btnImportStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnImportStock.ForeColor = Color.White;
            btnImportStock.Location = new Point(588, 12);
            btnImportStock.Margin = new Padding(4, 4, 4, 4);
            btnImportStock.Name = "btnImportStock";
            btnImportStock.Size = new Size(125, 44);
            btnImportStock.TabIndex = 4;
            btnImportStock.Text = "Nhập kho";
            btnImportStock.UseVisualStyleBackColor = false;
            btnImportStock.Click += btnImportStock_Click;
            // 
            // btnViewDetail
            // 
            btnViewDetail.BackColor = Color.Teal;
            btnViewDetail.FlatStyle = FlatStyle.Flat;
            btnViewDetail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnViewDetail.ForeColor = Color.White;
            btnViewDetail.Location = new Point(425, 12);
            btnViewDetail.Margin = new Padding(4, 4, 4, 4);
            btnViewDetail.Name = "btnViewDetail";
            btnViewDetail.Size = new Size(150, 44);
            btnViewDetail.TabIndex = 3;
            btnViewDetail.Text = "Xem chi tiết";
            btnViewDetail.UseVisualStyleBackColor = false;
            btnViewDetail.Click += btnViewDetail_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Crimson;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(288, 12);
            btnDelete.Margin = new Padding(4, 4, 4, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(125, 44);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Xóa/K.phục";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.DodgerBlue;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(150, 12);
            btnEdit.Margin = new Padding(4, 4, 4, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(125, 44);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.ForestGreen;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(12, 12);
            btnAdd.Margin = new Padding(4, 4, 4, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(125, 44);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.WhiteSmoke;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(lblStatus);
            panel3.Controls.Add(btnNextPage);
            panel3.Controls.Add(lblPageInfo);
            panel3.Controls.Add(btnPrevPage);
            panel3.Location = new Point(15, 715);
            panel3.Margin = new Padding(4, 4, 4, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(1124, 62);
            panel3.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblStatus.Location = new Point(812, 19);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(93, 25);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Đang tải...";
            // 
            // btnNextPage
            // 
            btnNextPage.BackColor = Color.Gray;
            btnNextPage.FlatStyle = FlatStyle.Flat;
            btnNextPage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNextPage.ForeColor = Color.White;
            btnNextPage.Location = new Point(212, 12);
            btnNextPage.Margin = new Padding(4, 4, 4, 4);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(100, 38);
            btnNextPage.TabIndex = 2;
            btnNextPage.Text = "Sau";
            btnNextPage.UseVisualStyleBackColor = false;
            btnNextPage.Click += btnNextPage_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPageInfo.Location = new Point(125, 19);
            lblPageInfo.Margin = new Padding(4, 0, 4, 0);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(83, 28);
            lblPageInfo.TabIndex = 1;
            lblPageInfo.Text = "Trang 1";
            // 
            // btnPrevPage
            // 
            btnPrevPage.BackColor = Color.Gray;
            btnPrevPage.FlatStyle = FlatStyle.Flat;
            btnPrevPage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrevPage.ForeColor = Color.White;
            btnPrevPage.Location = new Point(12, 12);
            btnPrevPage.Margin = new Padding(4, 4, 4, 4);
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Size = new Size(100, 38);
            btnPrevPage.TabIndex = 0;
            btnPrevPage.Text = "Trước";
            btnPrevPage.UseVisualStyleBackColor = false;
            btnPrevPage.Click += btnPrevPage_Click;
            // 
            // frmMedicine
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1155, 792);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 4, 4, 4);
            MinimumSize = new Size(1170, 836);
            Name = "frmMedicine";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thuốc - Phòng khám";
            Load += frmMedicine_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbSortBy;
        private System.Windows.Forms.Button btnFilterLowStock;
        private System.Windows.Forms.Button btnFilterNearExpiry;
        private System.Windows.Forms.Button btnFilterExpired;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnExpiryReport;
        private System.Windows.Forms.Button btnLowStockReport;
        private System.Windows.Forms.Button btnAdjustStock;
        private System.Windows.Forms.Button btnImportStock;
        private System.Windows.Forms.Button btnViewDetail;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnNextPage;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Button btnPrevPage;
    }
}