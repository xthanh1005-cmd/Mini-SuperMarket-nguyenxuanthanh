namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelSidebar = null!;
        private Panel panelSidebarBorder = null!;
        private Label lblLogo = null!;
        private FlowLayoutPanel panelMenuItems = null!;
        private RoundedButton btnPOS = null!;
        private RoundedButton btnCategory = null!;
        private RoundedButton btnProduct = null!;
        private RoundedButton btnCustomer = null!;
        private RoundedButton btnReports = null!;
        private RoundedButton btnUserManage = null!;
        private RoundedButton btnOrderManage = null!;
        private RoundedButton btnOrderDetailManage = null!;
        private Panel panelUserFooterHost = null!;
        private RoundedPanel panelUserFooter = null!;
        private Label lblFooterCaption = null!;
        private Label lblFooterUser = null!;
        private RoundedButton btnLogout = null!;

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
            btnPOS = new RoundedButton();
            btnCategory = new RoundedButton();
            btnProduct = new RoundedButton();
            btnCustomer = new RoundedButton();
            btnReports = new RoundedButton();
            btnUserManage = new RoundedButton();
            btnOrderManage = new RoundedButton();
            btnOrderDetailManage = new RoundedButton();
            panelUserFooterHost = new Panel();
            panelUserFooter = new RoundedPanel();
            lblFooterCaption = new Label();
            lblFooterUser = new Label();
            btnLogout = new RoundedButton();
            panelTopHeader = new Panel();
            panelHeaderBorder = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            panelMainContent = new Panel();

            panelSidebar.SuspendLayout();
            panelMenuItems.SuspendLayout();
            panelUserFooterHost.SuspendLayout();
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
            lblLogo.Padding = new Padding(8, 8, 8, 6);
            lblLogo.Size = new Size(229, 76);
            lblLogo.Text = "🌿 Hệ thống Cửa hàng\nThực phẩm Sạch Organic Farm";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // Menu buttons (RoundedButton - no dotted focus cues)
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
            panelMenuItems.Padding = new Padding(0, 6, 0, 8);
            panelMenuItems.WrapContents = false;

            // 
            // lblFooterCaption
            // 
            lblFooterCaption.AutoSize = true;
            lblFooterCaption.BackColor = ThemeColors.SidebarFooterBg;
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
            lblFooterUser.BackColor = ThemeColors.SidebarFooterBg;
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
            btnLogout.CornerRadius = 9;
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
            // panelUserFooter (Rounded card inside Sidebar footer)
            // 
            panelUserFooter.BackColor = ThemeColors.SidebarBg;
            panelUserFooter.FillColor = ThemeColors.SidebarFooterBg;
            panelUserFooter.BorderColor = ThemeColors.SidebarBorder;
            panelUserFooter.CornerRadius = 12;
            panelUserFooter.Controls.Add(lblFooterUser);
            panelUserFooter.Controls.Add(btnLogout);
            panelUserFooter.Controls.Add(lblFooterCaption);
            panelUserFooter.Dock = DockStyle.Fill;
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Padding = new Padding(12, 10, 12, 12);

            panelUserFooterHost.BackColor = ThemeColors.SidebarBg;
            panelUserFooterHost.Controls.Add(panelUserFooter);
            panelUserFooterHost.Dock = DockStyle.Bottom;
            panelUserFooterHost.Height = 136;
            panelUserFooterHost.Name = "panelUserFooterHost";
            panelUserFooterHost.Padding = new Padding(8, 4, 8, 10);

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
            panelSidebar.Controls.Add(panelUserFooterHost);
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
            panelUserFooterHost.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelUserFooter.PerformLayout();
            panelTopHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigureSidebarButton(
            RoundedButton btn,
            string name,
            string text,
            int tabIndex,
            EventHandler clickHandler)
        {
            btn.BackColor = ThemeColors.SidebarBg;
            btn.CornerRadius = 10;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ThemeColors.SidebarHoverBg;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.ForeColor = ThemeColors.SidebarText;
            btn.Margin = new Padding(8, 2, 8, 2);
            btn.Name = name;
            btn.Padding = new Padding(12, 0, 8, 0);
            btn.Size = new Size(213, 40);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
            btn.Click += clickHandler;
        }
    }
}
