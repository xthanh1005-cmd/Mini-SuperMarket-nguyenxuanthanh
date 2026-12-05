
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Panel pnlContent;
        private Label lblWelcome;
        private Button btnCustomers;
        private Button btnCategories;
        private Button btnLogout;

        private Form currentChildForm;

        public FormMain()
        {
            InitializeComponent();
            InitializeMainForm();

            // Mở trang khách hàng mặc định
            OpenChildForm(new FormCustomerManagement());
        }

        private void InitializeMainForm()
        {
            Text = "Mini Supermarket - Hệ thống quản lý";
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
                Text = "MINI SUPERMARKET",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                Location = new Point(10, 25),
                Size = new Size(210, 45),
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

            btnCustomers = CreateMenuButton(
                "Khách hàng", 150);

            btnCategories = CreateMenuButton(
                "Nhóm hàng", 210);

            btnLogout = CreateMenuButton(
                "Đăng xuất", 700);
            btnLogout.Dock = DockStyle.Bottom;

            btnCustomers.Click += (s, e) =>
            {
                OpenChildForm(new FormCustomerManagement());
            };

            btnCategories.Click += (s, e) =>
            {
                OpenChildForm(new FormCategoryManagement());
            };

            btnLogout.Click += BtnLogout_Click;

            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(lblMenu);
            pnlSidebar.Controls.Add(btnCustomers);
            pnlSidebar.Controls.Add(btnCategories);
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
                Text = "Xin chào: " + SessionManager.CurrentRole,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 50, 78),
                Dock = DockStyle.Right,
                Width = 280,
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
        private void BtnLogout_Click(object sender, EventArgs e)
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
