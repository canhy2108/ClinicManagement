using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Business.Common;
using System.Globalization;

namespace ClinicManagement.UI.Forms
{
    public partial class frmDoctor : Form
    {
        private readonly IDoctorService _doctorService;
        private int _currentUserId;
        private DoctorFilterDto _currentFilter;
        private PagedResult<IEnumerable<DoctorListDto>>? _currentPage;

        public frmDoctor(IDoctorService doctorService, int currentUserId)
        {
            InitializeComponent();
            _doctorService = doctorService;
            _currentUserId = currentUserId;
            _currentFilter = new DoctorFilterDto();

            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Quản lý Bác sĩ";

            // Cấu hình DataGridView
            ConfigureDataGridView();

            // Load dữ liệu ban đầu
            LoadSpecialties();
            LoadStatistics();
            LoadDoctors();

            // Cấu hình phân trang
            ConfigurePagination();
        }

        public void SetCurrentUserId(int userId)
        {
            _currentUserId = userId;
        }

        private void ConfigureDataGridView()
        {
            // Cấu hình cột DataGridView
            dgvDoctors.AutoGenerateColumns = false;
            dgvDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoctors.MultiSelect = false;
            dgvDoctors.AllowUserToAddRows = false;
            dgvDoctors.AllowUserToDeleteRows = false;
            dgvDoctors.ReadOnly = true;
            dgvDoctors.RowHeadersVisible = false;

            // Thêm các cột - SỬA LỖI: Tạo từng cột riêng lẻ
            var columns = new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                {
                    Name = "DoctorCode",
                    HeaderText = "Mã BS",
                    DataPropertyName = "DoctorCode",
                    Width = 80
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "FullName",
                    HeaderText = "Họ tên",
                    DataPropertyName = "FullName",
                    Width = 200,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Specialty",
                    HeaderText = "Chuyên khoa",
                    DataPropertyName = "Specialty",
                    Width = 150
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "YearsOfExperience",
                    HeaderText = "Năm KN",
                    DataPropertyName = "YearsOfExperience",
                    Width = 70
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Phone",
                    HeaderText = "Số ĐT",
                    DataPropertyName = "Phone",
                    Width = 100
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Email",
                    HeaderText = "Email",
                    DataPropertyName = "Email",
                    Width = 150
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "ExaminationCount",
                    HeaderText = "Số lượt khám",
                    DataPropertyName = "ExaminationCount",
                    Width = 100
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "StatusText",
                    HeaderText = "Trạng thái",
                    DataPropertyName = "StatusText",
                    Width = 100
                },
                new DataGridViewCheckBoxColumn
                {
                    Name = "IsActive",
                    HeaderText = "Hoạt động",
                    DataPropertyName = "IsActive",
                    Width = 80,
                    ReadOnly = true
                }
            };

            dgvDoctors.Columns.Clear();
            dgvDoctors.Columns.AddRange(columns);
        }

