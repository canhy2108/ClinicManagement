using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ClinicManagement.UI.Forms
{
    public partial class frmDashboard : Form
    {
        public frmDashboard()
        {
            InitializeComponent();
        }

        private async void frmDashboard_Load(object sender, EventArgs e)
        {
            await LoadData();
        }

        private async Task LoadData()
        {
            lblLượtKham.Text = "Đang tải...";
            lblDoanhThu.Text = "Đang tải...";
            lblBenhNhanMoi.Text = "Đang tải...";
            lblThuocSapHet.Text = "Đang tải...";

            // Ở đây bạn sẽ gọi BLL để lấy dữ liệu thực tế
            // Ví dụ tạm thời dùng số giả để demo
            await Task.Delay(500); // Giả lập chờ tải dữ liệu

            // Dữ liệu mẫu
            lblLượtKham.Text = "25 lượt";
            lblDoanhThu.Text = "4.500.000 ₫";
            lblBenhNhanMoi.Text = "8 người";
            lblThuocSapHet.Text = "12 loại";

            // Biểu đồ lượt khám 7 ngày gần nhất
            LoadChart();
        }

        private void LoadChart()
        {
            chartLượtKham.Series.Clear();
            chartLượtKham.ChartAreas.Clear();
            chartLượtKham.Titles.Clear();

            // Thêm tiêu đề
            chartLượtKham.Titles.Add("Lượt khám 7 ngày gần nhất");
            chartLượtKham.Titles[0].Font = new Font("Tahoma", 14, FontStyle.Bold);

            // Thêm khu vực biểu đồ
            ChartArea chartArea = new ChartArea();
            chartLượtKham.ChartAreas.Add(chartArea);

            // Tạo series
            Series series = new Series("Lượt khám");
            series.ChartType = SeriesChartType.Column; // Cột
            series.Color = Color.SkyBlue;
            series.IsValueShownAsLabel = true; // Hiển thị số trên cột

            // Dữ liệu mẫu 7 ngày
            string[] days = { "18/12", "19/12", "20/12", "21/12", "22/12", "23/12", "24/12" };
            int[] values = { 15, 18, 22, 20, 28, 25, 25 };

            for (int i = 0; i < days.Length; i++)
            {
                series.Points.AddXY(days[i], values[i]);
            }

            chartLượtKham.Series.Add(series);
        }
    }
}