namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel layoutMain = null!;
        private Panel panelLeft = null!;
        private TableLayoutPanel panelBarcodeTop = null!;
        private Label lblBarcodePrompt = null!;
        private TextBox txtBarcode = null!;
        private Button btnAddBarcode = null!;
        private DataGridView dgvCart = null!;
        private FlowLayoutPanel panelCartFooter = null!;
        private Button btnRemoveItem = null!;
        private Button btnIncreaseQty = null!;
        private Button btnDecreaseQty = null!;

        private Panel panelRight = null!;
        private GroupBox grpCustomer = null!;
        private FlowLayoutPanel flowCustomer = null!;
        private Label lblPhone = null!;
        private TableLayoutPanel panelPhoneRow = null!;
        private TextBox txtCustomerPhone = null!;
        private Button btnFindCustomer = null!;
        private Label lblCustomerName = null!;
        private Label lblCustomerRank = null!;

        private GroupBox grpPayment = null!;
        private FlowLayoutPanel flowPayment = null!;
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
            panelBarcodeTop = new TableLayoutPanel();
            lblBarcodePrompt = new Label();
            txtBarcode = new TextBox();
            btnAddBarcode = new Button();
            dgvCart = new DataGridView();
            panelCartFooter = new FlowLayoutPanel();
            btnRemoveItem = new Button();
            btnIncreaseQty = new Button();
            btnDecreaseQty = new Button();

            panelRight = new Panel();
            grpCustomer = new GroupBox();
            flowCustomer = new FlowLayoutPanel();
            lblPhone = new Label();
            panelPhoneRow = new TableLayoutPanel();
            txtCustomerPhone = new TextBox();
            btnFindCustomer = new Button();
            lblCustomerName = new Label();
            lblCustomerRank = new Label();

            grpPayment = new GroupBox();
            flowPayment = new FlowLayoutPanel();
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
            flowCustomer.SuspendLayout();
            panelPhoneRow.SuspendLayout();
            grpPayment.SuspendLayout();
            flowPayment.SuspendLayout();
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
            // panelBarcodeTop (DPI-safe TableLayoutPanel)
            // 
            lblBarcodePrompt.Text = "Quét mã vạch:";
            lblBarcodePrompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBarcodePrompt.ForeColor = ThemeColors.TextPrimary;
            lblBarcodePrompt.AutoSize = true;
            lblBarcodePrompt.Anchor = AnchorStyles.Left;
            lblBarcodePrompt.Margin = new Padding(4, 0, 10, 0);

            txtBarcode.Name = "txtBarcode";
            txtBarcode.Font = new Font("Segoe UI", 10.5F);
            txtBarcode.Dock = DockStyle.Fill;
            txtBarcode.Margin = new Padding(0, 6, 8, 6);
            txtBarcode.PlaceholderText = "Nhập/quét mã vạch rồi nhấn Enter...";
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            btnAddBarcode.Name = "btnAddBarcode";
            btnAddBarcode.Text = "Thêm SP";
            btnAddBarcode.Dock = DockStyle.Fill;
            btnAddBarcode.Margin = new Padding(0, 5, 4, 5);
            ThemeColors.StylePrimaryButton(btnAddBarcode);
            btnAddBarcode.Click += btnAddBarcode_Click;

            panelBarcodeTop.BackColor = Color.White;
            panelBarcodeTop.ColumnCount = 3;
            panelBarcodeTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelBarcodeTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelBarcodeTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 102F));
            panelBarcodeTop.RowCount = 1;
            panelBarcodeTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelBarcodeTop.Controls.Add(lblBarcodePrompt, 0, 0);
            panelBarcodeTop.Controls.Add(txtBarcode, 1, 0);
            panelBarcodeTop.Controls.Add(btnAddBarcode, 2, 0);
            panelBarcodeTop.Dock = DockStyle.Top;
            panelBarcodeTop.Height = 52;
            panelBarcodeTop.Padding = new Padding(8, 4, 8, 4);

            // 
            // panelCartFooter
            // 
            btnIncreaseQty.Text = "+ Tăng SL";
            btnIncreaseQty.Size = new Size(102, 34);
            btnIncreaseQty.Margin = new Padding(0, 0, 8, 0);
            ThemeColors.StyleNeutralButton(btnIncreaseQty);
            btnIncreaseQty.Click += btnIncreaseQty_Click;

            btnDecreaseQty.Text = "- Giảm SL";
            btnDecreaseQty.Size = new Size(102, 34);
            btnDecreaseQty.Margin = new Padding(0, 0, 8, 0);
            ThemeColors.StyleNeutralButton(btnDecreaseQty);
            btnDecreaseQty.Click += btnDecreaseQty_Click;

            btnRemoveItem.Text = "Xóa dòng";
            btnRemoveItem.Size = new Size(102, 34);
            btnRemoveItem.Margin = new Padding(0);
            ThemeColors.StyleDangerButton(btnRemoveItem);
            btnRemoveItem.Click += btnRemoveItem_Click;

            panelCartFooter.BackColor = Color.White;
            panelCartFooter.Controls.Add(btnIncreaseQty);
            panelCartFooter.Controls.Add(btnDecreaseQty);
            panelCartFooter.Controls.Add(btnRemoveItem);
            panelCartFooter.Dock = DockStyle.Bottom;
            panelCartFooter.Height = 52;
            panelCartFooter.Padding = new Padding(10, 9, 10, 9);
            panelCartFooter.WrapContents = false;

            // 
            // dgvCart
            // 
            dgvCart.Name = "dgvCart";
            dgvCart.Dock = DockStyle.Fill;
            ThemeColors.StyleDataGridView(dgvCart);

            // 
            // panelLeft
            // 
            panelLeft.BackColor = ThemeColors.ContentBg;
            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(panelCartFooter);
            panelLeft.Controls.Add(panelBarcodeTop);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Margin = new Padding(0, 0, 8, 0);

            // 
            // grpCustomer (DPI-safe FlowLayoutPanel)
            // 
            lblPhone.Text = "SĐT khách hàng thành viên:";
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhone.ForeColor = ThemeColors.TextMuted;
            lblPhone.AutoSize = true;
            lblPhone.Margin = new Padding(0, 2, 0, 4);

            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.Font = new Font("Segoe UI", 10F);
            txtCustomerPhone.Dock = DockStyle.Fill;
            txtCustomerPhone.Margin = new Padding(0, 2, 6, 2);
            txtCustomerPhone.PlaceholderText = "Nhập SĐT tích điểm...";
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            txtCustomerPhone.Leave += txtCustomerPhone_Leave;

            btnFindCustomer.Text = "Tìm";
            btnFindCustomer.Dock = DockStyle.Fill;
            btnFindCustomer.Margin = new Padding(0);
            ThemeColors.StyleSecondaryButton(btnFindCustomer);
            btnFindCustomer.Click += btnFindCustomer_Click;

            panelPhoneRow.ColumnCount = 2;
            panelPhoneRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelPhoneRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            panelPhoneRow.RowCount = 1;
            panelPhoneRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelPhoneRow.Controls.Add(txtCustomerPhone, 0, 0);
            panelPhoneRow.Controls.Add(btnFindCustomer, 1, 0);
            panelPhoneRow.Size = new Size(288, 32);
            panelPhoneRow.Margin = new Padding(0, 0, 0, 8);

            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCustomerName.ForeColor = ThemeColors.TextPrimary;
            lblCustomerName.AutoSize = true;
            lblCustomerName.Margin = new Padding(0, 2, 0, 2);

            lblCustomerRank.Name = "lblCustomerRank";
            lblCustomerRank.Text = "Hạng thẻ: - | Điểm: 0";
            lblCustomerRank.ForeColor = ThemeColors.TextMuted;
            lblCustomerRank.AutoSize = true;
            lblCustomerRank.Margin = new Padding(0, 2, 0, 2);

            flowCustomer.Dock = DockStyle.Fill;
            flowCustomer.FlowDirection = FlowDirection.TopDown;
            flowCustomer.WrapContents = false;
            flowCustomer.AutoScroll = true;
            flowCustomer.Padding = new Padding(12, 8, 12, 8);
            flowCustomer.Controls.Add(lblPhone);
            flowCustomer.Controls.Add(panelPhoneRow);
            flowCustomer.Controls.Add(lblCustomerName);
            flowCustomer.Controls.Add(lblCustomerRank);

            grpCustomer.Text = "Thông tin Khách hàng";
            grpCustomer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpCustomer.ForeColor = ThemeColors.TextPrimary;
            grpCustomer.BackColor = Color.White;
            grpCustomer.Controls.Add(flowCustomer);
            grpCustomer.Dock = DockStyle.Top;
            grpCustomer.Height = 162;

            // 
            // grpPayment (DPI-safe FlowLayoutPanel)
            // 
            lblTotalCaption.Text = "TỔNG TIỀN THANH TOÁN:";
            lblTotalCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTotalCaption.ForeColor = ThemeColors.TextMuted;
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Margin = new Padding(0, 4, 0, 2);

            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(185, 28, 28);
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Margin = new Padding(0, 0, 0, 10);

            lblCashCaption.Text = "Tiền khách đưa (đ):";
            lblCashCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCashCaption.ForeColor = ThemeColors.TextMuted;
            lblCashCaption.AutoSize = true;
            lblCashCaption.Margin = new Padding(0, 4, 0, 4);

            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtCashReceived.Size = new Size(288, 30);
            txtCashReceived.Margin = new Padding(0, 0, 0, 10);
            txtCashReceived.PlaceholderText = "0";
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            lblChangeCaption.Text = "Tiền thừa trả khách:";
            lblChangeCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblChangeCaption.ForeColor = ThemeColors.TextMuted;
            lblChangeCaption.AutoSize = true;
            lblChangeCaption.Margin = new Padding(0, 4, 0, 2);

            lblChange.Name = "lblChange";
            lblChange.Text = "0 đ";
            lblChange.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblChange.ForeColor = ThemeColors.TextPrimary;
            lblChange.AutoSize = true;
            lblChange.Margin = new Padding(0, 0, 0, 14);

            btnCheckout.Name = "btnCheckout";
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.Size = new Size(288, 48);
            btnCheckout.Margin = new Padding(0, 2, 0, 8);
            ThemeColors.StylePrimaryButton(btnCheckout);
            btnCheckout.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.Name = "btnClearCart";
            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.Size = new Size(288, 38);
            btnClearCart.Margin = new Padding(0);
            ThemeColors.StyleDangerButton(btnClearCart);
            btnClearCart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClearCart.Click += btnClearCart_Click;

            flowPayment.Dock = DockStyle.Fill;
            flowPayment.FlowDirection = FlowDirection.TopDown;
            flowPayment.WrapContents = false;
            flowPayment.AutoScroll = true;
            flowPayment.Padding = new Padding(12, 10, 12, 10);
            flowPayment.Controls.Add(lblTotalCaption);
            flowPayment.Controls.Add(lblTotalAmount);
            flowPayment.Controls.Add(lblCashCaption);
            flowPayment.Controls.Add(txtCashReceived);
            flowPayment.Controls.Add(lblChangeCaption);
            flowPayment.Controls.Add(lblChange);
            flowPayment.Controls.Add(btnCheckout);
            flowPayment.Controls.Add(btnClearCart);

            grpPayment.Text = "Thanh toán";
            grpPayment.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpPayment.ForeColor = ThemeColors.TextPrimary;
            grpPayment.BackColor = Color.White;
            grpPayment.Controls.Add(flowPayment);
            grpPayment.Dock = DockStyle.Fill;

            // 
            // panelRight
            // 
            panelRight.BackColor = ThemeColors.ContentBg;
            panelRight.Controls.Add(grpPayment);
            panelRight.Controls.Add(grpCustomer);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Margin = new Padding(8, 0, 0, 0);

            // 
            // FormPOS
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeColors.ContentBg;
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
            flowCustomer.ResumeLayout(false);
            flowCustomer.PerformLayout();
            panelPhoneRow.ResumeLayout(false);
            panelPhoneRow.PerformLayout();
            grpPayment.ResumeLayout(false);
            flowPayment.ResumeLayout(false);
            flowPayment.PerformLayout();
            ResumeLayout(false);
        }
    }
}
