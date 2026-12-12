using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        private bool _isLoadingCategories;

        // Khởi tạo HttpClient có đính kèm JWT Token từ SessionManager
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

        public FormProductManagement()
        {
            InitializeComponent();
            ApplyPermissions();
        }

        // Phân quyền người dùng: chỉ Admin được phép xóa sản phẩm
        private void ApplyPermissions()
        {
            bool isAdmin = string.Equals(
                SessionManager.CurrentRole,
                "Admin",
                StringComparison.OrdinalIgnoreCase);

            bool canAddOrEdit = isAdmin || string.Equals(
                SessionManager.CurrentRole,
                "Cashier",
                StringComparison.OrdinalIgnoreCase);

            btnAdd.Enabled = canAddOrEdit;
            btnUpdate.Enabled = canAddOrEdit;
            btnDelete.Enabled = isAdmin;
            btnDelete.Text = isAdmin ? "Xóa" : "Xóa (Chỉ Admin)";
            btnDelete.Width = isAdmin ? 130 : 150;

            btnSearch.Enabled = true;
            btnLoad.Enabled = true;

            if (SessionManager.IsLoggedIn)
            {
                Text = $"Quản lý sản phẩm - Quyền hiện tại: {SessionManager.CurrentRole}";
            }
        }

        // LOAD FORM: Áp dụng phân quyền, tải danh mục và danh sách sản phẩm
        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            ApplyPermissions();
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        // GET: Tải danh sách nhóm hàng đổ vào ComboBox
        private async Task LoadCategoriesAsync()
        {
            try
            {
                _isLoadingCategories = true;
                using var client = GetAuthenticatedClient();

                var categories =
                    await client.GetFromJsonAsync<List<CategoryDto>>("categories")
                    ?? new List<CategoryDto>();

                cboCategory.DataSource = new List<CategoryDto>(categories);
                cboCategory.DisplayMember = nameof(CategoryDto.CategoryName);
                cboCategory.ValueMember = nameof(CategoryDto.CategoryId);

                var filterList = new List<CategoryDto>
                {
                    new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" }
                };
                filterList.AddRange(categories);

                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.DisplayMember = nameof(CategoryDto.CategoryName);
                cboFilterCategory.ValueMember = nameof(CategoryDto.CategoryId);
                cboFilterCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách nhóm hàng!\n" + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingCategories = false;
            }
        }

        // GET: Tải danh sách sản phẩm (tất cả hoặc lọc theo nhóm hàng)
        private async Task LoadProductsAsync(int? categoryId = null)
        {
            try
            {
                using var client = GetAuthenticatedClient();
                string endpoint = categoryId.HasValue && categoryId.Value > 0
                    ? $"products/by-category/{categoryId.Value}"
                    : "products";

                var products =
                    await client.GetFromJsonAsync<List<ProductDto>>(endpoint)
                    ?? new List<ProductDto>();

                dgvProducts.DataSource = products;

                if (dgvProducts.Columns["Price"] is DataGridViewColumn priceCol)
                {
                    priceCol.DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu sản phẩm!\n" + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Lọc theo nhóm hàng trên ComboBox
        private async void cboFilterCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoadingCategories) return;

            if (cboFilterCategory.SelectedValue is int catId)
            {
                await LoadProductsAsync(catId > 0 ? catId : null);
            }
        }

        // Nút tải lại
        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        // Chọn dòng trên DataGridView
        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

            txtProductId.Text = row.Cells["ProductId"].Value?.ToString() ?? "";
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? "";
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? "";

            if (decimal.TryParse(row.Cells["Price"].Value?.ToString(), out decimal price))
            {
                txtPrice.Text = price.ToString("0.##");
            }
            else
            {
                txtPrice.Text = "0";
            }

            txtStockQuantity.Text = row.Cells["StockQuantity"].Value?.ToString() ?? "0";

            if (int.TryParse(row.Cells["CategoryId"].Value?.ToString(), out int categoryId))
            {
                cboCategory.SelectedValue = categoryId;
            }
        }

        // Kiểm tra dữ liệu nhập
        private bool ValidateInputs(out decimal price, out int stockQuantity, out int categoryId)
        {
            price = 0;
            stockQuantity = 0;
            categoryId = 0;

            if (string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                MessageBox.Show("Vui lòng nhập mã vạch sản phẩm!");
                txtBarcode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm!");
                txtProductName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out price) || price < 0)
            {
                MessageBox.Show("Giá bán phải là số không âm!");
                txtPrice.Focus();
                return false;
            }

            if (!int.TryParse(txtStockQuantity.Text.Trim(), out stockQuantity) || stockQuantity < 0)
            {
                MessageBox.Show("Số lượng tồn kho phải là số nguyên không âm!");
                txtStockQuantity.Focus();
                return false;
            }

            if (cboCategory.SelectedValue is not int selectedCatId || selectedCatId <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!");
                return false;
            }

            categoryId = selectedCatId;
            return true;
        }

        // POST: Thêm sản phẩm
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal price, out int stockQuantity, out int categoryId))
                return;

            try
            {
                using var client = GetAuthenticatedClient();
                var newProduct = new
                {
                    Barcode = txtBarcode.Text.Trim(),
                    ProductName = txtProductName.Text.Trim(),
                    Price = price,
                    StockQuantity = stockQuantity,
                    CategoryId = categoryId
                };

                var response = await client.PostAsJsonAsync("products", newProduct);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm sản phẩm thành công!");
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Thêm thất bại!\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // PUT: Cập nhật sản phẩm
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtProductId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!");
                return;
            }

            if (!ValidateInputs(out decimal price, out int stockQuantity, out int categoryId))
                return;

            try
            {
                using var client = GetAuthenticatedClient();
                var updateProduct = new
                {
                    ProductId = id,
                    Barcode = txtBarcode.Text.Trim(),
                    ProductName = txtProductName.Text.Trim(),
                    Price = price,
                    StockQuantity = stockQuantity,
                    CategoryId = categoryId
                };

                var response = await client.PutAsJsonAsync($"products/{id}", updateProduct);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật sản phẩm thành công!");
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Cập nhật thất bại!\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // DELETE: Xóa sản phẩm (Chỉ Admin)
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Bạn không có quyền xóa sản phẩm!\nChỉ Admin mới được thực hiện chức năng này.",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtProductId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm ID = {id}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.DeleteAsync($"products/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa sản phẩm thành công!");
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Xóa thất bại!\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // GET: Tìm kiếm theo tên sản phẩm hoặc mã vạch
        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadProductsAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                string url = "products/search?keyword=" + Uri.EscapeDataString(keyword);
                var result =
                    await client.GetFromJsonAsync<List<ProductDto>>(url)
                    ?? new List<ProductDto>();

                dgvProducts.DataSource = result;

                if (dgvProducts.Columns["Price"] is DataGridViewColumn priceCol)
                {
                    priceCol.DefaultCellStyle.Format = "N0";
                }

                if (result.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm phù hợp!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // Xóa dữ liệu trên các ô nhập
        private void ClearInputs()
        {
            txtProductId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            txtPrice.Text = "0";
            txtStockQuantity.Text = "0";

            if (cboCategory.Items.Count > 0)
            {
                cboCategory.SelectedIndex = 0;
            }

            txtBarcode.Focus();
        }
    }

    // DTO nhận dữ liệu sản phẩm từ API
    public class ProductDto
    {
        public int ProductId { get; set; }

        public string Barcode { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }

        [Browsable(false)]
        public CategoryDto? Category { get; set; }

        public string CategoryName => Category?.CategoryName ?? string.Empty;
    }
}
