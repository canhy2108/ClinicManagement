using ClinicManagement.Business.DTOs;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Entities;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using System.Data;

namespace ClinicManagement.UI.Forms
{
    public partial class frmExaminationDetail : Form
    {
        private readonly IExaminationService _examinationService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly IMedicineService _medicineService;
        private readonly IServiceProvider _serviceProvider;
        private readonly int _currentUserId;
        private readonly int? _examinationId;
        private BindingList<PrescriptionItem> _prescriptions;

        private bool _readOnlyMode;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ReadOnlyMode
        {
            get => _readOnlyMode;
            set => _readOnlyMode = value;
        }

        public frmExaminationDetail(IServiceProvider serviceProvider, int currentUserId, int? examinationId = null)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _currentUserId = currentUserId;
            _examinationId = examinationId;

            _examinationService = serviceProvider.GetRequiredService<IExaminationService>();
            _patientService = serviceProvider.GetRequiredService<IPatientService>();
            _doctorService = serviceProvider.GetRequiredService<IDoctorService>();
            _medicineService = serviceProvider.GetRequiredService<IMedicineService>();
            LoadInitialData();
            InitializeForm();
        }

        private async void InitializeForm()
        {
            _prescriptions = new BindingList<PrescriptionItem>();
            dgvPrescriptions.DataSource = _prescriptions;
            dgvPrescriptions.AutoGenerateColumns = false;

            await LoadPatients();
            await LoadDoctors();
            await LoadMedicines();

            if (_examinationId.HasValue)
            {
                Text = "Chi tiết Phiếu Khám";
                await LoadExaminationData();

                if (ReadOnlyMode)
                {
                    SetReadOnlyMode();
                }
            }
            else
            {
                Text = "Thêm Phiếu Khám Mới";
                txtExaminationCode.Text = "Tự động";
                dtpExaminationDate.Value = DateTime.Now;
                numExaminationFee.Value = 100000;
            }

            CalculateTotal();
        }

        private async void LoadInitialData()
        {
            await LoadPatientsAndDoctorsAsync();  // Đã có trong code cũ
            await LoadMedicinesAsync();           // ← THÊM DÒNG NÀY

            // Nếu là chỉnh sửa phiếu cũ, load thêm chi tiết phiếu...
            if (_examinationId.HasValue)
            {
                await LoadExaminationDetailAsync(_examinationId.Value);
            }
        }

