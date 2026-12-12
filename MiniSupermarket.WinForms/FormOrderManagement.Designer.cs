namespace MiniSupermarket.WinForms
{
    partial class FormOrderManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Label lblTitle = null!;
        private GroupBox grpCreateOrder = null!;
        private Label lblCustomer = null!;
        private ComboBox cboCustomer = null!;
        private Label lblNote = null!;
        private TextBox txtNote = null!;
        private Label lblProduct = null!;
        private ComboBox cboProduct = null!;
        private Label lblQuantity = null!;
        private NumericUpDown numQuantity = null!;
        private Button btnAddItem = null!;
        private Button btnRemoveItem = null!;
        private DataGridView dgvCart = null!;
        private Label lblCartTotal = null!;
        private Button btnCreateOrder = null!;

        private GroupBox grpOrderHistory = null!;
        private Label lblKeyword = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private Button btnDeleteOrder = null!;
        private DataGridView dgvOrders = null!;
        private DataGridView dgvOrderDetails = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            grpCreateOrder = new GroupBox();
            lblCustomer = new Label();
            cboCustomer = new ComboBox();
            lblNote = new Label();
            txtNote = new TextBox();
            lblProduct = new Label();
            cboProduct = new ComboBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            btnAddItem = new Button();
            btnRemoveItem = new Button();
            dgvCart = new DataGridView();
            lblCartTotal = new Label();
            btnCreateOrder = new Button();

            grpOrderHistory = new GroupBox();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            btnDeleteOrder = new Button();
            dgvOrders = new DataGridView();
            dgvOrderDetails = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            grpCreateOrder.SuspendLayout();
            grpOrderHistory.SuspendLayout();
            SuspendLayout();

            // FORM
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 720);
            MinimumSize = new Size(920, 660);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý đơn hàng & Bán hàng";
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.White;

            // TITLE
            lblTitle.Text = "QUẢN LÝ ĐƠN HÀNG & BÁN HÀNG (POS)";
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Size = new Size(600, 32);

            // GROUP CREATE ORDER
            grpCreateOrder.Text = "Tạo đơn hàng mới";
            grpCreateOrder.Location = new Point(20, 52);
            grpCreateOrder.Size = new Size(960, 275);
            grpCreateOrder.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblCustomer.Text = "Khách hàng:";
            lblCustomer.Location = new Point(15, 28);
            lblCustomer.AutoSize = true;

            cboCustomer.Location = new Point(100, 24);
            cboCustomer.Size = new Size(270, 25);
            cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;

            lblNote.Text = "Ghi chú:";
            lblNote.Location = new Point(390, 28);
            lblNote.AutoSize = true;

            txtNote.Location = new Point(455, 24);
            txtNote.Size = new Size(485, 25);
            txtNote.PlaceholderText = "Ghi chú đơn hàng (nếu có)...";

            lblProduct.Text = "Sản phẩm:";
            lblProduct.Location = new Point(15, 64);
            lblProduct.AutoSize = true;

            cboProduct.Location = new Point(100, 60);
            cboProduct.Size = new Size(370, 25);
            cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;

            lblQuantity.Text = "SL:";
            lblQuantity.Location = new Point(485, 64);
            lblQuantity.AutoSize = true;

            numQuantity.Location = new Point(515, 60);
            numQuantity.Size = new Size(70, 25);
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 1000;
            numQuantity.Value = 1;

            btnAddItem.Text = "+ Thêm vào giỏ";
            btnAddItem.Location = new Point(600, 58);
            btnAddItem.Size = new Size(125, 29);
            btnAddItem.Click += btnAddItem_Click;

            btnRemoveItem.Text = "Bỏ khỏi giỏ";
            btnRemoveItem.Location = new Point(735, 58);
            btnRemoveItem.Size = new Size(105, 29);
            btnRemoveItem.Click += btnRemoveItem_Click;

            dgvCart.Location = new Point(15, 96);
            dgvCart.Size = new Size(925, 130);
            dgvCart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.MultiSelect = false;
            dgvCart.ReadOnly = true;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.RowHeadersVisible = false;

            lblCartTotal.Text = "Tổng tiền: 0 VNĐ";
            lblCartTotal.Location = new Point(15, 236);
            lblCartTotal.Size = new Size(450, 28);
            lblCartTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCartTotal.ForeColor = Color.FromArgb(198, 40, 40);

            btnCreateOrder.Text = "Thanh toán & Tạo đơn";
            btnCreateOrder.Location = new Point(760, 233);
            btnCreateOrder.Size = new Size(180, 34);
            btnCreateOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreateOrder.BackColor = Color.FromArgb(46, 125, 50);
            btnCreateOrder.ForeColor = Color.White;
            btnCreateOrder.FlatStyle = FlatStyle.Flat;
            btnCreateOrder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCreateOrder.Click += btnCreateOrder_Click;

            grpCreateOrder.Controls.Add(lblCustomer);
            grpCreateOrder.Controls.Add(cboCustomer);
            grpCreateOrder.Controls.Add(lblNote);
            grpCreateOrder.Controls.Add(txtNote);
            grpCreateOrder.Controls.Add(lblProduct);
            grpCreateOrder.Controls.Add(cboProduct);
            grpCreateOrder.Controls.Add(lblQuantity);
            grpCreateOrder.Controls.Add(numQuantity);
            grpCreateOrder.Controls.Add(btnAddItem);
            grpCreateOrder.Controls.Add(btnRemoveItem);
            grpCreateOrder.Controls.Add(dgvCart);
            grpCreateOrder.Controls.Add(lblCartTotal);
            grpCreateOrder.Controls.Add(btnCreateOrder);

            // GROUP ORDER HISTORY
            grpOrderHistory.Text = "Danh sách đơn hàng & Chi tiết hóa đơn";
            grpOrderHistory.Location = new Point(20, 336);
            grpOrderHistory.Size = new Size(960, 368);
            grpOrderHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            lblKeyword.Text = "Tìm đơn:";
            lblKeyword.Location = new Point(15, 30);
            lblKeyword.AutoSize = true;

            txtKeyword.Location = new Point(85, 26);
            txtKeyword.Size = new Size(450, 25);
            txtKeyword.PlaceholderText = "Nhập mã đơn, tên/SĐT khách hàng hoặc ghi chú...";

            btnSearch.Text = "Tìm kiếm";
            btnSearch.Location = new Point(550, 24);
            btnSearch.Size = new Size(95, 30);
            btnSearch.Click += btnSearch_Click;

            btnLoad.Text = "Tải lại";
            btnLoad.Location = new Point(655, 24);
            btnLoad.Size = new Size(95, 30);
            btnLoad.Click += btnLoad_Click;

            btnDeleteOrder.Text = "Xóa đơn";
            btnDeleteOrder.Location = new Point(765, 24);
            btnDeleteOrder.Size = new Size(175, 30);
            btnDeleteOrder.Click += btnDeleteOrder_Click;

            dgvOrders.Location = new Point(15, 66);
            dgvOrders.Size = new Size(510, 286);
            dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;
            dgvOrders.ReadOnly = true;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.CellClick += dgvOrders_CellClick;

            dgvOrderDetails.Location = new Point(538, 66);
            dgvOrderDetails.Size = new Size(402, 286);
            dgvOrderDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrderDetails.BackgroundColor = Color.White;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderDetails.MultiSelect = false;
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.RowHeadersVisible = false;

            grpOrderHistory.Controls.Add(lblKeyword);
            grpOrderHistory.Controls.Add(txtKeyword);
            grpOrderHistory.Controls.Add(btnSearch);
            grpOrderHistory.Controls.Add(btnLoad);
            grpOrderHistory.Controls.Add(btnDeleteOrder);
            grpOrderHistory.Controls.Add(dgvOrders);
            grpOrderHistory.Controls.Add(dgvOrderDetails);

            Controls.Add(lblTitle);
            Controls.Add(grpCreateOrder);
            Controls.Add(grpOrderHistory);

            Load += FormOrderManagement_Load;

            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            grpCreateOrder.ResumeLayout(false);
            grpCreateOrder.PerformLayout();
            grpOrderHistory.ResumeLayout(false);
            grpOrderHistory.PerformLayout();
            ResumeLayout(false);
        }
    }
}
