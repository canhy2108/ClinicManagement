using System;
using System.Windows.Forms;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.UI.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicManagement.UI
{
    public partial class frmMain : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private AuthenticatedUserDto? _currentUser;

        public frmMain(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        public void SetCurrentUser(AuthenticatedUserDto user)
        {
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            lblWelcome.Text = $"Chào mừng: {user.FullName} ({user.RoleName})";
            lblDate.Text = $"Ngày: {DateTime.Now:dd/MM/yyyy}";
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Có thể thêm logic load dashboard ở đây sau này
        }

        private void btnQuanLyBenhNhan_Click(object sender, EventArgs e)
        {
            var frm = _serviceProvider.GetRequiredService<frmPatient>();
            frm.ShowDialog();
        }

        private void btnQuanLyBacSi_Click(object sender, EventArgs e)
        {
            // Lấy service thủ công nếu cần, nhưng tạo form bằng new + truyền tham số
            var doctorService = _serviceProvider.GetRequiredService<IDoctorService>();

            var frm = new frmDoctor(doctorService, _currentUser.UserId);  // Truyền int thủ công
            frm.ShowDialog();
        }

        private void btnQuanLyThuoc_Click(object sender, EventArgs e)
        {
            var frm = _serviceProvider.GetRequiredService<frmMedicine>();
            frm.ShowDialog();
        }

        private void btnLapPhieuKham_Click(object sender, EventArgs e)
        {
            // Lấy IServiceScopeFactory từ DI
            var scopeFactory = _serviceProvider.GetRequiredService<IServiceScopeFactory>();

            // Tạo form bằng new + truyền tham số thủ công
            var frm = new frmExamination(scopeFactory, _currentUser.UserId);

            frm.ShowDialog();
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng báo cáo đang được phát triển...",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}