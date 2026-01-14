using ClinicManagement.Business.Common;
using ClinicManagement.Business.Interfaces;
using System.Windows.Forms;

namespace ClinicManagement.UI
{
    public partial class frmLogin : Form
    {
        private readonly IAuthenticationService _authService;
        public AuthenticatedUserDto? CurrentUser { get; private set; }

        public frmLogin(IAuthenticationService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            lblStatus.Text = "Đang đăng nhập...";
            lblStatus.Visible = true;

            var result = await _authService.LoginAsync(txtUsername.Text.Trim(), txtPassword.Text.Trim());

            if (result.IsSuccess && result.Data != null)
            {
                CurrentUser = result.Data;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(result.Message ?? "Đăng nhập thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnLogin.Enabled = true;
            lblStatus.Visible = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }
    }
}