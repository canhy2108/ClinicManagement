using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicManagement.Business.Common;
using ClinicManagement.Business.DTOs;
using ClinicManagement.Business.Interfaces;
using ClinicManagement.Business.Services;
using ClinicManagement.Entities;

namespace ClinicManagement.UI
{
    public partial class frmMedicine : Form
    {
        private readonly IMedicineService _medicineService;
        private int _currentPage = 1;
        private const int _pageSize = 20;
        private string _currentSearchKeyword = "";
        private string _currentCategory = "";
        private bool _showActiveOnly = true;
        private DataGridViewTextBoxColumn colMedicineCode;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colCurrentStock;
        private DataGridViewTextBoxColumn colMinimumStock;
        private DataGridViewTextBoxColumn colSellingPrice;
        private DataGridViewTextBoxColumn colManufacturer;
        private DataGridViewCheckBoxColumn colIsLowStock;
        private DataGridViewCheckBoxColumn colIsNearExpiry;
        private DataGridViewCheckBoxColumn colIsActive;

        public frmMedicine(IMedicineService medicineService)
        {
            InitializeComponent();
            _medicineService = medicineService;

            // Thiết lập DataGridView
            SetupDataGridView();
            InitializeControls();
        }

        private void SetupDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;

            // Tạo cột một cách rõ ràng
            colMedicineCode = new DataGridViewTextBoxColumn
            {
                Name = "MedicineCode",
                HeaderText = "Mã thuốc",
                DataPropertyName = "MedicineCode",
                Width = 100
            };

            colName = new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "Tên thuốc",
                DataPropertyName = "Name",
                Width = 200
            };

            colCategory = new DataGridViewTextBoxColumn
            {
                Name = "Category",
                HeaderText = "Danh mục",
                DataPropertyName = "Category",
                Width = 120
            };

            colUnit = new DataGridViewTextBoxColumn
            {
                Name = "Unit",
                HeaderText = "Đơn vị",
                DataPropertyName = "Unit",
                Width = 80
            };

            colCurrentStock = new DataGridViewTextBoxColumn
            {
                Name = "CurrentStock",
                HeaderText = "Tồn kho",
                DataPropertyName = "CurrentStock",
                Width = 80
            };

            colMinimumStock = new DataGridViewTextBoxColumn
            {
                Name = "MinimumStock",
                HeaderText = "Tồn tối thiểu",
                DataPropertyName = "MinimumStock",
                Width = 100
            };

            colSellingPrice = new DataGridViewTextBoxColumn
            {
                Name = "SellingPrice",
                HeaderText = "Giá bán",
                DataPropertyName = "SellingPrice",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            };

            colManufacturer = new DataGridViewTextBoxColumn
            {
                Name = "Manufacturer",
                HeaderText = "Nhà SX",
                DataPropertyName = "Manufacturer",
                Width = 150
            };

            colIsLowStock = new DataGridViewCheckBoxColumn
            {
                Name = "IsLowStock",
                HeaderText = "Tồn thấp",
                DataPropertyName = "IsLowStock",
                Width = 80
            };

            colIsNearExpiry = new DataGridViewCheckBoxColumn
            {
                Name = "IsNearExpiry",
                HeaderText = "Sắp hết hạn",
                DataPropertyName = "IsNearExpiry",
                Width = 100
            };

            colIsActive = new DataGridViewCheckBoxColumn
            {
                Name = "IsActive",
                HeaderText = "Hoạt động",
                DataPropertyName = "IsActive",
                Width = 80
            };

