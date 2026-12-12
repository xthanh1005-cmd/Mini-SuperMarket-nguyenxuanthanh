using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderManagement : Form
    {
        private readonly List<CartItemDto> _cart = new();
        private List<ProductDto> _products = new();
        private int? _selectedOrderId;

        private static HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7128/api/")
            };

            if (!string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }

            return client;
        }

        public FormOrderManagement()
        {
            InitializeComponent();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            bool isAdmin = SessionManager.IsAdmin;
            btnDeleteOrder.Enabled = isAdmin;
            btnDeleteOrder.Text = isAdmin ? "Xóa đơn" : "Xóa đơn (Chỉ Admin)";

            if (SessionManager.IsLoggedIn)
            {
                Text = $"Quản lý đơn hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
            }
        }

        private async void FormOrderManagement_Load(object? sender, EventArgs e)
        {
            ApplyPermissions();
            await LoadCustomersComboAsync();
            await LoadProductsComboAsync();
            await LoadOrdersAsync();
            RefreshCartGrid();
        }

        private async Task LoadCustomersComboAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers")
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
                MessageBox.Show("Không thể tải danh sách khách hàng!\n" + ex.Message);
            }
        }

        private async Task LoadProductsComboAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                _products = await client.GetFromJsonAsync<List<ProductDto>>("products")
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
                MessageBox.Show("Không thể tải danh sách sản phẩm!\n" + ex.Message);
            }
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var orders = await client.GetFromJsonAsync<List<OrderSummaryDto>>("orders")
                    ?? new List<OrderSummaryDto>();

                dgvOrders.DataSource = orders;
                FormatOrdersGrid();

                if (orders.Count > 0)
                {
                    _selectedOrderId = orders[0].OrderId;
                    await LoadOrderDetailsAsync(orders[0].OrderId);
                }
                else
                {
                    _selectedOrderId = null;
                    dgvOrderDetails.DataSource = new List<OrderDetailItemDto>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách đơn hàng!\n" + ex.Message);
            }
        }

        private async Task LoadOrderDetailsAsync(int orderId)
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var details = await client.GetFromJsonAsync<List<OrderDetailItemDto>>($"orderdetails/by-order/{orderId}")
                    ?? new List<OrderDetailItemDto>();

                dgvOrderDetails.DataSource = details;

                if (dgvOrderDetails.Columns["OrderDetailId"] is DataGridViewColumn colId)
                    colId.HeaderText = "Mã CT";
                if (dgvOrderDetails.Columns["OrderId"] is DataGridViewColumn colOrderId)
                    colOrderId.Visible = false;
                if (dgvOrderDetails.Columns["ProductId"] is DataGridViewColumn colProdId)
                    colProdId.Visible = false;
                if (dgvOrderDetails.Columns["ProductName"] is DataGridViewColumn colName)
                    colName.HeaderText = "Sản phẩm";
                if (dgvOrderDetails.Columns["Quantity"] is DataGridViewColumn colQty)
                    colQty.HeaderText = "SL";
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
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải chi tiết đơn hàng!\n" + ex.Message);
            }
        }

        private void FormatOrdersGrid()
        {
            if (dgvOrders.Columns["OrderId"] is DataGridViewColumn colId)
                colId.HeaderText = "Mã ĐH";
            if (dgvOrders.Columns["OrderDate"] is DataGridViewColumn colDate)
            {
                colDate.HeaderText = "Ngày lập";
                colDate.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvOrders.Columns["CustomerName"] is DataGridViewColumn colCust)
                colCust.HeaderText = "Khách hàng";
            if (dgvOrders.Columns["StaffName"] is DataGridViewColumn colStaff)
                colStaff.HeaderText = "Nhân viên";
            if (dgvOrders.Columns["ItemCount"] is DataGridViewColumn colCount)
                colCount.HeaderText = "Số SP";
            if (dgvOrders.Columns["TotalAmount"] is DataGridViewColumn colTotal)
            {
                colTotal.HeaderText = "Tổng tiền";
                colTotal.DefaultCellStyle.Format = "N0";
            }
            if (dgvOrders.Columns["Status"] is DataGridViewColumn colStatus)
                colStatus.HeaderText = "Trạng thái";
            if (dgvOrders.Columns["Note"] is DataGridViewColumn colNote)
                colNote.HeaderText = "Ghi chú";
        }

        private void btnAddItem_Click(object? sender, EventArgs e)
        {
            if (cboProduct.SelectedValue is not int productId)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            var product = _products.FirstOrDefault(p => p.ProductId == productId);
            if (product == null) return;

            int qty = (int)numQuantity.Value;
            var existing = _cart.FirstOrDefault(c => c.ProductId == productId);
            int totalRequested = qty + (existing?.Quantity ?? 0);

            if (totalRequested > product.StockQuantity)
            {
                MessageBox.Show($"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!");
                return;
            }

            if (existing != null)
            {
                existing.Quantity += qty;
                existing.SubTotal = existing.Quantity * existing.UnitPrice;
            }
            else
            {
                _cart.Add(new CartItemDto
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    UnitPrice = product.Price,
                    Quantity = qty,
                    SubTotal = product.Price * qty
                });
            }

            numQuantity.Value = 1;
            RefreshCartGrid();
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm trong giỏ cần bỏ!");
                return;
            }

            if (int.TryParse(dgvCart.CurrentRow.Cells["ProductId"].Value?.ToString(), out int productId))
            {
                var item = _cart.FirstOrDefault(c => c.ProductId == productId);
                if (item != null)
                {
                    _cart.Remove(item);
                    RefreshCartGrid();
                }
            }
        }

        private void RefreshCartGrid()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.ToList();

            if (dgvCart.Columns["ProductId"] is DataGridViewColumn colId)
                colId.HeaderText = "Mã SP";
            if (dgvCart.Columns["ProductName"] is DataGridViewColumn colName)
                colName.HeaderText = "Tên sản phẩm";
            if (dgvCart.Columns["UnitPrice"] is DataGridViewColumn colPrice)
            {
                colPrice.HeaderText = "Đơn giá";
                colPrice.DefaultCellStyle.Format = "N0";
            }
            if (dgvCart.Columns["Quantity"] is DataGridViewColumn colQty)
                colQty.HeaderText = "Số lượng";
            if (dgvCart.Columns["SubTotal"] is DataGridViewColumn colSub)
            {
                colSub.HeaderText = "Thành tiền";
                colSub.DefaultCellStyle.Format = "N0";
            }

            decimal total = _cart.Sum(c => c.SubTotal);
            lblCartTotal.Text = $"Tổng tiền: {total:N0} VNĐ";
        }

        private async void btnCreateOrder_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống! Vui lòng thêm sản phẩm trước khi tạo đơn.");
                return;
            }

            int? customerId = cboCustomer.SelectedValue is int cid && cid > 0 ? cid : null;

            try
            {
                using var client = GetAuthenticatedClient();
                var payload = new
                {
                    CustomerId = customerId,
                    Note = txtNote.Text.Trim(),
                    Items = _cart.Select(c => new
                    {
                        c.ProductId,
                        c.Quantity
                    }).ToList()
                };

                var response = await client.PostAsJsonAsync("orders", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tạo đơn hàng thành công! Đã tự động trừ tồn kho và tích điểm khách hàng.");
                    _cart.Clear();
                    txtNote.Clear();
                    cboCustomer.SelectedIndex = 0;
                    RefreshCartGrid();
                    await LoadProductsComboAsync();
                    await LoadOrdersAsync();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Tạo đơn hàng thất bại!\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo đơn hàng: " + ex.Message);
            }
        }

        private async void dgvOrders_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (int.TryParse(dgvOrders.Rows[e.RowIndex].Cells["OrderId"].Value?.ToString(), out int orderId))
            {
                _selectedOrderId = orderId;
                await LoadOrderDetailsAsync(orderId);
            }
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            await LoadCustomersComboAsync();
            await LoadProductsComboAsync();
            await LoadOrdersAsync();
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
                using var client = GetAuthenticatedClient();
                string url = "orders/search?keyword=" + Uri.EscapeDataString(keyword);
                var orders = await client.GetFromJsonAsync<List<OrderSummaryDto>>(url)
                    ?? new List<OrderSummaryDto>();

                dgvOrders.DataSource = orders;
                FormatOrdersGrid();

                if (orders.Count > 0)
                {
                    _selectedOrderId = orders[0].OrderId;
                    await LoadOrderDetailsAsync(orders[0].OrderId);
                }
                else
                {
                    _selectedOrderId = null;
                    dgvOrderDetails.DataSource = new List<OrderDetailItemDto>();
                    MessageBox.Show("Không tìm thấy đơn hàng phù hợp!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm đơn hàng: " + ex.Message);
            }
        }

        private async void btnDeleteOrder_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show(
                    "Chỉ Admin mới có quyền xóa đơn hàng!",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!_selectedOrderId.HasValue)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần xóa!");
                return;
            }

            int orderId = _selectedOrderId.Value;
            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa đơn hàng #{orderId}? (Tồn kho sản phẩm sẽ được hoàn lại)",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.DeleteAsync($"orders/{orderId}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa đơn hàng thành công!");
                    await LoadProductsComboAsync();
                    await LoadOrdersAsync();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Xóa đơn hàng thất bại!\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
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
