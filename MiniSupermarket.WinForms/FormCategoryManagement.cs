
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        // ==========================================
        // 1. KHỞI TẠO HTTP CLIENT CÓ JWT TOKEN
        // ==========================================
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7128/api/")
            };

            if (!string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SessionManager.JwtToken
                    );
            }

            return client;
        }

        // ==========================================
        // 2. CONSTRUCTOR
        // ==========================================
        public FormCategoryManagement()
        {
            InitializeComponent();

            // Thiết lập quyền theo tài khoản đăng nhập
            ApplyPermissions();
        }

        // ==========================================
        // 3. PHÂN QUYỀN NGƯỜI DÙNG
        // ==========================================
        private void ApplyPermissions()
        {
            bool isAdmin = string.Equals(
                SessionManager.CurrentRole,
                "Admin",
                StringComparison.OrdinalIgnoreCase
            );

            bool canAddOrEdit = isAdmin || string.Equals(
                SessionManager.CurrentRole,
                "Cashier",
                StringComparison.OrdinalIgnoreCase
            );

            // Admin và Cashier (nhân viên) đều được thêm, sửa; chỉ Admin được xóa
            btnAdd.Enabled = canAddOrEdit;
            btnUpdate.Enabled = canAddOrEdit;
            btnDelete.Enabled = isAdmin;
            btnDelete.Text = isAdmin ? "Xóa" : "Xóa (Chỉ Admin)";

            // Admin và Cashier đều được tìm kiếm, tải lại
            btnSearch.Enabled = true;
            btnLoad.Enabled = true;

            this.Text =
                $"Quản lý nhóm hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
        }

        // ==========================================
        // 4. LOAD FORM
        // ==========================================
        private async void FormCategoryManagement_Load(
            object sender,
            EventArgs e)
        {
            ApplyPermissions();

            await LoadDataAsync();
        }

        // ==========================================
        // 5. GET: LẤY DANH SÁCH NHÓM HÀNG
        // GET /api/categories
        // ==========================================
        private async Task LoadDataAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();

                var categories =
                    await client.GetFromJsonAsync<List<CategoryDto>>(
                        "categories"
                    );

                dgvCategories.DataSource = categories;

                // Đặt tên cột hiển thị
                if (dgvCategories.Columns.Count > 0)
                {
                    if (dgvCategories.Columns["CategoryId"] is DataGridViewColumn colId)
                        colId.HeaderText = "Mã nhóm hàng";

                    if (dgvCategories.Columns["CategoryName"] is DataGridViewColumn colName)
                        colName.HeaderText = "Tên nhóm hàng";

                    if (dgvCategories.Columns["Description"] is DataGridViewColumn colDesc)
                        colDesc.HeaderText = "Mô tả";
                }

                dgvCategories.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách nhóm hàng!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 6. BUTTON: TẢI LẠI
        // ==========================================
        private async void btnLoad_Click(
            object sender,
            EventArgs e)
        {
            txtKeyword.Clear();
            ClearInputs();

            await LoadDataAsync();
        }

        // ==========================================
        // 7. CLICK DÒNG DATAGRIDVIEW
        // HIỂN THỊ THÔNG TIN LÊN TEXTBOX
        // ==========================================
        private void dgvCategories_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCategories.Rows[e.RowIndex];

            txtId.Text =
                row.Cells["CategoryId"].Value?.ToString() ?? "";

            txtCategoryName.Text =
                row.Cells["CategoryName"].Value?.ToString() ?? "";

            txtDescription.Text =
                row.Cells["Description"].Value?.ToString() ?? "";
        }

        // ==========================================
        // 8. CREATE: THÊM NHÓM HÀNG
        // POST /api/categories
        // ADMIN VÀ CASHIER
        // ==========================================
        private async void btnAdd_Click(
            object sender,
            EventArgs e)
        {
            if (!btnAdd.Enabled)
                return;

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên nhóm hàng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCategoryName.Focus();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();

                var newCat = new
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var response = await client.PostAsJsonAsync(
                    "categories",
                    newCat
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Thêm nhóm hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    ClearInputs();
                    await LoadDataAsync();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Thêm nhóm hàng thất bại!\n" + error,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối API: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 9. UPDATE: CẬP NHẬT NHÓM HÀNG
        // PUT /api/categories/{id}
        // ADMIN VÀ CASHIER
        // ==========================================
        private async void btnUpdate_Click(
            object sender,
            EventArgs e)
        {
            if (!btnUpdate.Enabled)
                return;

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn nhóm hàng cần sửa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show(
                    "Tên nhóm hàng không được để trống!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCategoryName.Focus();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();

                var updateCat = new
                {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var response = await client.PutAsJsonAsync(
                    $"categories/{id}",
                    updateCat
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Cập nhật nhóm hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    ClearInputs();
                    await LoadDataAsync();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Cập nhật thất bại!\n" + error,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối API: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 10. DELETE: XÓA NHÓM HÀNG
        // DELETE /api/categories/{id}
        // CHỈ ADMIN
        // ==========================================
        private async void btnDelete_Click(
            object sender,
            EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Bạn không có quyền xóa nhóm hàng!\n" +
                    "Chỉ Admin mới được thực hiện chức năng này.",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!btnDelete.Enabled)
                return;

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn nhóm hàng cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa nhóm hàng ID = {id}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var client = GetAuthenticatedClient();

                var response = await client.DeleteAsync(
                    $"categories/{id}"
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Xóa nhóm hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    ClearInputs();
                    await LoadDataAsync();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Xóa nhóm hàng thất bại!\n" + error,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối API: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 11. SEARCH: TÌM KIẾM NHÓM HÀNG
        // GET /api/categories/search?keyword=...
        // ADMIN VÀ CASHIER
        // ==========================================
        private async void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();

                string encodedKeyword =
                    Uri.EscapeDataString(keyword);

                var result =
                    await client.GetFromJsonAsync<List<CategoryDto>>(
                        $"categories/search?keyword={encodedKeyword}"
                    );

                dgvCategories.DataSource = result;

                if (dgvCategories.Columns.Count > 0)
                {
                    if (dgvCategories.Columns["CategoryId"] is DataGridViewColumn colId)
                        colId.HeaderText = "Mã nhóm hàng";

                    if (dgvCategories.Columns["CategoryName"] is DataGridViewColumn colName)
                        colName.HeaderText = "Tên nhóm hàng";

                    if (dgvCategories.Columns["Description"] is DataGridViewColumn colDesc)
                        colDesc.HeaderText = "Mô tả";
                }

                dgvCategories.ClearSelection();

                if (result == null || result.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy nhóm hàng phù hợp!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 12. TÌM KIẾM KHI THAY ĐỔI TỪ KHÓA
        // ==========================================
        private void txtKeyword_TextChanged(
            object sender,
            EventArgs e)
        {
            // Tìm kiếm khi nhấn nút Tìm kiếm.
        }

        // ==========================================
        // 13. XÓA TRẮNG CÁC Ô NHẬP
        // ==========================================
        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();

            dgvCategories.ClearSelection();
        }
    }

    // ==========================================
    // DTO: NHẬN DỮ LIỆU JSON TỪ API
    // ==========================================
    public class CategoryDto
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
