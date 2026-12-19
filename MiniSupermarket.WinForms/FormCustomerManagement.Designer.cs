namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelCrud = null!;
        private Panel panelCrudBorder = null!;
        private FlowLayoutPanel flowCrud = null!;
        private Label lblCrudHeader = null!;
        private Label lblCustomerId = null!;
        private TextBox txtCustomerId = null!;
        private Label lblCustomerName = null!;
        private TextBox txtCustomerName = null!;
        private Label lblPhoneNumber = null!;
        private TextBox txtPhoneNumber = null!;
        private Label lblAddress = null!;
        private TextBox txtAddress = null!;
        private Label lblRewardPoints = null!;
        private TextBox txtRewardPoints = null!;
        private Label lblMembershipRank = null!;
        private ComboBox cboMembershipRank = null!;
        private TableLayoutPanel panelActions = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;

        private Panel panelList = null!;
        private TableLayoutPanel panelSearch = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private DataGridView dgvCustomers = null!;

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
            panelCrud = new Panel();
            panelCrudBorder = new Panel();
            flowCrud = new FlowLayoutPanel();
            lblCrudHeader = new Label();
            lblCustomerId = new Label();
            txtCustomerId = new TextBox();
            lblCustomerName = new Label();
            txtCustomerName = new TextBox();
            lblPhoneNumber = new Label();
            txtPhoneNumber = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblRewardPoints = new Label();
            txtRewardPoints = new TextBox();
            lblMembershipRank = new Label();
            cboMembershipRank = new ComboBox();
            panelActions = new TableLayoutPanel();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();

            panelList = new Panel();
            panelSearch = new TableLayoutPanel();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvCustomers = new DataGridView();

            panelCrud.SuspendLayout();
            flowCrud.SuspendLayout();
            panelActions.SuspendLayout();
            panelList.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            // 
            // Section 2 - CRUD Form (DPI-safe FlowLayoutPanel)
            // 
            lblCrudHeader.Text = "THÔNG TIN KHÁCH HÀNG";
            lblCrudHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCrudHeader.ForeColor = ThemeColors.TextPrimary;
            lblCrudHeader.AutoSize = true;
            lblCrudHeader.Margin = new Padding(0, 0, 0, 8);

            lblCustomerId.Text = "Mã khách hàng";
            lblCustomerId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomerId.ForeColor = ThemeColors.TextMuted;
            lblCustomerId.AutoSize = true;
            lblCustomerId.Margin = new Padding(0, 6, 0, 3);

            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(246, 26);
            txtCustomerId.Margin = new Padding(0, 0, 0, 2);
            txtCustomerId.ReadOnly = true;
            txtCustomerId.BackColor = Color.FromArgb(238, 245, 240);
            txtCustomerId.PlaceholderText = "Tự động tăng";

            lblCustomerName.Text = "Tên khách hàng";
            lblCustomerName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomerName.ForeColor = ThemeColors.TextMuted;
            lblCustomerName.AutoSize = true;
            lblCustomerName.Margin = new Padding(0, 8, 0, 3);

            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(246, 26);
            txtCustomerName.Margin = new Padding(0, 0, 0, 2);
            txtCustomerName.PlaceholderText = "Nhập họ tên khách hàng";

            lblPhoneNumber.Text = "Số điện thoại";
            lblPhoneNumber.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPhoneNumber.ForeColor = ThemeColors.TextMuted;
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Margin = new Padding(0, 8, 0, 3);

            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(246, 26);
            txtPhoneNumber.Margin = new Padding(0, 0, 0, 2);
            txtPhoneNumber.PlaceholderText = "VD: 0901234567";

            lblAddress.Text = "Địa chỉ";
            lblAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAddress.ForeColor = ThemeColors.TextMuted;
            lblAddress.AutoSize = true;
            lblAddress.Margin = new Padding(0, 8, 0, 3);

            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(246, 62);
            txtAddress.Margin = new Padding(0, 0, 0, 4);
            txtAddress.Multiline = true;
            txtAddress.ScrollBars = ScrollBars.Vertical;
            txtAddress.PlaceholderText = "Số nhà, đường, phường, tỉnh/TP";

            lblRewardPoints.Text = "Điểm tích lũy";
            lblRewardPoints.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRewardPoints.ForeColor = ThemeColors.TextMuted;
            lblRewardPoints.AutoSize = true;
            lblRewardPoints.Margin = new Padding(0, 8, 0, 3);

            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(246, 26);
            txtRewardPoints.Margin = new Padding(0, 0, 0, 2);
            txtRewardPoints.Text = "0";
            txtRewardPoints.TextChanged += textBox5_TextChanged;

            lblMembershipRank.Text = "Hạng thành viên";
            lblMembershipRank.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMembershipRank.ForeColor = ThemeColors.TextMuted;
            lblMembershipRank.AutoSize = true;
            lblMembershipRank.Margin = new Padding(0, 8, 0, 3);

            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(246, 26);
            cboMembershipRank.Margin = new Padding(0, 0, 0, 4);
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;

            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Thêm";
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Margin = new Padding(0, 0, 6, 0);
            ThemeColors.StylePrimaryButton(btnAdd);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.Margin = new Padding(0, 0, 6, 0);
            ThemeColors.StyleSecondaryButton(btnUpdate);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xóa";
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Margin = new Padding(0);
            ThemeColors.StyleDangerButton(btnDelete);
            btnDelete.Click += btnDelete_Click;

            panelActions.ColumnCount = 3;
            panelActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            panelActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            panelActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            panelActions.RowCount = 1;
            panelActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelActions.Controls.Add(btnAdd, 0, 0);
            panelActions.Controls.Add(btnUpdate, 1, 0);
            panelActions.Controls.Add(btnDelete, 2, 0);
            panelActions.Size = new Size(246, 36);
            panelActions.Margin = new Padding(0, 14, 0, 6);

            flowCrud.BackColor = ThemeColors.CrudPanelBg;
            flowCrud.Dock = DockStyle.Fill;
            flowCrud.FlowDirection = FlowDirection.TopDown;
            flowCrud.WrapContents = false;
            flowCrud.AutoScroll = true;
            flowCrud.Padding = new Padding(16, 14, 14, 16);
            flowCrud.Controls.Add(lblCrudHeader);
            flowCrud.Controls.Add(lblCustomerId);
            flowCrud.Controls.Add(txtCustomerId);
            flowCrud.Controls.Add(lblCustomerName);
            flowCrud.Controls.Add(txtCustomerName);
            flowCrud.Controls.Add(lblPhoneNumber);
            flowCrud.Controls.Add(txtPhoneNumber);
            flowCrud.Controls.Add(lblAddress);
            flowCrud.Controls.Add(txtAddress);
            flowCrud.Controls.Add(lblRewardPoints);
            flowCrud.Controls.Add(txtRewardPoints);
            flowCrud.Controls.Add(lblMembershipRank);
            flowCrud.Controls.Add(cboMembershipRank);
            flowCrud.Controls.Add(panelActions);

            panelCrudBorder.BackColor = ThemeColors.Divider;
            panelCrudBorder.Dock = DockStyle.Right;
            panelCrudBorder.Width = 1;

            panelCrud.BackColor = ThemeColors.CrudPanelBg;
            panelCrud.Dock = DockStyle.Left;
            panelCrud.Width = 290;
            panelCrud.Controls.Add(flowCrud);
            panelCrud.Controls.Add(panelCrudBorder);

            // 
            // panelSearch
            // 
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Dock = DockStyle.Fill;
            txtKeyword.Font = new Font("Segoe UI", 10F);
            txtKeyword.Margin = new Padding(0, 4, 8, 4);
            txtKeyword.PlaceholderText = "Nhập tên hoặc số điện thoại...";
            txtKeyword.TextChanged += txtKeyword_TextChanged;

            btnSearch.Name = "btnSearch";
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Margin = new Padding(0, 3, 6, 3);
            ThemeColors.StylePrimaryButton(btnSearch);
            btnSearch.Click += btnSearch_Click;

            btnLoad.Name = "btnLoad";
            btnLoad.Text = "Tải lại";
            btnLoad.Dock = DockStyle.Fill;
            btnLoad.Margin = new Padding(0, 3, 0, 3);
            ThemeColors.StyleNeutralButton(btnLoad);
            btnLoad.Click += btnLoad_Click;

            panelSearch.ColumnCount = 3;
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            panelSearch.RowCount = 1;
            panelSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelSearch.Controls.Add(txtKeyword, 0, 0);
            panelSearch.Controls.Add(btnSearch, 1, 0);
            panelSearch.Controls.Add(btnLoad, 2, 0);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Height = 42;
            panelSearch.Padding = new Padding(0, 0, 0, 6);

            // 
            // dgvCustomers
            // 
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.Dock = DockStyle.Fill;
            ThemeColors.StyleDataGridView(dgvCustomers);
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // 
            // panelList (Section 3 - Search + DataGridView)
            // 
            panelList.BackColor = ThemeColors.ContentBg;
            panelList.Dock = DockStyle.Fill;
            panelList.Padding = new Padding(14, 14, 16, 16);
            panelList.Controls.Add(dgvCustomers);
            panelList.Controls.Add(panelSearch);

            // 
            // FormCustomerManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeColors.ContentBg;
            ClientSize = new Size(1050, 660);
            Controls.Add(panelList);
            Controls.Add(panelCrud);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            Load += FormCustomerManagement_Load;

            panelCrud.ResumeLayout(false);
            flowCrud.ResumeLayout(false);
            flowCrud.PerformLayout();
            panelActions.ResumeLayout(false);
            panelList.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
        }
    }
}
