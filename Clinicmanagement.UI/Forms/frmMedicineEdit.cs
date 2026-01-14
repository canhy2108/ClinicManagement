using System;
using System.Windows.Forms;
using ClinicManagement.Business.DTOs;

namespace ClinicManagement.UI
{
    public partial class frmMedicineEdit : Form
    {
        public MedicineCreateDto MedicineDto { get; private set; }
        private bool _isEditMode = false;
        private MedicineDetailDto _originalMedicine;

        // Constructor cho Thêm mới thuốc
        public frmMedicineEdit()
        {
            InitializeComponent();
            this.Text = "Thêm mới thuốc";
            MedicineDto = new MedicineCreateDto();
            _isEditMode = false;
        }

        // Constructor cho Sửa thuốc (nhận MedicineDetailDto)
        public frmMedicineEdit(MedicineDetailDto medicine)
        {
            InitializeComponent();
            this.Text = "Sửa thông tin thuốc";
            _isEditMode = true;
            _originalMedicine = medicine;

            // Map từ DetailDto sang CreateDto để chỉnh sửa
            MedicineDto = new MedicineCreateDto
            {
                Name = medicine.Name,
                Category = medicine.Category,
                Unit = medicine.Unit,
                ActiveIngredient = medicine.ActiveIngredient,
                Manufacturer = medicine.Manufacturer,
                Country = medicine.Country,
                Description = medicine.Description,
                PurchasePrice = medicine.PurchasePrice,
                SellingPrice = medicine.SellingPrice,
                MinimumStock = medicine.MinimumStock,
                ExpiryDate = medicine.ExpiryDate
            };

            LoadDataToForm();
            SetupEditMode();
        }

        private void frmMedicineEdit_Load(object sender, EventArgs e)
        {
            if (!_isEditMode)
            {
                // Mặc định cho thêm mới
                numPurchasePrice.Value = 0;
                numSellingPrice.Value = 0;
                numMinimumStock.Value = 10;
                dtpExpiryDate.Value = DateTime.Today.AddYears(2); // Hạn 2 năm
                dtpExpiryDate.Checked = true;
            }
        }

        private void SetupEditMode()
        {
            if (_isEditMode && _originalMedicine != null)
            {
                lblMedicineCode.Text = $"Mã thuốc: {_originalMedicine.MedicineCode}";
                lblCurrentStock.Text = $"Tồn kho hiện tại: {_originalMedicine.CurrentStock}";

                // Hiển thị cảnh báo nếu cần
                if (_originalMedicine.IsLowStock)
                {
                    lblWarning.Text = "⚠ Thuốc đang ở mức tồn kho thấp";
                    lblWarning.ForeColor = System.Drawing.Color.OrangeRed;
                    lblWarning.Visible = true;
                }
                else if (_originalMedicine.IsNearExpiry)
                {
                    lblWarning.Text = $"⚠ Thuốc sắp hết hạn ({_originalMedicine.ExpiryDate:dd/MM/yyyy})";
                    lblWarning.ForeColor = System.Drawing.Color.DarkOrange;
                    lblWarning.Visible = true;
                }
                else if (_originalMedicine.IsExpired)
                {
                    lblWarning.Text = $"✗ Thuốc đã hết hạn ({_originalMedicine.ExpiryDate:dd/MM/yyyy})";
                    lblWarning.ForeColor = System.Drawing.Color.Red;
                    lblWarning.Visible = true;
                }
            }
        }

        private void LoadDataToForm()
        {
            txtName.Text = MedicineDto.Name;
            txtCategory.Text = MedicineDto.Category;
            txtUnit.Text = MedicineDto.Unit;
            txtActiveIngredient.Text = MedicineDto.ActiveIngredient;
            txtManufacturer.Text = MedicineDto.Manufacturer;
            txtCountry.Text = MedicineDto.Country;
            txtDescription.Text = MedicineDto.Description;

            numPurchasePrice.Value = MedicineDto.PurchasePrice;
            numSellingPrice.Value = MedicineDto.SellingPrice;
            numMinimumStock.Value = MedicineDto.MinimumStock;

            if (MedicineDto.ExpiryDate.HasValue)
            {
                dtpExpiryDate.Value = MedicineDto.ExpiryDate.Value;
                dtpExpiryDate.Checked = true;
            }
            else
            {
                dtpExpiryDate.Checked = false;
            }
        }

        private bool ValidateForm()
        {
            // Validation cơ bản
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên thuốc!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                MessageBox.Show("Vui lòng nhập danh mục thuốc!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategory.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                MessageBox.Show("Vui lòng nhập đơn vị tính!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnit.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtActiveIngredient.Text))
            {
                MessageBox.Show("Vui lòng nhập hoạt chất!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtActiveIngredient.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtManufacturer.Text))
            {
                MessageBox.Show("Vui lòng nhập nhà sản xuất!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtManufacturer.Focus();
                return false;
            }

            if (numSellingPrice.Value <= 0)
            {
                MessageBox.Show("Giá bán phải lớn hơn 0!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numSellingPrice.Focus();
                return false;
            }

            if (numMinimumStock.Value < 0)
            {
                MessageBox.Show("Tồn kho tối thiểu không được âm!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numMinimumStock.Focus();
                return false;
            }

            if (dtpExpiryDate.Checked && dtpExpiryDate.Value <= DateTime.Today)
            {
                var result = MessageBox.Show("Hạn sử dụng đã qua hoặc hôm nay. Bạn có chắc không?", "Cảnh báo",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes)
                {
                    dtpExpiryDate.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            // Gán dữ liệu vào DTO
            MedicineDto.Name = txtName.Text.Trim();
            MedicineDto.Category = txtCategory.Text.Trim();
            MedicineDto.Unit = txtUnit.Text.Trim();
            MedicineDto.ActiveIngredient = txtActiveIngredient.Text.Trim();
            MedicineDto.Manufacturer = txtManufacturer.Text.Trim();
            MedicineDto.Country = txtCountry.Text.Trim();
            MedicineDto.Description = txtDescription.Text.Trim();

            MedicineDto.PurchasePrice = numPurchasePrice.Value;
            MedicineDto.SellingPrice = numSellingPrice.Value;
            MedicineDto.MinimumStock = (int)numMinimumStock.Value;

            MedicineDto.ExpiryDate = dtpExpiryDate.Checked ? dtpExpiryDate.Value : (DateTime?)null;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Tự động điền giá bán = giá nhập + 30%
        private void numPurchasePrice_ValueChanged(object sender, EventArgs e)
        {
            if (!_isEditMode && numPurchasePrice.Value > 0)
            {
                decimal suggested = numPurchasePrice.Value * 1.3m;
                numSellingPrice.Value = Math.Ceiling(suggested / 1000) * 1000; // Làm tròn lên
            }
        }

        private void btnClearExpiry_Click(object sender, EventArgs e)
        {
            dtpExpiryDate.Checked = false;
        }

        private void btnSetExpiry_Click(object sender, EventArgs e)
        {
            dtpExpiryDate.Checked = true;
            dtpExpiryDate.Value = DateTime.Today.AddYears(2);
        }
    }
}