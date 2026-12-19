namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel layoutMain = null!;
        private Panel panelLeft = null!;
        private RoundedPanel panelBarcodeCard = null!;
        private TableLayoutPanel panelBarcodeTop = null!;
        private Label lblBarcodePrompt = null!;
        private RoundedTextBox txtBarcode = null!;
        private RoundedButton btnAddBarcode = null!;
        private RoundedPanel panelCartCard = null!;
        private DataGridView dgvCart = null!;
        private RoundedPanel panelCartFooterCard = null!;
        private FlowLayoutPanel panelCartFooter = null!;
        private RoundedButton btnRemoveItem = null!;
        private RoundedButton btnIncreaseQty = null!;
        private RoundedButton btnDecreaseQty = null!;

        private Panel panelRight = null!;
        private RoundedPanel cardCustomer = null!;
        private FlowLayoutPanel flowCustomer = null!;
        private Label lblCustomerHeader = null!;
        private Label lblPhone = null!;
        private TableLayoutPanel panelPhoneRow = null!;
        private RoundedTextBox txtCustomerPhone = null!;
        private RoundedButton btnFindCustomer = null!;
        private Label lblCustomerName = null!;
        private Label lblCustomerRank = null!;

        private Panel panelRightSpacer = null!;
        private RoundedPanel cardPayment = null!;
        private FlowLayoutPanel flowPayment = null!;
        private Label lblPaymentHeader = null!;
        private Label lblTotalCaption = null!;
        private Label lblTotalAmount = null!;
        private Label lblCashCaption = null!;
        private RoundedTextBox txtCashReceived = null!;
        private FlowLayoutPanel flowQuickCash = null!;
        private RoundedButton btnCashExact = null!;
        private RoundedButton btnCash50k = null!;
        private RoundedButton btnCash100k = null!;
        private RoundedButton btnCash200k = null!;
        private RoundedButton btnCash500k = null!;
        private Label lblChangeCaption = null!;
        private Label lblChange = null!;
        private RoundedButton btnCheckout = null!;
        private RoundedButton btnClearCart = null!;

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
            panelBarcodeCard = new RoundedPanel();
            panelBarcodeTop = new TableLayoutPanel();
            lblBarcodePrompt = new Label();
            txtBarcode = new RoundedTextBox();
            btnAddBarcode = new RoundedButton();
            panelCartCard = new RoundedPanel();
            dgvCart = new DataGridView();
            panelCartFooterCard = new RoundedPanel();
            panelCartFooter = new FlowLayoutPanel();
            btnRemoveItem = new RoundedButton();
            btnIncreaseQty = new RoundedButton();
            btnDecreaseQty = new RoundedButton();

            panelRight = new Panel();
            cardCustomer = new RoundedPanel();
            flowCustomer = new FlowLayoutPanel();
            lblCustomerHeader = new Label();
            lblPhone = new Label();
            panelPhoneRow = new TableLayoutPanel();
            txtCustomerPhone = new RoundedTextBox();
            btnFindCustomer = new RoundedButton();
            lblCustomerName = new Label();
            lblCustomerRank = new Label();

            panelRightSpacer = new Panel();
            cardPayment = new RoundedPanel();
            flowPayment = new FlowLayoutPanel();
            lblPaymentHeader = new Label();
            lblTotalCaption = new Label();
            lblTotalAmount = new Label();
            lblCashCaption = new Label();
            txtCashReceived = new RoundedTextBox();
            flowQuickCash = new FlowLayoutPanel();
            btnCashExact = new RoundedButton();
            btnCash50k = new RoundedButton();
            btnCash100k = new RoundedButton();
            btnCash200k = new RoundedButton();
            btnCash500k = new RoundedButton();
            lblChangeCaption = new Label();
            lblChange = new Label();
            btnCheckout = new RoundedButton();
            btnClearCart = new RoundedButton();

            layoutMain.SuspendLayout();
            panelLeft.SuspendLayout();
            panelBarcodeCard.SuspendLayout();
            panelBarcodeTop.SuspendLayout();
            panelCartCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            panelCartFooterCard.SuspendLayout();
            panelCartFooter.SuspendLayout();
            panelRight.SuspendLayout();
            cardCustomer.SuspendLayout();
            flowCustomer.SuspendLayout();
            panelPhoneRow.SuspendLayout();
            cardPayment.SuspendLayout();
            flowPayment.SuspendLayout();
            flowQuickCash.SuspendLayout();
            SuspendLayout();

            // 
            // layoutMain (64% Left / 36% Right)
            // 
            layoutMain.BackColor = ThemeColors.ContentBg;
            layoutMain.ColumnCount = 2;
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            layoutMain.RowCount = 1;
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMain.Controls.Add(panelLeft, 0, 0);
            layoutMain.Controls.Add(panelRight, 1, 0);
            layoutMain.Dock = DockStyle.Fill;
            layoutMain.Padding = new Padding(14);
            layoutMain.Name = "layoutMain";

            // 
            // panelBarcodeCard (Rounded 36px search bar)
            // 
            lblBarcodePrompt.Text = "Quét mã vạch:";
            lblBarcodePrompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBarcodePrompt.ForeColor = ThemeColors.TextPrimary;
            lblBarcodePrompt.BackColor = Color.White;
            lblBarcodePrompt.AutoSize = true;
            lblBarcodePrompt.Anchor = AnchorStyles.Left;
            lblBarcodePrompt.Margin = new Padding(4, 0, 10, 0);

            txtBarcode.Name = "txtBarcode";
            txtBarcode.CornerRadius = 10;
            txtBarcode.ShowSearchIcon = true;
            txtBarcode.Font = new Font("Segoe UI", 10F);
            txtBarcode.Dock = DockStyle.Fill;
            txtBarcode.Margin = new Padding(0, 0, 8, 0);
            txtBarcode.PlaceholderText = "Nhập/quét mã vạch rồi nhấn Enter...";
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            btnAddBarcode.Name = "btnAddBarcode";
            btnAddBarcode.Text = "Thêm SP";
            btnAddBarcode.CornerRadius = 10;
            btnAddBarcode.Dock = DockStyle.Fill;
            btnAddBarcode.Margin = new Padding(0);
            ThemeColors.StylePrimaryButton(btnAddBarcode);
            btnAddBarcode.Click += btnAddBarcode_Click;

            panelBarcodeTop.BackColor = Color.White;
            panelBarcodeTop.ColumnCount = 3;
            panelBarcodeTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelBarcodeTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelBarcodeTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
            panelBarcodeTop.RowCount = 1;
            panelBarcodeTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            panelBarcodeTop.Controls.Add(lblBarcodePrompt, 0, 0);
            panelBarcodeTop.Controls.Add(txtBarcode, 1, 0);
            panelBarcodeTop.Controls.Add(btnAddBarcode, 2, 0);
            panelBarcodeTop.Dock = DockStyle.Fill;

            panelBarcodeCard.BackColor = ThemeColors.ContentBg;
            panelBarcodeCard.FillColor = Color.White;
            panelBarcodeCard.BorderColor = ThemeColors.Divider;
            panelBarcodeCard.CornerRadius = 12;
            panelBarcodeCard.Dock = DockStyle.Top;
            panelBarcodeCard.Height = 56;
            panelBarcodeCard.Padding = new Padding(10, 10, 10, 10);
            panelBarcodeCard.Margin = new Padding(0, 0, 0, 10);
            panelBarcodeCard.Controls.Add(panelBarcodeTop);

            // 
            // panelCartFooterCard
            // 
            btnIncreaseQty.Text = "+ Tăng SL";
            btnIncreaseQty.CornerRadius = 9;
            btnIncreaseQty.Size = new Size(102, 36);
            btnIncreaseQty.Margin = new Padding(0, 0, 8, 0);
            ThemeColors.StyleNeutralButton(btnIncreaseQty);
            btnIncreaseQty.Click += btnIncreaseQty_Click;

            btnDecreaseQty.Text = "- Giảm SL";
            btnDecreaseQty.CornerRadius = 9;
            btnDecreaseQty.Size = new Size(102, 36);
            btnDecreaseQty.Margin = new Padding(0, 0, 8, 0);
            ThemeColors.StyleNeutralButton(btnDecreaseQty);
            btnDecreaseQty.Click += btnDecreaseQty_Click;

            btnRemoveItem.Text = "Xóa dòng";
            btnRemoveItem.CornerRadius = 9;
            btnRemoveItem.Size = new Size(102, 36);
            btnRemoveItem.Margin = new Padding(0);
            ThemeColors.StyleDangerButton(btnRemoveItem);
            btnRemoveItem.Click += btnRemoveItem_Click;

            panelCartFooter.BackColor = Color.White;
            panelCartFooter.Controls.Add(btnIncreaseQty);
            panelCartFooter.Controls.Add(btnDecreaseQty);
            panelCartFooter.Controls.Add(btnRemoveItem);
            panelCartFooter.Dock = DockStyle.Fill;
            panelCartFooter.WrapContents = false;

            panelCartFooterCard.BackColor = ThemeColors.ContentBg;
            panelCartFooterCard.FillColor = Color.White;
            panelCartFooterCard.BorderColor = ThemeColors.Divider;
            panelCartFooterCard.CornerRadius = 12;
            panelCartFooterCard.Dock = DockStyle.Bottom;
            panelCartFooterCard.Height = 54;
            panelCartFooterCard.Padding = new Padding(10, 9, 10, 9);
            panelCartFooterCard.Controls.Add(panelCartFooter);

            // 
            // panelCartCard
            // 
            dgvCart.Name = "dgvCart";
            dgvCart.Dock = DockStyle.Fill;
            ThemeColors.StyleDataGridView(dgvCart);

            panelCartCard.BackColor = ThemeColors.ContentBg;
            panelCartCard.FillColor = Color.White;
            panelCartCard.BorderColor = ThemeColors.Divider;
            panelCartCard.CornerRadius = 12;
            panelCartCard.Dock = DockStyle.Fill;
            panelCartCard.Padding = new Padding(6);
            panelCartCard.Controls.Add(dgvCart);

            var leftSpacerTop = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = ThemeColors.ContentBg };
            var leftSpacerBot = new Panel { Dock = DockStyle.Bottom, Height = 10, BackColor = ThemeColors.ContentBg };

            // 
            // panelLeft
            // 
            panelLeft.BackColor = ThemeColors.ContentBg;
            panelLeft.Controls.Add(panelCartCard);
            panelLeft.Controls.Add(leftSpacerTop);
            panelLeft.Controls.Add(leftSpacerBot);
            panelLeft.Controls.Add(panelCartFooterCard);
            panelLeft.Controls.Add(panelBarcodeCard);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Margin = new Padding(0, 0, 10, 0);

            // 
            // cardCustomer (Rounded Card)
            // 
            lblCustomerHeader.Text = "THÔNG TIN KHÁCH HÀNG";
            lblCustomerHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCustomerHeader.ForeColor = ThemeColors.TextPrimary;
            lblCustomerHeader.BackColor = Color.White;
            lblCustomerHeader.AutoSize = true;
            lblCustomerHeader.Margin = new Padding(0, 0, 0, 8);

            lblPhone.Text = "SĐT khách hàng thành viên";
            lblPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPhone.ForeColor = ThemeColors.TextMuted;
            lblPhone.BackColor = Color.White;
            lblPhone.AutoSize = true;
            lblPhone.Margin = new Padding(0, 0, 0, 4);

            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.CornerRadius = 9;
            txtCustomerPhone.Font = new Font("Segoe UI", 9.5F);
            txtCustomerPhone.Dock = DockStyle.Fill;
            txtCustomerPhone.Margin = new Padding(0, 0, 6, 0);
            txtCustomerPhone.PlaceholderText = "Nhập SĐT tích điểm...";
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            txtCustomerPhone.Leave += txtCustomerPhone_Leave;

            btnFindCustomer.Text = "Tìm";
            btnFindCustomer.CornerRadius = 9;
            btnFindCustomer.Dock = DockStyle.Fill;
            btnFindCustomer.Margin = new Padding(0);
            ThemeColors.StyleSecondaryButton(btnFindCustomer);
            btnFindCustomer.Click += btnFindCustomer_Click;

            panelPhoneRow.BackColor = Color.White;
            panelPhoneRow.ColumnCount = 2;
            panelPhoneRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelPhoneRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
            panelPhoneRow.RowCount = 1;
            panelPhoneRow.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            panelPhoneRow.Controls.Add(txtCustomerPhone, 0, 0);
            panelPhoneRow.Controls.Add(btnFindCustomer, 1, 0);
            panelPhoneRow.Size = new Size(276, 36);
            panelPhoneRow.Margin = new Padding(0, 0, 0, 8);

            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCustomerName.ForeColor = ThemeColors.TextPrimary;
            lblCustomerName.BackColor = Color.White;
            lblCustomerName.AutoSize = true;
            lblCustomerName.Margin = new Padding(0, 2, 0, 2);

            lblCustomerRank.Name = "lblCustomerRank";
            lblCustomerRank.Text = "Hạng thẻ: - | Điểm: 0";
            lblCustomerRank.ForeColor = ThemeColors.TextMuted;
            lblCustomerRank.BackColor = Color.White;
            lblCustomerRank.AutoSize = true;
            lblCustomerRank.Margin = new Padding(0, 2, 0, 2);

            flowCustomer.BackColor = Color.White;
            flowCustomer.Dock = DockStyle.Fill;
            flowCustomer.FlowDirection = FlowDirection.TopDown;
            flowCustomer.WrapContents = false;
            flowCustomer.AutoScroll = true;
            flowCustomer.Padding = new Padding(14, 12, 14, 12);
            flowCustomer.Controls.Add(lblCustomerHeader);
            flowCustomer.Controls.Add(lblPhone);
            flowCustomer.Controls.Add(panelPhoneRow);
            flowCustomer.Controls.Add(lblCustomerName);
            flowCustomer.Controls.Add(lblCustomerRank);

            cardCustomer.BackColor = ThemeColors.ContentBg;
            cardCustomer.FillColor = Color.White;
            cardCustomer.BorderColor = ThemeColors.Divider;
            cardCustomer.CornerRadius = 12;
            cardCustomer.Controls.Add(flowCustomer);
            cardCustomer.Dock = DockStyle.Top;
            cardCustomer.Height = 166;
            cardCustomer.Padding = new Padding(4);

            panelRightSpacer.BackColor = ThemeColors.ContentBg;
            panelRightSpacer.Dock = DockStyle.Top;
            panelRightSpacer.Height = 10;

            // 
            // cardPayment (Rounded Card with Quick Cash Denominations)
            // 
            lblPaymentHeader.Text = "THANH TOÁN";
            lblPaymentHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPaymentHeader.ForeColor = ThemeColors.TextPrimary;
            lblPaymentHeader.BackColor = Color.White;
            lblPaymentHeader.AutoSize = true;
            lblPaymentHeader.Margin = new Padding(0, 0, 0, 6);

            lblTotalCaption.Text = "TỔNG TIỀN THANH TOÁN:";
            lblTotalCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalCaption.ForeColor = ThemeColors.TextMuted;
            lblTotalCaption.BackColor = Color.White;
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Margin = new Padding(0, 2, 0, 2);

            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(185, 28, 28);
            lblTotalAmount.BackColor = Color.White;
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Margin = new Padding(0, 0, 0, 8);

            lblCashCaption.Text = "Tiền khách đưa (đ):";
            lblCashCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCashCaption.ForeColor = ThemeColors.TextMuted;
            lblCashCaption.BackColor = Color.White;
            lblCashCaption.AutoSize = true;
            lblCashCaption.Margin = new Padding(0, 2, 0, 4);

            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.CornerRadius = 9;
            txtCashReceived.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            txtCashReceived.Size = new Size(276, 38);
            txtCashReceived.Margin = new Padding(0, 0, 0, 8);
            txtCashReceived.PlaceholderText = "0";
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            // Quick cash denomination buttons (balanced 2-row grid aligned flush to 276px)
            ConfigureQuickCashButton(btnCashExact, "btnCashExact", "Đúng tiền", 88, new Padding(0, 0, 6, 6), btnCashExact_Click);
            ConfigureQuickCashButton(btnCash50k, "btnCash50k", "50.000", 88, new Padding(0, 0, 6, 6), btnCash50k_Click);
            ConfigureQuickCashButton(btnCash100k, "btnCash100k", "100.000", 88, new Padding(0, 0, 0, 6), btnCash100k_Click);
            ConfigureQuickCashButton(btnCash200k, "btnCash200k", "200.000", 135, new Padding(0, 0, 6, 0), btnCash200k_Click);
            ConfigureQuickCashButton(btnCash500k, "btnCash500k", "500.000", 135, new Padding(0, 0, 0, 0), btnCash500k_Click);

            flowQuickCash.BackColor = Color.White;
            flowQuickCash.FlowDirection = FlowDirection.LeftToRight;
            flowQuickCash.WrapContents = true;
            flowQuickCash.AutoSize = true;
            flowQuickCash.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowQuickCash.MaximumSize = new Size(278, 0);
            flowQuickCash.Width = 278;
            flowQuickCash.Margin = new Padding(0, 0, 0, 8);
            flowQuickCash.Controls.Add(btnCashExact);
            flowQuickCash.Controls.Add(btnCash50k);
            flowQuickCash.Controls.Add(btnCash100k);
            flowQuickCash.Controls.Add(btnCash200k);
            flowQuickCash.Controls.Add(btnCash500k);

            lblChangeCaption.Text = "Tiền thừa trả khách:";
            lblChangeCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblChangeCaption.ForeColor = ThemeColors.TextMuted;
            lblChangeCaption.BackColor = Color.White;
            lblChangeCaption.AutoSize = true;
            lblChangeCaption.Margin = new Padding(0, 2, 0, 2);

            lblChange.Name = "lblChange";
            lblChange.Text = "0 đ";
            lblChange.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblChange.ForeColor = ThemeColors.TextPrimary;
            lblChange.BackColor = Color.White;
            lblChange.AutoSize = true;
            lblChange.Margin = new Padding(0, 0, 0, 12);

            btnCheckout.Name = "btnCheckout";
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.CornerRadius = 10;
            btnCheckout.Size = new Size(276, 44);
            btnCheckout.Margin = new Padding(0, 0, 0, 8);
            ThemeColors.StylePrimaryButton(btnCheckout);
            btnCheckout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.Name = "btnClearCart";
            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.CornerRadius = 10;
            btnClearCart.Size = new Size(276, 36);
            btnClearCart.Margin = new Padding(0);
            ThemeColors.StyleDangerButton(btnClearCart);
            btnClearCart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClearCart.Click += btnClearCart_Click;

            flowPayment.BackColor = Color.White;
            flowPayment.Dock = DockStyle.Fill;
            flowPayment.FlowDirection = FlowDirection.TopDown;
            flowPayment.WrapContents = false;
            flowPayment.AutoScroll = true;
            flowPayment.Padding = new Padding(14, 12, 14, 12);
            flowPayment.Controls.Add(lblPaymentHeader);
            flowPayment.Controls.Add(lblTotalCaption);
            flowPayment.Controls.Add(lblTotalAmount);
            flowPayment.Controls.Add(lblCashCaption);
            flowPayment.Controls.Add(txtCashReceived);
            flowPayment.Controls.Add(flowQuickCash);
            flowPayment.Controls.Add(lblChangeCaption);
            flowPayment.Controls.Add(lblChange);
            flowPayment.Controls.Add(btnCheckout);
            flowPayment.Controls.Add(btnClearCart);

            cardPayment.BackColor = ThemeColors.ContentBg;
            cardPayment.FillColor = Color.White;
            cardPayment.BorderColor = ThemeColors.Divider;
            cardPayment.CornerRadius = 12;
            cardPayment.Controls.Add(flowPayment);
            cardPayment.Dock = DockStyle.Fill;
            cardPayment.Padding = new Padding(4);

            // 
            // panelRight
            // 
            panelRight.BackColor = ThemeColors.ContentBg;
            panelRight.Controls.Add(cardPayment);
            panelRight.Controls.Add(panelRightSpacer);
            panelRight.Controls.Add(cardCustomer);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Margin = new Padding(4, 0, 0, 0);

            // 
            // FormPOS
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeColors.ContentBg;
            ClientSize = new Size(1050, 660);
            Controls.Add(layoutMain);
            Font = new Font("Segoe UI", 9.5F);
            KeyPreview = true;
            Name = "FormPOS";
            Text = "Bán hàng tại Quầy POS";
            KeyDown += FormPOS_KeyDown;
            Load += FormPOS_Load;

            layoutMain.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            panelBarcodeCard.ResumeLayout(false);
            panelBarcodeTop.ResumeLayout(false);
            panelBarcodeTop.PerformLayout();
            panelCartCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            panelCartFooterCard.ResumeLayout(false);
            panelCartFooter.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            cardCustomer.ResumeLayout(false);
            flowCustomer.ResumeLayout(false);
            flowCustomer.PerformLayout();
            panelPhoneRow.ResumeLayout(false);
            cardPayment.ResumeLayout(false);
            flowPayment.ResumeLayout(false);
            flowPayment.PerformLayout();
            flowQuickCash.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigureQuickCashButton(
            RoundedButton btn,
            string name,
            string text,
            int width,
            Padding margin,
            EventHandler clickHandler)
        {
            btn.Name = name;
            btn.Text = text;
            btn.CornerRadius = 9;
            btn.Size = new Size(width, 32);
            btn.Margin = margin;
            ThemeColors.StyleNeutralButton(btn);
            btn.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn.Click += clickHandler;
        }
    }
}
