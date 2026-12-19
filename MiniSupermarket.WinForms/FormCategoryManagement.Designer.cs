namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelCrud = null!;
        private Panel panelCrudBorder = null!;
        private Label lblCrudHeader = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblCategoryName = null!;
        private TextBox txtCategoryName = null!;
        private Label lblDescription = null!;
        private TextBox txtDescription = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

        private Panel panelList = null!;
        private TableLayoutPanel panelSearch = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private DataGridView dgvCategories = null!;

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
            lblId = new Label();
            txtId = new TextBox();
            lblCategoryName = new Label();
            txtCategoryName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            panelList = new Panel();
            panelSearch = new TableLayoutPanel();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvCategories = new DataGridView();

            panelCrud.SuspendLayout();
            panelList.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            // 
            // panelCrud (Section 2 - CRUD Form)
            // 
            lblCrudHeader.Text = "THÔNG TIN DANH MỤC";
            lblCrudHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCrudHeader.ForeColor = ThemeColors.TextPrimary;
            lblCrudHeader.Location = new Point(16, 16);
            lblCrudHeader.Size = new Size(250, 22);

            lblId.Text = "Mã danh mục";
            lblId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblId.ForeColor = ThemeColors.TextMuted;
            lblId.Location = new Point(16, 48);
            lblId.AutoSize = true;

            txtId.Name = "txtId";
            txtId.Location = new Point(16, 68);
            txtId.Size = new Size(250, 26);
            txtId.ReadOnly = true;
            txtId.BackColor = Color.FromArgb(238, 245, 240);
            txtId.PlaceholderText = "Tự động tăng";

            lblCategoryName.Text = "Tên danh mục";
            lblCategoryName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategoryName.ForeColor = ThemeColors.TextMuted;
            lblCategoryName.Location = new Point(16, 108);
            lblCategoryName.AutoSize = true;

            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Location = new Point(16, 128);
            txtCategoryName.Size = new Size(250, 26);
            txtCategoryName.PlaceholderText = "Nhập tên danh mục";

            lblDescription.Text = "Mô tả";
            lblDescription.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDescription.ForeColor = ThemeColors.TextMuted;
            lblDescription.Location = new Point(16, 168);
            lblDescription.AutoSize = true;

            txtDescription.Name = "txtDescription";
            txtDescription.Location = new Point(16, 188);
            txtDescription.Size = new Size(250, 82);
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.PlaceholderText = "Nhập mô tả danh mục";

            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(16, 294);
            btnAdd.Size = new Size(78, 34);
            ThemeColors.StylePrimaryButton(btnAdd);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Location = new Point(100, 294);
            btnUpdate.Size = new Size(86, 34);
            ThemeColors.StyleSecondaryButton(btnUpdate);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(192, 294);
            btnDelete.Size = new Size(74, 34);
            ThemeColors.StyleDangerButton(btnDelete);
            btnDelete.Click += btnDelete_Click;

            btnClear.Name = "btnClear";
            btnClear.Text = "Xóa trắng";
            btnClear.Location = new Point(16, 336);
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
            panelCrud.Controls.Add(lblId);
            panelCrud.Controls.Add(txtId);
            panelCrud.Controls.Add(lblCategoryName);
            panelCrud.Controls.Add(txtCategoryName);
            panelCrud.Controls.Add(lblDescription);
            panelCrud.Controls.Add(txtDescription);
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
            txtKeyword.PlaceholderText = "Nhập tên danh mục...";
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
            // dgvCategories
            // 
            dgvCategories.Name = "dgvCategories";
            dgvCategories.Dock = DockStyle.Fill;
            ThemeColors.StyleDataGridView(dgvCategories);
            dgvCategories.CellClick += dgvCategories_CellClick;

            // 
            // panelList (Section 3 - Search + DataGridView)
            // 
            panelList.BackColor = ThemeColors.ContentBg;
            panelList.Dock = DockStyle.Fill;
            panelList.Padding = new Padding(14, 14, 16, 16);
            panelList.Controls.Add(dgvCategories);
            panelList.Controls.Add(panelSearch);

            // 
            // FormCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeColors.ContentBg;
            ClientSize = new Size(1050, 660);
            Controls.Add(panelList);
            Controls.Add(panelCrud);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý danh mục";
            Load += FormCategoryManagement_Load;

            panelCrud.ResumeLayout(false);
            panelCrud.PerformLayout();
            panelList.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
        }
    }
}
