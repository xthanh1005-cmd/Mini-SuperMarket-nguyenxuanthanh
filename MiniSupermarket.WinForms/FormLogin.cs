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

                    // Tạo màn hình khung điều khiển trung tâm (Single-Form Shell)
                    FormMainShell mainShell = new FormMainShell();

                    // Khi FormMainShell đóng: nếu đăng xuất thì quay lại FormLogin, nếu đóng cửa sổ X thì thoát ứng dụng
                    mainShell.FormClosed += (s, args) =>
                    {
                        if (mainShell.IsLoggedOut)
                        {
                            SessionManager.Logout();
                            txtPassword.Clear();
                            Show();
                            Activate();
                        }
                        else
                        {
                            Application.Exit();
                        }
                    };

                    // Ẩn màn hình đăng nhập
                    Hide();

                    // Mở màn hình điều khiển trung tâm
                    mainShell.Show();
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
