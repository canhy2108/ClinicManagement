using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Business.Interfaces;

namespace ClinicManagement.UI
{
    public partial class frmPatient : Form
    {
        private readonly IPatientService _patientService;
        private readonly IAuthenticationService _authService;
        private List<PatientListDto> _patients = new();
        private int _currentUserId;
        private int _currentPage = 1;
        private const int _pageSize = 50;
        private string _searchKeyword = "";
        private string _genderFilter = "";
        private string _statusFilter = "";

        public frmPatient(IPatientService patientService, IAuthenticationService authService)
        {
            InitializeComponent();
            _patientService = patientService;
            _authService = authService;
            _currentUserId = GetCurrentUserId();
            SetupDataGridView();
            SetupComboBoxes();
        }

        private async void frmPatient_Load(object sender, EventArgs e)
        {
            await LoadPatientsAsync();
        }

        private void SetupDataGridView()
        {
            dgvPatients.AutoGenerateColumns = false;

            // Tạo các cột một cách riêng biệt thay vì dùng mảng
            var colCode = new DataGridViewTextBoxColumn
            {
                Name = "PatientCode",
                HeaderText = "Mã BN",
                DataPropertyName = "PatientCode",
                Width = 80
            };

            var colName = new DataGridViewTextBoxColumn
            {
                Name = "FullName",
                HeaderText = "Họ tên",
                DataPropertyName = "FullName",
                Width = 200
            };

            var colPhone = new DataGridViewTextBoxColumn
            {
                Name = "Phone",
                HeaderText = "Điện thoại",
                DataPropertyName = "Phone",
                Width = 120
            };

            var colBirth = new DataGridViewTextBoxColumn
            {
                Name = "DateOfBirth",
                HeaderText = "Ngày sinh",
                DataPropertyName = "DateOfBirth",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" },
                Width = 100
            };

            var colGender = new DataGridViewTextBoxColumn
            {
                Name = "Gender",
                HeaderText = "Giới tính",
                DataPropertyName = "Gender",
                Width = 80
            };

            var colExamCount = new DataGridViewTextBoxColumn
            {
                Name = "ExaminationCount",
                HeaderText = "Số lần khám",
                DataPropertyName = "ExaminationCount",
                Width = 100
            };

            var colLastVisit = new DataGridViewTextBoxColumn
            {
                Name = "LastVisit",
                HeaderText = "Lần khám cuối",
                DataPropertyName = "LastVisit",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" },
                Width = 120
            };

            var colActive = new DataGridViewCheckBoxColumn
            {
                Name = "IsActive",
                HeaderText = "Hoạt động",
                DataPropertyName = "IsActive",
                Width = 80
            };

            dgvPatients.Columns.Clear();
            dgvPatients.Columns.AddRange(new DataGridViewColumn[] {
                colCode, colName, colPhone, colBirth, colGender, colExamCount, colLastVisit, colActive
            });
        }

        private void SetupComboBoxes()
        {
            cboFilterGender.SelectedIndex = 0;
            cboFilterStatus.SelectedIndex = 0;
        }

        private int GetCurrentUserId()
        {
            // Trong thực tế, lấy từ authentication context
            // Ở đây tạm trả về 1 (admin)
            return 1;
        }



        private async Task LoadPatientsAsync()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                lblResult.Text = "Đang tải danh sách bệnh nhân...";

                var result = await _patientService.GetPatientsPagedAsync(
                    pageIndex: _currentPage,
                    pageSize: _pageSize,
                    searchKeyword: _searchKeyword,
                    gender: string.IsNullOrEmpty(_genderFilter) || _genderFilter == "Tất cả" ? null : _genderFilter,
                    isActive: string.IsNullOrEmpty(_statusFilter) || _statusFilter == "Tất cả"
                        ? null
                        : _statusFilter == "Hoạt động" ? true : false
                );