        private async void LoadSpecialties()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                var result = await _doctorService.GetSpecialtyStatisticsAsync();
                if (result.IsSuccess)
                {
                    cmbSpecialty.Items.Clear();
                    cmbSpecialty.Items.Add("Tất cả chuyên khoa");

                    foreach (var specialty in result.Data.Keys.OrderBy(s => s))
                    {
                        cmbSpecialty.Items.Add(specialty);
                    }

                    cmbSpecialty.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách chuyên khoa: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private async void LoadStatistics()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                var result = await _doctorService.GetDoctorStatisticsAsync();
                if (result.IsSuccess)
                {
                    var stats = result.Data;

                    lblTotalDoctorsValue.Text = stats.TotalDoctors.ToString("N0");
                    lblActiveDoctorsValue.Text = stats.ActiveDoctors.ToString("N0");
                    lblTotalExaminationsValue.Text = stats.TotalExaminations.ToString("N0");
                    lblTotalRevenueValue.Text = stats.TotalRevenue.ToString("C0", CultureInfo.GetCultureInfo("vi-VN"));
                    lblAvgExperienceValue.Text = $"{stats.AverageExperienceYears} năm";
                }
            }
            catch (Exception ex)
            {
                // Không hiển thị lỗi cho thống kê
                Console.WriteLine($"Lỗi thống kê: {ex.Message}");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private async void LoadDoctors()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                dgvDoctors.DataSource = null;

                // SỬA LỖI: GetDoctorsPagedAsync trả về Result<PagedResult<...>>
                var result = await _doctorService.GetDoctorsPagedAsync(_currentFilter);
                if (result.IsSuccess)
                {
                    _currentPage = (PagedResult<IEnumerable<DoctorListDto>>?)result.Data; // result.Data là PagedResult<IEnumerable<DoctorListDto>>

                    // SỬA LỖI: Sử dụng đúng property (có thể là Data hoặc Items)
                    if (_currentPage != null)
                    {
                        // Kiểm tra cấu trúc thực tế của PagedResult
                        var data = GetPagedData(_currentPage);
                        dgvDoctors.DataSource = data?.ToList() ?? new List<DoctorListDto>();
                        UpdatePaginationInfo();
                    }
                }
                else
                {
                    MessageBox.Show($"Lỗi khi tải danh sách bác sĩ: {result.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // Helper method để lấy dữ liệu từ PagedResult
        private IEnumerable<DoctorListDto>? GetPagedData(PagedResult<IEnumerable<DoctorListDto>> pagedResult)
        {
            // Kiểm tra property nào tồn tại trong PagedResult
            if (pagedResult == null) return null;

            // Thử các property có thể có
            var type = pagedResult.GetType();

            // Nếu có property Data
            var dataProperty = type.GetProperty("Data");
            if (dataProperty != null)
            {
                return dataProperty.GetValue(pagedResult) as IEnumerable<DoctorListDto>;
            }

            // Nếu có property Items
            var itemsProperty = type.GetProperty("Items");
            if (itemsProperty != null)
            {
                return itemsProperty.GetValue(pagedResult) as IEnumerable<DoctorListDto>;
            }

            // Nếu không có property nào, trả về null
            return null;
        }

        private void ConfigurePagination()
        {
            txtPageSize.Text = _currentFilter.PageSize.ToString();
            cmbPageSize.SelectedItem = _currentFilter.PageSize.ToString();

            // Sự kiện cho các nút phân trang
            btnFirstPage.Click += (s, e) => GoToPage(1);
            btnPrevPage.Click += (s, e) => GoToPage(_currentFilter.PageIndex - 1);
            btnNextPage.Click += (s, e) => GoToPage(_currentFilter.PageIndex + 1);
            btnLastPage.Click += (s, e) => GoToPage(GetTotalPages());

            txtPageNumber.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    if (int.TryParse(txtPageNumber.Text, out int pageNumber))
                    {
                        GoToPage(pageNumber);
                    }
                }
            };
        }

        private void UpdatePaginationInfo()
        {
            if (_currentPage == null) return;

            txtPageNumber.Text = _currentFilter.PageIndex.ToString();
            lblPageInfo.Text = $"Trang {_currentFilter.PageIndex} / {GetTotalPages()}";

            // Lấy TotalCount từ PagedResult
            int totalCount = 0;
            var type = _currentPage.GetType();
            var totalCountProperty = type.GetProperty("TotalCount");
            if (totalCountProperty != null)
            {
                totalCount = (int)(totalCountProperty.GetValue(_currentPage) ?? 0);
            }

            lblTotalRecords.Text = $"Tổng số: {totalCount:N0} bác sĩ";

            // Cập nhật trạng thái nút
            btnFirstPage.Enabled = _currentFilter.PageIndex > 1;
            btnPrevPage.Enabled = _currentFilter.PageIndex > 1;
            btnNextPage.Enabled = _currentFilter.PageIndex < GetTotalPages();
            btnLastPage.Enabled = _currentFilter.PageIndex < GetTotalPages();
        }

        private int GetTotalPages()
        {
            if (_currentPage == null || _currentFilter.PageSize <= 0)
                return 1;

            // Lấy TotalCount từ PagedResult
            int totalCount = 0;
            var type = _currentPage.GetType();
            var totalCountProperty = type.GetProperty("TotalCount");
            if (totalCountProperty != null)
            {
                totalCount = (int)(totalCountProperty.GetValue(_currentPage) ?? 0);
            }

            return (int)Math.Ceiling(totalCount / (double)_currentFilter.PageSize);
        }

        private void GoToPage(int pageNumber)
        {
            if (pageNumber < 1) pageNumber = 1;

            int totalPages = GetTotalPages();
            if (pageNumber > totalPages) pageNumber = totalPages;

            if (pageNumber != _currentFilter.PageIndex)
            {
                _currentFilter.PageIndex = pageNumber;
                LoadDoctors();
            }
        }

        private void UpdateFilter()
        {
            _currentFilter.SearchKeyword = txtSearch.Text.Trim();
            _currentFilter.Specialty = cmbSpecialty.SelectedIndex > 0 ? cmbSpecialty.Text : null;

            if (chkFilterActive.Checked)
                _currentFilter.IsActive = cmbStatus.SelectedIndex switch
                {
                    1 => true,  // Đang hoạt động
                    2 => false, // Ngừng hoạt động
                    _ => (bool?)null // Tất cả
                };
            else
                _currentFilter.IsActive = null;

            // Reset về trang đầu
            _currentFilter.PageIndex = 1;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            UpdateFilter();
            LoadDoctors();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbSpecialty.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            chkFilterActive.Checked = false;

            UpdateFilter();
            LoadDoctors();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            OpenDoctorEditForm(null);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một bác sĩ để chỉnh sửa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var doctor = dgvDoctors.SelectedRows[0].DataBoundItem as DoctorListDto;
            if (doctor != null)
            {
                OpenDoctorEditForm(doctor.DoctorId);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một bác sĩ để xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var doctor = dgvDoctors.SelectedRows[0].DataBoundItem as DoctorListDto;
            if (doctor != null)
            {
                DeleteDoctor(doctor.DoctorId, doctor.FullName);
            }
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một bác sĩ để xem chi tiết.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var doctor = dgvDoctors.SelectedRows[0].DataBoundItem as DoctorListDto;
            if (doctor != null)
            {
                // Tạo form chi tiết đơn giản
                ShowDoctorDetails(doctor.DoctorId);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDoctors();
            LoadStatistics();
        }

        private async void DeleteDoctor(int doctorId, string doctorName)
        {
            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa bác sĩ '{doctorName}'?\n\n" +
                "Lưu ý: Bác sĩ đã có lịch sử khám sẽ không thể xóa hoàn toàn, chỉ có thể ẩn.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;

                    var result = await _doctorService.DeleteDoctorAsync(doctorId, _currentUserId);
                    if (result.IsSuccess)
                    {
                        MessageBox.Show("Xóa bác sĩ thành công!",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadDoctors();
                        LoadStatistics();
                    }
                    else
                    {
                        MessageBox.Show($"Lỗi: {result.Message}",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}",
                        "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private void OpenDoctorEditForm(int? doctorId)
        {
            using (var form = new frmDoctorEdit(_doctorService, _currentUserId, doctorId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadDoctors();
                    LoadStatistics();
                }
            }
        }

        private async void ShowDoctorDetails(int doctorId)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                var result = await _doctorService.GetDoctorByIdAsync(doctorId);
                if (result.IsSuccess)
                {
                    var doctor = result.Data;

                    // Hiển thị thông tin trong MessageBox đơn giản
                    var details = new StringBuilder();
                    details.AppendLine($"Mã BS: {doctor.DoctorCode}");
                    details.AppendLine($"Họ tên: {doctor.FullName}");
                    details.AppendLine($"Chuyên khoa: {doctor.Specialty}");
                    details.AppendLine($"Số chứng chỉ: {doctor.LicenseNumber}");
                    details.AppendLine($"Kinh nghiệm: {doctor.YearsOfExperience} năm");
                    details.AppendLine($"Số ĐT: {doctor.Phone}");
                    details.AppendLine($"Email: {doctor.Email}");
                    details.AppendLine($"Địa chỉ: {doctor.Address}");
                    details.AppendLine($"Trạng thái: {(doctor.IsActive ? "Đang hoạt động" : "Ngừng hoạt động")}");
                    details.AppendLine($"Tổng lượt khám: {doctor.TotalExaminations:N0}");
                    details.AppendLine($"Doanh thu: {doctor.TotalRevenue.ToString("C0", CultureInfo.GetCultureInfo("vi-VN"))}");

                    MessageBox.Show(details.ToString(),
                        $"Chi tiết bác sĩ: {doctor.FullName}",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Không thể tải thông tin chi tiết: {result.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}",
                    "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void dgvDoctors_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var doctor = dgvDoctors.Rows[e.RowIndex].DataBoundItem as DoctorListDto;
                if (doctor != null)
                {
                    ShowDoctorDetails(doctor.DoctorId);
                }
            }
        }

        private void dgvDoctors_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && dgvDoctors.SelectedRows.Count > 0)
            {
                var doctor = dgvDoctors.SelectedRows[0].DataBoundItem as DoctorListDto;
                if (doctor != null)
                {
                    OpenDoctorEditForm(doctor.DoctorId);
                    e.Handled = true;
                }
            }
            else if (e.KeyCode == Keys.Delete && dgvDoctors.SelectedRows.Count > 0)
            {
                var doctor = dgvDoctors.SelectedRows[0].DataBoundItem as DoctorListDto;
                if (doctor != null)
                {
                    DeleteDoctor(doctor.DoctorId, doctor.FullName);
                    e.Handled = true;
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }

        private async void ExportToExcel()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                var result = await _doctorService.ExportDoctorsToExcelAsync(_currentFilter);
                if (result.IsSuccess)
                {
                    using (var saveDialog = new SaveFileDialog())
                    {
                        saveDialog.Filter = "Excel Files|*.xlsx|CSV Files|*.csv|All Files|*.*";
                        saveDialog.FileName = $"Doctors_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        saveDialog.DefaultExt = ".xlsx";

                        if (saveDialog.ShowDialog() == DialogResult.OK)
                        {
                            System.IO.File.WriteAllBytes(saveDialog.FileName, result.Data);
                            MessageBox.Show("Xuất file thành công!",
                                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Mở file sau khi xuất
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = saveDialog.FileName,
                                UseShellExecute = true
                            });
                        }
                    }
                }
                else
                {
                    MessageBox.Show($"Lỗi khi xuất file: {result.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}",
                    "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void cmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cmbPageSize.Text, out int pageSize) && pageSize > 0)
            {
                _currentFilter.PageSize = pageSize;
                _currentFilter.PageIndex = 1;
                LoadDoctors();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintDoctorsList();
        }

        private void PrintDoctorsList()
        {
            MessageBox.Show("Chức năng in đang được phát triển.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void frmDoctor_Load(object sender, EventArgs e)
        {
            // Có thể thêm các cài đặt khởi tạo khác ở đây
        }
    }
}