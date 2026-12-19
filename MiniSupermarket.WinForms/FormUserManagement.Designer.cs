namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Label lblTitle = null!;
        private Label lblKeyword = null!;
        private Label lblUserId = null!;
        private Label lblUsername = null!;
        private Label lblPassword = null!;
        private Label lblFullName = null!;
        private Label lblRole = null!;

        private GroupBox grpSearch = null!;
        private GroupBox grpInformation = null!;

        private DataGridView dgvUsers = null!;

        private TextBox txtUserId = null!;
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private TextBox txtFullName = null!;
        private TextBox txtKeyword = null!;

        private ComboBox cboRole = null!;
        private CheckBox chkIsActive = null!;

        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnResetPassword = null!;
        private Button btnToggleLock = null!;
        private Button btnSearch = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblKeyword = new Label();

            lblUserId = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            lblFullName = new Label();
            lblRole = new Label();

            grpSearch = new GroupBox();
            grpInformation = new GroupBox();

            dgvUsers = new DataGridView();

            txtUserId = new TextBox();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtFullName = new TextBox();
            txtKeyword = new TextBox();

            cboRole = new ComboBox();
            chkIsActive = new CheckBox();

            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();
            btnSearch = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            grpSearch.SuspendLayout();
            grpInformation.SuspendLayout();
            SuspendLayout();

            // FORM
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 620);
            MinimumSize = new Size(0, 0);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý tài khoản";
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.White;

            // TITLE
            lblTitle.Text = "QUẢN LÝ TÀI KHOẢN NGƯỜI DÙNG";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(25, 18);
            lblTitle.Size = new Size(550, 35);

            // SEARCH GROUP
            grpSearch.Text = "Tìm kiếm tài khoản";
            grpSearch.Location = new Point(25, 65);
            grpSearch.Size = new Size(950, 85);
            grpSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblKeyword.Text = "Từ khóa:";
            lblKeyword.Location = new Point(20, 38);
            lblKeyword.AutoSize = true;

            txtKeyword.Location = new Point(100, 33);
            txtKeyword.Size = new Size(590, 25);
            txtKeyword.PlaceholderText = "Nhập tên đăng nhập hoặc họ tên...";

            btnSearch.Text = "Tìm kiếm";
            btnSearch.Location = new Point(710, 30);
            btnSearch.Size = new Size(100, 32);
            btnSearch.Click += btnSearch_Click;

            btnLoad.Text = "Tải lại";
            btnLoad.Location = new Point(825, 30);
            btnLoad.Size = new Size(100, 32);
            btnLoad.Click += btnLoad_Click;

            grpSearch.Controls.Add(lblKeyword);
            grpSearch.Controls.Add(txtKeyword);
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Controls.Add(btnLoad);

            // INFORMATION GROUP
            grpInformation.Text = "Thông tin tài khoản";
            grpInformation.Location = new Point(25, 160);
            grpInformation.Size = new Size(950, 220);
            grpInformation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblUserId.Text = "Mã tài khoản:";
            lblUserId.Location = new Point(25, 40);
            lblUserId.AutoSize = true;

            txtUserId.Location = new Point(155, 35);
            txtUserId.Size = new Size(290, 25);
            txtUserId.ReadOnly = true;
            txtUserId.PlaceholderText = "Tự động tăng";

            lblUsername.Text = "Tên đăng nhập:";
            lblUsername.Location = new Point(25, 88);
            lblUsername.AutoSize = true;

            txtUsername.Location = new Point(155, 83);
            txtUsername.Size = new Size(290, 25);
            txtUsername.PlaceholderText = "Ví dụ: nhanvien01";

            lblPassword.Text = "Mật khẩu:";
            lblPassword.Location = new Point(25, 136);
            lblPassword.AutoSize = true;

            txtPassword.Location = new Point(155, 131);
            txtPassword.Size = new Size(290, 25);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.PlaceholderText = "Để trống nếu không đổi khi sửa";

            lblFullName.Text = "Họ và tên:";
            lblFullName.Location = new Point(490, 40);
            lblFullName.AutoSize = true;

            txtFullName.Location = new Point(625, 35);
            txtFullName.Size = new Size(290, 25);

            lblRole.Text = "Vai trò:";
            lblRole.Location = new Point(490, 88);
            lblRole.AutoSize = true;

            cboRole.Location = new Point(625, 83);
            cboRole.Size = new Size(290, 25);
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;

            chkIsActive.Text = "Đang hoạt động (Kích hoạt)";
            chkIsActive.Location = new Point(625, 134);
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;

            grpInformation.Controls.Add(lblUserId);
            grpInformation.Controls.Add(txtUserId);
            grpInformation.Controls.Add(lblUsername);
            grpInformation.Controls.Add(txtUsername);
            grpInformation.Controls.Add(lblPassword);
            grpInformation.Controls.Add(txtPassword);
            grpInformation.Controls.Add(lblFullName);
            grpInformation.Controls.Add(txtFullName);
            grpInformation.Controls.Add(lblRole);
            grpInformation.Controls.Add(cboRole);
            grpInformation.Controls.Add(chkIsActive);

            // BUTTONS
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(25, 400);
            btnAdd.Size = new Size(130, 38);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Text = "Sửa";
            btnUpdate.Location = new Point(170, 400);
            btnUpdate.Size = new Size(130, 38);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(315, 400);
            btnDelete.Size = new Size(130, 38);
            btnDelete.Click += btnDelete_Click;

            btnResetPassword.Text = "Đặt lại MK";
            btnResetPassword.Location = new Point(460, 400);
            btnResetPassword.Size = new Size(140, 38);
            btnResetPassword.Click += btnResetPassword_Click;

            btnToggleLock.Text = "Khóa / Mở khóa";
            btnToggleLock.Location = new Point(615, 400);
            btnToggleLock.Size = new Size(155, 38);
            btnToggleLock.Click += btnToggleLock_Click;

            // DATAGRIDVIEW
            dgvUsers.Name = "dgvUsers";
            dgvUsers.Location = new Point(25, 455);
            dgvUsers.Size = new Size(950, 145);
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.FixedSingle;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.ColumnHeadersHeight = 35;
            dgvUsers.RowTemplate.Height = 30;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvUsers.CellClick += dgvUsers_CellClick;

            Controls.Add(lblTitle);
            Controls.Add(grpSearch);
            Controls.Add(grpInformation);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnResetPassword);
            Controls.Add(btnToggleLock);
            Controls.Add(dgvUsers);

            Load += FormUserManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            grpInformation.ResumeLayout(false);
            grpInformation.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
