namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelFilter = null!;
        private Label lblDatePrompt = null!;
        private DateTimePicker dtpReportDate = null!;
        private Button btnRunReport = null!;
        private Label lblStatus = null!;

        private TableLayoutPanel layoutKpi = null!;
        private Panel panelCardOrders = null!;
        private Label lblCardOrdersTitle = null!;
        private Label lblTotalOrders = null!;

        private Panel panelCardRevenue = null!;
        private Label lblCardRevenueTitle = null!;
        private Label lblTotalRevenue = null!;

        private Panel panelCardBestSeller = null!;
        private Label lblCardBestSellerTitle = null!;
        private Label lblBestSeller = null!;

        private Panel panelOrdersContainer = null!;
        private Label lblOrdersHeading = null!;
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
            panelFilter = new Panel();
            lblDatePrompt = new Label();
            dtpReportDate = new DateTimePicker();
            btnRunReport = new Button();
            lblStatus = new Label();

            layoutKpi = new TableLayoutPanel();
            panelCardOrders = new Panel();
            lblCardOrdersTitle = new Label();
            lblTotalOrders = new Label();

            panelCardRevenue = new Panel();
            lblCardRevenueTitle = new Label();
            lblTotalRevenue = new Label();

            panelCardBestSeller = new Panel();
            lblCardBestSellerTitle = new Label();
            lblBestSeller = new Label();

            panelOrdersContainer = new Panel();
            lblOrdersHeading = new Label();
            dgvReportOrders = new DataGridView();

            panelFilter.SuspendLayout();
            layoutKpi.SuspendLayout();
            panelCardOrders.SuspendLayout();
            panelCardRevenue.SuspendLayout();
            panelCardBestSeller.SuspendLayout();
            panelOrdersContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportOrders).BeginInit();
            SuspendLayout();

            // 
            // panelFilter
            // 
            lblDatePrompt.Text = "Chọn ngày báo cáo:";
            lblDatePrompt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDatePrompt.AutoSize = true;
            lblDatePrompt.Location = new Point(20, 22);

            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Format = DateTimePickerFormat.Custom;
            dtpReportDate.CustomFormat = "dd/MM/yyyy";
            dtpReportDate.Font = new Font("Segoe UI", 10.5F);
            dtpReportDate.Location = new Point(170, 18);
            dtpReportDate.Size = new Size(160, 27);

            btnRunReport.Name = "btnRunReport";
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.BackColor = Color.FromArgb(41, 100, 180);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRunReport.Cursor = Cursors.Hand;
            btnRunReport.Location = new Point(350, 15);
            btnRunReport.Size = new Size(140, 34);
            btnRunReport.Click += btnRunReport_Click;

            lblStatus.Name = "lblStatus";
            lblStatus.Text = "";
            lblStatus.ForeColor = Color.FromArgb(75, 85, 99);
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblStatus.Location = new Point(510, 22);
            lblStatus.AutoSize = true;

            panelFilter.BackColor = Color.White;
            panelFilter.Controls.Add(lblDatePrompt);
            panelFilter.Controls.Add(dtpReportDate);
            panelFilter.Controls.Add(btnRunReport);
            panelFilter.Controls.Add(lblStatus);
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Height = 64;

            // 
            // KPI Card 1: Total Orders
            // 
            lblCardOrdersTitle.Text = "TỔNG SỐ HÓA ĐƠN";
            lblCardOrdersTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardOrdersTitle.ForeColor = Color.FromArgb(219, 234, 254);
            lblCardOrdersTitle.Dock = DockStyle.Top;
            lblCardOrdersTitle.Height = 32;
            lblCardOrdersTitle.TextAlign = ContentAlignment.BottomLeft;

            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Text = "0";
            lblTotalOrders.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTotalOrders.ForeColor = Color.White;
            lblTotalOrders.Dock = DockStyle.Fill;
            lblTotalOrders.TextAlign = ContentAlignment.MiddleLeft;

            panelCardOrders.BackColor = Color.FromArgb(37, 99, 235);
            panelCardOrders.Padding = new Padding(20, 12, 20, 12);
            panelCardOrders.Margin = new Padding(0, 0, 10, 0);
            panelCardOrders.Dock = DockStyle.Fill;
            panelCardOrders.Controls.Add(lblTotalOrders);
            panelCardOrders.Controls.Add(lblCardOrdersTitle);

            // 
            // KPI Card 2: Total Revenue
            // 
            lblCardRevenueTitle.Text = "TỔNG DOANH THU TRONG NGÀY";
            lblCardRevenueTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardRevenueTitle.ForeColor = Color.FromArgb(220, 252, 231);
            lblCardRevenueTitle.Dock = DockStyle.Top;
            lblCardRevenueTitle.Height = 32;
            lblCardRevenueTitle.TextAlign = ContentAlignment.BottomLeft;

            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Text = "0 đ";
            lblTotalRevenue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.White;
            lblTotalRevenue.Dock = DockStyle.Fill;
            lblTotalRevenue.TextAlign = ContentAlignment.MiddleLeft;

            panelCardRevenue.BackColor = Color.FromArgb(21, 128, 61);
            panelCardRevenue.Padding = new Padding(20, 12, 20, 12);
            panelCardRevenue.Margin = new Padding(5, 0, 5, 0);
            panelCardRevenue.Dock = DockStyle.Fill;
            panelCardRevenue.Controls.Add(lblTotalRevenue);
            panelCardRevenue.Controls.Add(lblCardRevenueTitle);

            // 
            // KPI Card 3: Best Seller
            // 
            lblCardBestSellerTitle.Text = "MẶT HÀNG BÁN CHẠY NHẤT";
            lblCardBestSellerTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardBestSellerTitle.ForeColor = Color.FromArgb(254, 243, 199);
            lblCardBestSellerTitle.Dock = DockStyle.Top;
            lblCardBestSellerTitle.Height = 32;
            lblCardBestSellerTitle.TextAlign = ContentAlignment.BottomLeft;

            lblBestSeller.Name = "lblBestSeller";
            lblBestSeller.Text = "Chưa có dữ liệu";
            lblBestSeller.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBestSeller.ForeColor = Color.White;
            lblBestSeller.Dock = DockStyle.Fill;
            lblBestSeller.TextAlign = ContentAlignment.MiddleLeft;

            panelCardBestSeller.BackColor = Color.FromArgb(217, 119, 6);
            panelCardBestSeller.Padding = new Padding(20, 12, 20, 12);
            panelCardBestSeller.Margin = new Padding(10, 0, 0, 0);
            panelCardBestSeller.Dock = DockStyle.Fill;
            panelCardBestSeller.Controls.Add(lblBestSeller);
            panelCardBestSeller.Controls.Add(lblCardBestSellerTitle);

            // 
            // layoutKpi
            // 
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
            layoutKpi.Height = 148;
            layoutKpi.Padding = new Padding(16, 16, 16, 8);

            // 
            // panelOrdersContainer
            // 
            lblOrdersHeading.Text = "DANH SÁCH HÓA ĐƠN TRONG NGÀY";
            lblOrdersHeading.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblOrdersHeading.ForeColor = Color.FromArgb(24, 30, 48);
            lblOrdersHeading.Dock = DockStyle.Top;
            lblOrdersHeading.Height = 36;
            lblOrdersHeading.Padding = new Padding(4, 8, 0, 0);

            dgvReportOrders.Name = "dgvReportOrders";
            dgvReportOrders.Dock = DockStyle.Fill;
            dgvReportOrders.BackgroundColor = Color.White;
            dgvReportOrders.BorderStyle = BorderStyle.FixedSingle;
            dgvReportOrders.AllowUserToAddRows = false;
            dgvReportOrders.AllowUserToDeleteRows = false;
            dgvReportOrders.ReadOnly = true;
            dgvReportOrders.RowHeadersVisible = false;
            dgvReportOrders.MultiSelect = false;
            dgvReportOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportOrders.ColumnHeadersHeight = 36;
            dgvReportOrders.RowTemplate.Height = 30;
            dgvReportOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            panelOrdersContainer.Dock = DockStyle.Fill;
            panelOrdersContainer.Padding = new Padding(16, 4, 16, 16);
            panelOrdersContainer.Controls.Add(dgvReportOrders);
            panelOrdersContainer.Controls.Add(lblOrdersHeading);

            // 
            // FormQuickReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1020, 620);
            Controls.Add(panelOrdersContainer);
            Controls.Add(layoutKpi);
            Controls.Add(panelFilter);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FormQuickReport";
            Text = "Báo cáo Doanh thu nhanh";
            Load += FormQuickReport_Load;

            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            layoutKpi.ResumeLayout(false);
            panelCardOrders.ResumeLayout(false);
            panelCardRevenue.ResumeLayout(false);
            panelCardBestSeller.ResumeLayout(false);
            panelOrdersContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReportOrders).EndInit();
            ResumeLayout(false);
        }
    }
}
