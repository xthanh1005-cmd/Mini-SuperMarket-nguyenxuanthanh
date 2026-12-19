namespace MiniSupermarket.WinForms
{
    partial class FormOrderManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelCrud = null!;
        private Panel panelCrudBorder = null!;
        private Label lblCrudHeader = null!;
        private Label lblOrderId = null!;
        private TextBox txtOrderId = null!;
        private Label lblCustomer = null!;
        private ComboBox cboCustomer = null!;
        private Label lblProduct = null!;
        private ComboBox cboProduct = null!;
        private Label lblQuantity = null!;
        private NumericUpDown numQuantity = null!;
        private Label lblStatus = null!;
        private ComboBox cboStatus = null!;
        private Label lblTotalAmount = null!;
        private TextBox txtTotalAmount = null!;
        private Label lblNote = null!;
        private TextBox txtNote = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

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
            lblCrudHeader = new Label();
            lblOrderId = new Label();
            txtOrderId = new TextBox();
            lblCustomer = new Label();
            cboCustomer = new ComboBox();
            lblProduct = new Label();
            cboProduct = new ComboBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblTotalAmount = new Label();
            txtTotalAmount = new TextBox();
            lblNote = new Label();
            txtNote = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            panelList = new Panel();
            panelSearch = new TableLayoutPanel();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvOrders = new DataGridView();

            panelCrud.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            panelList.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();

            // 
            // panelCrud (Section 2 - CRUD Form)
            // 
            lblCrudHeader.Text = "THÔNG TIN HÓA ĐƠN";
            lblCrudHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCrudHeader.ForeColor = ThemeColors.TextPrimary;
            lblCrudHeader.Location = new Point(16, 16);
            lblCrudHeader.Size = new Size(256, 22);

            lblOrderId.Text = "Mã hóa đơn";
            lblOrderId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrderId.ForeColor = ThemeColors.TextMuted;
            lblOrderId.Location = new Point(16, 46);
            lblOrderId.AutoSize = true;

            txtOrderId.Name = "txtOrderId";
            txtOrderId.Location = new Point(16, 66);
            txtOrderId.Size = new Size(256, 26);
            txtOrderId.ReadOnly = true;
            txtOrderId.BackColor = Color.FromArgb(238, 245, 240);
            txtOrderId.PlaceholderText = "Tự động tăng";

            lblCustomer.Text = "Khách hàng";
            lblCustomer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomer.ForeColor = ThemeColors.TextMuted;
            lblCustomer.Location = new Point(16, 100);
            lblCustomer.AutoSize = true;

            cboCustomer.Name = "cboCustomer";
            cboCustomer.Location = new Point(16, 120);
            cboCustomer.Size = new Size(256, 26);
            cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;

            lblProduct.Text = "Sản phẩm (khi tạo mới)";
            lblProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProduct.ForeColor = ThemeColors.TextMuted;
            lblProduct.Location = new Point(16, 154);
            lblProduct.AutoSize = true;

            cboProduct.Name = "cboProduct";
            cboProduct.Location = new Point(16, 174);
            cboProduct.Size = new Size(256, 26);
            cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;

            lblQuantity.Text = "Số lượng";
            lblQuantity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblQuantity.ForeColor = ThemeColors.TextMuted;
            lblQuantity.Location = new Point(16, 208);
            lblQuantity.AutoSize = true;

            numQuantity.Name = "numQuantity";
            numQuantity.Location = new Point(16, 228);
            numQuantity.Size = new Size(120, 26);
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 10000;
            numQuantity.Value = 1;

            lblStatus.Text = "Trạng thái";
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = ThemeColors.TextMuted;
            lblStatus.Location = new Point(146, 208);
            lblStatus.AutoSize = true;

            cboStatus.Name = "cboStatus";
            cboStatus.Location = new Point(146, 228);
            cboStatus.Size = new Size(126, 26);
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            lblTotalAmount.Text = "Tổng tiền (VNĐ)";
            lblTotalAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalAmount.ForeColor = ThemeColors.TextMuted;
            lblTotalAmount.Location = new Point(16, 262);
            lblTotalAmount.AutoSize = true;

            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.Location = new Point(16, 282);
            txtTotalAmount.Size = new Size(256, 26);
            txtTotalAmount.ReadOnly = true;
            txtTotalAmount.BackColor = Color.FromArgb(238, 245, 240);
            txtTotalAmount.Text = "0";

            lblNote.Text = "Ghi chú";
            lblNote.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNote.ForeColor = ThemeColors.TextMuted;
            lblNote.Location = new Point(16, 316);
            lblNote.AutoSize = true;

            txtNote.Name = "txtNote";
            txtNote.Location = new Point(16, 336);
            txtNote.Size = new Size(256, 62);
            txtNote.Multiline = true;
            txtNote.ScrollBars = ScrollBars.Vertical;
            txtNote.PlaceholderText = "Nhập ghi chú hóa đơn...";

            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(16, 414);
            btnAdd.Size = new Size(80, 34);
            ThemeColors.StylePrimaryButton(btnAdd);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Location = new Point(102, 414);
            btnUpdate.Size = new Size(88, 34);
            ThemeColors.StyleSecondaryButton(btnUpdate);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(196, 414);
            btnDelete.Size = new Size(76, 34);
            ThemeColors.StyleDangerButton(btnDelete);
            btnDelete.Click += btnDelete_Click;

            btnClear.Name = "btnClear";
            btnClear.Text = "Xóa trắng";
            btnClear.Location = new Point(16, 456);
            btnClear.Size = new Size(100, 32);
            ThemeColors.StyleNeutralButton(btnClear);
            btnClear.Click += btnClear_Click;

            panelCrudBorder.BackColor = ThemeColors.Divider;
            panelCrudBorder.Dock = DockStyle.Right;
            panelCrudBorder.Width = 1;

            panelCrud.BackColor = ThemeColors.CrudPanelBg;
            panelCrud.AutoScroll = true;
            panelCrud.Dock = DockStyle.Left;
            panelCrud.Width = 290;
            panelCrud.Controls.Add(lblCrudHeader);
            panelCrud.Controls.Add(lblOrderId);
            panelCrud.Controls.Add(txtOrderId);
            panelCrud.Controls.Add(lblCustomer);
            panelCrud.Controls.Add(cboCustomer);
            panelCrud.Controls.Add(lblProduct);
            panelCrud.Controls.Add(cboProduct);
            panelCrud.Controls.Add(lblQuantity);
            panelCrud.Controls.Add(numQuantity);
            panelCrud.Controls.Add(lblStatus);
            panelCrud.Controls.Add(cboStatus);
            panelCrud.Controls.Add(lblTotalAmount);
            panelCrud.Controls.Add(txtTotalAmount);
            panelCrud.Controls.Add(lblNote);
            panelCrud.Controls.Add(txtNote);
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
            panelCrud.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            panelList.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
        }
    }
}
