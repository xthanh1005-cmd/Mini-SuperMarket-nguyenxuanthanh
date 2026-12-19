namespace MiniSupermarket.WinForms
{
    partial class FormOrderManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelCrud = null!;
        private Panel panelCrudBorder = null!;
        private FlowLayoutPanel flowCrud = null!;
        private Label lblCrudHeader = null!;
        private Label lblOrderId = null!;
        private TextBox txtOrderId = null!;
        private Label lblCustomer = null!;
        private ComboBox cboCustomer = null!;
        private Label lblProduct = null!;
        private ComboBox cboProduct = null!;
        private TableLayoutPanel panelQtyStatus = null!;
        private Label lblQuantity = null!;
        private NumericUpDown numQuantity = null!;
        private Label lblStatus = null!;
        private ComboBox cboStatus = null!;
        private Label lblTotalAmount = null!;
        private TextBox txtTotalAmount = null!;
        private Label lblNote = null!;
        private TextBox txtNote = null!;
        private TableLayoutPanel panelActions = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;

        private Panel panelList = null!;
        private TableLayoutPanel panelSearch = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private DataGridView dgvOrders = null!;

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
            lblOrderId = new Label();
            txtOrderId = new TextBox();
            lblCustomer = new Label();
            cboCustomer = new ComboBox();
            lblProduct = new Label();
            cboProduct = new ComboBox();
            panelQtyStatus = new TableLayoutPanel();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblTotalAmount = new Label();
            txtTotalAmount = new TextBox();
            lblNote = new Label();
            txtNote = new TextBox();
            panelActions = new TableLayoutPanel();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();

            panelList = new Panel();
            panelSearch = new TableLayoutPanel();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvOrders = new DataGridView();

            panelCrud.SuspendLayout();
            flowCrud.SuspendLayout();
            panelQtyStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            panelActions.SuspendLayout();
            panelList.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();

            // 
            // Section 2 - CRUD Form (DPI-safe FlowLayoutPanel)
            // 
            lblCrudHeader.Text = "THÔNG TIN HÓA ĐƠN";
            lblCrudHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCrudHeader.ForeColor = ThemeColors.TextPrimary;
            lblCrudHeader.AutoSize = true;
            lblCrudHeader.Margin = new Padding(0, 0, 0, 8);

            lblOrderId.Text = "Mã hóa đơn";
            lblOrderId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrderId.ForeColor = ThemeColors.TextMuted;
            lblOrderId.AutoSize = true;
            lblOrderId.Margin = new Padding(0, 6, 0, 3);

            txtOrderId.Name = "txtOrderId";
            txtOrderId.Size = new Size(246, 26);
            txtOrderId.Margin = new Padding(0, 0, 0, 2);
            txtOrderId.ReadOnly = true;
            txtOrderId.BackColor = Color.FromArgb(238, 245, 240);
            txtOrderId.PlaceholderText = "Tự động tăng";

            lblCustomer.Text = "Khách hàng";
            lblCustomer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomer.ForeColor = ThemeColors.TextMuted;
            lblCustomer.AutoSize = true;
            lblCustomer.Margin = new Padding(0, 8, 0, 3);

            cboCustomer.Name = "cboCustomer";
            cboCustomer.Size = new Size(246, 26);
            cboCustomer.Margin = new Padding(0, 0, 0, 2);
            cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;

            lblProduct.Text = "Sản phẩm (khi tạo mới)";
            lblProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProduct.ForeColor = ThemeColors.TextMuted;
            lblProduct.AutoSize = true;
            lblProduct.Margin = new Padding(0, 8, 0, 3);

            cboProduct.Name = "cboProduct";
            cboProduct.Size = new Size(246, 26);
            cboProduct.Margin = new Padding(0, 0, 0, 2);
            cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;

            // 
            // panelQtyStatus (Số lượng | Trạng thái)
            // 
            lblQuantity.Text = "Số lượng";
            lblQuantity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblQuantity.ForeColor = ThemeColors.TextMuted;
            lblQuantity.AutoSize = true;
            lblQuantity.Margin = new Padding(0, 0, 6, 3);

            numQuantity.Name = "numQuantity";
            numQuantity.Dock = DockStyle.Fill;
            numQuantity.Margin = new Padding(0, 0, 8, 0);
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 10000;
            numQuantity.Value = 1;

            lblStatus.Text = "Trạng thái";
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = ThemeColors.TextMuted;
            lblStatus.AutoSize = true;
            lblStatus.Margin = new Padding(0, 0, 0, 3);

            cboStatus.Name = "cboStatus";
            cboStatus.Dock = DockStyle.Fill;
            cboStatus.Margin = new Padding(0);
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            panelQtyStatus.ColumnCount = 2;
            panelQtyStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            panelQtyStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            panelQtyStatus.RowCount = 2;
            panelQtyStatus.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelQtyStatus.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelQtyStatus.Controls.Add(lblQuantity, 0, 0);
            panelQtyStatus.Controls.Add(lblStatus, 1, 0);
            panelQtyStatus.Controls.Add(numQuantity, 0, 1);
            panelQtyStatus.Controls.Add(cboStatus, 1, 1);
            panelQtyStatus.Width = 246;
            panelQtyStatus.AutoSize = true;
            panelQtyStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelQtyStatus.Margin = new Padding(0, 8, 0, 2);

            lblTotalAmount.Text = "Tổng tiền (VNĐ)";
            lblTotalAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalAmount.ForeColor = ThemeColors.TextMuted;
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Margin = new Padding(0, 8, 0, 3);

            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.Size = new Size(246, 26);
            txtTotalAmount.Margin = new Padding(0, 0, 0, 2);
            txtTotalAmount.ReadOnly = true;
            txtTotalAmount.BackColor = Color.FromArgb(238, 245, 240);
            txtTotalAmount.Text = "0";

            lblNote.Text = "Ghi chú";
            lblNote.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNote.ForeColor = ThemeColors.TextMuted;
            lblNote.AutoSize = true;
            lblNote.Margin = new Padding(0, 8, 0, 3);

            txtNote.Name = "txtNote";
            txtNote.Size = new Size(246, 68);
            txtNote.Margin = new Padding(0, 0, 0, 6);
            txtNote.Multiline = true;
            txtNote.ScrollBars = ScrollBars.Vertical;
            txtNote.PlaceholderText = "Nhập ghi chú hóa đơn...";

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
            flowCrud.Controls.Add(lblOrderId);
            flowCrud.Controls.Add(txtOrderId);
            flowCrud.Controls.Add(lblCustomer);
            flowCrud.Controls.Add(cboCustomer);
            flowCrud.Controls.Add(lblProduct);
            flowCrud.Controls.Add(cboProduct);
            flowCrud.Controls.Add(panelQtyStatus);
            flowCrud.Controls.Add(lblTotalAmount);
            flowCrud.Controls.Add(txtTotalAmount);
            flowCrud.Controls.Add(lblNote);
            flowCrud.Controls.Add(txtNote);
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
            txtKeyword.PlaceholderText = "Tìm mã HĐ, tên/SĐT khách hoặc ghi chú...";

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
            // dgvOrders
            // 
            dgvOrders.Name = "dgvOrders";
            dgvOrders.Dock = DockStyle.Fill;
            ThemeColors.StyleDataGridView(dgvOrders);
            dgvOrders.CellClick += dgvOrders_CellClick;

            // 
            // panelList (Section 3 - Search + DataGridView)
            // 
            panelList.BackColor = ThemeColors.ContentBg;
            panelList.Dock = DockStyle.Fill;
            panelList.Padding = new Padding(14, 14, 16, 16);
            panelList.Controls.Add(dgvOrders);
            panelList.Controls.Add(panelSearch);

            // 
            // FormOrderManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeColors.ContentBg;
            ClientSize = new Size(1050, 660);
            Controls.Add(panelList);
            Controls.Add(panelCrud);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FormOrderManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý hóa đơn";
            Load += FormOrderManagement_Load;

            panelCrud.ResumeLayout(false);
            flowCrud.ResumeLayout(false);
            flowCrud.PerformLayout();
            panelQtyStatus.ResumeLayout(false);
            panelQtyStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            panelActions.ResumeLayout(false);
            panelList.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
        }
    }
}
