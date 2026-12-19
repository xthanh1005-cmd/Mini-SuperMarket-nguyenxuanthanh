using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderDetailManagement : Form
    {
        private List<OrderDetailItemDto> _allDetails = new();
        private List<ProductDto> _products = new();
        private List<OrderSummaryDto> _orders = new();
        private bool _isLoadingCombos;
        private decimal _currentUnitPrice;

        public FormOrderDetailManagement()
        {
            InitializeComponent();
        }

        private async void FormOrderDetailManagement_Load(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsCashier)
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chi tiết hóa đơn!",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                Close();
                return;
            }

            ApplyPermissions();
            await LoadCombosAsync();
            await LoadOrderDetailsAsync();
        }

        private void ApplyPermissions()
        {
            bool isAdmin = SessionManager.IsAdmin;

            btnAdd.Enabled = isAdmin;
            btnUpdate.Enabled = isAdmin;
            btnDelete.Enabled = isAdmin;

            cboOrder.Enabled = isAdmin;
            cboProduct.Enabled = isAdmin;
            numQuantity.Enabled = isAdmin;

            txtKeyword.Enabled = true;
            cboFilterOrder.Enabled = true;
            btnSearch.Enabled = true;
            btnLoad.Enabled = true;

            lblCrudHeader.Text = isAdmin
                ? "THÔNG TIN CHI TIẾT HÓA ĐƠN"
                : "THÔNG TIN CHI TIẾT HÓA ĐƠN (CHỈ XEM)";
            Text = isAdmin
                ? "Chi tiết hóa đơn"
                : "Chi tiết hóa đơn (Chỉ xem)";
        }

        private async Task LoadCombosAsync()
        {
            try
            {
                _isLoadingCombos = true;

                _orders = await ApiClientService.Client.GetFromJsonAsync<List<OrderSummaryDto>>("orders")
                    ?? new List<OrderSummaryDto>();
                _products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products")
                    ?? new List<ProductDto>();

                var orderChoices = _orders.Select(o => new OrderChoiceDto
                {
                    OrderId = o.OrderId,
                    DisplayText = $"#{o.OrderId} - {o.CustomerName} ({o.TotalAmount:N0}đ)"
                }).ToList();

                cboOrder.DataSource = new List<OrderChoiceDto>(orderChoices);
                cboOrder.DisplayMember = nameof(OrderChoiceDto.DisplayText);
                cboOrder.ValueMember = nameof(OrderChoiceDto.OrderId);

                var filterChoices = new List<OrderChoiceDto>
                {
                    new OrderChoiceDto { OrderId = 0, DisplayText = "-- Tất cả hóa đơn --" }
                };
                filterChoices.AddRange(orderChoices);

                cboFilterOrder.DataSource = filterChoices;
                cboFilterOrder.DisplayMember = nameof(OrderChoiceDto.DisplayText);
                cboFilterOrder.ValueMember = nameof(OrderChoiceDto.OrderId);
                cboFilterOrder.SelectedIndex = 0;

                var productChoices = _products.Select(p => new DetailProductChoiceDto
                {
                    ProductId = p.ProductId,
                    DisplayText = $"{p.ProductName} ({p.Price:N0}đ - Tồn: {p.StockQuantity})",
                    Price = p.Price
                }).ToList();

                cboProduct.DataSource = productChoices;
                cboProduct.DisplayMember = nameof(DetailProductChoiceDto.DisplayText);
                cboProduct.ValueMember = nameof(DetailProductChoiceDto.ProductId);

                UpdateSelectedProductPrice();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu hóa đơn/sản phẩm!\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingCombos = false;
            }
        }

        private async Task LoadOrderDetailsAsync(int? filterOrderId = null)
        {
            try
            {
                string endpoint = filterOrderId.HasValue && filterOrderId.Value > 0
                    ? $"orderdetails/by-order/{filterOrderId.Value}"
                    : "orderdetails";

                _allDetails = await ApiClientService.Client.GetFromJsonAsync<List<OrderDetailItemDto>>(endpoint)
                    ?? new List<OrderDetailItemDto>();

                dgvOrderDetails.DataSource = _allDetails;
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải chi tiết hóa đơn!\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGridColumns()
        {
            if (dgvOrderDetails.Columns["OrderDetailId"] is DataGridViewColumn colId)
                colId.HeaderText = "Mã CT";
            if (dgvOrderDetails.Columns["OrderId"] is DataGridViewColumn colOrder)
                colOrder.HeaderText = "Mã HĐ";
            if (dgvOrderDetails.Columns["ProductId"] is DataGridViewColumn colProdId)
                colProdId.HeaderText = "Mã SP";
            if (dgvOrderDetails.Columns["ProductName"] is DataGridViewColumn colName)
                colName.HeaderText = "Tên sản phẩm";
            if (dgvOrderDetails.Columns["Quantity"] is DataGridViewColumn colQty)
                colQty.HeaderText = "Số lượng";
            if (dgvOrderDetails.Columns["UnitPrice"] is DataGridViewColumn colPrice)
            {
                colPrice.HeaderText = "Đơn giá";
                colPrice.DefaultCellStyle.Format = "N0";
            }
            if (dgvOrderDetails.Columns["SubTotal"] is DataGridViewColumn colSub)
            {
                colSub.HeaderText = "Thành tiền";
                colSub.DefaultCellStyle.Format = "N0";
            }
        }

        private void cboProduct_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoadingCombos || !cboProduct.Enabled) return;
            UpdateSelectedProductPrice();
        }

        private void UpdateSelectedProductPrice()
        {
            if (cboProduct.SelectedItem is DetailProductChoiceDto choice)
            {
                _currentUnitPrice = choice.Price;
            }
            else
            {
                _currentUnitPrice = 0;
            }
            txtUnitPrice.Text = _currentUnitPrice.ToString("N0");
            UpdateSubTotalPreview();
        }

        private void numQuantity_ValueChanged(object? sender, EventArgs e)
        {
            UpdateSubTotalPreview();
        }

        private void UpdateSubTotalPreview()
        {
            decimal subTotal = _currentUnitPrice * numQuantity.Value;
            txtSubTotal.Text = subTotal.ToString("N0");
        }

        private async void cboFilterOrder_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoadingCombos) return;

            if (cboFilterOrder.SelectedValue is int orderId)
            {
                await LoadOrderDetailsAsync(orderId > 0 ? orderId : null);
            }
        }

        private void dgvOrderDetails_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvOrderDetails.Rows[e.RowIndex].DataBoundItem is not OrderDetailItemDto item)
                return;

            txtOrderDetailId.Text = item.OrderDetailId.ToString();
            cboOrder.SelectedValue = item.OrderId;
            cboProduct.SelectedValue = item.ProductId;
            _currentUnitPrice = item.UnitPrice;
            txtUnitPrice.Text = item.UnitPrice.ToString("N0");
            numQuantity.Value = Math.Max(numQuantity.Minimum, Math.Min(numQuantity.Maximum, item.Quantity));
            txtSubTotal.Text = item.SubTotal.ToString("N0");

            cboOrder.Enabled = false;
            cboProduct.Enabled = false;
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Chỉ Admin mới có quyền thêm chi tiết hóa đơn!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboOrder.SelectedValue is not int orderId || orderId <= 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboProduct.SelectedValue is not int productId || productId <= 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var payload = new
                {
                    OrderId = orderId,
                    ProductId = productId,
                    Quantity = (int)numQuantity.Value
                };

                var response = await ApiClientService.Client.PostAsJsonAsync("orderdetails", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm chi tiết hóa đơn thành công! (Đã đồng bộ tồn kho & tổng tiền)", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    int? selectedFilter = cboFilterOrder.SelectedValue is int fid && fid > 0 ? fid : null;
                    await LoadCombosAsync();
                    if (selectedFilter.HasValue)
                    {
                        cboFilterOrder.SelectedValue = selectedFilter.Value;
                    }
                    await LoadOrderDetailsAsync(selectedFilter);
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Thêm thất bại!\n" + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Chỉ Admin mới có quyền sửa chi tiết hóa đơn!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtOrderDetailId.Text, out int detailId))
            {
                MessageBox.Show("Vui lòng chọn dòng chi tiết hóa đơn cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var payload = new { Quantity = (int)numQuantity.Value };
                var response = await ApiClientService.Client.PutAsJsonAsync($"orderdetails/{detailId}", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật số lượng thành công! (Đã đồng bộ tồn kho & tổng tiền)", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    int? selectedFilter = cboFilterOrder.SelectedValue is int fid && fid > 0 ? fid : null;
                    await LoadCombosAsync();
                    if (selectedFilter.HasValue)
                    {
                        cboFilterOrder.SelectedValue = selectedFilter.Value;
                    }
                    await LoadOrderDetailsAsync(selectedFilter);
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Cập nhật thất bại!\n" + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Chỉ Admin mới có quyền xóa chi tiết hóa đơn!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtOrderDetailId.Text, out int detailId))
            {
                MessageBox.Show("Vui lòng chọn dòng chi tiết cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa chi tiết hóa đơn #{detailId}? (Tồn kho & tổng tiền sẽ được cập nhật lại)",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                var response = await ApiClientService.Client.DeleteAsync($"orderdetails/{detailId}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa chi tiết hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    int? selectedFilter = cboFilterOrder.SelectedValue is int fid && fid > 0 ? fid : null;
                    await LoadCombosAsync();
                    if (selectedFilter.HasValue)
                    {
                        cboFilterOrder.SelectedValue = selectedFilter.Value;
                    }
                    await LoadOrderDetailsAsync(selectedFilter);
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Xóa thất bại!\n" + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                dgvOrderDetails.DataSource = _allDetails;
                FormatGridColumns();
                return;
            }

            var filtered = _allDetails.Where(d =>
                d.OrderDetailId.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                d.OrderId.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                d.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvOrderDetails.DataSource = filtered;
            FormatGridColumns();

            if (filtered.Count == 0)
            {
                MessageBox.Show("Không tìm thấy chi tiết hóa đơn phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            ClearInputs();
            await LoadCombosAsync();
            await LoadOrderDetailsAsync();
        }

        private void ClearInputs()
        {
            bool isAdmin = SessionManager.IsAdmin;
            txtOrderDetailId.Clear();
            cboOrder.Enabled = isAdmin;
            cboProduct.Enabled = isAdmin;
            numQuantity.Enabled = isAdmin;
            numQuantity.Value = 1;
            UpdateSelectedProductPrice();
            dgvOrderDetails.ClearSelection();
        }

        private sealed class OrderChoiceDto
        {
            public int OrderId { get; set; }
            public string DisplayText { get; set; } = string.Empty;
        }

        private sealed class DetailProductChoiceDto
        {
            public int ProductId { get; set; }
            public string DisplayText { get; set; } = string.Empty;
            public decimal Price { get; set; }
        }
    }
}
