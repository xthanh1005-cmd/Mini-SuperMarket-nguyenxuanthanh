using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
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

        public FormUserManagement()
        {
            InitializeComponent();
            cboRole.Items.Clear();
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            bool isAdmin = SessionManager.IsAdmin;
            btnAdd.Enabled = isAdmin;
            btnUpdate.Enabled = isAdmin;
            btnDelete.Enabled = isAdmin;
            btnResetPassword.Enabled = isAdmin;
            btnToggleLock.Enabled = isAdmin;
            btnDelete.Text = isAdmin ? "Xóa" : "Xóa (Chỉ Admin)";

            if (SessionManager.IsLoggedIn)
            {
                Text = $"Quản lý tài khoản - Quyền hiện tại: {SessionManager.CurrentRole}";
            }
        }

        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            ApplyPermissions();

            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show(
                    "Chỉ tài khoản Admin mới có quyền quản lý người dùng!",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var users = await client.GetFromJsonAsync<List<UserDto>>("users")
                    ?? new List<UserDto>();

                dgvUsers.DataSource = users;
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách tài khoản!\n" + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void FormatGridColumns()
        {
            if (dgvUsers.Columns["UserId"] is DataGridViewColumn colId)
                colId.HeaderText = "Mã TK";
            if (dgvUsers.Columns["Username"] is DataGridViewColumn colUser)
                colUser.HeaderText = "Tên đăng nhập";
            if (dgvUsers.Columns["FullName"] is DataGridViewColumn colName)
                colName.HeaderText = "Họ và tên";
            if (dgvUsers.Columns["Role"] is DataGridViewColumn colRole)
                colRole.HeaderText = "Vai trò";
            if (dgvUsers.Columns["IsActive"] is DataGridViewColumn colActive)
                colActive.HeaderText = "Hoạt động";
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            ClearInputs();
            await LoadUsersAsync();
        }

        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
            txtUserId.Text = row.Cells["UserId"].Value?.ToString() ?? "";
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
            txtUsername.ReadOnly = true;
            txtPassword.Clear();
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            cboRole.Text = row.Cells["Role"].Value?.ToString() ?? "Cashier";

            if (bool.TryParse(row.Cells["IsActive"].Value?.ToString(), out bool isActive))
            {
                chkIsActive.Checked = isActive;
            }
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập, Mật khẩu và Họ tên!");
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var payload = new
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text,
                    FullName = txtFullName.Text.Trim(),
                    Role = cboRole.Text,
                    IsActive = chkIsActive.Checked
                };

                var response = await client.PostAsJsonAsync("users", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm tài khoản thành công!");
                    ClearInputs();
                    await LoadUsersAsync();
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

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtUserId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Họ và tên không được để trống!");
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var payload = new
                {
                    FullName = txtFullName.Text.Trim(),
                    Password = string.IsNullOrWhiteSpace(txtPassword.Text) ? null : txtPassword.Text,
                    Role = cboRole.Text,
                    IsActive = chkIsActive.Checked
                };

                var response = await client.PutAsJsonAsync($"users/{id}", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật tài khoản thành công!");
                    ClearInputs();
                    await LoadUsersAsync();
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

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show(
                    "Chỉ Admin mới có quyền xóa người dùng!",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtUserId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa tài khoản ID = {id}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.DeleteAsync($"users/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa tài khoản thành công!");
                    ClearInputs();
                    await LoadUsersAsync();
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

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadUsersAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                string url = "users/search?keyword=" + Uri.EscapeDataString(keyword);
                var result = await client.GetFromJsonAsync<List<UserDto>>(url)
                    ?? new List<UserDto>();

                dgvUsers.DataSource = result;
                FormatGridColumns();

                if (result.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy tài khoản phù hợp!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Chỉ Admin mới có quyền đặt lại mật khẩu!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtUserId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần đặt lại mật khẩu!");
                return;
            }

            string newPassword = string.IsNullOrWhiteSpace(txtPassword.Text) ? "123456" : txtPassword.Text.Trim();
            DialogResult confirm = MessageBox.Show(
                $"Đặt lại mật khẩu cho tài khoản '{txtUsername.Text}' thành '{newPassword}'?",
                "Xác nhận đặt lại mật khẩu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"users/{id}/reset-password", new { NewPassword = newPassword });
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đặt lại mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPassword.Clear();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Đặt lại mật khẩu thất bại!\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Chỉ Admin mới có quyền khóa/mở khóa tài khoản!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtUserId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần khóa/mở khóa!");
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsync($"users/{id}/toggle-lock", null);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật trạng thái tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    await LoadUsersAsync();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Thao tác thất bại!\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtUserId.Clear();
            txtUsername.Clear();
            txtUsername.ReadOnly = false;
            txtPassword.Clear();
            txtFullName.Clear();
            cboRole.SelectedIndex = 1;
            chkIsActive.Checked = true;
            txtUsername.Focus();
        }
    }

    public class UserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
