namespace MiniSupermarket.WinForms
{
    partial class FormOrderDetailManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelCrud = null!;
        private Panel panelCrudBorder = null!;
        private FlowLayoutPanel flowCrud = null!;
        private Label lblCrudHeader = null!;
        private Label lblOrderDetailId = null!;
        private TextBox txtOrderDetailId = null!;
        private Label lblOrder = null!;
        private ComboBox cboOrder = null!;
        private Label lblProduct = null!;
        private ComboBox cboProduct = null!;
        private Label lblQuantity = null!;
        private NumericUpDown numQuantity = null!;
        private Label lblUnitPrice = null!;
        private TextBox txtUnitPrice = null!;
        private Label lblSubTotal = null!;
        private TextBox txtSubTotal = null!;
        private TableLayoutPanel panelActions = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;

        private Panel panelList = null!;
        private TableLayoutPanel panelSearch = null!;
        private TextBox txtKeyword = null!;
        private ComboBox cboFilterOrder = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private DataGridView dgvOrderDetails = null!;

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
            lblOrderDetailId = new Label();
            txtOrderDetailId = new TextBox();
            lblOrder = new Label();
            cboOrder = new ComboBox();
            lblProduct = new Label();
            cboProduct = new ComboBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            lblUnitPrice = new Label();
            txtUnitPrice = new TextBox();
            lblSubTotal = new Label();
            txtSubTotal = new TextBox();
            panelActions = new TableLayoutPanel();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();

            panelList = new Panel();
            panelSearch = new TableLayoutPanel();
            txtKeyword = new TextBox();
            cboFilterOrder = new ComboBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvOrderDetails = new DataGridView();

            panelCrud.SuspendLayout();
            flowCrud.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            panelActions.SuspendLayout();
            panelList.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();

            // 
            // Section 2 - CRUD Form (DPI-safe FlowLayoutPanel)
            // 
            lblCrudHeader.Text = "THÔNG TIN CHI TIẾT HÓA ĐƠN";
            lblCrudHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCrudHeader.ForeColor = ThemeColors.TextPrimary;
            lblCrudHeader.AutoSize = true;
            lblCrudHeader.Margin = new Padding(0, 0, 0, 8);

            lblOrderDetailId.Text = "Mã chi tiết";
            lblOrderDetailId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrderDetailId.ForeColor = ThemeColors.TextMuted;
            lblOrderDetailId.AutoSize = true;
            lblOrderDetailId.Margin = new Padding(0, 6, 0, 3);

            txtOrderDetailId.Name = "txtOrderDetailId";
            txtOrderDetailId.Size = new Size(246, 26);
            txtOrderDetailId.Margin = new Padding(0, 0, 0, 2);
            txtOrderDetailId.ReadOnly = true;
            txtOrderDetailId.BackColor = Color.FromArgb(238, 245, 240);
            txtOrderDetailId.PlaceholderText = "Tự động tăng";

            lblOrder.Text = "Hóa đơn";
            lblOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrder.ForeColor = ThemeColors.TextMuted;
            lblOrder.AutoSize = true;
            lblOrder.Margin = new Padding(0, 8, 0, 3);

            cboOrder.Name = "cboOrder";
            cboOrder.Size = new Size(246, 26);
            cboOrder.Margin = new Padding(0, 0, 0, 2);
            cboOrder.DropDownStyle = ComboBoxStyle.DropDownList;

            lblProduct.Text = "Sản phẩm";
            lblProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProduct.ForeColor = ThemeColors.TextMuted;
            lblProduct.AutoSize = true;
            lblProduct.Margin = new Padding(0, 8, 0, 3);

            cboProduct.Name = "cboProduct";
            cboProduct.Size = new Size(246, 26);
            cboProduct.Margin = new Padding(0, 0, 0, 2);
            cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduct.SelectedIndexChanged += cboProduct_SelectedIndexChanged;

            lblQuantity.Text = "Số lượng";
            lblQuantity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblQuantity.ForeColor = ThemeColors.TextMuted;
            lblQuantity.AutoSize = true;
            lblQuantity.Margin = new Padding(0, 8, 0, 3);

            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(246, 26);
            numQuantity.Margin = new Padding(0, 0, 0, 2);
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 10000;
            numQuantity.Value = 1;
            numQuantity.ValueChanged += numQuantity_ValueChanged;