        private async Task LoadPatients()
        {
            try
            {
                // Sử dụng method có sẵn trong IPatientService
                var result = await _patientService.GetAllAsync(); // Đổi tên từ GetAllPatientsAsync
                if (result.IsSuccess && result.Data != null)
                {
                    var patients = result.Data.ToList();
                    cboPatient.DataSource = patients;
                    cboPatient.DisplayMember = "FullName";
                    cboPatient.ValueMember = "PatientId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách bệnh nhân: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadDoctors()
        {
            try
            {
                // Sử dụng method có sẵn trong IDoctorService
                var result = await _doctorService.GetAllAsync(); // Đổi tên từ GetAllDoctorsAsync
                if (result.IsSuccess && result.Data != null)
                {
                    var doctors = result.Data.Where(d => d.IsActive).ToList();
                    cboDoctor.DataSource = doctors;
                    cboDoctor.DisplayMember = "FullName";
                    cboDoctor.ValueMember = "DoctorId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách bác sĩ: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadMedicines()
        {
            try
            {
                // Sử dụng method có sẵn trong IMedicineService
                var result = await _medicineService.GetAllAsync(); // Đổi tên từ GetAllMedicinesAsync
                if (result.IsSuccess && result.Data != null)
                {
                    var medicines = result.Data.Where(m => m.IsActive && m.CurrentStock > 0).ToList();
                    cboMedicine.DataSource = medicines;
                    cboMedicine.DisplayMember = "Name";
                    cboMedicine.ValueMember = "MedicineId";

                    foreach (var item in cboMedicine.Items)
                    {
                        if (item is Medicine medicine)
                        {
                            int index = cboMedicine.Items.IndexOf(item);
                            // Cập nhật display text
                            cboMedicine.Items[index] = medicine;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách thuốc: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadMedicinesAsync()
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var medicineService = scope.ServiceProvider.GetRequiredService<IMedicineService>();

                // Giả sử IMedicineService có method GetAllActiveAsync() hoặc tương tự
                var result = await medicineService.GetAllActiveMedicinesAsync();  // Hoặc GetMedicinesForPrescriptionAsync()

                if (result.IsSuccess)
                {
                    var medicines = result.Data ?? new List<MedicineListDto>();

                    cboMedicine.DataSource = null; // Clear trước
                    cboMedicine.DataSource = medicines;
                    cboMedicine.DisplayMember = "Name";        // Hiển thị tên thuốc
                    cboMedicine.ValueMember = "MedicineId";     // Giá trị là ID
                    cboMedicine.SelectedIndex = -1;             // Không chọn mặc định
                }
                else
                {
                    MessageBox.Show("Không tải được danh sách thuốc: " + result.Message, "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thuốc: " + ex.Message, "Lỗi hệ thống");
            }
        }

        private async Task LoadExaminationData()
        {
            if (!_examinationId.HasValue) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                var result = await _examinationService.GetExaminationFullDetailsAsync(_examinationId.Value);

                if (result.IsSuccess && result.Data != null)
                {
                    var exam = result.Data;

                    txtExaminationCode.Text = exam.ExaminationCode;
                    dtpExaminationDate.Value = exam.ExaminationDate;
                    txtSymptoms.Text = exam.Symptoms;
                    txtDiagnosis.Text = exam.Diagnosis;
                    txtNotes.Text = exam.Notes;
                    numExaminationFee.Value = exam.ExaminationFee;

                    if (cboPatient.Items.Count > 0)
                    {
                        for (int i = 0; i < cboPatient.Items.Count; i++)
                        {
                            if (cboPatient.Items[i] is Patient patient && patient.PatientId == exam.PatientId)
                            {
                                cboPatient.SelectedIndex = i;
                                break;
                            }
                        }
                    }

                    if (cboDoctor.Items.Count > 0)
                    {
                        for (int i = 0; i < cboDoctor.Items.Count; i++)
                        {
                            if (cboDoctor.Items[i] is Doctor doctor && doctor.DoctorId == exam.DoctorId)
                            {
                                cboDoctor.SelectedIndex = i;
                                break;
                            }
                        }
                    }

                    _prescriptions.Clear();
                    foreach (var prescription in exam.Prescriptions)
                    {
                        _prescriptions.Add(new PrescriptionItem
                        {
                            MedicineId = prescription.MedicineId,
                            MedicineName = prescription.Medicine?.Name ?? "",
                            Quantity = prescription.Quantity,
                            Dosage = prescription.Dosage,
                            UsageInstructions = prescription.UsageInstructions,
                            UnitPrice = prescription.UnitPrice
                        });
                    }
                }
                else
                {
                    MessageBox.Show(result.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void SetReadOnlyMode()
        {
            cboPatient.Enabled = false;
            cboDoctor.Enabled = false;
            dtpExaminationDate.Enabled = false;
            txtSymptoms.ReadOnly = true;
            txtDiagnosis.ReadOnly = true;
            txtNotes.ReadOnly = true;
            numExaminationFee.Enabled = false;
            cboMedicine.Enabled = false;
            numQuantity.Enabled = false;
            txtDosage.ReadOnly = true;
            txtUsageInstructions.ReadOnly = true;
            btnAddPrescription.Enabled = false;
            btnRemovePrescription.Enabled = false;
            btnSave.Enabled = false;

            txtSymptoms.BackColor = SystemColors.Control;
            txtDiagnosis.BackColor = SystemColors.Control;
            txtNotes.BackColor = SystemColors.Control;

            btnSave.Text = "Đóng";
            btnCancel.Visible = false;
        }

        private void btnAddPrescription_Click(object sender, EventArgs e)
        {
            if (cboMedicine.SelectedItem is MedicineListDto selected)
            {
                decimal unitPrice = selected.SellingPrice;  // Hoặc tên đúng

                if (unitPrice <= 0)
                {
                    MessageBox.Show($"Thuốc '{selected.Name}' không có giá bán hợp lệ (giá = 0 hoặc null)!", "Cảnh báo");
                    return;
                }

                _prescriptions.Add(new PrescriptionItem
                {
                    MedicineId = selected.MedicineId,
                    MedicineName = selected.Name,
                    UnitPrice = unitPrice,  // Đảm bảo > 0
                    Quantity = (int)numQuantity.Value,
                    Dosage = txtDosage.Text.Trim(),
                    UsageInstructions = txtUsageInstructions.Text.Trim()
                });

                // Cập nhật tổng tiền
                CalculateTotal();  // Nếu bạn có hàm này
            }
        }

        private void btnRemovePrescription_Click(object sender, EventArgs e)
        {
            if (dgvPrescriptions.SelectedRows.Count > 0)
            {
                var selectedRow = dgvPrescriptions.SelectedRows[0];
                var prescription = (PrescriptionItem)selectedRow.DataBoundItem;
                _prescriptions.Remove(prescription);
                CalculateTotal();
            }
        }

        private void ClearPrescriptionForm()
        {
            cboMedicine.SelectedIndex = -1;
            numQuantity.Value = 1;
            txtDosage.Clear();
            txtUsageInstructions.Clear();
            cboMedicine.Focus();
        }

        private void CalculateTotal()
        {
            decimal totalMedicine = _prescriptions.Sum(p => p.TotalPrice);
            decimal examinationFee = numExaminationFee.Value;
            decimal total = examinationFee + totalMedicine;

            lblTotalMedicine.Text = totalMedicine.ToString("N0") + " đ";
            lblTotalAmount.Text = total.ToString("N0") + " đ";
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // Kiểm tra validation cơ bản trước
            if (cboPatient.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboPatient.Focus();
                return;
            }

            if (cboDoctor.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn bác sĩ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDoctor.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSymptoms.Text.Trim()))
            {
                MessageBox.Show("Triệu chứng không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSymptoms.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDiagnosis.Text.Trim()))
            {
                MessageBox.Show("Chẩn đoán không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiagnosis.Focus();
                return;
            }

            if (_prescriptions.Any())
            {
                var invalidPrice = _prescriptions.FirstOrDefault(p => p.UnitPrice <= 0);
                if (invalidPrice != null)
                {
                    MessageBox.Show($"Thuốc '{invalidPrice.MedicineName}' có đơn giá không hợp lệ (≤ 0)!", "Cảnh báo");
                    return;
                }
            }

            try
            {
                var dto = new ExaminationCreateDto
                {
                    PatientId = (int)cboPatient.SelectedValue,
                    DoctorId = (int)cboDoctor.SelectedValue,
                    ExaminationDate = dtpExaminationDate.Value,
                    Symptoms = txtSymptoms.Text.Trim(),
                    Diagnosis = txtDiagnosis.Text.Trim(),
                    Notes = txtNotes.Text.Trim(),
                    ExaminationFee = numExaminationFee.Value,
                    Prescriptions = _prescriptions.Select(p => new PrescriptionCreateDto
                    {
                        MedicineId = p.MedicineId,
                        Quantity = p.Quantity,
                        Dosage = p.Dosage.Trim(),
                        UsageInstructions = p.UsageInstructions.Trim()
                    }).ToList()
                };

                var result = await _examinationService.CreateExaminationAsync(dto, _currentUserId);

                if (result.IsSuccess)
                {
                    MessageBox.Show("Tạo phiếu khám thành công!", "Thành công");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(result.Message ?? "Lỗi từ service", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi chi tiết khi lưu:\n{ex.Message}\n\nStackTrace:\n{ex.StackTrace}", "Lỗi hệ thống");
            }
        }

        private int GetSelectedPatientId()
        {
            if (cboPatient.SelectedItem is Patient patient)
                return patient.PatientId;

            if (cboPatient.SelectedValue != null && int.TryParse(cboPatient.SelectedValue.ToString(), out int id))
                return id;

            return 0;
        }

        private int GetSelectedDoctorId()
        {
            if (cboDoctor.SelectedItem is Doctor doctor)
                return doctor.DoctorId;

            if (cboDoctor.SelectedValue != null && int.TryParse(cboDoctor.SelectedValue.ToString(), out int id))
                return id;

            return 0;
        }

        private bool ValidateForm()
        {
            if (GetSelectedPatientId() == 0)
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboPatient.Focus();
                return false;
            }

            if (GetSelectedDoctorId() == 0)
            {
                MessageBox.Show("Vui lòng chọn bác sĩ", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDoctor.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSymptoms.Text))
            {
                MessageBox.Show("Vui lòng nhập triệu chứng", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSymptoms.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                MessageBox.Show("Vui lòng nhập chẩn đoán", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiagnosis.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void numExaminationFee_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void dgvPrescriptions_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void cboMedicine_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMedicine.SelectedItem is MedicineListDto selectedMedicine)
            {
                numQuantity.Value = 1;
                txtDosage.Text = "";
                txtUsageInstructions.Text = "";

                // Tạo item mới với tên thuốc
                var item = new PrescriptionItem
                {
                    MedicineId = selectedMedicine.MedicineId,
                    MedicineName = selectedMedicine.Name,  // ← Quan trọng: Gán tên thuốc từ combobox
                    UnitPrice = selectedMedicine.SellingPrice
                };

                // Thêm vào BindingList để hiển thị ngay trong dgv
                _prescriptions.Add(item);
            }
        }

        private async Task LoadPatientsAndDoctorsAsync()
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var patientService = scope.ServiceProvider.GetRequiredService<IPatientService>();
                var doctorService = scope.ServiceProvider.GetRequiredService<IDoctorService>();

                // Load bệnh nhân
                var patientsResult = await patientService.GetAllAsync();  // Hoặc GetPatientsForComboAsync() nếu có
                if (patientsResult.IsSuccess)
                {
                    var patients = patientsResult.Data?.ToList() ?? [];

                    cboPatient.DataSource = null;
                    cboPatient.DataSource = patients;
                    cboPatient.DisplayMember = "FullName";
                    cboPatient.ValueMember = "PatientId";
                    cboPatient.SelectedIndex = -1;
                }

                // Load bác sĩ
                var doctorsResult = await doctorService.GetAllDoctorsAsync();  // Giả sử IDoctorService có method này
                if (doctorsResult.IsSuccess)
                {
                    var doctors = doctorsResult.Data ?? new List<DoctorListDto>();

                    cboDoctor.DataSource = null;
                    cboDoctor.DataSource = doctors;
                    cboDoctor.DisplayMember = "FullName";
                    cboDoctor.ValueMember = "DoctorId";
                    cboDoctor.SelectedIndex = -1;
                }

                cboPatient.SelectedIndex = 0;  // Chọn mặc định bệnh nhân đầu tiên nếu có
cboDoctor.SelectedIndex = 0;   // Tương tự cho bác sĩ
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách bệnh nhân/bác sĩ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadExaminationDetailAsync(int examinationId)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var examinationService = scope.ServiceProvider.GetRequiredService<IExaminationService>();

                var result = await examinationService.GetExaminationFullDetailsAsync(examinationId);
                if (result.IsSuccess && result.Data != null)
                {
                    var exam = result.Data;

                    // Load thông tin chung
                    txtExaminationCode.Text = exam.ExaminationCode;
                    cboPatient.SelectedValue = exam.PatientId;
                    cboDoctor.SelectedValue = exam.DoctorId;
                    dtpExaminationDate.Value = exam.ExaminationDate;
                    txtSymptoms.Text = exam.Symptoms ?? "";
                    txtDiagnosis.Text = exam.Diagnosis ?? "";
                    txtNotes.Text = exam.Notes ?? "";
                    numExaminationFee.Value = exam.ExaminationFee;

                    // Load danh sách đơn thuốc (prescriptions)
                    _prescriptions.Clear();
                    if (exam.Prescriptions != null)
                    {
                        foreach (var pres in exam.Prescriptions)
                        {
                            _prescriptions.Add(new PrescriptionItem
                            {
                                MedicineId = pres.MedicineId,
                                MedicineName = pres.Medicine?.Name ?? "Thuốc không tồn tại",  // Nếu không có tên, fallback
                                Quantity = pres.Quantity,
                                Dosage = pres.Dosage ?? "",
                                UsageInstructions = pres.UsageInstructions ?? "",
                                UnitPrice = pres.UnitPrice
                            });
                        }
                    }

                    CalculateTotal();  // Nếu có hàm tính tổng
                }
                else
                {
                    MessageBox.Show("Không tìm thấy phiếu khám!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải chi tiết phiếu khám: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class PrescriptionItem
        {
            public int MedicineId { get; set; }
            public string MedicineName { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public string Dosage { get; set; } = string.Empty;
            public string UsageInstructions { get; set; } = string.Empty;
            public decimal UnitPrice { get; set; }
            public decimal TotalPrice => Quantity * UnitPrice;
        }
    }
}