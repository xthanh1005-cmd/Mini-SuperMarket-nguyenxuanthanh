namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelFilterHost = null!;
        private RoundedPanel panelFilterCard = null!;
        private FlowLayoutPanel panelFilter = null!;
        private Label lblDatePrompt = null!;
        private DateTimePicker dtpReportDate = null!;
        private RoundedButton btnRunReport = null!;
        private Label lblStatus = null!;

        private TableLayoutPanel layoutKpi = null!;
        private RoundedPanel panelCardOrders = null!;
        private Label lblCardOrdersTitle = null!;
        private Label lblTotalOrders = null!;

        private RoundedPanel panelCardRevenue = null!;
        private Label lblCardRevenueTitle = null!;
        private Label lblTotalRevenue = null!;

        private RoundedPanel panelCardBestSeller = null!;
        private Label lblCardBestSellerTitle = null!;
        private Label lblBestSeller = null!;

        private Panel panelOrdersContainer = null!;
        private Label lblOrdersHeading = null!;
        private RoundedPanel panelGridCard = null!;
        private DataGridView dgvReportOrders = null!;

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
            panelFilterHost = new Panel();
            panelFilterCard = new RoundedPanel();
            panelFilter = new FlowLayoutPanel();
            lblDatePrompt = new Label();
            dtpReportDate = new DateTimePicker();
            btnRunReport = new RoundedButton();
            lblStatus = new Label();

            layoutKpi = new TableLayoutPanel();
            panelCardOrders = new RoundedPanel();
            lblCardOrdersTitle = new Label();
            lblTotalOrders = new Label();

            panelCardRevenue = new RoundedPanel();
            lblCardRevenueTitle = new Label();
            lblTotalRevenue = new Label();

            panelCardBestSeller = new RoundedPanel();
            lblCardBestSellerTitle = new Label();
            lblBestSeller = new Label();

            panelOrdersContainer = new Panel();
            lblOrdersHeading = new Label();
            panelGridCard = new RoundedPanel();
            dgvReportOrders = new DataGridView();

            panelFilterHost.SuspendLayout();
            panelFilterCard.SuspendLayout();
            panelFilter.SuspendLayout();
            layoutKpi.SuspendLayout();
            panelCardOrders.SuspendLayout();
            panelCardRevenue.SuspendLayout();
            panelCardBestSeller.SuspendLayout();
            panelOrdersContainer.SuspendLayout();
            panelGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportOrders).BeginInit();
            SuspendLayout();

            // 
            // panelFilter (Rounded card + DPI-safe FlowLayoutPanel)
            // 
            lblDatePrompt.Text = "Chọn ngày báo cáo:";
            lblDatePrompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDatePrompt.ForeColor = ThemeColors.TextPrimary;
            lblDatePrompt.BackColor = Color.White;
            lblDatePrompt.AutoSize = true;
            lblDatePrompt.Margin = new Padding(0, 9, 10, 0);

            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Format = DateTimePickerFormat.Custom;
            dtpReportDate.CustomFormat = "dd/MM/yyyy";
            dtpReportDate.Font = new Font("Segoe UI", 10F);
            dtpReportDate.Size = new Size(155, 28);
            dtpReportDate.Margin = new Padding(0, 4, 12, 0);

            btnRunReport.Name = "btnRunReport";
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.CornerRadius = 10;
            ThemeColors.StylePrimaryButton(btnRunReport);
            btnRunReport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRunReport.Size = new Size(138, 36);
            btnRunReport.Margin = new Padding(0, 0, 14, 0);
            btnRunReport.Click += btnRunReport_Click;

            lblStatus.Name = "lblStatus";
            lblStatus.Text = "";
            lblStatus.ForeColor = ThemeColors.TextMuted;
            lblStatus.BackColor = Color.White;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblStatus.AutoSize = true;
            lblStatus.Margin = new Padding(0, 9, 0, 0);

            panelFilter.BackColor = Color.White;
            panelFilter.FlowDirection = FlowDirection.LeftToRight;
            panelFilter.WrapContents = false;
            panelFilter.Controls.Add(lblDatePrompt);
            panelFilter.Controls.Add(dtpReportDate);
            panelFilter.Controls.Add(btnRunReport);
            panelFilter.Controls.Add(lblStatus);
            panelFilter.Dock = DockStyle.Fill;

            panelFilterCard.BackColor = ThemeColors.ContentBg;
            panelFilterCard.FillColor = Color.White;
            panelFilterCard.BorderColor = ThemeColors.Divider;
            panelFilterCard.CornerRadius = 12;
            panelFilterCard.Dock = DockStyle.Fill;
            panelFilterCard.Padding = new Padding(14, 10, 14, 10);
            panelFilterCard.Controls.Add(panelFilter);

            panelFilterHost.BackColor = ThemeColors.ContentBg;
            panelFilterHost.Dock = DockStyle.Top;
            panelFilterHost.Height = 72;
            panelFilterHost.Padding = new Padding(16, 12, 16, 4);
            panelFilterHost.Controls.Add(panelFilterCard);

            // 
            // KPI Card 1: Total Orders (Rounded)
            // 
            lblCardOrdersTitle.Text = "TỔNG SỐ HÓA ĐƠN";
            lblCardOrdersTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardOrdersTitle.ForeColor = Color.FromArgb(236, 253, 245);
            lblCardOrdersTitle.BackColor = ThemeColors.SecondaryGreen;
            lblCardOrdersTitle.Dock = DockStyle.Top;
            lblCardOrdersTitle.Height = 32;
            lblCardOrdersTitle.TextAlign = ContentAlignment.BottomLeft;

            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Text = "0";
            lblTotalOrders.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTotalOrders.ForeColor = Color.White;
            lblTotalOrders.BackColor = ThemeColors.SecondaryGreen;
            lblTotalOrders.Dock = DockStyle.Fill;
            lblTotalOrders.TextAlign = ContentAlignment.MiddleLeft;

            panelCardOrders.BackColor = ThemeColors.ContentBg;
            panelCardOrders.FillColor = ThemeColors.SecondaryGreen;
            panelCardOrders.CornerRadius = 14;
            panelCardOrders.Padding = new Padding(22, 12, 22, 14);
            panelCardOrders.Margin = new Padding(0, 0, 10, 0);
            panelCardOrders.Dock = DockStyle.Fill;
            panelCardOrders.Controls.Add(lblTotalOrders);
            panelCardOrders.Controls.Add(lblCardOrdersTitle);

            // 
            // KPI Card 2: Total Revenue (Rounded)
            // 
            lblCardRevenueTitle.Text = "TỔNG DOANH THU TRONG NGÀY";
            lblCardRevenueTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardRevenueTitle.ForeColor = Color.FromArgb(220, 252, 231);
            lblCardRevenueTitle.BackColor = ThemeColors.PrimaryGreen;
            lblCardRevenueTitle.Dock = DockStyle.Top;
            lblCardRevenueTitle.Height = 32;
            lblCardRevenueTitle.TextAlign = ContentAlignment.BottomLeft;

            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Text = "0 đ";
            lblTotalRevenue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.White;
            lblTotalRevenue.BackColor = ThemeColors.PrimaryGreen;
            lblTotalRevenue.Dock = DockStyle.Fill;
            lblTotalRevenue.TextAlign = ContentAlignment.MiddleLeft;

            panelCardRevenue.BackColor = ThemeColors.ContentBg;
            panelCardRevenue.FillColor = ThemeColors.PrimaryGreen;
            panelCardRevenue.CornerRadius = 14;
            panelCardRevenue.Padding = new Padding(22, 12, 22, 14);
            panelCardRevenue.Margin = new Padding(5, 0, 5, 0);
            panelCardRevenue.Dock = DockStyle.Fill;
            panelCardRevenue.Controls.Add(lblTotalRevenue);
            panelCardRevenue.Controls.Add(lblCardRevenueTitle);

            // 
            // KPI Card 3: Best Seller (Rounded)
            // 
            lblCardBestSellerTitle.Text = "MẶT HÀNG BÁN CHẠY NHẤT";
            lblCardBestSellerTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardBestSellerTitle.ForeColor = ThemeColors.TextMuted;
            lblCardBestSellerTitle.BackColor = ThemeColors.SidebarBg;
            lblCardBestSellerTitle.Dock = DockStyle.Top;
            lblCardBestSellerTitle.Height = 32;
            lblCardBestSellerTitle.TextAlign = ContentAlignment.BottomLeft;

            lblBestSeller.Name = "lblBestSeller";
            lblBestSeller.Text = "Chưa có dữ liệu";
            lblBestSeller.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBestSeller.ForeColor = ThemeColors.TextPrimary;
            lblBestSeller.BackColor = ThemeColors.SidebarBg;
            lblBestSeller.Dock = DockStyle.Fill;
            lblBestSeller.TextAlign = ContentAlignment.MiddleLeft;

            panelCardBestSeller.BackColor = ThemeColors.ContentBg;
            panelCardBestSeller.FillColor = ThemeColors.SidebarBg;
            panelCardBestSeller.BorderColor = ThemeColors.SidebarBorder;
            panelCardBestSeller.CornerRadius = 14;
            panelCardBestSeller.Padding = new Padding(22, 12, 22, 14);
            panelCardBestSeller.Margin = new Padding(10, 0, 0, 0);
            panelCardBestSeller.Dock = DockStyle.Fill;
            panelCardBestSeller.Controls.Add(lblBestSeller);
            panelCardBestSeller.Controls.Add(lblCardBestSellerTitle);

            // 
            // layoutKpi
            // 
            layoutKpi.BackColor = ThemeColors.ContentBg;
            layoutKpi.ColumnCount = 3;
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            layoutKpi.RowCount = 1;
            layoutKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutKpi.Controls.Add(panelCardOrders, 0, 0);
            layoutKpi.Controls.Add(panelCardRevenue, 1, 0);
            layoutKpi.Controls.Add(panelCardBestSeller, 2, 0);
            layoutKpi.Dock = DockStyle.Top;
            layoutKpi.Height = 144;
            layoutKpi.Padding = new Padding(16, 12, 16, 8);

            // 
            // panelOrdersContainer
            // 
            lblOrdersHeading.Text = "DANH SÁCH HÓA ĐƠN TRONG NGÀY";
            lblOrdersHeading.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblOrdersHeading.ForeColor = ThemeColors.TextPrimary;
            lblOrdersHeading.Dock = DockStyle.Top;
            lblOrdersHeading.Height = 34;
            lblOrdersHeading.Padding = new Padding(4, 6, 0, 0);

            dgvReportOrders.Name = "dgvReportOrders";
            dgvReportOrders.Dock = DockStyle.Fill;
            ThemeColors.StyleDataGridView(dgvReportOrders);

            panelGridCard.BackColor = ThemeColors.ContentBg;
            panelGridCard.FillColor = Color.White;
            panelGridCard.BorderColor = ThemeColors.Divider;
            panelGridCard.CornerRadius = 12;
            panelGridCard.Dock = DockStyle.Fill;
            panelGridCard.Padding = new Padding(6);
            panelGridCard.Controls.Add(dgvReportOrders);

            panelOrdersContainer.BackColor = ThemeColors.ContentBg;
            panelOrdersContainer.Dock = DockStyle.Fill;
            panelOrdersContainer.Padding = new Padding(16, 4, 16, 16);
            panelOrdersContainer.Controls.Add(panelGridCard);
            panelOrdersContainer.Controls.Add(lblOrdersHeading);

            // 
            // FormQuickReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeColors.ContentBg;
            ClientSize = new Size(1050, 660);
            Controls.Add(panelOrdersContainer);
            Controls.Add(layoutKpi);
            Controls.Add(panelFilterHost);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FormQuickReport";
            Text = "Báo cáo Doanh thu nhanh";
            Load += FormQuickReport_Load;

            panelFilterHost.ResumeLayout(false);
            panelFilterCard.ResumeLayout(false);
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            layoutKpi.ResumeLayout(false);
            panelCardOrders.ResumeLayout(false);
            panelCardRevenue.ResumeLayout(false);
            panelCardBestSeller.ResumeLayout(false);
            panelOrdersContainer.ResumeLayout(false);
            panelGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReportOrders).EndInit();
            ResumeLayout(false);
        }
    }
}
