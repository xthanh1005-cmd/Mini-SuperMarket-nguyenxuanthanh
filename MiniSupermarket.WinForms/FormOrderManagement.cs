using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderManagement : Form
    {
        private List<OrderSummaryDto> _orders = new();
        private List<ProductDto> _products = new();

        public FormOrderManagement()
        {
            InitializeComponent();
            cboStatus.Items.Clear();
            cboStatus.Items.AddRange(new object[] { "Hoàn thành", "Đang xử lý", "Đã hủy" });
            cboStatus.SelectedIndex = 0;
        }

        private async void FormOrderManagement_Load(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsCashier)
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập quản lý hóa đơn!",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                Close();
                return;
            }

            ApplyPermissions();
            await LoadCustomersComboAsync();
            await LoadProductsComboAsync();
            await LoadOrdersAsync();
        }

        private void ApplyPermissions()
        {
            bool isAdmin = SessionManager.IsAdmin;

            btnAdd.Enabled = isAdmin;
            btnUpdate.Enabled = isAdmin;
            btnDelete.Enabled = isAdmin;

            cboCustomer.Enabled = isAdmin;
            cboProduct.Enabled = isAdmin;
            numQuantity.Enabled = isAdmin;
            cboStatus.Enabled = isAdmin;
            txtNote.ReadOnly = !isAdmin;

            btnSearch.Enabled = true;
            btnLoad.Enabled = true;

            lblCrudHeader.Text = isAdmin
                ? "THÔNG TIN HÓA ĐƠN"
                : "THÔNG TIN HÓA ĐƠN (CHỈ XEM)";
            Text = isAdmin
                ? "Quản lý hóa đơn"
                : "Quản lý hóa đơn (Chỉ xem)";
        }

        private async Task LoadCustomersComboAsync()
        {
            try
            {
                var customers = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>("customers")
                    ?? new List<CustomerDto>();

                var list = new List<CustomerDto>
                {
                    new CustomerDto { CustomerId = 0, CustomerName = "-- Khách lẻ --" }
                };
                list.AddRange(customers);

                cboCustomer.DataSource = list;
                cboCustomer.DisplayMember = nameof(CustomerDto.CustomerName);
                cboCustomer.ValueMember = nameof(CustomerDto.CustomerId);
                cboCustomer.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách khách hàng!\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsComboAsync()
        {
            try
            {
                _products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products")
                    ?? new List<ProductDto>();

                var choices = _products.Select(p => new ProductChoiceDto
                {
                    ProductId = p.ProductId,
                    DisplayText = $"{p.ProductName} ({p.Price:N0}đ - Tồn: {p.StockQuantity})"
                }).ToList();

                cboProduct.DataSource = choices;
                cboProduct.DisplayMember = nameof(ProductChoiceDto.DisplayText);
                cboProduct.ValueMember = nameof(ProductChoiceDto.ProductId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách sản phẩm!\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                _orders = await ApiClientService.Client.GetFromJsonAsync<List<OrderSummaryDto>>("orders")
                    ?? new List<OrderSummaryDto>();

                dgvOrders.DataSource = _orders;
                FormatOrdersGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách hóa đơn!\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatOrdersGrid()
        {
            if (dgvOrders.Columns["OrderId"] is DataGridViewColumn colId)
            {
                colId.HeaderText = "Mã HĐ";
                colId.FillWeight = 72;
            }
            if (dgvOrders.Columns["OrderDate"] is DataGridViewColumn colDate)
            {
                colDate.HeaderText = "Ngày lập";
                colDate.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                colDate.FillWeight = 104;
            }
            if (dgvOrders.Columns["CustomerName"] is DataGridViewColumn colCust)
            {
                colCust.HeaderText = "Khách hàng";
                colCust.FillWeight = 112;
            }
            if (dgvOrders.Columns["StaffName"] is DataGridViewColumn colStaff)
            {
                colStaff.HeaderText = "Nhân viên";
                colStaff.FillWeight = 98;
            }
            if (dgvOrders.Columns["ItemCount"] is DataGridViewColumn colCount)
            {
                colCount.HeaderText = "Số SP";
                colCount.FillWeight = 66;
            }
            if (dgvOrders.Columns["TotalAmount"] is DataGridViewColumn colTotal)
            {
                colTotal.HeaderText = "Tổng tiền";
                colTotal.DefaultCellStyle.Format = "N0";
                colTotal.FillWeight = 82;
            }
            if (dgvOrders.Columns["Status"] is DataGridViewColumn colStatus)
            {
                colStatus.HeaderText = "Trạng thái";
                colStatus.FillWeight = 84;
            }
            if (dgvOrders.Columns["Note"] is DataGridViewColumn colNote)
            {
                colNote.HeaderText = "Ghi chú";
                colNote.FillWeight = 92;
            }
        }

        private void dgvOrders_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvOrders.Rows[e.RowIndex].DataBoundItem is not OrderSummaryDto order)
                return;

            txtOrderId.Text = order.OrderId.ToString();
            txtTotalAmount.Text = order.TotalAmount.ToString("N0");
            txtNote.Text = order.Note ?? string.Empty;

            int statusIdx = cboStatus.FindStringExact(order.Status);
            cboStatus.SelectedIndex = statusIdx >= 0 ? statusIdx : 0;

            int custIdx = cboCustomer.FindStringExact(order.CustomerName);
            cboCustomer.SelectedIndex = custIdx >= 0 ? custIdx : 0;

            cboCustomer.Enabled = false;
            cboProduct.Enabled = false;
            numQuantity.Enabled = false;
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Chỉ Admin mới có quyền thêm hóa đơn!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboProduct.SelectedValue is not int productId || productId <= 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để tạo hóa đơn mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? customerId = cboCustomer.SelectedValue is int cid && cid > 0 ? cid : null;
            int qty = (int)numQuantity.Value;

            try
            {
                var payload = new
                {
                    CustomerId = customerId,
                    Note = txtNote.Text.Trim(),
                    Items = new[] { new { ProductId = productId, Quantity = qty } }
                };

                var response = await ApiClientService.Client.PostAsJsonAsync("orders", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm hóa đơn mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    await LoadProductsComboAsync();
                    await LoadOrdersAsync();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Thêm hóa đơn thất bại!\n" + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Chỉ Admin mới có quyền sửa hóa đơn!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtOrderId.Text, out int orderId))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần cập nhật từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var payload = new
                {
                    Status = cboStatus.SelectedItem?.ToString() ?? "Hoàn thành",
                    Note = txtNote.Text.Trim()
                };

                var response = await ApiClientService.Client.PutAsJsonAsync($"orders/{orderId}", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    await LoadOrdersAsync();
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
                MessageBox.Show("Chỉ Admin mới có quyền xóa hóa đơn!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtOrderId.Text, out int orderId))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa hóa đơn #{orderId}? (Tồn kho sản phẩm sẽ được hoàn lại)",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                var response = await ApiClientService.Client.DeleteAsync($"orders/{orderId}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    await LoadProductsComboAsync();
                    await LoadOrdersAsync();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Xóa hóa đơn thất bại!\n" + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadOrdersAsync();
                return;
            }

            try
            {
                string url = "orders/search?keyword=" + Uri.EscapeDataString(keyword);
                var orders = await ApiClientService.Client.GetFromJsonAsync<List<OrderSummaryDto>>(url)
                    ?? new List<OrderSummaryDto>();

                dgvOrders.DataSource = orders;
                FormatOrdersGrid();

                if (orders.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            ClearInputs();
            await LoadCustomersComboAsync();
            await LoadProductsComboAsync();
            await LoadOrdersAsync();
        }

        private void ClearInputs()
        {
            bool isAdmin = SessionManager.IsAdmin;
            txtOrderId.Clear();
            txtTotalAmount.Text = "0";
            txtNote.Clear();
            cboCustomer.Enabled = isAdmin;
            cboProduct.Enabled = isAdmin;
            numQuantity.Enabled = isAdmin;
            cboStatus.Enabled = isAdmin;
            txtNote.ReadOnly = !isAdmin;
            numQuantity.Value = 1;
            if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;
            if (cboProduct.Items.Count > 0) cboProduct.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            dgvOrders.ClearSelection();
        }

        private sealed class ProductChoiceDto
        {
            public int ProductId { get; set; }
            public string DisplayText { get; set; } = string.Empty;
        }
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
    }

    public class OrderSummaryDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string StaffName { get; set; } = string.Empty;
        public int ItemCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Note { get; set; }
    }

    public class OrderDetailItemDto
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
    }
}
