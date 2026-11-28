
namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblKeyword;
        private Label lblCustomerId;
        private Label lblCustomerName;
        private Label lblPhoneNumber;
        private Label lblAddress;
        private Label lblRewardPoints;
        private Label lblMembershipRank;

        private GroupBox grpSearch;
        private GroupBox grpInformation;

        private DataGridView dgvCustomers;

        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtKeyword;

        private ComboBox cboMembershipRank;

        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;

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

            lblCustomerId = new Label();
            lblCustomerName = new Label();
            lblPhoneNumber = new Label();
            lblAddress = new Label();
            lblRewardPoints = new Label();
            lblMembershipRank = new Label();

            grpSearch = new GroupBox();
            grpInformation = new GroupBox();

            dgvCustomers = new DataGridView();

            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            txtKeyword = new TextBox();

            cboMembershipRank = new ComboBox();

            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            grpSearch.SuspendLayout();
            grpInformation.SuspendLayout();
            SuspendLayout();

            // FORM
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 720);
            MinimumSize = new Size(900, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.White;

            // TITLE
            lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(25, 18);
            lblTitle.Size = new Size(500, 35);

            // SEARCH GROUP
            grpSearch.Text = "Tìm kiếm khách hàng";
            grpSearch.Location = new Point(25, 65);
            grpSearch.Size = new Size(950, 85);

            lblKeyword.Text = "Từ khóa:";
            lblKeyword.Location = new Point(20, 38);
            lblKeyword.AutoSize = true;

            txtKeyword.Location = new Point(100, 33);
            txtKeyword.Size = new Size(590, 25);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.TextChanged += txtKeyword_TextChanged;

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
            grpInformation.Text = "Thông tin khách hàng";
            grpInformation.Location = new Point(25, 160);
            grpInformation.Size = new Size(950, 220);

            // CUSTOMER ID
            lblCustomerId.Text = "Mã khách hàng:";
            lblCustomerId.Location = new Point(25, 40);
            lblCustomerId.AutoSize = true;

            txtCustomerId.Location = new Point(155, 35);
            txtCustomerId.Size = new Size(290, 25);
            txtCustomerId.ReadOnly = true;

            // CUSTOMER NAME
            lblCustomerName.Text = "Tên khách hàng:";
            lblCustomerName.Location = new Point(25, 88);
            lblCustomerName.AutoSize = true;

            txtCustomerName.Location = new Point(155, 83);
            txtCustomerName.Size = new Size(290, 25);

            // PHONE
            lblPhoneNumber.Text = "Số điện thoại:";
            lblPhoneNumber.Location = new Point(25, 136);
            lblPhoneNumber.AutoSize = true;

            txtPhoneNumber.Location = new Point(155, 131);
            txtPhoneNumber.Size = new Size(290, 25);

            // ADDRESS
            lblAddress.Text = "Địa chỉ:";
            lblAddress.Location = new Point(490, 40);
            lblAddress.AutoSize = true;

            txtAddress.Location = new Point(625, 35);
            txtAddress.Size = new Size(290, 25);

            // REWARD POINTS
            lblRewardPoints.Text = "Điểm tích lũy:";
            lblRewardPoints.Location = new Point(490, 88);
            lblRewardPoints.AutoSize = true;

            txtRewardPoints.Location = new Point(625, 83);
            txtRewardPoints.Size = new Size(290, 25);
            txtRewardPoints.Text = "0";
            txtRewardPoints.TextChanged += textBox5_TextChanged;

            // MEMBERSHIP RANK
            lblMembershipRank.Text = "Hạng thành viên:";
            lblMembershipRank.Location = new Point(490, 136);
            lblMembershipRank.AutoSize = true;

            cboMembershipRank.Location = new Point(625, 131);
            cboMembershipRank.Size = new Size(290, 25);
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;

            grpInformation.Controls.Add(lblCustomerId);
            grpInformation.Controls.Add(txtCustomerId);

            grpInformation.Controls.Add(lblCustomerName);
            grpInformation.Controls.Add(txtCustomerName);

            grpInformation.Controls.Add(lblPhoneNumber);
            grpInformation.Controls.Add(txtPhoneNumber);

            grpInformation.Controls.Add(lblAddress);
            grpInformation.Controls.Add(txtAddress);

            grpInformation.Controls.Add(lblRewardPoints);
            grpInformation.Controls.Add(txtRewardPoints);

            grpInformation.Controls.Add(lblMembershipRank);
            grpInformation.Controls.Add(cboMembershipRank);

            // BUTTONS
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(180, 400);
            btnAdd.Size = new Size(130, 38);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Text = "Sửa";
            btnUpdate.Location = new Point(350, 400);
            btnUpdate.Size = new Size(130, 38);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(520, 400);
            btnDelete.Size = new Size(130, 38);
            btnDelete.Click += btnDelete_Click;

            // DATAGRIDVIEW
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.Location = new Point(25, 455);
            dgvCustomers.Size = new Size(950, 235);

            dgvCustomers.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.FixedSingle;
            dgvCustomers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCustomers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCustomers.MultiSelect = false;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.RowHeadersVisible = false;

            dgvCustomers.ColumnHeadersHeight = 35;
            dgvCustomers.RowTemplate.Height = 30;

            dgvCustomers.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // ADD CONTROLS TO FORM
            Controls.Add(lblTitle);
            Controls.Add(grpSearch);
            Controls.Add(grpInformation);

            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);

            Controls.Add(dgvCustomers);

            // FORM LOAD
            Load += FormCustomerManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            grpInformation.ResumeLayout(false);
            grpInformation.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
