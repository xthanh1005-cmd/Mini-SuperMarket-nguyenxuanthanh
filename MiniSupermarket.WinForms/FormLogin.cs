using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private readonly Action? _onLoginSuccess;

        public FormLogin(Action? onLoginSuccess = null)
        {
            InitializeComponent();
            _onLoginSuccess = onLoginSuccess;

            // Ẩn mật khẩu
            txtPassword.PasswordChar = '*';

            // Gắn sự kiện đăng nhập
            btnLogin.Click += btnLogin_Click;
        }

        // ================= XỬ LÝ ĐĂNG NHẬP =================
        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên đăng nhập và mật khẩu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                btnLogin.Enabled = false;
                btnLogin.Text = "Đang đăng nhập...";

                // Gọi API xác thực tài khoản và nhận JWT
                bool success = await ApiClientService.LoginAsync(
                    username,
                    password
                );

                if (success)
                {
                    // Thông báo đăng nhập thành công
                    MessageBox.Show(
                        "Đăng nhập thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    if (_onLoginSuccess != null)
                    {
                        txtPassword.Clear();
                        _onLoginSuccess();
                        return;
                    }

                    // Tạo màn hình quản lý chính khi chạy FormLogin độc lập
                    FormMain mainForm = new FormMain();

                    // Khi FormMain đóng (đăng xuất),
                    // hiển thị lại màn hình đăng nhập này
                    mainForm.FormClosed += (s, args) =>
                    {
                        SessionManager.Logout();
                        txtPassword.Clear();
                        Show();
                        Activate();
                    };

                    // Ẩn màn hình đăng nhập
                    Hide();

                    // Mở màn hình quản lý chính
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show(
                        "Tên đăng nhập hoặc mật khẩu không chính xác!",
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi đăng nhập: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "ĐĂNG NHẬP";
            }
        }
    }
}
