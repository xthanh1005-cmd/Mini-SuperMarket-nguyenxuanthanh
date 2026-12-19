namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelCrud = null!;
        private Panel panelCrudBorder = null!;
        private FlowLayoutPanel flowCrud = null!;
        private Label lblCrudHeader = null!;
        private Label lblProductId = null!;
        private RoundedTextBox txtProductId = null!;
        private Label lblBarcode = null!;
        private RoundedTextBox txtBarcode = null!;
        private Label lblProductName = null!;
        private RoundedTextBox txtProductName = null!;
        private Label lblCategory = null!;
        private RoundedComboBox cboCategory = null!;
        private Label lblPrice = null!;
        private RoundedTextBox txtPrice = null!;
        private Label lblStockQuantity = null!;
        private RoundedTextBox txtStockQuantity = null!;
        private TableLayoutPanel panelActions = null!;
        private RoundedButton btnAdd = null!;
        private RoundedButton btnUpdate = null!;
        private RoundedButton btnDelete = null!;

        private Panel panelList = null!;
        private TableLayoutPanel panelSearch = null!;
        private RoundedTextBox txtKeyword = null!;
        private RoundedComboBox cboFilterCategory = null!;
        private RoundedButton btnSearch = null!;
        private RoundedButton btnLoad = null!;
        private RoundedPanel panelGridCard = null!;
        private DataGridView dgvProducts = null!;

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
            lblProductId = new Label();
            txtProductId = new RoundedTextBox();
            lblBarcode = new Label();
            txtBarcode = new RoundedTextBox();
            lblProductName = new Label();
            txtProductName = new RoundedTextBox();
            lblCategory = new Label();
            cboCategory = new RoundedComboBox();
            lblPrice = new Label();
            txtPrice = new RoundedTextBox();
            lblStockQuantity = new Label();
            txtStockQuantity = new RoundedTextBox();
            panelActions = new TableLayoutPanel();
            btnAdd = new RoundedButton();
            btnUpdate = new RoundedButton();
            btnDelete = new RoundedButton();

            panelList = new Panel();
            panelSearch = new TableLayoutPanel();
            txtKeyword = new RoundedTextBox();
            cboFilterCategory = new RoundedComboBox();
            btnSearch = new RoundedButton();
            btnLoad = new RoundedButton();
            panelGridCard = new RoundedPanel();
            dgvProducts = new DataGridView();

            panelCrud.SuspendLayout();
            flowCrud.SuspendLayout();
            panelActions.SuspendLayout();
            panelList.SuspendLayout();
            panelSearch.SuspendLayout();
            panelGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();

            // 
            // Section 2 - CRUD Form (Rounded + DPI-safe FlowLayoutPanel)
            // 
            lblCrudHeader.Text = "THÔNG TIN SẢN PHẨM";
            lblCrudHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCrudHeader.ForeColor = ThemeColors.TextPrimary;
            lblCrudHeader.AutoSize = true;
            lblCrudHeader.Margin = new Padding(0, 0, 0, 8);

            lblProductId.Text = "Mã sản phẩm";
            lblProductId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProductId.ForeColor = ThemeColors.TextMuted;
            lblProductId.AutoSize = true;
            lblProductId.Margin = new Padding(0, 4, 0, 3);

            txtProductId.Name = "txtProductId";
            txtProductId.Size = new Size(246, 36);
            txtProductId.CornerRadius = 9;
            txtProductId.Margin = new Padding(0, 0, 0, 2);
            txtProductId.ReadOnly = true;
            txtProductId.PlaceholderText = "Tự động tăng";

            lblBarcode.Text = "Mã vạch";
            lblBarcode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBarcode.ForeColor = ThemeColors.TextMuted;
            lblBarcode.AutoSize = true;
            lblBarcode.Margin = new Padding(0, 6, 0, 3);

            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(246, 36);
            txtBarcode.CornerRadius = 9;
            txtBarcode.Margin = new Padding(0, 0, 0, 2);
            txtBarcode.PlaceholderText = "Nhập mã vạch (VD: 8936...)";

            lblProductName.Text = "Tên sản phẩm";
            lblProductName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProductName.ForeColor = ThemeColors.TextMuted;
            lblProductName.AutoSize = true;
            lblProductName.Margin = new Padding(0, 6, 0, 3);

            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(246, 36);
            txtProductName.CornerRadius = 9;
            txtProductName.Margin = new Padding(0, 0, 0, 2);
            txtProductName.PlaceholderText = "Nhập tên sản phẩm";

            lblCategory.Text = "Nhóm hàng";
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategory.ForeColor = ThemeColors.TextMuted;
            lblCategory.AutoSize = true;
            lblCategory.Margin = new Padding(0, 6, 0, 3);

            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(246, 36);
            cboCategory.CornerRadius = 9;
            cboCategory.Margin = new Padding(0, 0, 0, 2);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            lblPrice.Text = "Giá bán (VNĐ)";
            lblPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrice.ForeColor = ThemeColors.TextMuted;
            lblPrice.AutoSize = true;
            lblPrice.Margin = new Padding(0, 6, 0, 3);

            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(246, 36);
            txtPrice.CornerRadius = 9;
            txtPrice.Margin = new Padding(0, 0, 0, 2);
            txtPrice.Text = "0";
            txtPrice.PlaceholderText = "Nhập giá bán";

            lblStockQuantity.Text = "Tồn kho";
            lblStockQuantity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStockQuantity.ForeColor = ThemeColors.TextMuted;
            lblStockQuantity.AutoSize = true;
            lblStockQuantity.Margin = new Padding(0, 6, 0, 3);

            txtStockQuantity.Name = "txtStockQuantity";
            txtStockQuantity.Size = new Size(246, 36);
            txtStockQuantity.CornerRadius = 9;
            txtStockQuantity.Margin = new Padding(0, 0, 0, 4);
            txtStockQuantity.Text = "0";
            txtStockQuantity.PlaceholderText = "Nhập số lượng tồn";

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

            flowCrud.BackColor = ThemeColors.CrudPanelBg;
            flowCrud.Dock = DockStyle.Fill;
            flowCrud.FlowDirection = FlowDirection.TopDown;
            flowCrud.WrapContents = false;
            flowCrud.AutoScroll = true;
            flowCrud.Padding = new Padding(16, 14, 14, 16);
            flowCrud.Controls.Add(lblCrudHeader);
            flowCrud.Controls.Add(lblProductId);
            flowCrud.Controls.Add(txtProductId);
            flowCrud.Controls.Add(lblBarcode);
            flowCrud.Controls.Add(txtBarcode);
            flowCrud.Controls.Add(lblProductName);
            flowCrud.Controls.Add(txtProductName);
            flowCrud.Controls.Add(lblCategory);
            flowCrud.Controls.Add(cboCategory);
            flowCrud.Controls.Add(lblPrice);
            flowCrud.Controls.Add(txtPrice);
            flowCrud.Controls.Add(lblStockQuantity);
            flowCrud.Controls.Add(txtStockQuantity);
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
            txtKeyword.PlaceholderText = "Nhập tên sản phẩm hoặc mã vạch...";

            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Dock = DockStyle.Fill;
            cboFilterCategory.CornerRadius = 10;
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Margin = new Padding(0, 0, 8, 0);
            cboFilterCategory.SelectedIndexChanged += cboFilterCategory_SelectedIndexChanged;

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
            panelSearch.ColumnCount = 4;
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            panelSearch.RowCount = 1;
            panelSearch.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            panelSearch.Controls.Add(txtKeyword, 0, 0);
            panelSearch.Controls.Add(cboFilterCategory, 1, 0);
            panelSearch.Controls.Add(btnSearch, 2, 0);
            panelSearch.Controls.Add(btnLoad, 3, 0);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Height = 46;
            panelSearch.Padding = new Padding(0, 0, 0, 10);

            // 
            // panelGridCard (Rounded card wrapping DataGridView)
            // 
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Dock = DockStyle.Fill;
            ThemeColors.StyleDataGridView(dgvProducts);
            dgvProducts.CellClick += dgvProducts_CellClick;

            panelGridCard.BackColor = ThemeColors.ContentBg;
            panelGridCard.FillColor = Color.White;
            panelGridCard.BorderColor = ThemeColors.Divider;
            panelGridCard.CornerRadius = 12;
            panelGridCard.Dock = DockStyle.Fill;
            panelGridCard.Padding = new Padding(6);
            panelGridCard.Controls.Add(dgvProducts);

            // 
            // panelList (Section 3 - Search + Rounded Grid Card)
            // 
            panelList.BackColor = ThemeColors.ContentBg;
            panelList.Dock = DockStyle.Fill;
            panelList.Padding = new Padding(14, 14, 16, 16);
            panelList.Controls.Add(panelGridCard);
            panelList.Controls.Add(panelSearch);

            // 
            // FormProductManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeColors.ContentBg;
            ClientSize = new Size(1050, 660);
            Controls.Add(panelList);
            Controls.Add(panelCrud);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FormProductManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý sản phẩm";
            Load += FormProductManagement_Load;

            panelCrud.ResumeLayout(false);
            flowCrud.ResumeLayout(false);
            flowCrud.PerformLayout();
            panelActions.ResumeLayout(false);
            panelList.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
        }
    }
}
