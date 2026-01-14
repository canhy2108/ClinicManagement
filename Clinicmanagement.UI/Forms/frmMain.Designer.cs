namespace ClinicManagement.UI
{
    partial class frmMain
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.btnQuanLyBenhNhan = new System.Windows.Forms.Button();
            this.btnQuanLyBacSi = new System.Windows.Forms.Button();
            this.btnQuanLyThuoc = new System.Windows.Forms.Button();
            this.btnLapPhieuKham = new System.Windows.Forms.Button();
            this.btnBaoCao = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Controls.Add(this.lblDate);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1000, 120);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(350, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(420, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ PHÒNG KHÁM";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblWelcome.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblWelcome.Location = new System.Drawing.Point(30, 40);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(180, 28);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Chào mừng bạn!";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDate.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblDate.Location = new System.Drawing.Point(30, 75);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(140, 25);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "Ngày: --/--/----";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.panelContent.Controls.Add(this.btnThoat);
            this.panelContent.Controls.Add(this.btnBaoCao);
            this.panelContent.Controls.Add(this.btnLapPhieuKham);
            this.panelContent.Controls.Add(this.btnQuanLyThuoc);
            this.panelContent.Controls.Add(this.btnQuanLyBacSi);
            this.panelContent.Controls.Add(this.btnQuanLyBenhNhan);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 120);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1000, 580);
            this.panelContent.TabIndex = 1;
            // 
            // btnQuanLyBenhNhan
            // 
            this.btnQuanLyBenhNhan.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnQuanLyBenhNhan.FlatAppearance.BorderSize = 0;
            this.btnQuanLyBenhNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuanLyBenhNhan.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnQuanLyBenhNhan.ForeColor = System.Drawing.Color.White;
            this.btnQuanLyBenhNhan.Location = new System.Drawing.Point(100, 80);
            this.btnQuanLyBenhNhan.Name = "btnQuanLyBenhNhan";
            this.btnQuanLyBenhNhan.Size = new System.Drawing.Size(350, 120);
            this.btnQuanLyBenhNhan.TabIndex = 0;
            this.btnQuanLyBenhNhan.Text = "QUẢN LÝ BỆNH NHÂN";
            this.btnQuanLyBenhNhan.UseVisualStyleBackColor = false;
            this.btnQuanLyBenhNhan.Click += new System.EventHandler(this.btnQuanLyBenhNhan_Click);
            // 
            // btnQuanLyBacSi
            // 
            this.btnQuanLyBacSi.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnQuanLyBacSi.FlatAppearance.BorderSize = 0;
            this.btnQuanLyBacSi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuanLyBacSi.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnQuanLyBacSi.ForeColor = System.Drawing.Color.White;
            this.btnQuanLyBacSi.Location = new System.Drawing.Point(550, 80);
            this.btnQuanLyBacSi.Name = "btnQuanLyBacSi";
            this.btnQuanLyBacSi.Size = new System.Drawing.Size(350, 120);
            this.btnQuanLyBacSi.TabIndex = 1;
            this.btnQuanLyBacSi.Text = "QUẢN LÝ BÁC SĨ";
            this.btnQuanLyBacSi.UseVisualStyleBackColor = false;
            this.btnQuanLyBacSi.Click += new System.EventHandler(this.btnQuanLyBacSi_Click);
            // 
            // btnQuanLyThuoc
            // 
            this.btnQuanLyThuoc.BackColor = System.Drawing.Color.FromArgb(255, 152, 0);
            this.btnQuanLyThuoc.FlatAppearance.BorderSize = 0;
            this.btnQuanLyThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuanLyThuoc.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnQuanLyThuoc.ForeColor = System.Drawing.Color.White;
            this.btnQuanLyThuoc.Location = new System.Drawing.Point(100, 240);
            this.btnQuanLyThuoc.Name = "btnQuanLyThuoc";
            this.btnQuanLyThuoc.Size = new System.Drawing.Size(350, 120);
            this.btnQuanLyThuoc.TabIndex = 2;
            this.btnQuanLyThuoc.Text = "QUẢN LÝ THUỐC";
            this.btnQuanLyThuoc.UseVisualStyleBackColor = false;
            this.btnQuanLyThuoc.Click += new System.EventHandler(this.btnQuanLyThuoc_Click);
            // 
            // btnLapPhieuKham
            // 
            this.btnLapPhieuKham.BackColor = System.Drawing.Color.FromArgb(156, 39, 176);
            this.btnLapPhieuKham.FlatAppearance.BorderSize = 0;
            this.btnLapPhieuKham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLapPhieuKham.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnLapPhieuKham.ForeColor = System.Drawing.Color.White;
            this.btnLapPhieuKham.Location = new System.Drawing.Point(550, 240);
            this.btnLapPhieuKham.Name = "btnLapPhieuKham";
            this.btnLapPhieuKham.Size = new System.Drawing.Size(350, 120);
            this.btnLapPhieuKham.TabIndex = 3;
            this.btnLapPhieuKham.Text = "LẬP PHIẾU KHÁM";
            this.btnLapPhieuKham.UseVisualStyleBackColor = false;
            this.btnLapPhieuKham.Click += new System.EventHandler(this.btnLapPhieuKham_Click);
            // 
            // btnBaoCao
            // 
            this.btnBaoCao.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnBaoCao.FlatAppearance.BorderSize = 0;
            this.btnBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaoCao.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnBaoCao.ForeColor = System.Drawing.Color.White;
            this.btnBaoCao.Location = new System.Drawing.Point(100, 400);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.Size = new System.Drawing.Size(350, 120);
            this.btnBaoCao.TabIndex = 4;
            this.btnBaoCao.Text = "BÁO CÁO";
            this.btnBaoCao.UseVisualStyleBackColor = false;
            this.btnBaoCao.Click += new System.EventHandler(this.btnBaoCao_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.btnThoat.FlatAppearance.BorderSize = 0;
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Location = new System.Drawing.Point(850, 500);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(120, 60);
            this.btnThoat.TabIndex = 5;
            this.btnThoat.Text = "THOÁT";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HỆ THỐNG QUẢN LÝ PHÒNG KHÁM";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Button btnQuanLyBenhNhan;
        private System.Windows.Forms.Button btnQuanLyBacSi;
        private System.Windows.Forms.Button btnQuanLyThuoc;
        private System.Windows.Forms.Button btnLapPhieuKham;
        private System.Windows.Forms.Button btnBaoCao;
        private System.Windows.Forms.Button btnThoat;
    }
}