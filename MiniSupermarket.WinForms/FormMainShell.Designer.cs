namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelSidebar = null!;
        private Label lblLogo = null!;
        private FlowLayoutPanel panelMenuItems = null!;
        private Button btnPOS = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnCustomer = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
        private Panel panelUserFooter = null!;
        private Button btnLogout = null!;

        private Panel panelTopHeader = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;

        private Panel panelMainContent = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            lblLogo = new Label();
            panelMenuItems = new FlowLayoutPanel();
            btnPOS = new Button();
            btnCategory = new Button();
            btnProduct = new Button();
            btnCustomer = new Button();
            btnReports = new Button();
            btnUserManage = new Button();
            panelUserFooter = new Panel();
            btnLogout = new Button();
            panelTopHeader = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            panelMainContent = new Panel();

            panelSidebar.SuspendLayout();
            panelMenuItems.SuspendLayout();
            panelUserFooter.SuspendLayout();
            panelTopHeader.SuspendLayout();
            SuspendLayout();

            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(230, 60);
            lblLogo.Text = "🛒 MiniMart POS";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // btnPOS
            // 
            btnPOS.BackColor = Color.FromArgb(24, 30, 48);
            btnPOS.Cursor = Cursors.Hand;
            btnPOS.FlatAppearance.BorderSize = 0;
            btnPOS.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 52, 84);
            btnPOS.FlatStyle = FlatStyle.Flat;
            btnPOS.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPOS.ForeColor = Color.White;
            btnPOS.Margin = new Padding(0, 2, 0, 2);
            btnPOS.Name = "btnPOS";
            btnPOS.Padding = new Padding(14, 0, 0, 0);
            btnPOS.Size = new Size(230, 45);
            btnPOS.TabIndex = 0;
            btnPOS.Text = "🛒  Bán hàng (POS)";
            btnPOS.TextAlign = ContentAlignment.MiddleLeft;
            btnPOS.UseVisualStyleBackColor = false;
            btnPOS.Click += btnPOS_Click;

            // 
            // btnCategory
            // 
            btnCategory.BackColor = Color.FromArgb(24, 30, 48);
            btnCategory.Cursor = Cursors.Hand;
            btnCategory.FlatAppearance.BorderSize = 0;
            btnCategory.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 52, 84);
            btnCategory.FlatStyle = FlatStyle.Flat;
            btnCategory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCategory.ForeColor = Color.White;
            btnCategory.Margin = new Padding(0, 2, 0, 2);
            btnCategory.Name = "btnCategory";
            btnCategory.Padding = new Padding(14, 0, 0, 0);
            btnCategory.Size = new Size(230, 45);
            btnCategory.TabIndex = 1;
            btnCategory.Text = "📁  Quản lý Danh mục";
            btnCategory.TextAlign = ContentAlignment.MiddleLeft;
            btnCategory.UseVisualStyleBackColor = false;
            btnCategory.Click += btnCategory_Click;

            // 
            // btnProduct
            // 
            btnProduct.BackColor = Color.FromArgb(24, 30, 48);
            btnProduct.Cursor = Cursors.Hand;
            btnProduct.FlatAppearance.BorderSize = 0;
            btnProduct.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 52, 84);
            btnProduct.FlatStyle = FlatStyle.Flat;
            btnProduct.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnProduct.ForeColor = Color.White;
            btnProduct.Margin = new Padding(0, 2, 0, 2);
            btnProduct.Name = "btnProduct";
            btnProduct.Padding = new Padding(14, 0, 0, 0);
            btnProduct.Size = new Size(230, 45);
            btnProduct.TabIndex = 2;
            btnProduct.Text = "📦  Quản lý Sản phẩm";
            btnProduct.TextAlign = ContentAlignment.MiddleLeft;
            btnProduct.UseVisualStyleBackColor = false;
            btnProduct.Click += btnProduct_Click;

            // 
            // btnCustomer
            // 
            btnCustomer.BackColor = Color.FromArgb(24, 30, 48);
            btnCustomer.Cursor = Cursors.Hand;
            btnCustomer.FlatAppearance.BorderSize = 0;
            btnCustomer.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 52, 84);
            btnCustomer.FlatStyle = FlatStyle.Flat;
            btnCustomer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCustomer.ForeColor = Color.White;
            btnCustomer.Margin = new Padding(0, 2, 0, 2);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Padding = new Padding(14, 0, 0, 0);
            btnCustomer.Size = new Size(230, 45);
            btnCustomer.TabIndex = 3;
            btnCustomer.Text = "👥  Quản lý Khách hàng";
            btnCustomer.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomer.UseVisualStyleBackColor = false;
            btnCustomer.Click += btnCustomer_Click;

            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(24, 30, 48);
            btnReports.Cursor = Cursors.Hand;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 52, 84);
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReports.ForeColor = Color.White;
            btnReports.Margin = new Padding(0, 2, 0, 2);
            btnReports.Name = "btnReports";
            btnReports.Padding = new Padding(14, 0, 0, 0);
            btnReports.Size = new Size(230, 45);
            btnReports.TabIndex = 4;
            btnReports.Text = "📊  Báo cáo Doanh thu";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;

            // 
            // btnUserManage
            // 
            btnUserManage.BackColor = Color.FromArgb(24, 30, 48);
            btnUserManage.Cursor = Cursors.Hand;
            btnUserManage.FlatAppearance.BorderSize = 0;
            btnUserManage.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 52, 84);
            btnUserManage.FlatStyle = FlatStyle.Flat;
            btnUserManage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUserManage.ForeColor = Color.White;
            btnUserManage.Margin = new Padding(0, 2, 0, 2);
            btnUserManage.Name = "btnUserManage";
            btnUserManage.Padding = new Padding(14, 0, 0, 0);
            btnUserManage.Size = new Size(230, 45);
            btnUserManage.TabIndex = 5;
            btnUserManage.Text = "🛡  Quản trị Tài khoản";
            btnUserManage.TextAlign = ContentAlignment.MiddleLeft;
            btnUserManage.UseVisualStyleBackColor = false;
            btnUserManage.Click += btnUserManage_Click;

            // 
            // panelMenuItems
            // 
            panelMenuItems.AutoScroll = true;
            panelMenuItems.BackColor = Color.FromArgb(24, 30, 48);
            panelMenuItems.Controls.Add(btnPOS);
            panelMenuItems.Controls.Add(btnCategory);
            panelMenuItems.Controls.Add(btnProduct);
            panelMenuItems.Controls.Add(btnCustomer);
            panelMenuItems.Controls.Add(btnReports);
            panelMenuItems.Controls.Add(btnUserManage);
            panelMenuItems.Dock = DockStyle.Fill;
            panelMenuItems.FlowDirection = FlowDirection.TopDown;
            panelMenuItems.Name = "panelMenuItems";
            panelMenuItems.Padding = new Padding(0, 12, 0, 0);
            panelMenuItems.WrapContents = false;

            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(38, 46, 70);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 45, 58);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(14, 0, 0, 0);
            btnLogout.Text = "🚪  Đăng xuất";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // 
            // panelUserFooter
            // 
            panelUserFooter.BackColor = Color.FromArgb(20, 25, 40);
            panelUserFooter.Controls.Add(btnLogout);
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Height = 60;
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Padding = new Padding(0, 6, 0, 6);

            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            panelSidebar.Controls.Add(panelMenuItems);
            panelSidebar.Controls.Add(panelUserFooter);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Width = 230;

            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(20, 0, 0, 0);
            lblTitle.Size = new Size(620, 60);
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblUserInfo
            // 
            lblUserInfo.Dock = DockStyle.Right;
            lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblUserInfo.ForeColor = Color.FromArgb(55, 65, 81);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Padding = new Padding(0, 0, 20, 0);
            lblUserInfo.Size = new Size(410, 60);
            lblUserInfo.Text = "Xin chào: ....";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;

            // 
            // panelTopHeader
            // 
            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Height = 60;
            panelTopHeader.Name = "panelTopHeader";

            // 
            // panelMainContent
            // 
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Name = "panelMainContent";

            // 
            // FormMainShell
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            MinimumSize = new Size(1100, 650);
            // Thứ tự Add đảm bảo Dock đúng chuẩn: Sidebar (Left) -> TopHeader (Top) -> MainContent (Fill)
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
            Load += FormMainShell_Load;

            panelSidebar.ResumeLayout(false);
            panelMenuItems.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