            lblUnitPrice.Text = "Đơn giá (VNĐ)";
            lblUnitPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUnitPrice.ForeColor = ThemeColors.TextMuted;
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.Margin = new Padding(0, 8, 0, 3);

            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(246, 26);
            txtUnitPrice.Margin = new Padding(0, 0, 0, 2);
            txtUnitPrice.ReadOnly = true;
            txtUnitPrice.BackColor = Color.FromArgb(238, 245, 240);
            txtUnitPrice.Text = "0";

            lblSubTotal.Text = "Thành tiền (VNĐ)";
            lblSubTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubTotal.ForeColor = ThemeColors.TextMuted;
            lblSubTotal.AutoSize = true;
            lblSubTotal.Margin = new Padding(0, 8, 0, 3);

            txtSubTotal.Name = "txtSubTotal";
            txtSubTotal.Size = new Size(246, 26);
            txtSubTotal.Margin = new Padding(0, 0, 0, 4);
            txtSubTotal.ReadOnly = true;
            txtSubTotal.BackColor = Color.FromArgb(238, 245, 240);
            txtSubTotal.Text = "0";

            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Thêm";
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Margin = new Padding(0, 0, 6, 0);
            ThemeColors.StylePrimaryButton(btnAdd);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.Margin = new Padding(0, 0, 6, 0);
            ThemeColors.StyleSecondaryButton(btnUpdate);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xóa";
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Margin = new Padding(0);
            ThemeColors.StyleDangerButton(btnDelete);
            btnDelete.Click += btnDelete_Click;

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
            flowCrud.Controls.Add(lblOrderDetailId);
            flowCrud.Controls.Add(txtOrderDetailId);
            flowCrud.Controls.Add(lblOrder);
            flowCrud.Controls.Add(cboOrder);
            flowCrud.Controls.Add(lblProduct);
            flowCrud.Controls.Add(cboProduct);
            flowCrud.Controls.Add(lblQuantity);
            flowCrud.Controls.Add(numQuantity);
            flowCrud.Controls.Add(lblUnitPrice);
            flowCrud.Controls.Add(txtUnitPrice);
            flowCrud.Controls.Add(lblSubTotal);
            flowCrud.Controls.Add(txtSubTotal);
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
            // panelSearch
            // 
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Dock = DockStyle.Fill;
            txtKeyword.Font = new Font("Segoe UI", 10F);
            txtKeyword.Margin = new Padding(0, 4, 8, 4);
            txtKeyword.PlaceholderText = "Tìm mã HĐ, mã CT hoặc tên sản phẩm...";

            cboFilterOrder.Name = "cboFilterOrder";
            cboFilterOrder.Dock = DockStyle.Fill;
            cboFilterOrder.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterOrder.Margin = new Padding(0, 5, 8, 4);
            cboFilterOrder.SelectedIndexChanged += cboFilterOrder_SelectedIndexChanged;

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

            panelSearch.ColumnCount = 4;
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            panelSearch.RowCount = 1;
            panelSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelSearch.Controls.Add(txtKeyword, 0, 0);
            panelSearch.Controls.Add(cboFilterOrder, 1, 0);
            panelSearch.Controls.Add(btnSearch, 2, 0);
            panelSearch.Controls.Add(btnLoad, 3, 0);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Height = 42;
            panelSearch.Padding = new Padding(0, 0, 0, 6);

            // 
            // dgvOrderDetails
            // 
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.Dock = DockStyle.Fill;
            ThemeColors.StyleDataGridView(dgvOrderDetails);
            dgvOrderDetails.CellClick += dgvOrderDetails_CellClick;

            // 
            // panelList (Section 3 - Search + DataGridView)
            // 
            panelList.BackColor = ThemeColors.ContentBg;
            panelList.Dock = DockStyle.Fill;
            panelList.Padding = new Padding(14, 14, 16, 16);
            panelList.Controls.Add(dgvOrderDetails);
            panelList.Controls.Add(panelSearch);

            // 
            // FormOrderDetailManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeColors.ContentBg;
            ClientSize = new Size(1050, 660);
            Controls.Add(panelList);
            Controls.Add(panelCrud);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FormOrderDetailManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chi tiết hóa đơn";
            Load += FormOrderDetailManagement_Load;

            panelCrud.ResumeLayout(false);
            flowCrud.ResumeLayout(false);
            flowCrud.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            panelActions.ResumeLayout(false);
            panelList.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
        }
    }
}