            // Thêm cột vào DataGridView
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] {
                colMedicineCode,
                colName,
                colCategory,
                colUnit,
                colCurrentStock,
                colMinimumStock,
                colSellingPrice,
                colManufacturer,
                colIsLowStock,
                colIsNearExpiry,
                colIsActive
            });
        }

        private void InitializeControls()
        {
            // Thiết lập combobox danh mục
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("Tất cả danh mục");
            cmbCategory.SelectedIndex = 0;

            // Thiết lập combobox trạng thái
            cmbStatus.Items.AddRange(new object[] { "Đang hoạt động", "Đã ngừng", "Tất cả" });
            cmbStatus.SelectedIndex = 0;

            // Thiết lập combobox sắp xếp
            cmbSortBy.Items.AddRange(new object[] { "Tên thuốc", "Mã thuốc", "Tồn kho", "Giá bán", "Hạn sử dụng" });
            cmbSortBy.SelectedIndex = 0;

            // Thiết lập các nút bộ lọc
            btnFilterLowStock.Tag = false;
            btnFilterNearExpiry.Tag = false;
            btnFilterExpired.Tag = false;

            // Thiết lập paging
            UpdatePagingInfo();
        }

        private async void frmMedicine_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadCategoriesAsync();
                await LoadMedicinesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var result = await _medicineService.GetStockByCategoryAsync();
                if (result.IsSuccess)
                {
                    cmbCategory.Items.Clear();
                    cmbCategory.Items.Add("Tất cả danh mục");
                    foreach (var category in result.Data.Keys)
                    {
                        cmbCategory.Items.Add(category);
                    }
                    cmbCategory.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh mục: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task LoadMedicinesAsync()
        {
            try
            {
                // Hiển thị loading
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Đang tải dữ liệu...";

                // Xác định bộ lọc
                bool? lowStockOnly = (bool)btnFilterLowStock.Tag ? true : (bool?)null;
                bool? nearExpiryOnly = (bool)btnFilterNearExpiry.Tag ? true : (bool?)null;
                bool? expiredOnly = (bool)btnFilterExpired.Tag ? true : (bool?)null;

                // Xác định danh mục
                string category = cmbCategory.SelectedIndex == 0 ? null : cmbCategory.Text;

                // Xác định trạng thái
                _showActiveOnly = cmbStatus.SelectedIndex == 0; // Đang hoạt động
                bool? activeOnly = cmbStatus.SelectedIndex == 0 ? true :
                                  cmbStatus.SelectedIndex == 1 ? false : (bool?)null;

                // Xác định sắp xếp
                var orderBy = GetOrderByExpression(cmbSortBy.Text);

                // Gọi service
                var result = await _medicineService.GetMedicinesPagedAsync(
                    pageIndex: _currentPage,
                    pageSize: _pageSize,
                    searchKeyword: _currentSearchKeyword,
                    category: category,
                    manufacturer: null,
                    activeIngredient: null,
                    minPrice: null,
                    maxPrice: null,
                    lowStockOnly: lowStockOnly,
                    nearExpiryOnly: nearExpiryOnly,
                    expiredOnly: expiredOnly,
                    activeOnly: activeOnly,
                    orderBy: orderBy,
                    ascending: true);

                if (result.IsSuccess)
                {
                    // Bind data
                    dataGridView1.DataSource = result.Data.ToList();

                    // Cập nhật thông tin paging
                    UpdatePagingInfo(result.TotalCount);

                    // Highlight các dòng đặc biệt
                    HighlightSpecialRows();

                    lblStatus.Text = $"Tổng số: {result.TotalCount} thuốc";
                }
                else
                {
                    MessageBox.Show($"Lỗi: {result.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblStatus.Text = "Lỗi khi tải dữ liệu";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi hệ thống: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi hệ thống";
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private System.Linq.Expressions.Expression<Func<Medicine, object>> GetOrderByExpression(string sortBy)
        {
            return sortBy switch
            {
                "Mã thuốc" => m => m.MedicineCode,
                "Tồn kho" => m => m.CurrentStock,
                "Giá bán" => m => m.SellingPrice,
                "Hạn sử dụng" => m => m.ExpiryDate ?? DateTime.MaxValue,
                _ => m => m.Name // Mặc định sắp xếp theo tên
            };
        }

        private void HighlightSpecialRows()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.DataBoundItem is MedicineListDto medicine)
                {
                    if (medicine.IsExpired)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                    }
                    else if (medicine.IsNearExpiry)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
                        row.DefaultCellStyle.ForeColor = Color.DarkOrange;
                    }
                    else if (medicine.IsLowStock)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCyan;
                        row.DefaultCellStyle.ForeColor = Color.DarkBlue;
                    }
                }
            }
        }

        private void UpdatePagingInfo(int totalCount = 0)
        {
            lblPageInfo.Text = $"Trang {_currentPage}";
            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = totalCount > _currentPage * _pageSize;
        }

        #region Event Handlers

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            _currentSearchKeyword = txtSearch.Text.Trim();
            _currentPage = 1;
            await LoadMedicinesAsync();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch.PerformClick();
            }
        }

        private async void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentPage = 1;
            await LoadMedicinesAsync();
        }

        private async void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentPage = 1;
            await LoadMedicinesAsync();
        }

        private async void cmbSortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            await LoadMedicinesAsync();
        }

        private async void btnFilterLowStock_Click(object sender, EventArgs e)
        {
            btnFilterLowStock.Tag = !(bool)btnFilterLowStock.Tag;
            btnFilterLowStock.BackColor = (bool)btnFilterLowStock.Tag ? Color.LightCyan : SystemColors.Control;
            _currentPage = 1;
            await LoadMedicinesAsync();
        }

        private async void btnFilterNearExpiry_Click(object sender, EventArgs e)
        {
            btnFilterNearExpiry.Tag = !(bool)btnFilterNearExpiry.Tag;
            btnFilterNearExpiry.BackColor = (bool)btnFilterNearExpiry.Tag ? Color.LightGoldenrodYellow : SystemColors.Control;
            _currentPage = 1;
            await LoadMedicinesAsync();
        }

        private async void btnFilterExpired_Click(object sender, EventArgs e)
        {
            btnFilterExpired.Tag = !(bool)btnFilterExpired.Tag;
            btnFilterExpired.BackColor = (bool)btnFilterExpired.Tag ? Color.LightCoral : SystemColors.Control;
            _currentPage = 1;
            await LoadMedicinesAsync();
        }

        private async void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                await LoadMedicinesAsync();
            }
        }

        private async void btnNextPage_Click(object sender, EventArgs e)
        {
            _currentPage++;
            await LoadMedicinesAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            _currentPage = 1;
            _currentSearchKeyword = "";
            txtSearch.Text = "";
            await LoadMedicinesAsync();
        }

        #endregion

        #region CRUD Operations

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new frmMedicineEdit())
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        // Giả định có currentUserId từ session
                        int currentUserId = GetCurrentUserId();
                        var result = await _medicineService.CreateMedicineAsync(form.MedicineDto, currentUserId);

                        if (result.IsSuccess)
                        {
                            MessageBox.Show("Thêm thuốc thành công!", "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadMedicinesAsync();
                        }
                        else
                        {
                            MessageBox.Show($"Lỗi: {result.Message}", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not MedicineListDto medicine)
            {
                MessageBox.Show("Vui lòng chọn một thuốc để sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Lấy thông tin chi tiết trước khi sửa
                var detailResult = await _medicineService.GetMedicineDetailAsync(medicine.MedicineId);
                if (!detailResult.IsSuccess)
                {
                    MessageBox.Show($"Lỗi: {detailResult.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (var form = new frmMedicineEdit(detailResult.Data))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        int currentUserId = GetCurrentUserId();
                        var updateDto = new MedicineUpdateDto
                        {
                            MedicineId = medicine.MedicineId,
                            Name = form.MedicineDto.Name,
                            Category = form.MedicineDto.Category,
                            Unit = form.MedicineDto.Unit,
                            ActiveIngredient = form.MedicineDto.ActiveIngredient,
                            Manufacturer = form.MedicineDto.Manufacturer,
                            Country = form.MedicineDto.Country,
                            Description = form.MedicineDto.Description,
                            PurchasePrice = form.MedicineDto.PurchasePrice,
                            SellingPrice = form.MedicineDto.SellingPrice,
                            MinimumStock = form.MedicineDto.MinimumStock,
                            ExpiryDate = form.MedicineDto.ExpiryDate
                        };

                        var result = await _medicineService.UpdateMedicineAsync(medicine.MedicineId, updateDto, currentUserId);

                        if (result.IsSuccess)
                        {
                            MessageBox.Show("Cập nhật thuốc thành công!", "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadMedicinesAsync();
                        }
                        else
                        {
                            MessageBox.Show($"Lỗi: {result.Message}", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not MedicineListDto medicine)
            {
                MessageBox.Show("Vui lòng chọn một thuốc để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string message = medicine.IsActive
                    ? $"Bạn có chắc muốn xóa thuốc '{medicine.Name}'?\n\n" +
                      $"Lưu ý: Nếu thuốc đã được kê đơn, hệ thống sẽ thực hiện xóa mềm (ẩn thuốc)."
                    : $"Bạn có chắc muốn khôi phục thuốc '{medicine.Name}'?";

                var dialogResult = MessageBox.Show(message, "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    int currentUserId = GetCurrentUserId();
                    Result result;

                    if (medicine.IsActive)
                    {
                        result = await _medicineService.DeleteMedicineAsync(medicine.MedicineId, currentUserId);
                    }
                    else
                    {
                        result = await _medicineService.RestoreMedicineAsync(medicine.MedicineId, currentUserId);
                    }

                    if (result.IsSuccess)
                    {
                        MessageBox.Show(result.Message ?? "Thao tác thành công!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadMedicinesAsync();
                    }
                    else
                    {
                        MessageBox.Show($"Lỗi: {result.Message}", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnViewDetail_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not MedicineListDto medicine)
            {
                MessageBox.Show("Vui lòng chọn một thuốc để xem chi tiết!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var detailResult = await _medicineService.GetMedicineDetailAsync(medicine.MedicineId);
                if (detailResult.IsSuccess)
                {
                    // Hiển thị thông tin chi tiết trong message box hoặc form đơn giản
                    var detail = detailResult.Data;
                    string message = $"Mã thuốc: {detail.MedicineCode}\n" +
                                   $"Tên: {detail.Name}\n" +
                                   $"Danh mục: {detail.Category}\n" +
                                   $"Đơn vị: {detail.Unit}\n" +
                                   $"Hoạt chất: {detail.ActiveIngredient}\n" +
                                   $"Nhà SX: {detail.Manufacturer}\n" +
                                   $"Xuất xứ: {detail.Country}\n" +
                                   $"Giá nhập: {detail.PurchasePrice:N0} VNĐ\n" +
                                   $"Giá bán: {detail.SellingPrice:N0} VNĐ\n" +
                                   $"Tồn kho: {detail.CurrentStock} {detail.Unit}\n" +
                                   $"Tồn tối thiểu: {detail.MinimumStock}\n" +
                                   $"Hạn sử dụng: {(detail.ExpiryDate.HasValue ? detail.ExpiryDate.Value.ToString("dd/MM/yyyy") : "Không có")}\n" +
                                   $"Số lần kê đơn: {detail.PrescriptionCount}\n" +
                                   $"Trạng thái: {(detail.IsActive ? "Đang hoạt động" : "Đã ngừng")}\n" +
                                   $"Cảnh báo: {(detail.IsLowStock ? "Tồn thấp" : "")} " +
                                   $"{(detail.IsNearExpiry ? "Sắp hết hạn" : "")} " +
                                   $"{(detail.IsExpired ? "Đã hết hạn" : "")}";

                    MessageBox.Show(message, $"Chi tiết thuốc: {detail.Name}",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Lỗi: {detailResult.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Stock Management (Đơn giản hóa)

        private async void btnImportStock_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not MedicineListDto medicine)
            {
                MessageBox.Show("Vui lòng chọn một thuốc để nhập kho!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Sử dụng InputBox đơn giản
                using (var form = new SimpleInputForm("Nhập kho thuốc", "Số lượng nhập:", "0"))
                {
                    if (form.ShowDialog() == DialogResult.OK && int.TryParse(form.InputValue, out int quantity) && quantity > 0)
                    {
                        int currentUserId = GetCurrentUserId();
                        var importDto = new MedicineImportDto
                        {
                            MedicineId = medicine.MedicineId,
                            Quantity = quantity,
                            PurchasePrice = 0, // Có thể thêm input cho giá nhập
                            ExpiryDate = null, // Có thể thêm input cho hạn sử dụng
                            Reason = $"Nhập kho thủ công - Số lượng: {quantity}"
                        };

                        var result = await _medicineService.ImportStockAsync(importDto, currentUserId);

                        if (result.IsSuccess)
                        {
                            MessageBox.Show($"Nhập kho thành công {quantity} {medicine.Unit}!", "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadMedicinesAsync();
                        }
                        else
                        {
                            MessageBox.Show($"Lỗi: {result.Message}", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAdjustStock_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not MedicineListDto medicine)
            {
                MessageBox.Show("Vui lòng chọn một thuốc để điều chỉnh kho!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Sử dụng InputBox đơn giản
                using (var form = new SimpleInputForm("Điều chỉnh kho", "Số lượng (+ tăng, - giảm):", "0"))
                {
                    if (form.ShowDialog() == DialogResult.OK && int.TryParse(form.InputValue, out int quantity))
                    {
                        int currentUserId = GetCurrentUserId();
                        var adjustDto = new MedicineStockAdjustDto
                        {
                            MedicineId = medicine.MedicineId,
                            Quantity = quantity,
                            Reason = $"Điều chỉnh kho thủ công - Thay đổi: {quantity}"
                        };

                        var result = await _medicineService.AdjustStockAsync(adjustDto, currentUserId);

                        if (result.IsSuccess)
                        {
                            MessageBox.Show("Điều chỉnh kho thành công!", "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadMedicinesAsync();
                        }
                        else
                        {
                            MessageBox.Show($"Lỗi: {result.Message}", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Reports and Alerts (Đơn giản hóa)

        private async void btnLowStockReport_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                var result = await _medicineService.GetLowStockMedicinesAsync();

                if (result.IsSuccess && result.Data.Any())
                {
                    string report = "DANH SÁCH THUỐC TỒN KHO THẤP\n\n";
                    int index = 1;

                    foreach (var medicine in result.Data)
                    {
                        report += $"{index}. {medicine.MedicineCode} - {medicine.Name}\n";
                        report += $"   Tồn kho: {medicine.CurrentStock} {medicine.Unit} (Tối thiểu: {medicine.MinimumStock})\n";
                        report += $"   Nhà SX: {medicine.Manufacturer}\n";
                        report += $"   Giá bán: {medicine.SellingPrice:N0} VNĐ\n\n";
                        index++;
                    }

                    MessageBox.Show(report, "Báo cáo thuốc tồn kho thấp",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Không có thuốc nào tồn kho thấp!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private async void btnExpiryReport_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                var nearExpiryResult = await _medicineService.GetNearExpiryMedicinesAsync();
                var expiredResult = await _medicineService.GetExpiredMedicinesAsync();

                var allMedicines = new List<MedicineListDto>();
                if (nearExpiryResult.IsSuccess) allMedicines.AddRange(nearExpiryResult.Data);
                if (expiredResult.IsSuccess) allMedicines.AddRange(expiredResult.Data);

                if (allMedicines.Any())
                {
                    string report = "DANH SÁCH THUỐC SẮP HẾT HẠN/ĐÃ HẾT HẠN\n\n";
                    int index = 1;

                    foreach (var medicine in allMedicines)
                    {
                        report += $"{index}. {medicine.MedicineCode} - {medicine.Name}\n";
                        report += $"   Tình trạng: {(medicine.IsExpired ? "ĐÃ HẾT HẠN" : "SẮP HẾT HẠN")}\n";
                        report += $"   Tồn kho: {medicine.CurrentStock} {medicine.Unit}\n";
                        report += $"   Nhà SX: {medicine.Manufacturer}\n\n";
                        index++;
                    }

                    MessageBox.Show(report, "Báo cáo thuốc hạn sử dụng",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Không có thuốc sắp hết hạn hoặc đã hết hạn!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        #endregion

        #region Helper Methods

        private int GetCurrentUserId()
        {
            // TODO: Lấy từ session/authentication
            // Tạm thời trả về 1 (admin)
            return 1;
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnViewDetail.PerformClick();
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dataGridView1.CurrentRow != null;
            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
            btnViewDetail.Enabled = hasSelection;
            btnImportStock.Enabled = hasSelection;
            btnAdjustStock.Enabled = hasSelection;
        }

        #endregion
    }

    #region Simple Input Form

    // Form đơn giản để nhập liệu
    public class SimpleInputForm : Form
    {
        private TextBox txtInput;
        private Button btnOK;
        private Button btnCancel;
        private Label lblPrompt;

        public string InputValue => txtInput.Text;

        public SimpleInputForm(string title, string prompt, string defaultValue = "")
        {
            InitializeComponent(title, prompt, defaultValue);
        }

        private void InitializeComponent(string title, string prompt, string defaultValue)
        {
            this.Text = title;
            this.Size = new Size(350, 150);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblPrompt = new Label
            {
                Text = prompt,
                Location = new Point(10, 20),
                Size = new Size(320, 20)
            };

            txtInput = new TextBox
            {
                Text = defaultValue,
                Location = new Point(10, 45),
                Size = new Size(320, 25)
            };

            btnOK = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(150, 80),
                Size = new Size(80, 30)
            };

            btnCancel = new Button
            {
                Text = "Hủy",
                DialogResult = DialogResult.Cancel,
                Location = new Point(240, 80),
                Size = new Size(80, 30)
            };

            this.Controls.Add(lblPrompt);
            this.Controls.Add(txtInput);
            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
    }

    #endregion
}