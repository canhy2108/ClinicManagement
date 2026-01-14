using ClinicManagement.Business.Common;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Business.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ClinicManagement.UI.Forms
{
    public partial class frmExamination : Form
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly int _currentUserId;

        private int _currentPage = 1;
        private int _totalPages = 1;

        public frmExamination(IServiceScopeFactory scopeFactory, int currentUserId)
        {
            _scopeFactory = scopeFactory;
            _currentUserId = currentUserId;
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            try
            {
                Text = "Quản lý Phiếu Khám";
                WindowState = FormWindowState.Maximized;
                StartPosition = FormStartPosition.CenterScreen;

                // Thiết lập combobox phân trang
                cboPageSize.Items.AddRange(new object[] { "10", "20", "50", "100" });
                cboPageSize.SelectedIndex = 1; // Mặc định 20 dòng/trang

                // Tải dữ liệu ban đầu
                LoadExaminations();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo form:\n{ex.Message}", "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void LoadExaminations()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Đang tải dữ liệu...";

                string patientKeyword = txtPatientName.Text.Trim();
                string doctorKeyword = txtDoctorName.Text.Trim();
                DateTime? fromDate = dtpFromDate.Checked ? dtpFromDate.Value.Date : null;
                DateTime? toDate = dtpToDate.Checked ? dtpToDate.Value.Date : null;

                using var scope = _scopeFactory.CreateScope();
                var examinationService = scope.ServiceProvider.GetRequiredService<IExaminationService>();

                var result = await examinationService.GetExaminationsPagedWithDtoAsync(
                    pageIndex: _currentPage,
                    pageSize: int.Parse(cboPageSize.SelectedItem?.ToString() ?? "20"),
                    patientKeyword: patientKeyword,
                    doctorKeyword: doctorKeyword,
                    fromDate: fromDate,
                    toDate: toDate,
                    orderBy: e => e.ExaminationDate,
                    ascending: false
                );

                if (result.IsSuccess)
                {
                    dgvExaminations.DataSource = result.Data;  // result.Data là List<ExaminationListDto>

                    int pageSize = int.Parse(cboPageSize.SelectedItem?.ToString() ?? "20");
                    _totalPages = (int)Math.Ceiling((double)result.TotalCount / pageSize);

                    lblPageInfo.Text = $"Trang {_currentPage}/{_totalPages} ({result.TotalCount} phiếu)";
                    lblStatus.Text = "Sẵn sàng";
                }
                else
                {
                    MessageBox.Show(result.Message ?? "Không tải được dữ liệu!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    lblStatus.Text = "Lỗi tải dữ liệu";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách phiếu khám:\n{ex.Message}", "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi hệ thống";
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // Tìm kiếm
        private void btnSearch_Click(object sender, EventArgs e)
        {
            _currentPage = 1;
            LoadExaminations();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtPatientName.Clear();
            txtDoctorName.Clear();
            dtpFromDate.Checked = false;
            dtpToDate.Checked = false;
            _currentPage = 1;
            LoadExaminations();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadExaminations();
        }

        // Phân trang
        private void btnFirstPage_Click(object sender, EventArgs e)
        {
            _currentPage = 1;
            LoadExaminations();
        }

        private void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                LoadExaminations();
            }
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                LoadExaminations();
            }
        }

        private void btnLastPage_Click(object sender, EventArgs e)
        {
            _currentPage = _totalPages;
            LoadExaminations();
        }

        private void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentPage = 1;
            LoadExaminations();
        }

        // Nhấn Enter để tìm kiếm
        private void TxtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.Handled = true;
            }
        }

        // Double click để xem chi tiết
        private void dgvExaminations_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnView_Click(sender, e);
            }
        }

        // ── CÁC CHỨC NĂNG CHÍNH ──

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var scope = _scopeFactory.CreateScope();  // Tạo scope mới từ factory
            using var detailScope = scope.ServiceProvider.CreateScope();  // Scope con cho form detail
            var form = new frmExaminationDetail(detailScope.ServiceProvider, _currentUserId, null);

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadExaminations();  // Reload dùng scope mới nếu cần
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!HasSelectedRow(out var selected))
                return;

            using var scope = _scopeFactory.CreateScope();
            using var form = new frmExaminationDetail(
                scope.ServiceProvider,
                _currentUserId,
                examinationId: selected.ExaminationId
            );

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadExaminations();
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (!HasSelectedRow(out var selected))
                return;

            using var scope = _scopeFactory.CreateScope();
            using var form = new frmExaminationDetail(
                scope.ServiceProvider,
                _currentUserId,
                examinationId: selected.ExaminationId
            )
            {
                ReadOnlyMode = true
            };

            form.ShowDialog(); // Chỉ xem → không cần reload
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!HasSelectedRow(out var selected))
                return;

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa phiếu khám {selected.ExaminationCode}?\n" +
                "Hành động này không thể hoàn tác!",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Đang xóa phiếu khám...";

                using var scope = _scopeFactory.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<IExaminationService>();

                var result = await service.DeleteExaminationAsync(selected.ExaminationId, _currentUserId);

                if (result.IsSuccess)
                {
                    MessageBox.Show("Xóa phiếu khám thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadExaminations();
                }
                else
                {
                    MessageBox.Show($"Không thể xóa: {result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa phiếu khám:\n{ex.Message}", "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                lblStatus.Text = "Sẵn sàng";
            }
        }

        // Hàm tiện ích kiểm tra có dòng được chọn không
        private bool HasSelectedRow(out ExaminationListDto? selected)
        {
            selected = null;

            if (dgvExaminations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một phiếu khám!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            selected = dgvExaminations.SelectedRows[0].DataBoundItem as ExaminationListDto;
            if (selected == null)
            {
                MessageBox.Show("Dữ liệu dòng được chọn không hợp lệ!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        // Menu
        private void menuClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Phần mềm Quản lý Phòng khám\nPhiên bản 1.0\n© 2025-2026", "Giới thiệu",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}