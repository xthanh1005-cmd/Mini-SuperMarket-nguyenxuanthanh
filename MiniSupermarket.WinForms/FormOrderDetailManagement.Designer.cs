namespace MiniSupermarket.WinForms
{
    partial class FormOrderDetailManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelCrud = null!;
        private Panel panelCrudBorder = null!;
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
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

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
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            panelList = new Panel();
            panelSearch = new TableLayoutPanel();
            txtKeyword = new TextBox();
            cboFilterOrder = new ComboBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvOrderDetails = new DataGridView();

            panelCrud.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            panelList.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();

            // 
            // panelCrud (Section 2 - CRUD Form)
            // 
            lblCrudHeader.Text = "THÔNG TIN CHI TIẾT HÓA ĐƠN";
            lblCrudHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCrudHeader.ForeColor = ThemeColors.TextPrimary;
            lblCrudHeader.Location = new Point(16, 16);
            lblCrudHeader.Size = new Size(256, 22);

            lblOrderDetailId.Text = "Mã chi tiết";
            lblOrderDetailId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrderDetailId.ForeColor = ThemeColors.TextMuted;
            lblOrderDetailId.Location = new Point(16, 48);
            lblOrderDetailId.AutoSize = true;

            txtOrderDetailId.Name = "txtOrderDetailId";
            txtOrderDetailId.Location = new Point(16, 68);
            txtOrderDetailId.Size = new Size(256, 26);
            txtOrderDetailId.ReadOnly = true;
            txtOrderDetailId.BackColor = Color.FromArgb(238, 245, 240);
            txtOrderDetailId.PlaceholderText = "Tự động tăng";

            lblOrder.Text = "Hóa đơn";
            lblOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrder.ForeColor = ThemeColors.TextMuted;
            lblOrder.Location = new Point(16, 104);
            lblOrder.AutoSize = true;

            cboOrder.Name = "cboOrder";
            cboOrder.Location = new Point(16, 124);
            cboOrder.Size = new Size(256, 26);
            cboOrder.DropDownStyle = ComboBoxStyle.DropDownList;

            lblProduct.Text = "Sản phẩm";
            lblProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProduct.ForeColor = ThemeColors.TextMuted;
            lblProduct.Location = new Point(16, 160);
            lblProduct.AutoSize = true;

            cboProduct.Name = "cboProduct";
            cboProduct.Location = new Point(16, 180);
            cboProduct.Size = new Size(256, 26);
            cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduct.SelectedIndexChanged += cboProduct_SelectedIndexChanged;

            lblQuantity.Text = "Số lượng";
            lblQuantity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblQuantity.ForeColor = ThemeColors.TextMuted;
            lblQuantity.Location = new Point(16, 216);
            lblQuantity.AutoSize = true;

            numQuantity.Name = "numQuantity";
            numQuantity.Location = new Point(16, 236);
            numQuantity.Size = new Size(256, 26);
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 10000;
            numQuantity.Value = 1;
            numQuantity.ValueChanged += numQuantity_ValueChanged;

            lblUnitPrice.Text = "Đơn giá (VNĐ)";
            lblUnitPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUnitPrice.ForeColor = ThemeColors.TextMuted;
            lblUnitPrice.Location = new Point(16, 272);
            lblUnitPrice.AutoSize = true;

            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Location = new Point(16, 292);
            txtUnitPrice.Size = new Size(256, 26);
            txtUnitPrice.ReadOnly = true;
            txtUnitPrice.BackColor = Color.FromArgb(238, 245, 240);
            txtUnitPrice.Text = "0";

            lblSubTotal.Text = "Thành tiền (VNĐ)";
            lblSubTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubTotal.ForeColor = ThemeColors.TextMuted;
            lblSubTotal.Location = new Point(16, 328);
            lblSubTotal.AutoSize = true;

            txtSubTotal.Name = "txtSubTotal";
            txtSubTotal.Location = new Point(16, 348);
            txtSubTotal.Size = new Size(256, 26);
            txtSubTotal.ReadOnly = true;
            txtSubTotal.BackColor = Color.FromArgb(238, 245, 240);
            txtSubTotal.Text = "0";

            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(16, 396);
            btnAdd.Size = new Size(80, 34);
            ThemeColors.StylePrimaryButton(btnAdd);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Location = new Point(102, 396);
            btnUpdate.Size = new Size(88, 34);
            ThemeColors.StyleSecondaryButton(btnUpdate);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(196, 396);
            btnDelete.Size = new Size(76, 34);
            ThemeColors.StyleDangerButton(btnDelete);
            btnDelete.Click += btnDelete_Click;

            btnClear.Name = "btnClear";
            btnClear.Text = "Xóa trắng";
            btnClear.Location = new Point(16, 438);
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
            panelCrud.Controls.Add(lblOrderDetailId);
            panelCrud.Controls.Add(txtOrderDetailId);
            panelCrud.Controls.Add(lblOrder);
            panelCrud.Controls.Add(cboOrder);
            panelCrud.Controls.Add(lblProduct);
            panelCrud.Controls.Add(cboProduct);
            panelCrud.Controls.Add(lblQuantity);
            panelCrud.Controls.Add(numQuantity);
            panelCrud.Controls.Add(lblUnitPrice);
            panelCrud.Controls.Add(txtUnitPrice);
            panelCrud.Controls.Add(lblSubTotal);
            panelCrud.Controls.Add(txtSubTotal);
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
            panelCrud.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            panelList.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
        }
    }
}
