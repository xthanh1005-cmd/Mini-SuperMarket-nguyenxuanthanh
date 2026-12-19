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

        // Phân quyền người dùng: Admin và Warehouse được phép thêm/sửa/xóa sản phẩm; Cashier chỉ xem
        private void ApplyPermissions()
        {
            bool canManage = SessionManager.IsAdmin || SessionManager.IsWarehouse;

            btnAdd.Enabled = canManage;
            btnUpdate.Enabled = canManage;
            btnDelete.Enabled = canManage;
            btnDelete.Text = "Xóa";

            txtBarcode.ReadOnly = !canManage;
            txtProductName.ReadOnly = !canManage;
            cboCategory.Enabled = canManage;
            txtPrice.ReadOnly = !canManage;
            txtStockQuantity.ReadOnly = !canManage;

            txtKeyword.Enabled = true;
            cboFilterCategory.Enabled = true;
            btnSearch.Enabled = true;
            btnLoad.Enabled = true;

            lblCrudHeader.Text = canManage
                ? "THÔNG TIN SẢN PHẨM"
                : "THÔNG TIN SẢN PHẨM (CHỈ XEM)";

            if (SessionManager.IsLoggedIn)
            {
                Text = canManage
                    ? $"Quản lý sản phẩm - Quyền hiện tại: {SessionManager.CurrentRole}"
                    : $"Quản lý sản phẩm (Chỉ xem) - Quyền hiện tại: {SessionManager.CurrentRole}";
            }
        }

        // LOAD FORM: Áp dụng phân quyền, tải danh mục và danh sách sản phẩm
        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsWarehouse && !SessionManager.IsCashier)
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập quản lý sản phẩm!",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                Close();
                return;
            }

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
                FormatProductsGrid();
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

        // Định dạng tiêu đề tiếng Việt và độ rộng cột cho lưới sản phẩm
        private void FormatProductsGrid()
        {
            if (dgvProducts.Columns["ProductId"] is DataGridViewColumn colId)
            {
                colId.HeaderText = "Mã SP";
                colId.FillWeight = 52;
            }
            if (dgvProducts.Columns["Barcode"] is DataGridViewColumn colBarcode)
            {
                colBarcode.HeaderText = "Mã vạch";
                colBarcode.FillWeight = 118;
            }
            if (dgvProducts.Columns["ProductName"] is DataGridViewColumn colName)
            {
                colName.HeaderText = "Tên sản phẩm";
                colName.FillWeight = 175;
            }
            if (dgvProducts.Columns["Price"] is DataGridViewColumn colPrice)
            {
                colPrice.HeaderText = "Giá bán";
                colPrice.DefaultCellStyle.Format = "N0";
                colPrice.FillWeight = 78;
            }
            if (dgvProducts.Columns["StockQuantity"] is DataGridViewColumn colStock)
            {
                colStock.HeaderText = "Tồn kho";
                colStock.FillWeight = 62;
            }
            if (dgvProducts.Columns["CategoryId"] is DataGridViewColumn colCatId)
            {
                colCatId.Visible = false;
            }
            if (dgvProducts.Columns["CategoryName"] is DataGridViewColumn colCatName)
            {
                colCatName.HeaderText = "Nhóm hàng";
                colCatName.FillWeight = 120;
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
            if (!SessionManager.IsAdmin && !SessionManager.IsWarehouse)
            {
                MessageBox.Show(
                    "Bạn không có quyền thêm sản phẩm!\nChỉ Admin hoặc Thủ kho mới được thực hiện chức năng này.",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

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
            if (!SessionManager.IsAdmin && !SessionManager.IsWarehouse)
            {
                MessageBox.Show(
                    "Bạn không có quyền sửa sản phẩm!\nChỉ Admin hoặc Thủ kho mới được thực hiện chức năng này.",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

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

        // DELETE: Xóa sản phẩm (Admin, Warehouse)
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsWarehouse)
            {
                MessageBox.Show(
                    "Bạn không có quyền xóa sản phẩm!\nChỉ Admin hoặc Thủ kho mới được thực hiện chức năng này.",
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
                FormatProductsGrid();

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

            if (SessionManager.IsAdmin || SessionManager.IsWarehouse)
            {
                txtBarcode.Focus();
            }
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
