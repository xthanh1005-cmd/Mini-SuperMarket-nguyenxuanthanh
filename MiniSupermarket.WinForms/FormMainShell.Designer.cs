namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelSidebar = null!;
        private Panel panelSidebarBorder = null!;
        private Label lblLogo = null!;
        private FlowLayoutPanel panelMenuItems = null!;
        private Button btnPOS = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnCustomer = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
        private Button btnOrderManage = null!;
        private Button btnOrderDetailManage = null!;
        private Panel panelUserFooter = null!;
        private Label lblFooterCaption = null!;
        private Label lblFooterUser = null!;
        private Button btnLogout = null!;

        private Panel panelTopHeader = null!;
        private Panel panelHeaderBorder = null!;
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
            panelSidebarBorder = new Panel();
            lblLogo = new Label();
            panelMenuItems = new FlowLayoutPanel();
            btnPOS = new Button();
            btnCategory = new Button();
            btnProduct = new Button();
            btnCustomer = new Button();
            btnReports = new Button();
            btnUserManage = new Button();
            btnOrderManage = new Button();
            btnOrderDetailManage = new Button();
            panelUserFooter = new Panel();
            lblFooterCaption = new Label();
            lblFooterUser = new Label();
            btnLogout = new Button();
            panelTopHeader = new Panel();
            panelHeaderBorder = new Panel();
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
            lblLogo.BackColor = ThemeColors.SidebarBg;
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLogo.ForeColor = ThemeColors.SidebarText;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Padding = new Padding(8, 6, 8, 6);
            lblLogo.Size = new Size(229, 76);
            lblLogo.Text = "🌿 Hệ thống Cửa hàng\nThực phẩm Sạch Organic Farm";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // Helper layout for menu buttons
            // 
            ConfigureSidebarButton(btnPOS, "btnPOS", "🛒  Bán hàng (POS)", 0, btnPOS_Click);
            ConfigureSidebarButton(btnCategory, "btnCategory", "📁  Quản lý Danh mục", 1, btnCategory_Click);
            ConfigureSidebarButton(btnProduct, "btnProduct", "📦  Quản lý Sản phẩm", 2, btnProduct_Click);
            ConfigureSidebarButton(btnCustomer, "btnCustomer", "👥  Quản lý Khách hàng", 3, btnCustomer_Click);
            ConfigureSidebarButton(btnReports, "btnReports", "📊  Báo cáo Doanh thu", 4, btnReports_Click);
            ConfigureSidebarButton(btnUserManage, "btnUserManage", "🛡  Quản trị Tài khoản", 5, btnUserManage_Click);
            ConfigureSidebarButton(btnOrderManage, "btnOrderManage", "🧾  Quản lý Hóa đơn", 6, btnOrderManage_Click);
            ConfigureSidebarButton(btnOrderDetailManage, "btnOrderDetailManage", "📋  Chi tiết Hóa đơn", 7, btnOrderDetailManage_Click);

            // 
            // panelMenuItems
            // 
            panelMenuItems.AutoScroll = true;
            panelMenuItems.BackColor = ThemeColors.SidebarBg;
            panelMenuItems.Controls.Add(btnPOS);
            panelMenuItems.Controls.Add(btnCategory);
            panelMenuItems.Controls.Add(btnProduct);
            panelMenuItems.Controls.Add(btnCustomer);
            panelMenuItems.Controls.Add(btnReports);
            panelMenuItems.Controls.Add(btnUserManage);
            panelMenuItems.Controls.Add(btnOrderManage);
            panelMenuItems.Controls.Add(btnOrderDetailManage);
            panelMenuItems.Dock = DockStyle.Fill;
            panelMenuItems.FlowDirection = FlowDirection.TopDown;
            panelMenuItems.Name = "panelMenuItems";
            panelMenuItems.Padding = new Padding(0, 8, 0, 8);
            panelMenuItems.WrapContents = false;

            // 
            // lblFooterCaption
            // 
            lblFooterCaption.AutoSize = true;
            lblFooterCaption.Dock = DockStyle.Top;
            lblFooterCaption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblFooterCaption.ForeColor = ThemeColors.TextMuted;
            lblFooterCaption.Name = "lblFooterCaption";
            lblFooterCaption.Padding = new Padding(0, 0, 0, 4);
            lblFooterCaption.Text = "ĐANG ĐĂNG NHẬP";

            // 
            // lblFooterUser
            // 
            lblFooterUser.AutoSize = false;
            lblFooterUser.Dock = DockStyle.Fill;
            lblFooterUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFooterUser.ForeColor = ThemeColors.SidebarText;
            lblFooterUser.Name = "lblFooterUser";
            lblFooterUser.Padding = new Padding(0, 2, 0, 6);
            lblFooterUser.Text = "Chưa đăng nhập";
            lblFooterUser.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatAppearance.BorderColor = ThemeColors.PrimaryGreen;
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.FlatAppearance.MouseOverBackColor = ThemeColors.DangerSoftBg;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogout.ForeColor = ThemeColors.SidebarText;
            btnLogout.Height = 34;
            btnLogout.Name = "btnLogout";
            btnLogout.Text = "Đăng xuất";
            btnLogout.TextAlign = ContentAlignment.MiddleCenter;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // 
            // panelUserFooter (Dock order: Fill -> Bottom -> Top)
            // 
            panelUserFooter.BackColor = ThemeColors.SidebarFooterBg;
            panelUserFooter.Controls.Add(lblFooterUser);
            panelUserFooter.Controls.Add(btnLogout);
            panelUserFooter.Controls.Add(lblFooterCaption);
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Height = 122;
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Padding = new Padding(12, 10, 12, 12);

            // 
            // panelSidebarBorder
            // 
            panelSidebarBorder.BackColor = ThemeColors.SidebarBorder;
            panelSidebarBorder.Dock = DockStyle.Right;
            panelSidebarBorder.Name = "panelSidebarBorder";
            panelSidebarBorder.Width = 1;

            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = ThemeColors.SidebarBg;
            panelSidebar.Controls.Add(panelMenuItems);
            panelSidebar.Controls.Add(panelUserFooter);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(panelSidebarBorder);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Width = 230;

            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblTitle.ForeColor = ThemeColors.TextPrimary;
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(18, 0, 0, 0);
            lblTitle.Size = new Size(620, 59);
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;

            // 
            // lblUserInfo
            // 
            lblUserInfo.Dock = DockStyle.Right;
            lblUserInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblUserInfo.ForeColor = ThemeColors.TextMuted;
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Padding = new Padding(0, 0, 18, 0);
            lblUserInfo.Size = new Size(410, 59);
            lblUserInfo.Text = "Xin chào: ....";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;

            // 
            // panelHeaderBorder
            // 
            panelHeaderBorder.BackColor = ThemeColors.Divider;
            panelHeaderBorder.Dock = DockStyle.Bottom;
            panelHeaderBorder.Height = 1;
            panelHeaderBorder.Name = "panelHeaderBorder";

            // 
            // panelTopHeader
            // 
            panelTopHeader.BackColor = ThemeColors.HeaderBg;
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Controls.Add(panelHeaderBorder);
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Height = 60;
            panelTopHeader.Name = "panelTopHeader";

            // 
            // panelMainContent
            // 
            panelMainContent.BackColor = ThemeColors.ContentBg;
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
            Text = "Hệ thống Cửa hàng Thực phẩm Sạch Organic Farm";
            Load += FormMainShell_Load;

            panelSidebar.ResumeLayout(false);
            panelMenuItems.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigureSidebarButton(
            Button btn,
            string name,
            string text,
            int tabIndex,
            EventHandler clickHandler)
        {
            btn.BackColor = ThemeColors.SidebarBg;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ThemeColors.SidebarHoverBg;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.ForeColor = ThemeColors.SidebarText;
            btn.Margin = new Padding(6, 2, 6, 2);
            btn.Name = name;
            btn.Padding = new Padding(12, 0, 0, 0);
            btn.Size = new Size(217, 42);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
            btn.Click += clickHandler;
        }
    }
}
