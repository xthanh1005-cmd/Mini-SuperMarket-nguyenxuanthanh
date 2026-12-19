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
        private RoundedTextBox txtOrderDetailId = null!;
        private Label lblOrder = null!;
        private RoundedComboBox cboOrder = null!;
        private Label lblProduct = null!;
        private RoundedComboBox cboProduct = null!;
        private Label lblQuantity = null!;
        private NumericUpDown numQuantity = null!;
        private Label lblUnitPrice = null!;
        private RoundedTextBox txtUnitPrice = null!;
        private Label lblSubTotal = null!;
        private RoundedTextBox txtSubTotal = null!;
        private TableLayoutPanel panelActions = null!;
        private RoundedButton btnAdd = null!;
        private RoundedButton btnUpdate = null!;
        private RoundedButton btnDelete = null!;

        private Panel panelList = null!;
        private TableLayoutPanel panelSearch = null!;
        private RoundedTextBox txtKeyword = null!;
        private RoundedComboBox cboFilterOrder = null!;
        private RoundedButton btnSearch = null!;
        private RoundedButton btnLoad = null!;
        private RoundedPanel panelGridCard = null!;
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
            txtOrderDetailId = new RoundedTextBox();
            lblOrder = new Label();
            cboOrder = new RoundedComboBox();
            lblProduct = new Label();
            cboProduct = new RoundedComboBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            lblUnitPrice = new Label();
            txtUnitPrice = new RoundedTextBox();
            lblSubTotal = new Label();
            txtSubTotal = new RoundedTextBox();
            panelActions = new TableLayoutPanel();
            btnAdd = new RoundedButton();
            btnUpdate = new RoundedButton();
            btnDelete = new RoundedButton();

            panelList = new Panel();
            panelSearch = new TableLayoutPanel();
            txtKeyword = new RoundedTextBox();
            cboFilterOrder = new RoundedComboBox();
            btnSearch = new RoundedButton();
            btnLoad = new RoundedButton();
            panelGridCard = new RoundedPanel();
            dgvOrderDetails = new DataGridView();

            panelCrud.SuspendLayout();
            flowCrud.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            panelActions.SuspendLayout();
            panelList.SuspendLayout();
            panelSearch.SuspendLayout();
            panelGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();

            // 
            // Section 2 - CRUD Form (Rounded + DPI-safe FlowLayoutPanel)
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
            lblOrderDetailId.Margin = new Padding(0, 4, 0, 3);

            txtOrderDetailId.Name = "txtOrderDetailId";
            txtOrderDetailId.Size = new Size(246, 36);
            txtOrderDetailId.CornerRadius = 9;
            txtOrderDetailId.Margin = new Padding(0, 0, 0, 2);
            txtOrderDetailId.ReadOnly = true;
            txtOrderDetailId.PlaceholderText = "Tự động tăng";

            lblOrder.Text = "Hóa đơn";
            lblOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrder.ForeColor = ThemeColors.TextMuted;
            lblOrder.AutoSize = true;
            lblOrder.Margin = new Padding(0, 6, 0, 3);

            cboOrder.Name = "cboOrder";
            cboOrder.Size = new Size(246, 36);
            cboOrder.CornerRadius = 9;
            cboOrder.Margin = new Padding(0, 0, 0, 2);
            cboOrder.DropDownStyle = ComboBoxStyle.DropDownList;

            lblProduct.Text = "Sản phẩm";
            lblProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProduct.ForeColor = ThemeColors.TextMuted;
            lblProduct.AutoSize = true;
            lblProduct.Margin = new Padding(0, 6, 0, 3);

            cboProduct.Name = "cboProduct";
            cboProduct.Size = new Size(246, 36);
            cboProduct.CornerRadius = 9;
            cboProduct.Margin = new Padding(0, 0, 0, 2);
            cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduct.SelectedIndexChanged += cboProduct_SelectedIndexChanged;

            lblQuantity.Text = "Số lượng";
            lblQuantity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblQuantity.ForeColor = ThemeColors.TextMuted;
            lblQuantity.AutoSize = true;
            lblQuantity.Margin = new Padding(0, 6, 0, 3);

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
            lblUnitPrice.Margin = new Padding(0, 6, 0, 3);

            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(246, 36);
            txtUnitPrice.CornerRadius = 9;
            txtUnitPrice.Margin = new Padding(0, 0, 0, 2);
            txtUnitPrice.ReadOnly = true;
            txtUnitPrice.Text = "0";

            lblSubTotal.Text = "Thành tiền (VNĐ)";
            lblSubTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubTotal.ForeColor = ThemeColors.TextMuted;
            lblSubTotal.AutoSize = true;
            lblSubTotal.Margin = new Padding(0, 6, 0, 3);

            txtSubTotal.Name = "txtSubTotal";
            txtSubTotal.Size = new Size(246, 36);
            txtSubTotal.CornerRadius = 9;
            txtSubTotal.Margin = new Padding(0, 0, 0, 4);
            txtSubTotal.ReadOnly = true;
            txtSubTotal.Text = "0";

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
            // panelSearch (Uniform 36px rounded row)
            // 
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Dock = DockStyle.Fill;
            txtKeyword.CornerRadius = 10;
            txtKeyword.ShowSearchIcon = true;
            txtKeyword.Font = new Font("Segoe UI", 9.5F);
            txtKeyword.Margin = new Padding(0, 0, 8, 0);
            txtKeyword.PlaceholderText = "Tìm mã HĐ, mã CT hoặc tên sản phẩm...";

            cboFilterOrder.Name = "cboFilterOrder";
            cboFilterOrder.Dock = DockStyle.Fill;
            cboFilterOrder.CornerRadius = 10;
            cboFilterOrder.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterOrder.Margin = new Padding(0, 0, 8, 0);
            cboFilterOrder.SelectedIndexChanged += cboFilterOrder_SelectedIndexChanged;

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
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 215F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
            panelSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            panelSearch.RowCount = 1;
            panelSearch.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            panelSearch.Controls.Add(txtKeyword, 0, 0);
            panelSearch.Controls.Add(cboFilterOrder, 1, 0);
            panelSearch.Controls.Add(btnSearch, 2, 0);
            panelSearch.Controls.Add(btnLoad, 3, 0);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Height = 46;
            panelSearch.Padding = new Padding(0, 0, 0, 10);

            // 
            // panelGridCard (Rounded card wrapping DataGridView)
            // 
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.Dock = DockStyle.Fill;
            ThemeColors.StyleDataGridView(dgvOrderDetails);
            dgvOrderDetails.CellClick += dgvOrderDetails_CellClick;

            panelGridCard.BackColor = ThemeColors.ContentBg;
            panelGridCard.FillColor = Color.White;
            panelGridCard.BorderColor = ThemeColors.Divider;
            panelGridCard.CornerRadius = 12;
            panelGridCard.Dock = DockStyle.Fill;
            panelGridCard.Padding = new Padding(6);
            panelGridCard.Controls.Add(dgvOrderDetails);

            // 
            // panelList (Section 3 - Search + Rounded Grid Card)
            // 
            panelList.BackColor = ThemeColors.ContentBg;
            panelList.Dock = DockStyle.Fill;
            panelList.Padding = new Padding(14, 14, 16, 16);
            panelList.Controls.Add(panelGridCard);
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
            panelGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
        }
    }
}
