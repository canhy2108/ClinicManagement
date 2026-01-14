using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicManagement.Business.DTOs;

namespace ClinicManagement.UI
{
    public partial class frmPatientEdit : Form
    {
        public PatientCreateDto PatientDto { get; private set; }
        private bool _isEditMode = false;
        private int? _patientId = null;
        private ErrorProvider errorProvider1;

        public frmPatientEdit()
        {
            InitializeComponent();
            InitializeErrorProvider();
            Text = "Thêm mới bệnh nhân";
            PatientDto = new PatientCreateDto();
            SetupDefaultValues();
        }

        public frmPatientEdit(PatientDetailDto patientDetail)
        {
            InitializeComponent();
            InitializeErrorProvider();
            Text = "Chỉnh sửa bệnh nhân";
            _isEditMode = true;
            _patientId = patientDetail.PatientId;

            // Map từ DetailDto sang CreateDto
            PatientDto = new PatientCreateDto
            {
                FullName = patientDetail.FullName,
                DateOfBirth = patientDetail.DateOfBirth,
                Gender = patientDetail.Gender,
                Address = patientDetail.Address,
                Phone = patientDetail.Phone,
                Email = patientDetail.Email,
                BloodType = patientDetail.BloodType,
                AllergyInfo = patientDetail.AllergyInfo,
                MedicalHistory = patientDetail.MedicalHistory
            };

            LoadDataToForm();
        }

        private void InitializeErrorProvider()
        {
            errorProvider1 = new ErrorProvider();
            errorProvider1.ContainerControl = this;
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }

        private void frmPatientEdit_Load(object sender, EventArgs e)
        {
            if (!_isEditMode)
            {
                SetupDefaultValues();
            }
        }

        private void SetupDefaultValues()
        {
            dtpDateOfBirth.Value = DateTime.Now.AddYears(-30);
            cboGender.SelectedIndex = 0;
            txtBloodType.Text = "O+";
        }

        private void LoadDataToForm()
        {
            txtFullName.Text = PatientDto.FullName;
            dtpDateOfBirth.Value = PatientDto.DateOfBirth;
            cboGender.Text = PatientDto.Gender;
            txtPhone.Text = PatientDto.Phone;
            txtEmail.Text = PatientDto.Email;
            txtAddress.Text = PatientDto.Address;
            txtBloodType.Text = PatientDto.BloodType;
            txtAllergy.Text = PatientDto.AllergyInfo;
            txtMedicalHistory.Text = PatientDto.MedicalHistory;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            // Cập nhật DTO từ form
            UpdateDtoFromForm();

            DialogResult = DialogResult.OK;
            Close();
        }

        private bool ValidateInput()
        {
            // Clear all errors
            errorProvider1.Clear();

            bool isValid = true;

            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errorProvider1.SetError(txtFullName, "Vui lòng nhập họ tên bệnh nhân");
                isValid = false;
            }

            if (dtpDateOfBirth.Value > DateTime.Now)
            {
                errorProvider1.SetError(dtpDateOfBirth, "Ngày sinh không được lớn hơn ngày hiện tại");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(cboGender.Text))
            {
                errorProvider1.SetError(cboGender, "Vui lòng chọn giới tính");
                isValid = false;
            }

            // Validate phone format (optional)
            if (!string.IsNullOrWhiteSpace(txtPhone.Text) && txtPhone.Text.Length < 10)
            {
                errorProvider1.SetError(txtPhone, "Số điện thoại phải có ít nhất 10 số");
                isValid = false;
            }

            // Validate email format (optional)
            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "Email không đúng định dạng");
                isValid = false;
            }

            if (!isValid)
            {
                MessageBox.Show("Vui lòng kiểm tra lại các thông tin nhập vào.", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return isValid;
        }

        private void UpdateDtoFromForm()
        {
            PatientDto.FullName = txtFullName.Text.Trim();
            PatientDto.DateOfBirth = dtpDateOfBirth.Value;
            PatientDto.Gender = cboGender.Text.Trim();
            PatientDto.Address = txtAddress.Text.Trim();
            PatientDto.Phone = txtPhone.Text.Trim();
            PatientDto.Email = txtEmail.Text.Trim();
            PatientDto.BloodType = txtBloodType.Text.Trim();
            PatientDto.AllergyInfo = txtAllergy.Text.Trim();
            PatientDto.MedicalHistory = txtMedicalHistory.Text.Trim();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // Event handlers for real-time validation
        private void txtFullName_TextChanged(object sender, EventArgs e)
        {
            ValidateFieldNotEmpty(txtFullName, "Họ tên không được để trống");
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            // Remove non-numeric characters
            if (System.Text.RegularExpressions.Regex.IsMatch(txtPhone.Text, "[^0-9]"))
            {
                txtPhone.Text = System.Text.RegularExpressions.Regex.Replace(txtPhone.Text, "[^0-9]", "");
                txtPhone.SelectionStart = txtPhone.Text.Length;
            }
        }

        private void ValidateFieldNotEmpty(Control control, string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(control.Text))
            {
                errorProvider1.SetError(control, errorMessage);
            }
            else
            {
                errorProvider1.SetError(control, "");
            }
        }

        // Thêm các event handlers cho validation real-time
        private void txtFullName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            ValidateFieldNotEmpty(txtFullName, "Họ tên không được để trống");
        }

        private void cboGender_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboGender.Text))
            {
                errorProvider1.SetError(cboGender, "Vui lòng chọn giới tính");
            }
            else
            {
                errorProvider1.SetError(cboGender, "");
            }
        }

        private void txtEmail_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "Email không đúng định dạng");
            }
            else
            {
                errorProvider1.SetError(txtEmail, "");
            }
        }
    }
}