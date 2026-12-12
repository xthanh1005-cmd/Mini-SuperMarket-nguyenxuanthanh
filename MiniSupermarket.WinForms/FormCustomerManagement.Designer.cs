
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle, lblKeyword, lblCustomerId, lblCustomerName;
        private Label lblPhoneNumber, lblAddress, lblRewardPoints, lblMembershipRank;

        private GroupBox grpSearch, grpInformation;

        private DataGridView dgvCustomers;

        private TextBox txtCustomerId, txtCustomerName, txtPhoneNumber;
        private TextBox txtAddress, txtRewardPoints, txtKeyword;

        private ComboBox cboMembershipRank;

        private Button btnLoad, btnAdd, btnUpdate, btnDelete, btnSearch;

        private TableLayoutPanel layoutRoot, searchLayout, infoLayout;
        private FlowLayoutPanel actionPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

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

            layoutRoot = new TableLayoutPanel();
            searchLayout = new TableLayoutPanel();
            infoLayout = new TableLayoutPanel();
            actionPanel = new FlowLayoutPanel();

            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();

            SuspendLayout();

            // FORM
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;

            Name = "FormCustomerManagement";
            Text = "Quản lý khách hàng";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(850, 650);
            ClientSize = new Size(1200, 800);

            Font = new Font("Microsoft Sans Serif", 9F);

            // ROOT LAYOUT
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Padding = new Padding(10);
            layoutRoot.ColumnCount = 1;
            layoutRoot.RowCount = 5;

            layoutRoot.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            layoutRoot.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45F));

            layoutRoot.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 85F));

            layoutRoot.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 200F));

            layoutRoot.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45F));

            layoutRoot.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            // TITLE
            lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG";
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // SEARCH GROUP
            grpSearch.Text = "Tìm kiếm khách hàng";
            grpSearch.Dock = DockStyle.Fill;

            searchLayout.Dock = DockStyle.Fill;
            searchLayout.ColumnCount = 4;
            searchLayout.RowCount = 1;

            searchLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 90F));

            searchLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            searchLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 100F));

            searchLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 100F));

            searchLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            lblKeyword.Text = "Từ khóa:";
            lblKeyword.Dock = DockStyle.Fill;
            lblKeyword.TextAlign = ContentAlignment.MiddleLeft;

            txtKeyword.Dock = DockStyle.Fill;
            txtKeyword.Margin = new Padding(5);
            txtKeyword.PlaceholderText = "Nhập tên hoặc số điện thoại...";

            btnSearch.Text = "Tìm kiếm";
            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Margin = new Padding(5);
            btnSearch.Click += btnSearch_Click;

            btnLoad.Text = "Tải lại";
            btnLoad.Dock = DockStyle.Fill;
            btnLoad.Margin = new Padding(5);
            btnLoad.Click += btnLoad_Click;

            searchLayout.Controls.Add(lblKeyword, 0, 0);
            searchLayout.Controls.Add(txtKeyword, 1, 0);
            searchLayout.Controls.Add(btnSearch, 2, 0);
            searchLayout.Controls.Add(btnLoad, 3, 0);

            grpSearch.Controls.Add(searchLayout);

            // INFORMATION GROUP
            grpInformation.Text = "Thông tin khách hàng";
            grpInformation.Dock = DockStyle.Fill;

            infoLayout.Dock = DockStyle.Fill;
            infoLayout.ColumnCount = 4;
            infoLayout.RowCount = 3;

            infoLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 130F));

            infoLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            infoLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 140F));

            infoLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            for (int i = 0; i < 3; i++)
            {
                infoLayout.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 33.33F));
            }

            // LABELS
            ConfigureLabel(lblCustomerId, "Mã khách hàng:");
            ConfigureLabel(lblCustomerName, "Tên khách hàng:");
            ConfigureLabel(lblPhoneNumber, "Số điện thoại:");
            ConfigureLabel(lblAddress, "Địa chỉ:");
            ConfigureLabel(lblRewardPoints, "Điểm tích lũy:");
            ConfigureLabel(lblMembershipRank, "Hạng thành viên:");

            // TEXTBOXES
            ConfigureTextBox(txtCustomerId);
            txtCustomerId.ReadOnly = true;

            ConfigureTextBox(txtCustomerName);
            ConfigureTextBox(txtPhoneNumber);
            ConfigureTextBox(txtAddress);
            ConfigureTextBox(txtRewardPoints);

            txtRewardPoints.Text = "0";
            txtRewardPoints.TextChanged += textBox5_TextChanged;

            // COMBOBOX
            cboMembershipRank.Dock = DockStyle.Fill;
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Margin = new Padding(5);

            // ROW 1
            infoLayout.Controls.Add(lblCustomerId, 0, 0);
            infoLayout.Controls.Add(txtCustomerId, 1, 0);

            infoLayout.Controls.Add(lblAddress, 2, 0);
            infoLayout.Controls.Add(txtAddress, 3, 0);

            // ROW 2
            infoLayout.Controls.Add(lblCustomerName, 0, 1);
            infoLayout.Controls.Add(txtCustomerName, 1, 1);

            infoLayout.Controls.Add(lblRewardPoints, 2, 1);
            infoLayout.Controls.Add(txtRewardPoints, 3, 1);

            // ROW 3
            infoLayout.Controls.Add(lblPhoneNumber, 0, 2);
            infoLayout.Controls.Add(txtPhoneNumber, 1, 2);

            infoLayout.Controls.Add(lblMembershipRank, 2, 2);
            infoLayout.Controls.Add(cboMembershipRank, 3, 2);

            grpInformation.Controls.Add(infoLayout);

            // ACTION BUTTONS
            actionPanel.Dock = DockStyle.Fill;
            actionPanel.FlowDirection = FlowDirection.LeftToRight;
            actionPanel.WrapContents = false;
            actionPanel.Padding = new Padding(0, 5, 0, 0);

            ConfigureButton(btnAdd, "Thêm");
            btnAdd.Click += btnAdd_Click;

            ConfigureButton(btnUpdate, "Sửa");
            btnUpdate.Click += btnUpdate_Click;

            ConfigureButton(btnDelete, "Xóa");
            btnDelete.Click += btnDelete_Click;

            actionPanel.Controls.Add(btnAdd);
            actionPanel.Controls.Add(btnUpdate);
            actionPanel.Controls.Add(btnDelete);

            // DATA GRID VIEW
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.Dock = DockStyle.Fill;

            dgvCustomers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCustomers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCustomers.MultiSelect = false;
            dgvCustomers.ReadOnly = true;

            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;

            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dgvCustomers.ColumnHeadersHeight = 35;
            dgvCustomers.RowTemplate.Height = 30;

            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // ADD CONTROLS TO FORM
            layoutRoot.Controls.Add(lblTitle, 0, 0);
            layoutRoot.Controls.Add(grpSearch, 0, 1);
            layoutRoot.Controls.Add(grpInformation, 0, 2);
            layoutRoot.Controls.Add(actionPanel, 0, 3);
            layoutRoot.Controls.Add(dgvCustomers, 0, 4);

            Controls.Add(layoutRoot);

            // FORM LOAD EVENT
            Load += FormCustomerManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();

            ResumeLayout(false);
        }

        // CẤU HÌNH LABEL
        private void ConfigureLabel(Label label, string text)
        {
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Margin = new Padding(5);
        }

        // CẤU HÌNH TEXTBOX
        private void ConfigureTextBox(TextBox textBox)
        {
            textBox.Dock = DockStyle.Fill;
            textBox.Margin = new Padding(5);
        }

        // CẤU HÌNH BUTTON
        private void ConfigureButton(Button button, string text)
        {
            button.Text = text;
            button.Size = new Size(100, 32);
            button.Margin = new Padding(5);
            button.UseVisualStyleBackColor = true;
        }
    }
}
