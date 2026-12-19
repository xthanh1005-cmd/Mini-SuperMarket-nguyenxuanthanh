namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelCrud = null!;
        private Panel panelCrudBorder = null!;
        private Label lblCrudHeader = null!;
        private Label lblUserId = null!;
        private TextBox txtUserId = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private Label lblRole = null!;
        private ComboBox cboRole = null!;
        private CheckBox chkIsActive = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private Button btnResetPassword = null!;
        private Button btnToggleLock = null!;

        private Panel panelList = null!;
        private TableLayoutPanel panelSearch = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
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
            lblCrudHeader = new Label();
            lblUserId = new Label();
            txtUserId = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            chkIsActive = new CheckBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();

            panelList = new Panel();
            panelSearch = new TableLayoutPanel();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvUsers = new DataGridView();

            panelCrud.SuspendLayout();
            panelList.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // 
            // panelCrud (Section 2 - CRUD Form)
            // 
            lblCrudHeader.Text = "THÔNG TIN TÀI KHOẢN";
            lblCrudHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCrudHeader.ForeColor = ThemeColors.TextPrimary;
            lblCrudHeader.Location = new Point(16, 16);
            lblCrudHeader.Size = new Size(250, 22);

            lblUserId.Text = "Mã tài khoản";
            lblUserId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUserId.ForeColor = ThemeColors.TextMuted;
            lblUserId.Location = new Point(16, 48);
            lblUserId.AutoSize = true;

            txtUserId.Name = "txtUserId";
            txtUserId.Location = new Point(16, 68);
            txtUserId.Size = new Size(250, 26);
            txtUserId.ReadOnly = true;
            txtUserId.BackColor = Color.FromArgb(238, 245, 240);
            txtUserId.PlaceholderText = "Tự động tăng";

            lblUsername.Text = "Tên đăng nhập";
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.ForeColor = ThemeColors.TextMuted;
            lblUsername.Location = new Point(16, 104);
            lblUsername.AutoSize = true;

            txtUsername.Name = "txtUsername";
            txtUsername.Location = new Point(16, 124);
            txtUsername.Size = new Size(250, 26);
            txtUsername.PlaceholderText = "VD: nhanvien01";

            lblPassword.Text = "Mật khẩu";
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = ThemeColors.TextMuted;
            lblPassword.Location = new Point(16, 160);
            lblPassword.AutoSize = true;

            txtPassword.Name = "txtPassword";
            txtPassword.Location = new Point(16, 180);
            txtPassword.Size = new Size(250, 26);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.PlaceholderText = "Để trống nếu không đổi khi sửa";

            lblFullName.Text = "Họ và tên";
            lblFullName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFullName.ForeColor = ThemeColors.TextMuted;
            lblFullName.Location = new Point(16, 216);
            lblFullName.AutoSize = true;

            txtFullName.Name = "txtFullName";
            txtFullName.Location = new Point(16, 236);
            txtFullName.Size = new Size(250, 26);
            txtFullName.PlaceholderText = "Nhập họ và tên nhân viên";

            lblRole.Text = "Vai trò";
            lblRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRole.ForeColor = ThemeColors.TextMuted;
            lblRole.Location = new Point(16, 272);
            lblRole.AutoSize = true;

            cboRole.Name = "cboRole";
            cboRole.Location = new Point(16, 292);
            cboRole.Size = new Size(250, 26);
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;

            chkIsActive.Name = "chkIsActive";
            chkIsActive.Text = "Đang hoạt động (Kích hoạt)";
            chkIsActive.ForeColor = ThemeColors.TextPrimary;
            chkIsActive.Location = new Point(16, 330);
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;

            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(16, 368);
            btnAdd.Size = new Size(78, 34);
            ThemeColors.StylePrimaryButton(btnAdd);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Location = new Point(100, 368);
            btnUpdate.Size = new Size(86, 34);
            ThemeColors.StyleSecondaryButton(btnUpdate);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(192, 368);
            btnDelete.Size = new Size(74, 34);
            ThemeColors.StyleDangerButton(btnDelete);
            btnDelete.Click += btnDelete_Click;

            btnClear.Name = "btnClear";
            btnClear.Text = "Xóa trắng";
            btnClear.Location = new Point(16, 410);
            btnClear.Size = new Size(120, 32);
            ThemeColors.StyleNeutralButton(btnClear);
            btnClear.Click += btnClear_Click;

            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Text = "Đặt lại MK";
            btnResetPassword.Location = new Point(144, 410);
            btnResetPassword.Size = new Size(122, 32);
            ThemeColors.StyleNeutralButton(btnResetPassword);
            btnResetPassword.Click += btnResetPassword_Click;

            btnToggleLock.Name = "btnToggleLock";
            btnToggleLock.Text = "Khóa / Mở khóa";
            btnToggleLock.Location = new Point(16, 450);
            btnToggleLock.Size = new Size(250, 32);
            ThemeColors.StyleNeutralButton(btnToggleLock);
            btnToggleLock.Click += btnToggleLock_Click;

            panelCrudBorder.BackColor = ThemeColors.Divider;
            panelCrudBorder.Dock = DockStyle.Right;
            panelCrudBorder.Width = 1;

            panelCrud.BackColor = ThemeColors.CrudPanelBg;
            panelCrud.AutoScroll = true;
            panelCrud.Dock = DockStyle.Left;
            panelCrud.Width = 285;
            panelCrud.Controls.Add(lblCrudHeader);
            panelCrud.Controls.Add(lblUserId);
            panelCrud.Controls.Add(txtUserId);
            panelCrud.Controls.Add(lblUsername);
            panelCrud.Controls.Add(txtUsername);
            panelCrud.Controls.Add(lblPassword);
            panelCrud.Controls.Add(txtPassword);
            panelCrud.Controls.Add(lblFullName);
            panelCrud.Controls.Add(txtFullName);
            panelCrud.Controls.Add(lblRole);
            panelCrud.Controls.Add(cboRole);
            panelCrud.Controls.Add(chkIsActive);
            panelCrud.Controls.Add(btnAdd);
            panelCrud.Controls.Add(btnUpdate);
            panelCrud.Controls.Add(btnDelete);
            panelCrud.Controls.Add(btnClear);
            panelCrud.Controls.Add(btnResetPassword);
            panelCrud.Controls.Add(btnToggleLock);
            panelCrud.Controls.Add(panelCrudBorder);

            // 
            // panelSearch
            // 
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Dock = DockStyle.Fill;
            txtKeyword.Font = new Font("Segoe UI", 10F);
            txtKeyword.Margin = new Padding(0, 4, 8, 4);
            txtKeyword.PlaceholderText = "Nhập tên đăng nhập hoặc họ tên...";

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
            // dgvUsers
            // 
            dgvUsers.Name = "dgvUsers";
            dgvUsers.Dock = DockStyle.Fill;
            ThemeColors.StyleDataGridView(dgvUsers);
            dgvUsers.CellClick += dgvUsers_CellClick;

            // 
            // panelList (Section 3 - Search + DataGridView)
            // 
            panelList.BackColor = ThemeColors.ContentBg;
            panelList.Dock = DockStyle.Fill;
            panelList.Padding = new Padding(14, 14, 16, 16);
            panelList.Controls.Add(dgvUsers);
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
            panelCrud.PerformLayout();
            panelList.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }
    }
}
