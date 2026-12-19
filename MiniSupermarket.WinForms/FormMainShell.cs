using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form
    {
        // Biến lưu trữ Form con đang được kích hoạt hiển thị
        private Form? _activeForm = null;

        // Cờ đánh dấu người dùng chủ động nhấn Đăng xuất
        public bool IsLoggedOut { get; private set; } = false;

        public FormMainShell()
        {
            InitializeComponent();
        }

        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            // 1. Hiển thị thông tin phiên người dùng đăng nhập ở Header và Footer Sidebar
            string fullName = string.IsNullOrWhiteSpace(SessionManager.CurrentFullName)
                ? SessionManager.CurrentUsername
                : SessionManager.CurrentFullName;

            Text = $"Hệ thống Cửa hàng Thực phẩm Sạch Organic Farm - {SessionManager.CurrentRole}";
            lblUserInfo.Text = $"{fullName} ({SessionManager.CurrentUsername})  |  {SessionManager.CurrentRole}";
            lblFooterUser.Text = $"{fullName}\n{SessionManager.CurrentUsername} - {SessionManager.CurrentRole}";

            // 2. Kích hoạt phân quyền giao diện theo vai trò (Role-Based Access)
            ApplyRolePermissions(SessionManager.CurrentRole);

            // 3. Mở màn hình mặc định tương ứng với vai trò
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        /// <summary>
        /// Hàm nhúng động một Form con vào vùng panelMainContent
        /// </summary>
        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            // Đóng và giải phóng Form con cũ nếu đang mở
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
            }

            HighlightActiveButton(senderButton);
            _activeForm = childForm;

            childForm.TopLevel = false;                       // Bỏ thuộc tính cửa sổ độc lập cấp cao nhất
            childForm.FormBorderStyle = FormBorderStyle.None; // Bỏ viền và thanh tiêu đề Windows
            childForm.Dock = DockStyle.Fill;                  // Tràn toàn bộ vùng panelMainContent

            panelMainContent.Controls.Clear();                // Dọn dẹp màn hình cũ
            panelMainContent.Controls.Add(childForm);         // Thêm form mới vào vùng chứa
            panelMainContent.Tag = childForm;
            lblTitle.Text = screenTitle;                      // Đồng bộ tên màn hình trên Header

            childForm.BringToFront();
            childForm.Show();
        }

        /// <summary>
        /// Làm nổi bật nút menu bên Sidebar đang được chọn
        /// </summary>
        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelMenuItems.Controls)
            {
                if (ctrl is Button btn && btn != btnLogout)
                {
                    btn.BackColor = ThemeColors.SidebarBg;
                    btn.ForeColor = ThemeColors.SidebarText;
                }
            }

            activeButton.BackColor = ThemeColors.SidebarActiveBg;
            activeButton.ForeColor = ThemeColors.SidebarActiveText;
        }

        /// <summary>
        /// Phân định quyền truy cập hiển thị theo vai trò người dùng (Lớp 1 - Giao diện Sidebar)
        /// </summary>
        private void ApplyRolePermissions(string role)
        {
            switch ((role ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "ADMIN":
                    // Quản trị viên: Có toàn quyền sử dụng tất cả 8 nút chức năng (gồm Hóa đơn & Chi tiết Hóa đơn)
                    btnPOS.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    btnOrderManage.Visible = true;
                    btnOrderDetailManage.Visible = true;
                    break;

                case "CASHIER":
                    // Thu ngân: Truy cập Bán hàng (POS), Khách hàng, và xem (chỉ đọc) Sản phẩm, Hóa đơn & Chi tiết hóa đơn
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = false;
                    btnProduct.Visible = true;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnOrderManage.Visible = true;
                    btnOrderDetailManage.Visible = true;
                    break;

                case "WAREHOUSE":
                    // Thủ kho: Chỉ quản lý Danh mục nhóm hàng và Sản phẩm tồn kho
                    btnPOS.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnOrderManage.Visible = false;
                    btnOrderDetailManage.Visible = false;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    break;

                default:
                    // Vai trò không xác định: Khóa toàn bộ
                    MessageBox.Show(
                        "Tài khoản chưa được cấp quyền hạn hợp lệ!",
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    IsLoggedOut = true;
                    Close();
                    break;
            }
        }

        /// <summary>
        /// Điều hướng ngay vào màn hình mặc định đúng chuyên môn của từng vai trò
        /// </summary>
        private void OpenDefaultScreenByRole(string role)
        {
            switch ((role ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "Quản lý Danh mục", btnCategory);
                    break;

                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "Quản lý Sản phẩm & Kho hàng", btnProduct);
                    break;

                case "CASHIER":
                    OpenChildForm(new FormPOS(), "Bán hàng tại Quầy (POS)", btnPOS);
                    break;
            }
        }

        // 1. Bán hàng POS (Admin & Cashier)
        private void btnPOS_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsCashier)
            {
                MessageBox.Show("Bạn không có quyền truy cập màn hình Bán hàng (POS)!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormPOS(), "Bán hàng tại Quầy (POS)", btnPOS);
        }

        // 2. Quản lý Danh mục (Admin & Warehouse)
        private void btnCategory_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsWarehouse)
            {
                MessageBox.Show("Bạn không có quyền quản lý danh mục nhóm hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormCategoryManagement(), "Quản lý Danh mục", btnCategory);
        }

        // 3. Quản lý Sản phẩm (Admin & Warehouse toàn quyền, Cashier chỉ xem)
        private void btnProduct_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsWarehouse && !SessionManager.IsCashier)
            {
                MessageBox.Show("Bạn không có quyền quản lý sản phẩm & tồn kho!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormProductManagement(), "Quản lý Sản phẩm & Kho hàng", btnProduct);
        }

        // 4. Quản lý Khách hàng (Admin & Cashier)
        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsCashier)
            {
                MessageBox.Show("Bạn không có quyền quản lý khách hàng thành viên!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormCustomerManagement(), "Quản lý Khách hàng", btnCustomer);
        }

        // 5. Báo cáo Doanh thu (Chỉ Admin - Phân quyền hai lớp Defense-in-Depth)
        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormQuickReport(), "Báo cáo Doanh thu", btnReports);
        }

        // 6. Quản trị Tài khoản Người dùng (Chỉ Admin)
        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Chỉ tài khoản Admin mới có quyền quản trị người dùng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormUserManagement(), "Quản trị Tài khoản", btnUserManage);
        }

        // 7. Quản lý Hóa đơn (Admin toàn quyền, Cashier chỉ xem)
        private void btnOrderManage_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsCashier)
            {
                MessageBox.Show("Bạn không có quyền truy cập quản lý hóa đơn!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormOrderManagement(), "Quản lý Hóa đơn", btnOrderManage);
        }

        // 8. Chi tiết Hóa đơn (Admin toàn quyền, Cashier chỉ xem)
        private void btnOrderDetailManage_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin && !SessionManager.IsCashier)
            {
                MessageBox.Show("Bạn không có quyền truy cập chi tiết hóa đơn!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormOrderDetailManagement(), "Chi tiết Hóa đơn", btnOrderDetailManage);
        }

        // Sự kiện Đăng xuất phiên làm việc
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất phiên làm việc?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (_activeForm != null)
                {
                    _activeForm.Close();
                    _activeForm.Dispose();
                    _activeForm = null;
                }

                SessionManager.Logout();
                IsLoggedOut = true;
                Close();
            }
        }
    }
}
