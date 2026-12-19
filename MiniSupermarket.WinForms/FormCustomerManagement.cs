
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        // ==========================================
        // 1. KẾT NỐI API VÀ XÁC THỰC JWT
        // ==========================================

        private static HttpClient GetAuthenticatedClient()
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

        public FormCustomerManagement()
        {
            InitializeComponent();

            // Thiết lập hạng thành viên
            cboMembershipRank.Items.Clear();

            cboMembershipRank.Items.AddRange(new object[]
            {
                "Chuẩn",
                "Bạc",
                "Vàng",
                "Bạch Kim"
            });

            cboMembershipRank.SelectedIndex = 0;
        }

        // ==========================================
        // 2. XỬ LÝ SỰ KIỆN FORM
        // ==========================================

        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
        }

        // Khởi động Form và phân quyền
        private async void FormCustomerManagement_Load(
            object sender, EventArgs e)
        {
            // Chỉ Admin được phép xóa khách hàng; nhân viên (Cashier) được thêm và sửa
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

            btnAdd.Enabled = canAddOrEdit;
            btnUpdate.Enabled = canAddOrEdit;
            btnDelete.Enabled = isAdmin;

            if (!isAdmin)
            {
                btnDelete.Text = "Xóa";
            }
            else
            {
                btnDelete.Text = "Xóa";
            }

            this.Text =
                $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            await LoadCustomersAsync();
        }

        // ==========================================
        // 3. ĐỌC THÔNG BÁO LỖI TỪ API
        // ==========================================

        private async Task<string> GetApiErrorMessageAsync(
            HttpResponseMessage response)
        {
            string content =
                await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
            {
                return $"Yêu cầu thất bại. Mã lỗi HTTP: {(int)response.StatusCode}";
            }

            try
            {
                using JsonDocument document =
                    JsonDocument.Parse(content);

                JsonElement root = document.RootElement;

                // Đọc message từ Controller:
                // { "message": "Số điện thoại đã tồn tại!" }

                if (root.TryGetProperty("message", out JsonElement message))
                {
                    return message.GetString() ?? content;
                }

                // Đọc lỗi ValidationProblemDetails trước title mặc định
                if (root.TryGetProperty("errors", out JsonElement errors)
                    && errors.ValueKind == JsonValueKind.Object)
                {
                    var messages = new List<string>();

                    foreach (JsonProperty property in errors.EnumerateObject())
                    {
                        if (property.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (JsonElement item in property.Value.EnumerateArray())
                            {
                                string error = item.GetString() ?? "";

                                if (!string.IsNullOrWhiteSpace(error))
                                    messages.Add(error);
                            }
                        }
                    }

                    if (messages.Count > 0)
                        return string.Join("\n", messages);
                }

                // Đọc title từ ProblemDetails
                if (root.TryGetProperty("title", out JsonElement title))
                {
                    string result = title.GetString() ?? "";

                    // Đọc detail nếu có
                    if (root.TryGetProperty("detail", out JsonElement detail))
                    {
                        string detailText = detail.GetString() ?? "";

                        if (!string.IsNullOrWhiteSpace(detailText))
                            result += "\n" + detailText;
                    }

                    return string.IsNullOrWhiteSpace(result)
                        ? content
                        : result;
                }
            }
            catch (JsonException)
            {
                // Nếu API trả về văn bản thông thường
                return content;
            }

            return content;
        }

        // ==========================================
        // 4. TẢI DANH SÁCH KHÁCH HÀNG
        // ==========================================

        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();

                var customers =
                    await client.GetFromJsonAsync<List<CustomerDto>>(
                        "customers"
                    );

                dgvCustomers.DataSource =
                    customers ?? new List<CustomerDto>();
                FormatCustomerColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu khách hàng!\n" + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Tải lại danh sách
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            txtKeyword.Clear();
            ClearInputs();
            await LoadCustomersAsync();
        }

        // ==========================================
        // 5. CHỌN KHÁCH HÀNG TRÊN DATAGRIDVIEW
        // ==========================================

        private void dgvCustomers_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

            txtCustomerId.Text =
                row.Cells["CustomerId"].Value?.ToString() ?? "";

            txtCustomerName.Text =
                row.Cells["CustomerName"].Value?.ToString() ?? "";

            txtPhoneNumber.Text =
                row.Cells["PhoneNumber"].Value?.ToString() ?? "";

            txtAddress.Text =
                row.Cells["Address"].Value?.ToString() ?? "";

            txtRewardPoints.Text =
                row.Cells["RewardPoints"].Value?.ToString() ?? "0";

            cboMembershipRank.Text =
                row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
        }

        // ==========================================
        // 6. KIỂM TRA DỮ LIỆU ĐẦU VÀO
        // ==========================================

        private bool ValidateInputs(out int points)
        {
            points = 0;

            // Kiểm tra tên khách hàng
            string customerName = txtCustomerName.Text.Trim();

            if (string.IsNullOrWhiteSpace(customerName))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên khách hàng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCustomerName.Focus();
                return false;
            }

            if (customerName.Length < 2 || customerName.Length > 100)
            {
                MessageBox.Show(
                    "Tên khách hàng phải từ 2 đến 100 ký tự!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCustomerName.Focus();
                return false;
            }

            // Kiểm tra số điện thoại
            string phone = txtPhoneNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show(
                    "Vui lòng nhập số điện thoại!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPhoneNumber.Focus();
                return false;
            }

            if (!Regex.IsMatch(phone, @"^0\d{9}$"))
            {
                MessageBox.Show(
                    "Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0!",
                    "Số điện thoại không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPhoneNumber.Focus();
                txtPhoneNumber.SelectAll();

                return false;
            }

            // Kiểm tra điểm tích lũy
            if (!int.TryParse(txtRewardPoints.Text, out points)
                || points < 0
                || points > 1000000)
            {
                MessageBox.Show(
                    "Điểm tích lũy phải từ 0 đến 1.000.000!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtRewardPoints.Focus();
                txtRewardPoints.SelectAll();

                return false;
            }

            // Kiểm tra hạng thành viên
            if (string.IsNullOrWhiteSpace(cboMembershipRank.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn hạng thành viên!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                cboMembershipRank.Focus();
                return false;
            }

            return true;
        }

        // ==========================================
        // 7. THÊM KHÁCH HÀNG - POST
        // ==========================================

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out int points))
                return;

            try
            {
                using var client = GetAuthenticatedClient();

                var newCustomer = new
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = points,
                    MembershipRank = cboMembershipRank.Text
                };

                var response = await client.PostAsJsonAsync(
                    "customers",
                    newCustomer
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Thêm khách hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error =
                        await GetApiErrorMessageAsync(response);

                    MessageBox.Show(
                        "Thêm khách hàng thất bại!\n\n" + error,
                        "Không thể thêm khách hàng",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối đến máy chủ!\n" + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 8. CẬP NHẬT KHÁCH HÀNG - PUT
        // ==========================================

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần sửa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!ValidateInputs(out int points))
                return;

            try
            {
                using var client = GetAuthenticatedClient();

                var updateCustomer = new
                {
                    CustomerId = id,
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = points,
                    MembershipRank = cboMembershipRank.Text
                };

                var response = await client.PutAsJsonAsync(
                    $"customers/{id}",
                    updateCustomer
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Cập nhật khách hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error =
                        await GetApiErrorMessageAsync(response);

                    MessageBox.Show(
                        "Cập nhật khách hàng thất bại!\n\n" + error,
                        "Không thể cập nhật khách hàng",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối đến máy chủ!\n" + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 9. XÓA KHÁCH HÀNG - DELETE
        // CHỈ ADMIN ĐƯỢC PHÉP
        // ==========================================

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Bạn không có quyền xóa khách hàng!\n" +
                    "Chỉ Admin mới được thực hiện chức năng này.",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa khách hàng ID = {id}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var client = GetAuthenticatedClient();

                var response =
                    await client.DeleteAsync($"customers/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Xóa khách hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error =
                        await GetApiErrorMessageAsync(response);

                    MessageBox.Show(
                        "Xóa khách hàng thất bại!\n\n" + error,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 10. TÌM KIẾM KHÁCH HÀNG - SEARCH
        // ==========================================

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();

                string url =
                    "customers/search?keyword=" +
                    Uri.EscapeDataString(keyword);

                var result =
                    await client.GetFromJsonAsync<List<CustomerDto>>(url);

                dgvCustomers.DataSource =
                    result ?? new List<CustomerDto>();
                FormatCustomerColumns();

                if (result == null || result.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy khách hàng phù hợp!",
                        "Kết quả tìm kiếm",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
        }

        private void FormatCustomerColumns()
        {
            if (dgvCustomers.Columns["CustomerId"] is DataGridViewColumn colId)
                colId.HeaderText = "Mã KH";
            if (dgvCustomers.Columns["CustomerName"] is DataGridViewColumn colName)
                colName.HeaderText = "Tên khách hàng";
            if (dgvCustomers.Columns["PhoneNumber"] is DataGridViewColumn colPhone)
                colPhone.HeaderText = "Số điện thoại";
            if (dgvCustomers.Columns["Address"] is DataGridViewColumn colAddr)
                colAddr.HeaderText = "Địa chỉ";
            if (dgvCustomers.Columns["RewardPoints"] is DataGridViewColumn colPts)
                colPts.HeaderText = "Điểm tích lũy";
            if (dgvCustomers.Columns["MembershipRank"] is DataGridViewColumn colRank)
                colRank.HeaderText = "Hạng thẻ";
        }

        // ==========================================
        // 11. XÓA TRẮNG FORM
        // ==========================================

        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();

            txtRewardPoints.Text = "0";

            cboMembershipRank.SelectedIndex = 0;

            txtCustomerName.Focus();
        }
    }

    // ==========================================
    // DTO: NHẬN DỮ LIỆU TỪ API
    // ==========================================

    public class CustomerDto
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Address { get; set; }

        public int RewardPoints { get; set; }

        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
