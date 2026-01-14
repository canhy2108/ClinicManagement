using ClinicManagement.Business.DTOs;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagement.UI.Forms
{
    public partial class frmDoctorEdit : Form
    {
        private readonly IDoctorService _doctorService;
        private readonly int _currentUserId;
        private int? _doctorId;
        private bool _isEditMode;

        // Properties for data binding
        public DoctorDetailDto Doctor { get; private set; }

        public frmDoctorEdit(IDoctorService doctorService, int currentUserId, int? doctorId = null)
        {
            InitializeComponent();
            _doctorService = doctorService;
            _currentUserId = currentUserId;
            _doctorId = doctorId;
            _isEditMode = doctorId.HasValue;

            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = _isEditMode ? "Chỉnh sửa Bác sĩ" : "Thêm Bác sĩ mới";
            btnSave.Text = _isEditMode ? "Cập nhật" : "Lưu";

            LoadSpecialties();
            LoadGenders();

            if (_isEditMode)
            {
                LoadDoctorData();
            }
        }

        private async void LoadDoctorData()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                var result = await _doctorService.GetDoctorByIdAsync(_doctorId.Value);
                if (result.IsSuccess)
                {
                    Doctor = result.Data;
                    BindDataToControls();
                }
                else
                {
                    MessageBox.Show($"Không thể tải dữ liệu bác sĩ: {result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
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

        private void BindDataToControls()
        {
            if (Doctor == null) return;

            txtDoctorCode.Text = Doctor.DoctorCode;
            txtFullName.Text = Doctor.FullName;
            cmbSpecialty.Text = Doctor.Specialty;
            txtLicenseNumber.Text = Doctor.LicenseNumber;
            numYearsOfExperience.Value = Doctor.YearsOfExperience;
            txtDegree.Text = Doctor.Degree;
            txtQualification.Text = Doctor.Qualification;
            txtPhone.Text = Doctor.Phone;
            txtEmail.Text = Doctor.Email;
            txtAddress.Text = Doctor.Address;
            dtpDateOfBirth.Value = Doctor.DateOfBirth ?? DateTime.Now.AddYears(-30);
            cmbGender.Text = Doctor.Gender;
            txtIdentityNumber.Text = Doctor.IdentityNumber;
            txtNotes.Text = Doctor.Notes;
            chkIsActive.Checked = Doctor.IsActive;

            lblCreatedInfo.Text = $"Tạo bởi: {Doctor.CreatedBy} - {Doctor.CreatedAt:dd/MM/yyyy HH:mm}";
            if (Doctor.UpdatedAt.HasValue)
            {
                lblUpdatedInfo.Text = $"Cập nhật bởi: {Doctor.UpdatedBy} - {Doctor.UpdatedAt:dd/MM/yyyy HH:mm}";
                lblUpdatedInfo.Visible = true;
            }
        }

        private void LoadSpecialties()
        {
            // This should come from configuration or database
            var specialties = new List<string>
            {
                "Nội khoa",
                "Ngoại khoa",
                "Sản phụ khoa",
                "Nhi khoa",
                "Da liễu",
                "Tai Mũi Họng",
                "Răng Hàm Mặt",
                "Mắt",
                "Thần kinh",
                "Tim mạch",
                "Tiêu hóa",
                "Nội tiết",
                "Cơ xương khớp",
                "Ung bướu",
                "Chấn thương chỉnh hình",
                "Vật lý trị liệu",
                "Tâm thần",
                "Dị ứng"
            };

            cmbSpecialty.Items.Clear();
            cmbSpecialty.Items.AddRange(specialties.ToArray());
        }

        private void LoadGenders()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.AddRange(new string[] { "Nam", "Nữ", "Khác" });
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                Cursor = Cursors.WaitCursor;

                if (_isEditMode)
                {
                    await UpdateDoctor();
                }
                else
                {
                    await CreateDoctor();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private async Task CreateDoctor()
        {
            var dto = GetDoctorCreateDto();

            var result = await _doctorService.CreateDoctorAsync(dto, _currentUserId);
            if (result.IsSuccess)
            {
                Doctor = result.Data;
                MessageBox.Show("Tạo bác sĩ thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show($"Lỗi: {result.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateDoctor()
        {
            var dto = GetDoctorUpdateDto();

            var result = await _doctorService.UpdateDoctorAsync(dto, _currentUserId);
            if (result.IsSuccess)
            {
                Doctor = result.Data;
                MessageBox.Show("Cập nhật bác sĩ thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show($"Lỗi: {result.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DoctorCreateDto GetDoctorCreateDto()
        {
            return new DoctorCreateDto
            {
                FullName = txtFullName.Text.Trim(),
                Specialty = cmbSpecialty.Text.Trim(),
                LicenseNumber = txtLicenseNumber.Text.Trim(),
                YearsOfExperience = (int)numYearsOfExperience.Value,
                Degree = txtDegree.Text.Trim(),
                Qualification = txtQualification.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                DateOfBirth = dtpDateOfBirth.Value,
                Gender = cmbGender.Text,
                IdentityNumber = txtIdentityNumber.Text.Trim(),
                Notes = txtNotes.Text.Trim(),
                IsActive = chkIsActive.Checked
            };
        }

        private DoctorUpdateDto GetDoctorUpdateDto()
        {
            var dto = new DoctorUpdateDto
            {
                DoctorId = _doctorId.Value,
                FullName = txtFullName.Text.Trim(),
                Specialty = cmbSpecialty.Text.Trim(),
                LicenseNumber = txtLicenseNumber.Text.Trim(),
                YearsOfExperience = (int)numYearsOfExperience.Value,
                Degree = txtDegree.Text.Trim(),
                Qualification = txtQualification.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                DateOfBirth = dtpDateOfBirth.Value,
                Gender = cmbGender.Text,
                IdentityNumber = txtIdentityNumber.Text.Trim(),
                Notes = txtNotes.Text.Trim(),
                IsActive = chkIsActive.Checked
            };

            return dto;
        }

        private bool ValidateForm()
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
                errors.AppendLine("• Họ tên không được để trống");

            if (string.IsNullOrWhiteSpace(cmbSpecialty.Text))
                errors.AppendLine("• Chuyên khoa không được để trống");

            if (string.IsNullOrWhiteSpace(txtLicenseNumber.Text))
                errors.AppendLine("• Số chứng chỉ hành nghề không được để trống");

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
                errors.AppendLine("• Số điện thoại không được để trống");

            if (errors.Length > 0)
            {
                MessageBox.Show($"Vui lòng kiểm tra lại thông tin:\n{errors.ToString()}",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmDoctorEdit_Load(object sender, EventArgs e)
        {
            if (_isEditMode)
            {
                txtDoctorCode.Enabled = false;
            }
        }
    }
}