
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSearch = new Label();
            lblId = new Label();
            lblCategoryName = new Label();
            lblDescription = new Label();
            dgvCategories = new DataGridView();
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            lblInputTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(281, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ NHÓM HÀNG";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(22, 83);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(142, 19);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Tìm kiếm nhóm hàng:";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(25, 500);
            lblId.Name = "lblId";
            lblId.Size = new Size(107, 19);
            lblId.TabIndex = 7;
            lblId.Text = "Mã nhóm hàng:";
            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(500, 500);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(108, 19);
            lblCategoryName.TabIndex = 9;
            lblCategoryName.Text = "Tên nhóm hàng:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(25, 545);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(49, 19);
            lblDescription.TabIndex = 11;
            lblDescription.Text = "Mô tả:";
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.Location = new Point(20, 125);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(950, 300);
            dgvCategories.TabIndex = 5;
            dgvCategories.CellClick += dgvCategories_CellClick;
            // 
            // txtId
            // 
            txtId.Location = new Point(150, 496);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(300, 25);
            txtId.TabIndex = 8;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(630, 496);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(340, 25);
            txtCategoryName.TabIndex = 10;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(150, 541);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(820, 25);
            txtDescription.TabIndex = 12;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(175, 79);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(570, 25);
            txtKeyword.TabIndex = 2;
            txtKeyword.TextChanged += txtKeyword_TextChanged;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(870, 77);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(100, 30);
            btnLoad.TabIndex = 4;
            btnLoad.Text = "Làm mới";
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(250, 600);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 35);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "Thêm";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(380, 600);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 35);
            btnUpdate.TabIndex = 14;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(510, 600);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 35);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(760, 77);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 30);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Click += btnSearch_Click;
            // 
            // lblInputTitle
            // 
            lblInputTitle.AutoSize = true;
            lblInputTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblInputTitle.Location = new Point(20, 445);
            lblInputTitle.Name = "lblInputTitle";
            lblInputTitle.Size = new Size(237, 25);
            lblInputTitle.TabIndex = 6;
            lblInputTitle.Text = "THÔNG TIN NHÓM HÀNG";
            // 
            // FormCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 680);
            Controls.Add(lblTitle);
            Controls.Add(lblSearch);
            Controls.Add(txtKeyword);
            Controls.Add(btnSearch);
            Controls.Add(btnLoad);
            Controls.Add(dgvCategories);
            Controls.Add(lblInputTitle);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblCategoryName);
            Controls.Add(txtCategoryName);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(850, 600);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ NHÓM HÀNG";
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSearch;
        private Label lblId;
        private Label lblCategoryName;
        private Label lblDescription;

        private DataGridView dgvCategories;

        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;

        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Label lblInputTitle;
    }
}
