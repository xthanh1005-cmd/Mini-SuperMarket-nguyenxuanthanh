
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle, lblKeyword, lblId;
        private Label lblCategoryName, lblDescription;

        private GroupBox grpSearch, grpInformation;

        private DataGridView dgvCategories;

        private TextBox txtId, txtCategoryName;
        private TextBox txtDescription, txtKeyword;

        private Button btnLoad, btnAdd, btnUpdate;
        private Button btnDelete, btnSearch;

        private TableLayoutPanel layoutRoot;
        private TableLayoutPanel searchLayout;
        private TableLayoutPanel infoLayout;

        private FlowLayoutPanel actionPanel;

        private Panel titlePanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblKeyword = new Label();
            lblId = new Label();
            lblCategoryName = new Label();
            lblDescription = new Label();
            grpSearch = new GroupBox();
            searchLayout = new TableLayoutPanel();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            grpInformation = new GroupBox();
            infoLayout = new TableLayoutPanel();
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            dgvCategories = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            layoutRoot = new TableLayoutPanel();
            titlePanel = new Panel();
            actionPanel = new FlowLayoutPanel();
            grpSearch.SuspendLayout();
            searchLayout.SuspendLayout();
            grpInformation.SuspendLayout();
            infoLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            layoutRoot.SuspendLayout();
            titlePanel.SuspendLayout();
            actionPanel.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1329, 65);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ NHÓM HÀNG";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblKeyword
            // 
            lblKeyword.Dock = DockStyle.Fill;
            lblKeyword.Location = new Point(3, 0);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(91, 63);
            lblKeyword.TabIndex = 0;
            lblKeyword.Text = "Từ khóa:";
            lblKeyword.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblId
            // 
            lblId.Dock = DockStyle.Fill;
            lblId.Location = new Point(3, 0);
            lblId.Margin = new Padding(5);
            lblId.Name = "lblId";
            lblId.Size = new Size(114, 31);
            lblId.TabIndex = 0;
            lblId.Text = "Mã nhóm hàng:";
            lblId.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCategoryName
            // 
            lblCategoryName.Dock = DockStyle.Fill;
            lblCategoryName.Location = new Point(650, 0);
            lblCategoryName.Margin = new Padding(5);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(114, 31);
            lblCategoryName.TabIndex = 2;
            lblCategoryName.Text = "Tên nhóm hàng:";
            lblCategoryName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDescription
            // 
            lblDescription.Dock = DockStyle.Fill;
            lblDescription.Location = new Point(3, 50);
            lblDescription.Margin = new Padding(5);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(114, 31);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Mô tả:";
            lblDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpSearch
            // 
            grpSearch.Controls.Add(searchLayout);
            grpSearch.Dock = DockStyle.Fill;
            grpSearch.Location = new Point(21, 98);
            grpSearch.Margin = new Padding(3, 4, 3, 4);
            grpSearch.Name = "grpSearch";
            grpSearch.Padding = new Padding(11, 13, 11, 13);
            grpSearch.Size = new Size(1329, 109);
            grpSearch.TabIndex = 1;
            grpSearch.TabStop = false;
            grpSearch.Text = "Tìm kiếm nhóm hàng";
            // 
            // searchLayout
            // 
            searchLayout.ColumnCount = 4;
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 97F));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 131F));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            searchLayout.Controls.Add(lblKeyword, 0, 0);
            searchLayout.Controls.Add(txtKeyword, 1, 0);
            searchLayout.Controls.Add(btnSearch, 2, 0);
            searchLayout.Controls.Add(btnLoad, 3, 0);
            searchLayout.Dock = DockStyle.Fill;
            searchLayout.Location = new Point(11, 33);
            searchLayout.Margin = new Padding(3, 4, 3, 4);
            searchLayout.Name = "searchLayout";
            searchLayout.RowCount = 1;
            searchLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            searchLayout.Size = new Size(1307, 63);
            searchLayout.TabIndex = 0;
            // 
            // txtKeyword
            // 
            txtKeyword.Dock = DockStyle.Fill;
            txtKeyword.Location = new Point(103, 11);
            txtKeyword.Margin = new Padding(6, 11, 11, 11);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Nhập tên nhóm hàng cần tìm...";
            txtKeyword.Size = new Size(942, 27);
            txtKeyword.TabIndex = 1;
            txtKeyword.TextChanged += txtKeyword_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Location = new Point(1061, 8);
            btnSearch.Margin = new Padding(5, 8, 5, 8);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(121, 47);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Click += btnSearch_Click;
            // 
            // btnLoad
            // 
            btnLoad.Dock = DockStyle.Fill;
            btnLoad.Location = new Point(1192, 8);
            btnLoad.Margin = new Padding(5, 8, 5, 8);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(110, 47);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Tải lại";
            btnLoad.Click += btnLoad_Click;
            // 
            // grpInformation
            // 
            grpInformation.Controls.Add(infoLayout);
            grpInformation.Dock = DockStyle.Fill;
            grpInformation.Location = new Point(21, 215);
            grpInformation.Margin = new Padding(3, 4, 3, 4);
            grpInformation.Name = "grpInformation";
            grpInformation.Padding = new Padding(14, 16, 14, 16);
            grpInformation.Size = new Size(1329, 152);
            grpInformation.TabIndex = 2;
            grpInformation.TabStop = false;
            grpInformation.Text = "Thông tin nhóm hàng";
            // 
            // infoLayout
            // 
            infoLayout.ColumnCount = 4;
            infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 154F));
            infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            infoLayout.Controls.Add(lblId, 0, 0);
            infoLayout.Controls.Add(txtId, 1, 0);
            infoLayout.Controls.Add(lblCategoryName, 2, 0);
            infoLayout.Controls.Add(txtCategoryName, 3, 0);
            infoLayout.Controls.Add(lblDescription, 0, 1);
            infoLayout.Controls.Add(txtDescription, 1, 1);
            infoLayout.Dock = DockStyle.Fill;
            infoLayout.Location = new Point(14, 36);
            infoLayout.Margin = new Padding(3, 4, 3, 4);
            infoLayout.Name = "infoLayout";
            infoLayout.RowCount = 2;
            infoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            infoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            infoLayout.Size = new Size(1301, 100);
            infoLayout.TabIndex = 0;
            // 
            // txtId
            // 
            txtId.Dock = DockStyle.Fill;
            txtId.Font = new Font("Segoe UI", 10F);
            txtId.Location = new Point(157, 3);
            txtId.Margin = new Padding(5, 10, 15, 10);
            txtId.Name = "txtId";
            txtId.PlaceholderText = "Tự động tăng";
            txtId.ReadOnly = true;
            txtId.Size = new Size(200, 27);
            txtId.TabIndex = 1;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Dock = DockStyle.Fill;
            txtCategoryName.Font = new Font("Segoe UI", 10F);
            txtCategoryName.Location = new Point(810, 3);
            txtCategoryName.Margin = new Padding(5, 10, 15, 10);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.PlaceholderText = "Nhập tên nhóm hàng...";
            txtCategoryName.Size = new Size(200, 27);
            txtCategoryName.TabIndex = 3;
            // 
            // txtDescription
            // 
            infoLayout.SetColumnSpan(txtDescription, 3);
            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.Location = new Point(157, 53);
            txtDescription.Margin = new Padding(5, 10, 15, 10);
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Nhập mô tả chi tiết...";
            txtDescription.Size = new Size(400, 27);
            txtDescription.TabIndex = 5;
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AllowUserToResizeRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = SystemColors.Window;
            dgvCategories.ColumnHeadersHeight = 35;
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.Location = new Point(21, 444);
            dgvCategories.Margin = new Padding(3, 4, 3, 4);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.RowHeadersWidth = 51;
            dgvCategories.RowTemplate.Height = 30;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(1329, 586);
            dgvCategories.TabIndex = 4;
            dgvCategories.CellClick += dgvCategories_CellClick;
            // 
            // btnAdd
            // 
            btnAdd.Enabled = false;
            btnAdd.Location = new Point(8, 9);
            btnAdd.Margin = new Padding(0, 0, 11, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(131, 48);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Thêm";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Enabled = false;
            btnUpdate.Location = new Point(150, 9);
            btnUpdate.Margin = new Padding(0, 0, 11, 0);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(131, 48);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Sửa";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Enabled = false;
            btnDelete.Location = new Point(292, 9);
            btnDelete.Margin = new Padding(0, 0, 11, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 48);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;
            // 
            // layoutRoot
            // 
            layoutRoot.ColumnCount = 1;
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutRoot.Controls.Add(titlePanel, 0, 0);
            layoutRoot.Controls.Add(grpSearch, 0, 1);
            layoutRoot.Controls.Add(grpInformation, 0, 2);
            layoutRoot.Controls.Add(actionPanel, 0, 3);
            layoutRoot.Controls.Add(dgvCategories, 0, 4);
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Location = new Point(0, 0);
            layoutRoot.Margin = new Padding(3, 4, 3, 4);
            layoutRoot.Name = "layoutRoot";
            layoutRoot.Padding = new Padding(18, 21, 18, 21);
            layoutRoot.RowCount = 5;
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 73F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 117F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutRoot.Size = new Size(1371, 1055);
            layoutRoot.TabIndex = 0;
            // 
            // titlePanel
            // 
            titlePanel.Controls.Add(lblTitle);
            titlePanel.Dock = DockStyle.Fill;
            titlePanel.Location = new Point(21, 25);
            titlePanel.Margin = new Padding(3, 4, 3, 4);
            titlePanel.Name = "titlePanel";
            titlePanel.Size = new Size(1329, 65);
            titlePanel.TabIndex = 0;
            // 
            // actionPanel
            // 
            actionPanel.Controls.Add(btnAdd);
            actionPanel.Controls.Add(btnUpdate);
            actionPanel.Controls.Add(btnDelete);
            actionPanel.Dock = DockStyle.Fill;
            actionPanel.Location = new Point(21, 375);
            actionPanel.Margin = new Padding(3, 4, 3, 4);
            actionPanel.Name = "actionPanel";
            actionPanel.Padding = new Padding(8, 9, 0, 4);
            actionPanel.Size = new Size(1329, 61);
            actionPanel.TabIndex = 3;
            actionPanel.WrapContents = false;
            // 
            // FormCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1371, 1055);
            Controls.Add(layoutRoot);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(800, 600);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý nhóm hàng";
            Load += FormCategoryManagement_Load;
            grpSearch.ResumeLayout(false);
            searchLayout.ResumeLayout(false);
            searchLayout.PerformLayout();
            grpInformation.ResumeLayout(false);
            infoLayout.ResumeLayout(false);
            infoLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            layoutRoot.ResumeLayout(false);
            titlePanel.ResumeLayout(false);
            actionPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        // CONFIGURE LABEL
        private void ConfigureLabel(Label label, string text)
        {
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = new Font("Segoe UI", 9F);
            label.Margin = new Padding(5);
        }

        // CONFIGURE TEXTBOX
        private void ConfigureTextBox(TextBox textBox)
        {
            textBox.Dock = DockStyle.Fill;
            textBox.Font = new Font("Segoe UI", 10F);
            textBox.Margin = new Padding(5, 7, 10, 7);
        }
    }
}
