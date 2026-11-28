
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        // Kết nối đến Web API
        // Kiểm tra port API của bạn trước khi chạy
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7128/api/")
        };

        public FormCategoryManagement()
        {
            InitializeComponent();

            // Gắn các sự kiện cho Form và điều khiển
            this.Load += FormCategoryManagement_Load;

            dgvCategories.CellClick += dgvCategories_CellClick;

            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
        }

        // LOAD FORM: Tự động tải danh sách danh mục
        private async void FormCategoryManagement_Load(
            object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // GET: Lấy danh sách danh mục
        private async Task LoadDataAsync()
        {
            try
            {
                var categories =
                    await _client.GetFromJsonAsync<List<CategoryDto>>(
                        "categories");

                dgvCategories.DataSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối Server: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CLICK NÚT TẢI LẠI
        private async void btnLoad_Click(
            object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // CLICK DÒNG DATAGRIDVIEW: Hiển thị dữ liệu lên TextBox
        private void dgvCategories_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];

                txtId.Text =
                    row.Cells["CategoryId"].Value?.ToString() ?? "";

                txtCategoryName.Text =
                    row.Cells["CategoryName"].Value?.ToString() ?? "";

                txtDescription.Text =
                    row.Cells["Description"].Value?.ToString() ?? "";
            }
        }

        // CREATE: THÊM DANH MỤC
        private async void btnAdd_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!");
                return;
            }

            try
            {
                var newCat = new
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var response = await _client.PostAsJsonAsync(
                    "categories", newCat);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới thành công!");

                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Thêm thất bại: " + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // UPDATE: CẬP NHẬT DANH MỤC
        private async void btnUpdate_Click(
            object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa!");
                return;
            }

            try
            {
                var updateCat = new
                {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var response = await _client.PutAsJsonAsync(
                    $"categories/{id}", updateCat);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!");

                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Cập nhật thất bại: " + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // DELETE: XÓA DANH MỤC
        private async void btnDelete_Click(
            object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa danh mục ID = {id}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    var response = await _client.DeleteAsync(
                        $"categories/{id}");

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa thành công!");

                        await LoadDataAsync();
                        ClearInputs();
                    }
                    else
                    {
                        string error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show("Xóa thất bại: " + error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        // SEARCH: TÌM KIẾM DANH MỤC
        private async void btnSearch_Click(
            object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                string encodedKeyword =
                    Uri.EscapeDataString(keyword);

                var result =
                    await _client.GetFromJsonAsync<List<CategoryDto>>(
                        $"categories/search?keyword={encodedKeyword}");

                dgvCategories.DataSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // XÓA TRẮNG CÁC Ô NHẬP
        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
            txtKeyword.Clear();
        }

        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {

        }
    }

    // DTO: Nhận dữ liệu JSON từ API
    public class CategoryDto
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
