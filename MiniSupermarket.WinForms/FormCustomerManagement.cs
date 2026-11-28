
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        // Kết nối Web API
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7128/api/")
        };

        public FormCustomerManagement()
        {
            InitializeComponent();

            // Thiết lập hạng thành viên
            cboMembershipRank.Items.Clear();
            cboMembershipRank.Items.AddRange(new object[]
            {
                "Chuẩn", "Bạc", "Vàng", "Bạch Kim"
            });

            cboMembershipRank.SelectedIndex = 0;
        }
        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {
            // Không cần xử lý khi người dùng nhập
        }
        // Tương thích với sự kiện cũ trong Designer
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            // Không cần xử lý
        }

        // Tải danh sách khi mở Form
        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // GET: Tải danh sách khách hàng
        private async Task LoadCustomersAsync()
        {
            try
            {
                var customers =
                    await _client.GetFromJsonAsync<List<CustomerDto>>("customers");

                dgvCustomers.DataSource = customers ?? new List<CustomerDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu khách hàng!\n" + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Nút tải lại
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // Chọn dòng trên bảng
        private void dgvCustomers_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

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

        // Kiểm tra dữ liệu nhập
        private bool ValidateInputs(out int points)
        {
            points = 0;

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!");
                txtCustomerName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!");
                txtPhoneNumber.Focus();
                return false;
            }

            if (!int.TryParse(txtRewardPoints.Text, out points) || points < 0)
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên không âm!");
                txtRewardPoints.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cboMembershipRank.Text))
            {
                MessageBox.Show("Vui lòng chọn hạng thành viên!");
                return false;
            }

            return true;
        }

        // POST: Thêm khách hàng
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out int points))
                return;

            try
            {
                var newCustomer = new
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = points,
                    MembershipRank = cboMembershipRank.Text
                };

                var response =
                    await _client.PostAsJsonAsync("customers", newCustomer);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng thành công!");

                    await LoadCustomersAsync();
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

        // PUT: Cập nhật khách hàng
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
                return;
            }

            if (!ValidateInputs(out int points))
                return;

            try
            {
                var updateCustomer = new
                {
                    CustomerId = id,
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = points,
                    MembershipRank = cboMembershipRank.Text
                };

                var response = await _client.PutAsJsonAsync(
                    $"customers/{id}", updateCustomer);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!");

                    await LoadCustomersAsync();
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

        // DELETE: Xóa khách hàng
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa khách hàng ID = {id}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                var response =
                    await _client.DeleteAsync($"customers/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa khách hàng thành công!");

                    await LoadCustomersAsync();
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

        // GET: Tìm kiếm theo tên hoặc số điện thoại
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
                string url = "customers/search?keyword=" +
                    Uri.EscapeDataString(keyword);

                var result =
                    await _client.GetFromJsonAsync<List<CustomerDto>>(url);

                dgvCustomers.DataSource =
                    result ?? new List<CustomerDto>();

                if (result == null || result.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy khách hàng phù hợp!");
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
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtRewardPoints.Text = "0";

            cboMembershipRank.SelectedIndex = 0;

            txtCustomerName.Focus();
        }
    }

    // DTO nhận dữ liệu từ API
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
