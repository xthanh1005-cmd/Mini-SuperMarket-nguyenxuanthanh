using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        private Panel pnlSidebar = null!;
        private Panel pnlHeader = null!;
        private Panel pnlContent = null!;
        private Label lblWelcome = null!;
        private Button btnCategories = null!;
        private Button btnProducts = null!;
        private Button btnCustomers = null!;
        private Button btnOrders = null!;
        private Button btnUsers = null!;
        private Button btnLogout = null!;

        private Form? currentChildForm;

        public FormMain()
        {
            InitializeComponent();
            InitializeMainForm();
            UpdateAuthState();
        }

        private void InitializeMainForm()
        {
            Text = "Hệ thống Cửa hàng Thực phẩm Sạch Organic Farm";
            Size = new Size(1250, 800);
            MinimumSize = new Size(1050, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 251);
            Font = new Font("Segoe UI", 10F);

            // ================= SIDEBAR =================
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = Color.FromArgb(23, 43, 77)
            };

            Label lblLogo = new Label
            {
                Text = "Hệ thống Cửa hàng\nThực phẩm Sạch Organic Farm",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(10, 20),
                Size = new Size(210, 65),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblMenu = new Label
            {
                Text = "DANH MỤC QUẢN LÝ",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(20, 105),
                Size = new Size(190, 30)
            };

            btnCategories = CreateMenuButton("Danh mục", 150);
            btnProducts = CreateMenuButton("Sản phẩm", 210);
            btnCustomers = CreateMenuButton("Khách hàng", 270);
            btnOrders = CreateMenuButton("Đơn hàng", 330);
            btnUsers = CreateMenuButton("Tài khoản", 390);

            btnLogout = CreateMenuButton("Đăng xuất", 700);
            btnLogout.Dock = DockStyle.Bottom;

            btnCategories.Click += (s, e) =>
            {
                if (!EnsureLoggedIn()) return;
                OpenChildForm(new FormCategoryManagement());
            };

            btnProducts.Click += (s, e) =>
            {
                if (!EnsureLoggedIn()) return;
                OpenChildForm(new FormProductManagement());
            };

            btnCustomers.Click += (s, e) =>
            {
                if (!EnsureLoggedIn()) return;
                OpenChildForm(new FormCustomerManagement());
            };

            btnOrders.Click += (s, e) =>
            {
                if (!EnsureLoggedIn()) return;
                OpenChildForm(new FormOrderManagement());
            };

            btnUsers.Click += (s, e) =>
            {
                if (!EnsureLoggedIn()) return;
                if (!SessionManager.IsAdmin)
                {
                    MessageBox.Show(
                        "Chỉ tài khoản Admin mới có quyền quản lý người dùng!",
                        "Từ chối truy cập",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
                OpenChildForm(new FormUserManagement());
            };

            btnLogout.Click += BtnLogout_Click;

            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(lblMenu);
            pnlSidebar.Controls.Add(btnCategories);
            pnlSidebar.Controls.Add(btnProducts);
            pnlSidebar.Controls.Add(btnCustomers);
            pnlSidebar.Controls.Add(btnOrders);
            pnlSidebar.Controls.Add(btnUsers);
            pnlSidebar.Controls.Add(btnLogout);

            // ================= HEADER =================
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.White
            };

            Label lblHeader = new Label
            {
                Text = "HỆ THỐNG QUẢN LÝ",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                Dock = DockStyle.Left,
                Width = 300,
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblWelcome = new Label
            {
                Text = "Chưa đăng nhập",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 50, 78),
                Dock = DockStyle.Right,
                Width = 340,
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(lblHeader);

            // ================= CONTENT =================
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 251)
            };

            // Thêm Header trước
            pnlContent.Controls.Add(pnlHeader);

            // ================= ADD TO FORM =================
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
        }

        private bool EnsureLoggedIn()
        {
            if (SessionManager.IsLoggedIn)
            {
                return true;
            }

            MessageBox.Show(
                "Vui lòng đăng nhập để sử dụng chức năng quản lý!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        private void UpdateAuthState()
        {
            bool isLoggedIn = SessionManager.IsLoggedIn;
            bool isAdmin = SessionManager.IsAdmin;

            btnCategories.Enabled = isLoggedIn;
            btnProducts.Enabled = isLoggedIn;
            btnCustomers.Enabled = isLoggedIn;
            btnOrders.Enabled = isLoggedIn;
            btnUsers.Enabled = isLoggedIn && isAdmin;
            btnUsers.Visible = isLoggedIn && isAdmin;
            btnLogout.Visible = isLoggedIn;

            if (isLoggedIn)
            {
                string displayName = string.IsNullOrWhiteSpace(SessionManager.CurrentFullName)
                    ? SessionManager.CurrentRole
                    : $"{SessionManager.CurrentFullName} ({SessionManager.CurrentRole})";
                lblWelcome.Text = "Xin chào: " + displayName;
                OpenChildForm(new FormCategoryManagement());
            }
            else
            {
                lblWelcome.Text = "Chưa đăng nhập";
                OpenChildForm(new FormLogin(UpdateAuthState));
            }
        }

        // Tạo nút menu
        private Button CreateMenuButton(string text, int top)
        {
            return new Button
            {
                Text = "   " + text,
                Location = new Point(12, top),
                Size = new Size(206, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(23, 43, 77),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                FlatAppearance =
                {
                    BorderSize = 0
                }
            };
        }

        // Mở Form con trong khu vực nội dung
        private void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
            {
                currentChildForm.Close();
                currentChildForm.Dispose();
            }

            currentChildForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            childForm.BringToFront();

            // Đảm bảo Header dock Top phía trên và không che mất vùng nội dung Fill
            pnlHeader.SendToBack();

            childForm.Show();
        }

        // Đăng xuất
        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                SessionManager.Logout();
                Close();
            }
        }
    }
}
