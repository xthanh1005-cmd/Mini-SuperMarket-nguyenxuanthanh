namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelCrud = null!;
        private Panel panelCrudBorder = null!;
        private FlowLayoutPanel flowCrud = null!;
        private Label lblCrudHeader = null!;
        private Label lblId = null!;
        private RoundedTextBox txtId = null!;
        private Label lblCategoryName = null!;
        private RoundedTextBox txtCategoryName = null!;
        private Label lblDescription = null!;
        private RoundedTextBox txtDescription = null!;
        private TableLayoutPanel panelActions = null!;
        private RoundedButton btnAdd = null!;
        private RoundedButton btnUpdate = null!;
        private RoundedButton btnDelete = null!;

        private Panel panelList = null!;
        private TableLayoutPanel panelSearch = null!;
        private RoundedTextBox txtKeyword = null!;
        private RoundedButton btnSearch = null!;
        private RoundedButton btnLoad = null!;
        private RoundedPanel panelGridCard = null!;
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
            flowCrud = new FlowLayoutPanel();
            lblCrudHeader = new Label();
            lblId = new Label();
            txtId = new RoundedTextBox();
            lblCategoryName = new Label();
            txtCategoryName = new RoundedTextBox();
            lblDescription = new Label();
            txtDescription = new RoundedTextBox();
            panelActions = new TableLayoutPanel();
            btnAdd = new RoundedButton();
            btnUpdate = new RoundedButton();
            btnDelete = new RoundedButton();

            panelList = new Panel();
            panelSearch = new TableLayoutPanel();
            txtKeyword = new RoundedTextBox();
            btnSearch = new RoundedButton();
            btnLoad = new RoundedButton();
            panelGridCard = new RoundedPanel();
            dgvCategories = new DataGridView();

            panelCrud.SuspendLayout();
            flowCrud.SuspendLayout();
            panelActions.SuspendLayout();
            panelList.SuspendLayout();
            panelSearch.SuspendLayout();
            panelGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            // 
            // Section 2 - CRUD Form (Rounded + DPI-safe FlowLayoutPanel)
            // 
            lblCrudHeader.Text = "THÔNG TIN DANH MỤC";
            lblCrudHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCrudHeader.ForeColor = ThemeColors.TextPrimary;
            lblCrudHeader.AutoSize = true;
            lblCrudHeader.Margin = new Padding(0, 0, 0, 8);

            lblId.Text = "Mã danh mục";
            lblId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblId.ForeColor = ThemeColors.TextMuted;
            lblId.AutoSize = true;
            lblId.Margin = new Padding(0, 6, 0, 4);

            txtId.Name = "txtId";
            txtId.Size = new Size(246, 36);
            txtId.CornerRadius = 9;
            txtId.Margin = new Padding(0, 0, 0, 2);
            txtId.ReadOnly = true;
            txtId.PlaceholderText = "Tự động tăng";

            lblCategoryName.Text = "Tên danh mục";
            lblCategoryName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategoryName.ForeColor = ThemeColors.TextMuted;
            lblCategoryName.AutoSize = true;
            lblCategoryName.Margin = new Padding(0, 8, 0, 4);

            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(246, 36);
            txtCategoryName.CornerRadius = 9;
            txtCategoryName.Margin = new Padding(0, 0, 0, 2);
            txtCategoryName.PlaceholderText = "Nhập tên danh mục";

            lblDescription.Text = "Mô tả";
            lblDescription.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDescription.ForeColor = ThemeColors.TextMuted;
            lblDescription.AutoSize = true;
            lblDescription.Margin = new Padding(0, 8, 0, 4);

            txtDescription.Name = "txtDescription";
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(246, 78);
            txtDescription.CornerRadius = 9;
            txtDescription.Margin = new Padding(0, 0, 0, 6);
            txtDescription.PlaceholderText = "Nhập mô tả danh mục";

            // 
            // panelActions (Thêm / Cập nhật / Xóa)
            // 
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
            panelActions.Margin = new Padding(0, 14, 0, 6);

            flowCrud.BackColor = ThemeColors.CrudPanelBg;
            flowCrud.Dock = DockStyle.Fill;
            flowCrud.FlowDirection = FlowDirection.TopDown;
            flowCrud.WrapContents = false;
            flowCrud.AutoScroll = true;
            flowCrud.Padding = new Padding(16, 14, 14, 16);
            flowCrud.Controls.Add(lblCrudHeader);
            flowCrud.Controls.Add(lblId);
            flowCrud.Controls.Add(txtId);
            flowCrud.Controls.Add(lblCategoryName);
            flowCrud.Controls.Add(txtCategoryName);
            flowCrud.Controls.Add(lblDescription);
            flowCrud.Controls.Add(txtDescription);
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
            // panelSearch (Uniform 36px rounded row)
            // 
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Dock = DockStyle.Fill;
            txtKeyword.CornerRadius = 10;
            txtKeyword.ShowSearchIcon = true;
            txtKeyword.Font = new Font("Segoe UI", 9.5F);
            txtKeyword.Margin = new Padding(0, 0, 8, 0);
            txtKeyword.PlaceholderText = "Nhập tên danh mục...";
            txtKeyword.TextChanged += txtKeyword_TextChanged;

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
            dgvCategories.Name = "dgvCategories";
            dgvCategories.Dock = DockStyle.Fill;
            ThemeColors.StyleDataGridView(dgvCategories);
            dgvCategories.CellClick += dgvCategories_CellClick;

            panelGridCard.BackColor = ThemeColors.ContentBg;
            panelGridCard.FillColor = Color.White;
            panelGridCard.BorderColor = ThemeColors.Divider;
            panelGridCard.CornerRadius = 12;
            panelGridCard.Dock = DockStyle.Fill;
            panelGridCard.Padding = new Padding(6);
            panelGridCard.Controls.Add(dgvCategories);

            // 
            // panelList (Section 3 - Search + Rounded Grid Card)
            // 
            panelList.BackColor = ThemeColors.ContentBg;
            panelList.Dock = DockStyle.Fill;
            panelList.Padding = new Padding(14, 14, 16, 16);
            panelList.Controls.Add(panelGridCard);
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
            flowCrud.ResumeLayout(false);
            flowCrud.PerformLayout();
            panelActions.ResumeLayout(false);
            panelList.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
        }
    }
}
