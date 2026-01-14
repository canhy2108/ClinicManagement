using System.Windows.Forms.DataVisualization;

namespace ClinicManagement.UI.Forms
{
    partial class frmDashboard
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

        private void InitializeComponent()
        {
            chartLượtKham = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblLượtKham = new Label();
            lblDoanhThu = new Label();
            lblBenhNhanMoi = new Label();
            lblThuocSapHet = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)chartLượtKham).BeginInit();
            SuspendLayout();
            // 
            // chartLượtKham
            // 
            chartLượtKham.Location = new Point(43, 333);
            chartLượtKham.Margin = new Padding(4, 5, 4, 5);
            chartLượtKham.Name = "chartLượtKham";
            chartLượtKham.Size = new Size(1210, 500);
            chartLượtKham.TabIndex = 0;
            chartLượtKham.Text = "chart1";
            // 
            // lblLượtKham
            // 
            lblLượtKham.AutoSize = true;
            lblLượtKham.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            lblLượtKham.ForeColor = Color.Blue;
            lblLượtKham.Location = new Point(114, 83);
            lblLượtKham.Margin = new Padding(4, 0, 4, 0);
            lblLượtKham.Name = "lblLượtKham";
            lblLượtKham.Size = new Size(112, 39);
            lblLượtKham.TabIndex = 1;
            lblLượtKham.Text = "0 lượt";
            // 
            // lblDoanhThu
            // 
            lblDoanhThu.AutoSize = true;
            lblDoanhThu.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            lblDoanhThu.ForeColor = Color.Green;
            lblDoanhThu.Location = new Point(400, 83);
            lblDoanhThu.Margin = new Padding(4, 0, 4, 0);
            lblDoanhThu.Name = "lblDoanhThu";
            lblDoanhThu.Size = new Size(66, 39);
            lblDoanhThu.TabIndex = 2;
            lblDoanhThu.Text = "0 ₫";
            // 
            // lblBenhNhanMoi
            // 
            lblBenhNhanMoi.AutoSize = true;
            lblBenhNhanMoi.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            lblBenhNhanMoi.ForeColor = Color.Orange;
            lblBenhNhanMoi.Location = new Point(743, 83);
            lblBenhNhanMoi.Margin = new Padding(4, 0, 4, 0);
            lblBenhNhanMoi.Name = "lblBenhNhanMoi";
            lblBenhNhanMoi.Size = new Size(139, 39);
            lblBenhNhanMoi.TabIndex = 3;
            lblBenhNhanMoi.Text = "0 người";
            // 
            // lblThuocSapHet
            // 
            lblThuocSapHet.AutoSize = true;
            lblThuocSapHet.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            lblThuocSapHet.ForeColor = Color.Red;
            lblThuocSapHet.Location = new Point(1029, 83);
            lblThuocSapHet.Margin = new Padding(4, 0, 4, 0);
            lblThuocSapHet.Name = "lblThuocSapHet";
            lblThuocSapHet.Size = new Size(105, 39);
            lblThuocSapHet.TabIndex = 4;
            lblThuocSapHet.Text = "0 loại";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F);
            label1.Location = new Point(114, 33);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(228, 29);
            label1.TabIndex = 5;
            label1.Text = "Lượt khám hôm nay";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 12F);
            label2.Location = new Point(400, 33);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(223, 29);
            label2.TabIndex = 6;
            label2.Text = "Doanh thu hôm nay";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 12F);
            label3.Location = new Point(743, 33);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(173, 29);
            label3.TabIndex = 7;
            label3.Text = "Bệnh nhân mới";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 12F);
            label4.Location = new Point(1029, 33);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(224, 29);
            label4.TabIndex = 8;
            label4.Text = "Thuốc sắp hết hàng";
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1291, 917);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblThuocSapHet);
            Controls.Add(lblBenhNhanMoi);
            Controls.Add(lblDoanhThu);
            Controls.Add(lblLượtKham);
            Controls.Add(chartLượtKham);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "frmDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard - Phòng khám";
            Load += frmDashboard_Load;
            ((System.ComponentModel.ISupportInitialize)chartLượtKham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.DataVisualization.Charting.Chart chartLượtKham;
        private System.Windows.Forms.Label lblLượtKham;
        private System.Windows.Forms.Label lblDoanhThu;
        private System.Windows.Forms.Label lblBenhNhanMoi;
        private System.Windows.Forms.Label lblThuocSapHet;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}