                if (result.IsSuccess)
                {
                    var (data, total) = result.Data;  // Destructuring tuple từ IPatientService

                    _patients = data ?? new List<PatientListDto>();
                    dgvPatients.DataSource = _patients;

                    int totalPages = total > 0 ? (int)Math.Ceiling((double)total / _pageSize) : 1;
                    lblResult.Text = $"Hiển thị {_patients.Count} / {total} bệnh nhân " +
                                     $"(Trang {_currentPage}/{totalPages})";
                }
                else
                {
                    ShowErrorMessage("Lỗi tải dữ liệu", result.Message ?? "Không thể tải danh sách bệnh nhân.");
                }
            }
            catch (Exception ex)
            {
                // Bắt mọi lỗi để form không đóng đột ngột
                ShowErrorMessage("Lỗi hệ thống",
                    $"Có lỗi xảy ra khi tải danh sách:\n{ex.Message}\n\nChi tiết:\n{ex.StackTrace}");
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            _searchKeyword = txtSearch.Text.Trim();
            _currentPage = 1;
            await LoadPatientsAsync();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch.PerformClick();
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra quyền
                if (!await CheckPermission("ManagePatients"))
                    return;

                using (var editForm = new frmPatientEdit())
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        var result = await _patientService.CreatePatientAsync(editForm.PatientDto, _currentUserId);
                        if (result.IsSuccess)
                        {
                            ShowSuccessMessage("Thêm bệnh nhân thành công");
                            await LoadPatientsAsync();
                        }
                        else
                        {
                            ShowErrorMessage("Lỗi thêm bệnh nhân", result.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Lỗi hệ thống", ex.Message);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!await CheckPermission("ManagePatients"))
                    return;

                var selectedPatient = GetSelectedPatient();
                if (selectedPatient == null)
                {
                    ShowWarningMessage("Vui lòng chọn bệnh nhân cần sửa");
                    return;
                }

                // Lấy thông tin chi tiết
                var detailResult = await _patientService.GetPatientByIdAsync(selectedPatient.PatientId);
                if (!detailResult.IsSuccess)
                {
                    ShowErrorMessage("Lỗi", detailResult.Message);
                    return;
                }

                using (var editForm = new frmPatientEdit(detailResult.Data))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        var updateDto = new PatientUpdateDto
                        {
                            PatientId = selectedPatient.PatientId,
                            FullName = editForm.PatientDto.FullName,
                            DateOfBirth = editForm.PatientDto.DateOfBirth,
                            Gender = editForm.PatientDto.Gender,
                            Address = editForm.PatientDto.Address,
                            Phone = editForm.PatientDto.Phone,
                            Email = editForm.PatientDto.Email,
                            BloodType = editForm.PatientDto.BloodType,
                            AllergyInfo = editForm.PatientDto.AllergyInfo,
                            MedicalHistory = editForm.PatientDto.MedicalHistory
                        };

                        var result = await _patientService.UpdatePatientAsync(selectedPatient.PatientId, updateDto, _currentUserId);
                        if (result.IsSuccess)
                        {
                            ShowSuccessMessage("Cập nhật bệnh nhân thành công");
                            await LoadPatientsAsync();
                        }
                        else
                        {
                            ShowErrorMessage("Lỗi cập nhật", result.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Lỗi hệ thống", ex.Message);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!await CheckPermission("ManagePatients"))
                    return;

                var selectedPatient = GetSelectedPatient();
                if (selectedPatient == null)
                {
                    ShowWarningMessage("Vui lòng chọn bệnh nhân cần xóa");
                    return;
                }

                if (MessageBox.Show(
                    $"Bạn có chắc chắn muốn {(selectedPatient.IsActive ? "ẩn" : "xóa")} bệnh nhân '{selectedPatient.FullName}'?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Result result;
                    if (selectedPatient.IsActive)
                    {
                        result = await _patientService.DeletePatientAsync(selectedPatient.PatientId, _currentUserId);
                    }
                    else
                    {
                        result = await _patientService.RestorePatientAsync(selectedPatient.PatientId, _currentUserId);
                    }

                    if (result.IsSuccess)
                    {
                        ShowSuccessMessage(result.Message ?? "Thao tác thành công");
                        await LoadPatientsAsync();
                    }
                    else
                    {
                        ShowErrorMessage("Lỗi thao tác", result.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Lỗi hệ thống", ex.Message);
            }
        }

        private async void btnViewDetail_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedPatient = GetSelectedPatient();
                if (selectedPatient == null)
                {
                    ShowWarningMessage("Vui lòng chọn bệnh nhân để xem chi tiết");
                    return;
                }

                var result = await _patientService.GetPatientByIdAsync(selectedPatient.PatientId);
                if (result.IsSuccess)
                {
                    // Hiển thị chi tiết trong messagebox hoặc form đơn giản
                    ShowPatientDetail(result.Data);
                }
                else
                {
                    ShowErrorMessage("Lỗi", result.Message);
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Lỗi hệ thống", ex.Message);
            }
        }

        private void ShowPatientDetail(PatientDetailDto patient)
        {
            string detail = $"MÃ BN: {patient.PatientCode}\n" +
                           $"HỌ TÊN: {patient.FullName}\n" +
                           $"NGÀY SINH: {patient.DateOfBirth:dd/MM/yyyy}\n" +
                           $"GIỚI TÍNH: {patient.Gender}\n" +
                           $"ĐIỆN THOẠI: {patient.Phone}\n" +
                           $"EMAIL: {patient.Email}\n" +
                           $"ĐỊA CHỈ: {patient.Address}\n" +
                           $"NHÓM MÁU: {patient.BloodType}\n" +
                           $"DỊ ỨNG/CKN: {patient.AllergyInfo}\n" +
                           $"TIỀN SỬ BỆNH: {patient.MedicalHistory}\n" +
                           $"NGÀY TẠO: {patient.CreatedAt:dd/MM/yyyy HH:mm}\n" +
                           $"SỐ LẦN KHÁM: {patient.TotalExaminations}\n" +
                           $"TỔNG CHI PHÍ: {patient.TotalSpent:N0} VNĐ";

            MessageBox.Show(detail, "Chi tiết bệnh nhân", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cboFilterGender.SelectedIndex = 0;
            cboFilterStatus.SelectedIndex = 0;
            _searchKeyword = "";
            _genderFilter = "";
            _statusFilter = "";
            _currentPage = 1;
            await LoadPatientsAsync();
        }

        private void cboFilterGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            _genderFilter = cboFilterGender.SelectedItem?.ToString() ?? "";
            if (!string.IsNullOrEmpty(_genderFilter) && _genderFilter != "Tất cả")
            {
                _currentPage = 1;
                _ = LoadPatientsAsync();
            }
        }

        private void cboFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _statusFilter = cboFilterStatus.SelectedItem?.ToString() ?? "";
            if (!string.IsNullOrEmpty(_statusFilter) && _statusFilter != "Tất cả")
            {
                _currentPage = 1;
                _ = LoadPatientsAsync();
            }
        }

        private void dgvPatients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnViewDetail.PerformClick();
            }
        }

        private PatientListDto GetSelectedPatient()
        {
            if (dgvPatients.SelectedRows.Count > 0)
            {
                return dgvPatients.SelectedRows[0].DataBoundItem as PatientListDto;
            }
            return null;
        }

        private async Task<bool> CheckPermission(string permission)
        {
            var result = await _authService.HasPermissionAsync(_currentUserId, permission);
            if (!result.IsSuccess || !result.Data)
            {
                ShowErrorMessage("Không có quyền", "Bạn không có quyền thực hiện thao tác này");
                return false;
            }
            return true;
        }

        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowWarningMessage(string message)
        {
            MessageBox.Show(message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowErrorMessage(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}