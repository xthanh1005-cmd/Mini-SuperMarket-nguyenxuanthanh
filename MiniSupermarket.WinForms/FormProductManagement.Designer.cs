namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblKeyword;
        private Label lblFilterCategory;
        private Label lblProductId;
        private Label lblBarcode;
        private Label lblProductName;
        private Label lblCategory;
        private Label lblPrice;
        private Label lblStockQuantity;

        private GroupBox grpSearch;
        private GroupBox grpInformation;

        private DataGridView dgvProducts;

        private TextBox txtProductId;
        private TextBox txtBarcode;
        private TextBox txtProductName;
        private TextBox txtPrice;
        private TextBox txtStockQuantity;
        private TextBox txtKeyword;

        private ComboBox cboFilterCategory;
        private ComboBox cboCategory;

        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblKeyword = new Label();
            lblFilterCategory = new Label();

            lblProductId = new Label();
            lblBarcode = new Label();
            lblProductName = new Label();
            lblCategory = new Label();
            lblPrice = new Label();
            lblStockQuantity = new Label();

            grpSearch = new GroupBox();
            grpInformation = new GroupBox();

            dgvProducts = new DataGridView();

            txtProductId = new TextBox();
            txtBarcode = new TextBox();
            txtProductName = new TextBox();
            txtPrice = new TextBox();
            txtStockQuantity = new TextBox();
            txtKeyword = new TextBox();

            cboFilterCategory = new ComboBox();
            cboCategory = new ComboBox();

            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            grpSearch.SuspendLayout();
            grpInformation.SuspendLayout();
            SuspendLayout();

            // FORM
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 620);
            MinimumSize = new Size(0, 0);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý sản phẩm";
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.White;

            // TITLE
            lblTitle.Text = "QUẢN LÝ SẢN PHẨM";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(25, 18);
            lblTitle.Size = new Size(500, 35);

            // SEARCH GROUP
            grpSearch.Text = "Tìm kiếm & lọc sản phẩm";
            grpSearch.Location = new Point(25, 65);
            grpSearch.Size = new Size(950, 85);
            grpSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblKeyword.Text = "Từ khóa:";
            lblKeyword.Location = new Point(20, 38);
            lblKeyword.AutoSize = true;

            txtKeyword.Location = new Point(90, 33);
            txtKeyword.Size = new Size(270, 25);
            txtKeyword.Name = "txtKeyword";

            lblFilterCategory.Text = "Nhóm hàng:";
            lblFilterCategory.Location = new Point(375, 38);
            lblFilterCategory.AutoSize = true;

            cboFilterCategory.Location = new Point(460, 33);
            cboFilterCategory.Size = new Size(230, 25);
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.SelectedIndexChanged += cboFilterCategory_SelectedIndexChanged;

            btnSearch.Text = "Tìm kiếm";
            btnSearch.Location = new Point(710, 30);
            btnSearch.Size = new Size(100, 32);
            btnSearch.Click += btnSearch_Click;

            btnLoad.Text = "Tải lại";
            btnLoad.Location = new Point(825, 30);
            btnLoad.Size = new Size(100, 32);
            btnLoad.Click += btnLoad_Click;

            grpSearch.Controls.Add(lblKeyword);
            grpSearch.Controls.Add(txtKeyword);
            grpSearch.Controls.Add(lblFilterCategory);
            grpSearch.Controls.Add(cboFilterCategory);
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Controls.Add(btnLoad);

            // INFORMATION GROUP
            grpInformation.Text = "Thông tin sản phẩm";
            grpInformation.Location = new Point(25, 160);
            grpInformation.Size = new Size(950, 220);
            grpInformation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // PRODUCT ID
            lblProductId.Text = "Mã sản phẩm:";
            lblProductId.Location = new Point(25, 40);
            lblProductId.AutoSize = true;

            txtProductId.Location = new Point(155, 35);
            txtProductId.Size = new Size(290, 25);
            txtProductId.ReadOnly = true;

            // BARCODE
            lblBarcode.Text = "Mã vạch:";
            lblBarcode.Location = new Point(25, 88);
            lblBarcode.AutoSize = true;

            txtBarcode.Location = new Point(155, 83);
            txtBarcode.Size = new Size(290, 25);

            // PRODUCT NAME
            lblProductName.Text = "Tên sản phẩm:";
            lblProductName.Location = new Point(25, 136);
            lblProductName.AutoSize = true;

            txtProductName.Location = new Point(155, 131);
            txtProductName.Size = new Size(290, 25);

            // CATEGORY
            lblCategory.Text = "Nhóm hàng:";
            lblCategory.Location = new Point(490, 40);
            lblCategory.AutoSize = true;

            cboCategory.Location = new Point(625, 35);
            cboCategory.Size = new Size(290, 25);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            // PRICE
            lblPrice.Text = "Giá bán:";
            lblPrice.Location = new Point(490, 88);
            lblPrice.AutoSize = true;

            txtPrice.Location = new Point(625, 83);
            txtPrice.Size = new Size(290, 25);
            txtPrice.Text = "0";

            // STOCK QUANTITY
            lblStockQuantity.Text = "Tồn kho:";
            lblStockQuantity.Location = new Point(490, 136);
            lblStockQuantity.AutoSize = true;

            txtStockQuantity.Location = new Point(625, 131);
            txtStockQuantity.Size = new Size(290, 25);
            txtStockQuantity.Text = "0";

            grpInformation.Controls.Add(lblProductId);
            grpInformation.Controls.Add(txtProductId);

            grpInformation.Controls.Add(lblBarcode);
            grpInformation.Controls.Add(txtBarcode);

            grpInformation.Controls.Add(lblProductName);
            grpInformation.Controls.Add(txtProductName);

            grpInformation.Controls.Add(lblCategory);
            grpInformation.Controls.Add(cboCategory);

            grpInformation.Controls.Add(lblPrice);
            grpInformation.Controls.Add(txtPrice);

            grpInformation.Controls.Add(lblStockQuantity);
            grpInformation.Controls.Add(txtStockQuantity);

            // BUTTONS
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(180, 400);
            btnAdd.Size = new Size(130, 38);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Text = "Sửa";
            btnUpdate.Location = new Point(350, 400);
            btnUpdate.Size = new Size(130, 38);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(520, 400);
            btnDelete.Size = new Size(130, 38);
            btnDelete.Click += btnDelete_Click;

            // DATAGRIDVIEW
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Location = new Point(25, 455);
            dgvProducts.Size = new Size(950, 145);

            dgvProducts.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.FixedSingle;
            dgvProducts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.RowHeadersVisible = false;

            dgvProducts.ColumnHeadersHeight = 35;
            dgvProducts.RowTemplate.Height = 30;

            dgvProducts.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvProducts.CellClick += dgvProducts_CellClick;

            // ADD CONTROLS TO FORM
            Controls.Add(lblTitle);
            Controls.Add(grpSearch);
            Controls.Add(grpInformation);

            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);

            Controls.Add(dgvProducts);

            // FORM LOAD
            Load += FormProductManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            grpInformation.ResumeLayout(false);
            grpInformation.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
