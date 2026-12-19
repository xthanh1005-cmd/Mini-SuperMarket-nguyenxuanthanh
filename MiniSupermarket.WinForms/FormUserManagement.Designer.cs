namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelCrud = null!;
        private Panel panelCrudBorder = null!;
        private FlowLayoutPanel flowCrud = null!;
        private Label lblCrudHeader = null!;
        private Label lblUserId = null!;
        private RoundedTextBox txtUserId = null!;
        private Label lblUsername = null!;
        private RoundedTextBox txtUsername = null!;
        private Label lblPassword = null!;
        private RoundedTextBox txtPassword = null!;
        private Label lblFullName = null!;
        private RoundedTextBox txtFullName = null!;
        private Label lblRole = null!;
        private RoundedComboBox cboRole = null!;
        private CheckBox chkIsActive = null!;
        private TableLayoutPanel panelActions = null!;
        private RoundedButton btnAdd = null!;
        private RoundedButton btnUpdate = null!;
        private RoundedButton btnDelete = null!;
        private RoundedButton btnToggleLock = null!;

        private Panel panelList = null!;
        private TableLayoutPanel panelSearch = null!;
        private RoundedTextBox txtKeyword = null!;
        private RoundedButton btnSearch = null!;
        private RoundedButton btnLoad = null!;
        private RoundedPanel panelGridCard = null!;
        private DataGridView dgvUsers = null!;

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
            lblUserId = new Label();
            txtUserId = new RoundedTextBox();
            lblUsername = new Label();
            txtUsername = new RoundedTextBox();
            lblPassword = new Label();
            txtPassword = new RoundedTextBox();
            lblFullName = new Label();
            txtFullName = new RoundedTextBox();
            lblRole = new Label();
            cboRole = new RoundedComboBox();
            chkIsActive = new CheckBox();
            panelActions = new TableLayoutPanel();
            btnAdd = new RoundedButton();
            btnUpdate = new RoundedButton();
            btnDelete = new RoundedButton();
            btnToggleLock = new RoundedButton();

            panelList = new Panel();
            panelSearch = new TableLayoutPanel();
            txtKeyword = new RoundedTextBox();
            btnSearch = new RoundedButton();
            btnLoad = new RoundedButton();
            panelGridCard = new RoundedPanel();
            dgvUsers = new DataGridView();

            panelCrud.SuspendLayout();
            flowCrud.SuspendLayout();
            panelActions.SuspendLayout();
            panelList.SuspendLayout();
            panelSearch.SuspendLayout();
            panelGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // 
            // Section 2 - CRUD Form (Rounded + DPI-safe FlowLayoutPanel)
            // 
            lblCrudHeader.Text = "THÔNG TIN TÀI KHOẢN";
            lblCrudHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCrudHeader.ForeColor = ThemeColors.TextPrimary;
            lblCrudHeader.AutoSize = true;
            lblCrudHeader.Margin = new Padding(0, 0, 0, 8);

            lblUserId.Text = "Mã tài khoản";
            lblUserId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUserId.ForeColor = ThemeColors.TextMuted;
            lblUserId.AutoSize = true;
            lblUserId.Margin = new Padding(0, 4, 0, 3);

            txtUserId.Name = "txtUserId";
            txtUserId.Size = new Size(246, 36);
            txtUserId.CornerRadius = 9;
            txtUserId.Margin = new Padding(0, 0, 0, 2);
            txtUserId.ReadOnly = true;
            txtUserId.PlaceholderText = "Tự động tăng";

            lblUsername.Text = "Tên đăng nhập";
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.ForeColor = ThemeColors.TextMuted;
            lblUsername.AutoSize = true;
            lblUsername.Margin = new Padding(0, 6, 0, 3);

            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(246, 36);
            txtUsername.CornerRadius = 9;
            txtUsername.Margin = new Padding(0, 0, 0, 2);
            txtUsername.PlaceholderText = "VD: nhanvien01";

            lblPassword.Text = "Mật khẩu";
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = ThemeColors.TextMuted;
            lblPassword.AutoSize = true;
            lblPassword.Margin = new Padding(0, 6, 0, 3);

            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(246, 36);
            txtPassword.CornerRadius = 9;
            txtPassword.Margin = new Padding(0, 0, 0, 2);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.PlaceholderText = "Để trống nếu không đổi khi sửa";

            lblFullName.Text = "Họ và tên";
            lblFullName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFullName.ForeColor = ThemeColors.TextMuted;
            lblFullName.AutoSize = true;
            lblFullName.Margin = new Padding(0, 6, 0, 3);

            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(246, 36);
            txtFullName.CornerRadius = 9;
            txtFullName.Margin = new Padding(0, 0, 0, 2);
            txtFullName.PlaceholderText = "Nhập họ và tên nhân viên";

            lblRole.Text = "Vai trò";
            lblRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRole.ForeColor = ThemeColors.TextMuted;
            lblRole.AutoSize = true;
            lblRole.Margin = new Padding(0, 6, 0, 3);

            cboRole.Name = "cboRole";
            cboRole.Size = new Size(246, 36);
            cboRole.CornerRadius = 9;
            cboRole.Margin = new Padding(0, 0, 0, 4);
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;

            chkIsActive.Name = "chkIsActive";
            chkIsActive.Text = "Đang hoạt động (Kích hoạt)";
            chkIsActive.ForeColor = ThemeColors.TextPrimary;
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.Margin = new Padding(0, 6, 0, 4);

            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Thêm";
            btnAdd.CornerRadius = 9;
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Margin = new Padding(0, 0, 6, 0);
            ThemeColors.StylePrimaryButton(btnAdd);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Cập nhật";
            btnUpdate.CornerRadius = 9;
            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.Margin = new Padding(0, 0, 6, 0);
            ThemeColors.StyleSecondaryButton(btnUpdate);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xóa";
            btnDelete.CornerRadius = 9;
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Margin = new Padding(0);
            ThemeColors.StyleDangerButton(btnDelete);
            btnDelete.Click += btnDelete_Click;

            panelActions.BackColor = ThemeColors.CrudPanelBg;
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
            panelActions.Margin = new Padding(0, 12, 0, 6);

            btnToggleLock.Name = "btnToggleLock";
            btnToggleLock.Text = "Khóa / Mở khóa";
            btnToggleLock.CornerRadius = 9;
            btnToggleLock.Size = new Size(246, 36);
            btnToggleLock.Margin = new Padding(0, 4, 0, 4);
            ThemeColors.StyleNeutralButton(btnToggleLock);
            btnToggleLock.Click += btnToggleLock_Click;

            flowCrud.BackColor = ThemeColors.CrudPanelBg;
            flowCrud.Dock = DockStyle.Fill;
            flowCrud.FlowDirection = FlowDirection.TopDown;
            flowCrud.WrapContents = false;
            flowCrud.AutoScroll = true;
            flowCrud.Padding = new Padding(16, 14, 14, 16);
            flowCrud.Controls.Add(lblCrudHeader);
            flowCrud.Controls.Add(lblUserId);
            flowCrud.Controls.Add(txtUserId);
            flowCrud.Controls.Add(lblUsername);
            flowCrud.Controls.Add(txtUsername);
            flowCrud.Controls.Add(lblPassword);
            flowCrud.Controls.Add(txtPassword);
            flowCrud.Controls.Add(lblFullName);
            flowCrud.Controls.Add(txtFullName);
            flowCrud.Controls.Add(lblRole);
            flowCrud.Controls.Add(cboRole);
            flowCrud.Controls.Add(chkIsActive);
            flowCrud.Controls.Add(panelActions);
            flowCrud.Controls.Add(btnToggleLock);

            panelCrudBorder.BackColor = ThemeColors.Divider;
            panelCrudBorder.Dock = DockStyle.Right;
            panelCrudBorder.Width = 1;

            panelCrud.BackColor = ThemeColors.CrudPanelBg;
            panelCrud.Dock = DockStyle.Left;
            panelCrud.Width = 290;
            panelCrud.Controls.Add(flowCrud);
            panelCrud.Controls.Add(panelCrudBorder);

            // 
            // panelSearch (Uniform 36px rounded row)
            // 
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Dock = DockStyle.Fill;
            txtKeyword.CornerRadius = 10;
            txtKeyword.ShowSearchIcon = true;
            txtKeyword.Font = new Font("Segoe UI", 9.5F);
            txtKeyword.Margin = new Padding(0, 0, 8, 0);
            txtKeyword.PlaceholderText = "Nhập tên đăng nhập hoặc họ tên...";

            btnSearch.Name = "btnSearch";
            btnSearch.Text = "Tìm kiếm";
            btnSearch.CornerRadius = 10;
            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Margin = new Padding(0, 0, 6, 0);
            ThemeColors.StylePrimaryButton(btnSearch);
            btnSearch.Click += btnSearch_Click;

            btnLoad.Name = "btnLoad";
            btnLoad.Text = "Tải lại";
            btnLoad.CornerRadius = 10;
            btnLoad.Dock = DockStyle.Fill;
            btnLoad.Margin = new Padding(0);
            ThemeColors.StyleNeutralButton(btnLoad);
            btnLoad.Click += btnLoad_Click;

            panelSearch.BackColor = ThemeColors.ContentBg;
            panelSearch.ColumnCount = 3;
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            panelSearch.RowCount = 1;
            panelSearch.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            panelSearch.Controls.Add(txtKeyword, 0, 0);
            panelSearch.Controls.Add(btnSearch, 1, 0);
            panelSearch.Controls.Add(btnLoad, 2, 0);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Height = 46;
            panelSearch.Padding = new Padding(0, 0, 0, 10);

            // 
            // panelGridCard (Rounded card wrapping DataGridView)
            // 
            dgvUsers.Name = "dgvUsers";
            dgvUsers.Dock = DockStyle.Fill;
            ThemeColors.StyleDataGridView(dgvUsers);
            dgvUsers.CellClick += dgvUsers_CellClick;

            panelGridCard.BackColor = ThemeColors.ContentBg;
            panelGridCard.FillColor = Color.White;
            panelGridCard.BorderColor = ThemeColors.Divider;
            panelGridCard.CornerRadius = 12;
            panelGridCard.Dock = DockStyle.Fill;
            panelGridCard.Padding = new Padding(6);
            panelGridCard.Controls.Add(dgvUsers);

            // 
            // panelList (Section 3 - Search + Rounded Grid Card)
            // 
            panelList.BackColor = ThemeColors.ContentBg;
            panelList.Dock = DockStyle.Fill;
            panelList.Padding = new Padding(14, 14, 16, 16);
            panelList.Controls.Add(panelGridCard);
            panelList.Controls.Add(panelSearch);

            // 
            // FormUserManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeColors.ContentBg;
            ClientSize = new Size(1050, 660);
            Controls.Add(panelList);
            Controls.Add(panelCrud);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FormUserManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản trị tài khoản";
            Load += FormUserManagement_Load;

            panelCrud.ResumeLayout(false);
            flowCrud.ResumeLayout(false);
            flowCrud.PerformLayout();
            panelActions.ResumeLayout(false);
            panelList.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }
    }
}
