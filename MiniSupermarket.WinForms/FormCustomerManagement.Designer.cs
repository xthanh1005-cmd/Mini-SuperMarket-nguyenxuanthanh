namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelCrud = null!;
        private Panel panelCrudBorder = null!;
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
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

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
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            panelList = new Panel();
            panelSearch = new TableLayoutPanel();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvCustomers = new DataGridView();

            panelCrud.SuspendLayout();
            panelList.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            // 
            // panelCrud (Section 2 - CRUD Form)
            // 
            lblCrudHeader.Text = "THÔNG TIN KHÁCH HÀNG";
            lblCrudHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCrudHeader.ForeColor = ThemeColors.TextPrimary;
            lblCrudHeader.Location = new Point(16, 16);
            lblCrudHeader.Size = new Size(250, 22);

            lblCustomerId.Text = "Mã khách hàng";
            lblCustomerId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomerId.ForeColor = ThemeColors.TextMuted;
            lblCustomerId.Location = new Point(16, 48);
            lblCustomerId.AutoSize = true;

            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Location = new Point(16, 68);
            txtCustomerId.Size = new Size(250, 26);
            txtCustomerId.ReadOnly = true;
            txtCustomerId.BackColor = Color.FromArgb(238, 245, 240);
            txtCustomerId.PlaceholderText = "Tự động tăng";

            lblCustomerName.Text = "Tên khách hàng";
            lblCustomerName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomerName.ForeColor = ThemeColors.TextMuted;
            lblCustomerName.Location = new Point(16, 104);
            lblCustomerName.AutoSize = true;

            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Location = new Point(16, 124);
            txtCustomerName.Size = new Size(250, 26);
            txtCustomerName.PlaceholderText = "Nhập họ tên khách hàng";

            lblPhoneNumber.Text = "Số điện thoại";
            lblPhoneNumber.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPhoneNumber.ForeColor = ThemeColors.TextMuted;
            lblPhoneNumber.Location = new Point(16, 160);
            lblPhoneNumber.AutoSize = true;

            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Location = new Point(16, 180);
            txtPhoneNumber.Size = new Size(250, 26);
            txtPhoneNumber.PlaceholderText = "VD: 0901234567";

            lblAddress.Text = "Địa chỉ";
            lblAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAddress.ForeColor = ThemeColors.TextMuted;
            lblAddress.Location = new Point(16, 216);
            lblAddress.AutoSize = true;

            txtAddress.Name = "txtAddress";
            txtAddress.Location = new Point(16, 236);
            txtAddress.Size = new Size(250, 56);
            txtAddress.Multiline = true;
            txtAddress.ScrollBars = ScrollBars.Vertical;
            txtAddress.PlaceholderText = "Số nhà, đường, phường, tỉnh/TP";

            lblRewardPoints.Text = "Điểm tích lũy";
            lblRewardPoints.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRewardPoints.ForeColor = ThemeColors.TextMuted;
            lblRewardPoints.Location = new Point(16, 302);
            lblRewardPoints.AutoSize = true;

            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Location = new Point(16, 322);
            txtRewardPoints.Size = new Size(250, 26);
            txtRewardPoints.Text = "0";
            txtRewardPoints.TextChanged += textBox5_TextChanged;

            lblMembershipRank.Text = "Hạng thành viên";
            lblMembershipRank.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMembershipRank.ForeColor = ThemeColors.TextMuted;
            lblMembershipRank.Location = new Point(16, 358);
            lblMembershipRank.AutoSize = true;

            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Location = new Point(16, 378);
            cboMembershipRank.Size = new Size(250, 26);
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;

            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(16, 424);
            btnAdd.Size = new Size(78, 34);
            ThemeColors.StylePrimaryButton(btnAdd);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Location = new Point(100, 424);
            btnUpdate.Size = new Size(86, 34);
            ThemeColors.StyleSecondaryButton(btnUpdate);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(192, 424);
            btnDelete.Size = new Size(74, 34);
            ThemeColors.StyleDangerButton(btnDelete);
            btnDelete.Click += btnDelete_Click;

            btnClear.Name = "btnClear";
            btnClear.Text = "Xóa trắng";
            btnClear.Location = new Point(16, 466);
            btnClear.Size = new Size(100, 32);
            ThemeColors.StyleNeutralButton(btnClear);
            btnClear.Click += btnClear_Click;

            panelCrudBorder.BackColor = ThemeColors.Divider;
            panelCrudBorder.Dock = DockStyle.Right;
            panelCrudBorder.Width = 1;

            panelCrud.BackColor = ThemeColors.CrudPanelBg;
            panelCrud.AutoScroll = true;
            panelCrud.Dock = DockStyle.Left;
            panelCrud.Width = 285;
            panelCrud.Controls.Add(lblCrudHeader);
            panelCrud.Controls.Add(lblCustomerId);
            panelCrud.Controls.Add(txtCustomerId);
            panelCrud.Controls.Add(lblCustomerName);
            panelCrud.Controls.Add(txtCustomerName);
            panelCrud.Controls.Add(lblPhoneNumber);
            panelCrud.Controls.Add(txtPhoneNumber);
            panelCrud.Controls.Add(lblAddress);
            panelCrud.Controls.Add(txtAddress);
            panelCrud.Controls.Add(lblRewardPoints);
            panelCrud.Controls.Add(txtRewardPoints);
            panelCrud.Controls.Add(lblMembershipRank);
            panelCrud.Controls.Add(cboMembershipRank);
            panelCrud.Controls.Add(btnAdd);
            panelCrud.Controls.Add(btnUpdate);
            panelCrud.Controls.Add(btnDelete);
            panelCrud.Controls.Add(btnClear);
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
            panelCrud.PerformLayout();
            panelList.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
        }
    }
}
