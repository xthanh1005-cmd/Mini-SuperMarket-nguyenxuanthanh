namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel layoutMain = null!;
        private Panel panelLeft = null!;
        private Panel panelBarcodeTop = null!;
        private Label lblBarcodePrompt = null!;
        private TextBox txtBarcode = null!;
        private Button btnAddBarcode = null!;
        private DataGridView dgvCart = null!;
        private Panel panelCartFooter = null!;
        private Button btnRemoveItem = null!;
        private Button btnIncreaseQty = null!;
        private Button btnDecreaseQty = null!;

        private Panel panelRight = null!;
        private GroupBox grpCustomer = null!;
        private Label lblPhone = null!;
        private TextBox txtCustomerPhone = null!;
        private Button btnFindCustomer = null!;
        private Label lblCustomerLabel = null!;
        private Label lblCustomerName = null!;
        private Label lblCustomerRank = null!;

        private GroupBox grpPayment = null!;
        private Label lblTotalCaption = null!;
        private Label lblTotalAmount = null!;
        private Label lblCashCaption = null!;
        private TextBox txtCashReceived = null!;
        private Label lblChangeCaption = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
        private Button btnClearCart = null!;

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
            layoutMain = new TableLayoutPanel();
            panelLeft = new Panel();
            panelBarcodeTop = new Panel();
            lblBarcodePrompt = new Label();
            txtBarcode = new TextBox();
            btnAddBarcode = new Button();
            dgvCart = new DataGridView();
            panelCartFooter = new Panel();
            btnRemoveItem = new Button();
            btnIncreaseQty = new Button();
            btnDecreaseQty = new Button();

            panelRight = new Panel();
            grpCustomer = new GroupBox();
            lblPhone = new Label();
            txtCustomerPhone = new TextBox();
            btnFindCustomer = new Button();
            lblCustomerLabel = new Label();
            lblCustomerName = new Label();
            lblCustomerRank = new Label();

            grpPayment = new GroupBox();
            lblTotalCaption = new Label();
            lblTotalAmount = new Label();
            lblCashCaption = new Label();
            txtCashReceived = new TextBox();
            lblChangeCaption = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();

            layoutMain.SuspendLayout();
            panelLeft.SuspendLayout();
            panelBarcodeTop.SuspendLayout();
            panelCartFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            panelRight.SuspendLayout();
            grpCustomer.SuspendLayout();
            grpPayment.SuspendLayout();
            SuspendLayout();

            // 
            // layoutMain (65% Left / 35% Right)
            // 
            layoutMain.ColumnCount = 2;
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            layoutMain.RowCount = 1;
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMain.Controls.Add(panelLeft, 0, 0);
            layoutMain.Controls.Add(panelRight, 1, 0);
            layoutMain.Dock = DockStyle.Fill;
            layoutMain.Padding = new Padding(12);
            layoutMain.Name = "layoutMain";

            // 
            // panelBarcodeTop
            // 
            lblBarcodePrompt.Text = "Quét mã vạch (Barcode):";
            lblBarcodePrompt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBarcodePrompt.AutoSize = true;
            lblBarcodePrompt.Location = new Point(12, 18);

            txtBarcode.Name = "txtBarcode";
            txtBarcode.Font = new Font("Segoe UI", 11F);
            txtBarcode.Location = new Point(190, 14);
            txtBarcode.Size = new Size(310, 27);
            txtBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBarcode.PlaceholderText = "Nhập/quét mã vạch rồi nhấn Enter...";
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            btnAddBarcode.Name = "btnAddBarcode";
            btnAddBarcode.Text = "Thêm SP";
            btnAddBarcode.BackColor = Color.FromArgb(41, 100, 180);
            btnAddBarcode.ForeColor = Color.White;
            btnAddBarcode.FlatStyle = FlatStyle.Flat;
            btnAddBarcode.FlatAppearance.BorderSize = 0;
            btnAddBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddBarcode.Cursor = Cursors.Hand;
            btnAddBarcode.Location = new Point(510, 12);
            btnAddBarcode.Size = new Size(95, 32);
            btnAddBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddBarcode.Click += btnAddBarcode_Click;

            panelBarcodeTop.BackColor = Color.White;
            panelBarcodeTop.Controls.Add(lblBarcodePrompt);
            panelBarcodeTop.Controls.Add(txtBarcode);
            panelBarcodeTop.Controls.Add(btnAddBarcode);
            panelBarcodeTop.Dock = DockStyle.Top;
            panelBarcodeTop.Height = 58;
            panelBarcodeTop.Size = new Size(620, 58);

            // 
            // panelCartFooter
            // 
            btnIncreaseQty.Text = "+ Tăng SL";
            btnIncreaseQty.Location = new Point(10, 10);
            btnIncreaseQty.Size = new Size(100, 34);
            btnIncreaseQty.BackColor = Color.FromArgb(241, 245, 249);
            btnIncreaseQty.FlatStyle = FlatStyle.Flat;
            btnIncreaseQty.Click += btnIncreaseQty_Click;

            btnDecreaseQty.Text = "- Giảm SL";
            btnDecreaseQty.Location = new Point(120, 10);
            btnDecreaseQty.Size = new Size(100, 34);
            btnDecreaseQty.BackColor = Color.FromArgb(241, 245, 249);
            btnDecreaseQty.FlatStyle = FlatStyle.Flat;
            btnDecreaseQty.Click += btnDecreaseQty_Click;

            btnRemoveItem.Text = "Xóa dòng";
            btnRemoveItem.Location = new Point(230, 10);
            btnRemoveItem.Size = new Size(100, 34);
            btnRemoveItem.BackColor = Color.FromArgb(254, 226, 226);
            btnRemoveItem.ForeColor = Color.FromArgb(153, 27, 27);
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Click += btnRemoveItem_Click;

            panelCartFooter.BackColor = Color.White;
            panelCartFooter.Controls.Add(btnIncreaseQty);
            panelCartFooter.Controls.Add(btnDecreaseQty);
            panelCartFooter.Controls.Add(btnRemoveItem);
            panelCartFooter.Dock = DockStyle.Bottom;
            panelCartFooter.Height = 54;

            // 
            // dgvCart
            // 
            dgvCart.Name = "dgvCart";
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.FixedSingle;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.MultiSelect = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.ColumnHeadersHeight = 36;
            dgvCart.RowTemplate.Height = 32;
            dgvCart.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(244, 245, 247);
            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(panelCartFooter);
            panelLeft.Controls.Add(panelBarcodeTop);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Margin = new Padding(0, 0, 8, 0);

            // 
            // grpCustomer
            // 
            lblPhone.Text = "SĐT khách hàng thành viên:";
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhone.Location = new Point(14, 28);
            lblPhone.AutoSize = true;

            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.Font = new Font("Segoe UI", 10.5F);
            txtCustomerPhone.Location = new Point(14, 54);
            txtCustomerPhone.Size = new Size(215, 26);
            txtCustomerPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCustomerPhone.PlaceholderText = "Nhập SĐT tích điểm...";
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            txtCustomerPhone.Leave += txtCustomerPhone_Leave;

            btnFindCustomer.Text = "Tìm";
            btnFindCustomer.BackColor = Color.FromArgb(41, 100, 180);
            btnFindCustomer.ForeColor = Color.White;
            btnFindCustomer.FlatStyle = FlatStyle.Flat;
            btnFindCustomer.FlatAppearance.BorderSize = 0;
            btnFindCustomer.Location = new Point(238, 52);
            btnFindCustomer.Size = new Size(72, 30);
            btnFindCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFindCustomer.Click += btnFindCustomer_Click;

            lblCustomerLabel.Text = "Khách hàng:";
            lblCustomerLabel.Location = new Point(14, 96);
            lblCustomerLabel.AutoSize = true;

            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCustomerName.ForeColor = Color.FromArgb(24, 30, 48);
            lblCustomerName.Location = new Point(100, 95);
            lblCustomerName.Size = new Size(210, 24);
            lblCustomerName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblCustomerRank.Name = "lblCustomerRank";
            lblCustomerRank.Text = "Hạng thẻ: - | Điểm: 0";
            lblCustomerRank.ForeColor = Color.FromArgb(75, 85, 99);
            lblCustomerRank.Location = new Point(14, 124);
            lblCustomerRank.Size = new Size(296, 22);
            lblCustomerRank.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            grpCustomer.Text = "Thông tin Khách hàng";
            grpCustomer.Font = new Font("Segoe UI", 9.5F);
            grpCustomer.BackColor = Color.White;
            grpCustomer.Controls.Add(lblPhone);
            grpCustomer.Controls.Add(txtCustomerPhone);
            grpCustomer.Controls.Add(btnFindCustomer);
            grpCustomer.Controls.Add(lblCustomerLabel);
            grpCustomer.Controls.Add(lblCustomerName);
            grpCustomer.Controls.Add(lblCustomerRank);
            grpCustomer.Dock = DockStyle.Top;
            grpCustomer.Height = 160;
            grpCustomer.Size = new Size(326, 160);

            // 
            // grpPayment
            // 
            lblTotalCaption.Text = "TỔNG TIỀN THANH TOÁN:";
            lblTotalCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalCaption.ForeColor = Color.FromArgb(55, 65, 81);
            lblTotalCaption.Location = new Point(14, 32);
            lblTotalCaption.AutoSize = true;

            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(185, 28, 28);
            lblTotalAmount.Location = new Point(14, 58);
            lblTotalAmount.Size = new Size(296, 44);
            lblTotalAmount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblCashCaption.Text = "Tiền khách đưa (đ):";
            lblCashCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCashCaption.Location = new Point(14, 118);
            lblCashCaption.AutoSize = true;

            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtCashReceived.Location = new Point(14, 144);
            txtCashReceived.Size = new Size(296, 29);
            txtCashReceived.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCashReceived.PlaceholderText = "0";
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            lblChangeCaption.Text = "Tiền thừa trả khách:";
            lblChangeCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChangeCaption.Location = new Point(14, 190);
            lblChangeCaption.AutoSize = true;

            lblChange.Name = "lblChange";
            lblChange.Text = "0 đ";
            lblChange.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblChange.ForeColor = Color.Black;
            lblChange.Location = new Point(14, 216);
            lblChange.Size = new Size(296, 32);
            lblChange.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            btnCheckout.Name = "btnCheckout";
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.BackColor = Color.FromArgb(21, 128, 61);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.Location = new Point(14, 268);
            btnCheckout.Size = new Size(296, 52);
            btnCheckout.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.Name = "btnClearCart";
            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.BackColor = Color.FromArgb(185, 28, 28);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.Location = new Point(14, 332);
            btnClearCart.Size = new Size(296, 42);
            btnClearCart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnClearCart.Click += btnClearCart_Click;

            grpPayment.Text = "Thanh toán";
            grpPayment.Font = new Font("Segoe UI", 9.5F);
            grpPayment.BackColor = Color.White;
            grpPayment.Controls.Add(lblTotalCaption);
            grpPayment.Controls.Add(lblTotalAmount);
            grpPayment.Controls.Add(lblCashCaption);
            grpPayment.Controls.Add(txtCashReceived);
            grpPayment.Controls.Add(lblChangeCaption);
            grpPayment.Controls.Add(lblChange);
            grpPayment.Controls.Add(btnCheckout);
            grpPayment.Controls.Add(btnClearCart);
            grpPayment.Dock = DockStyle.Fill;
            grpPayment.Size = new Size(326, 410);

            // 
            // panelRight
            // 
            panelRight.BackColor = Color.FromArgb(244, 245, 247);
            panelRight.Controls.Add(grpPayment);
            panelRight.Controls.Add(grpCustomer);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Margin = new Padding(8, 0, 0, 0);

            // 
            // FormPOS
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1020, 620);
            Controls.Add(layoutMain);
            Font = new Font("Segoe UI", 9.5F);
            KeyPreview = true;
            Name = "FormPOS";
            Text = "Bán hàng tại Quầy POS";
            KeyDown += FormPOS_KeyDown;
            Load += FormPOS_Load;

            layoutMain.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            panelBarcodeTop.ResumeLayout(false);
            panelBarcodeTop.PerformLayout();
            panelCartFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            panelRight.ResumeLayout(false);
            grpCustomer.ResumeLayout(false);
            grpCustomer.PerformLayout();
            grpPayment.ResumeLayout(false);
            grpPayment.PerformLayout();
            ResumeLayout(false);
        }
    }
}
