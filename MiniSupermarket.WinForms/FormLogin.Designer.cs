using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null!;

        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblUsername = null!;
        private Label lblPassword = null!;
        private RoundedTextBox txtUsername = null!;
        private RoundedTextBox txtPassword = null!;
        private RoundedButton btnLogin = null!;
        private TableLayoutPanel rootLayout = null!;
        private FlowLayoutPanel loginLayout = null!;
        private RoundedPanel loginPanel = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            txtUsername = new RoundedTextBox();
            txtPassword = new RoundedTextBox();
            btnLogin = new RoundedButton();
            rootLayout = new TableLayoutPanel();
            loginPanel = new RoundedPanel();
            loginLayout = new FlowLayoutPanel();

            rootLayout.SuspendLayout();
            loginPanel.SuspendLayout();
            loginLayout.SuspendLayout();
            SuspendLayout();

            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = ThemeColors.TextPrimary;
            lblTitle.Margin = new Padding(0, 4, 0, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 62);
            lblTitle.Text = "🌿 Hệ thống Cửa hàng\nThực phẩm Sạch Organic Farm";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.White;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = ThemeColors.TextMuted;
            lblSubtitle.Margin = new Padding(0, 0, 0, 18);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(400, 24);
            lblSubtitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.BackColor = Color.White;
            lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUsername.ForeColor = ThemeColors.TextMuted;
            lblUsername.Margin = new Padding(0, 4, 0, 4);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Tên đăng nhập";

            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.CornerRadius = 10;
            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.Margin = new Padding(0, 0, 0, 12);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Nhập tên đăng nhập";
            txtUsername.Size = new Size(400, 38);

            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.White;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = ThemeColors.TextMuted;
            lblPassword.Margin = new Padding(0, 4, 0, 4);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Mật khẩu";

            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.CornerRadius = 10;
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Margin = new Padding(0, 0, 0, 22);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Nhập mật khẩu";
            txtPassword.Size = new Size(400, 38);

            // 
            // btnLogin
            // 
            btnLogin.BackColor = ThemeColors.PrimaryGreen;
            btnLogin.CornerRadius = 10;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = ThemeColors.PrimaryGreenHover;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Margin = new Padding(0);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(400, 44);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.UseVisualStyleBackColor = false;

            // 
            // loginLayout
            // 
            loginLayout.AutoSize = true;
            loginLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            loginLayout.BackColor = Color.White;
            loginLayout.Controls.Add(lblTitle);
            loginLayout.Controls.Add(lblSubtitle);
            loginLayout.Controls.Add(lblUsername);
            loginLayout.Controls.Add(txtUsername);
            loginLayout.Controls.Add(lblPassword);
            loginLayout.Controls.Add(txtPassword);
            loginLayout.Controls.Add(btnLogin);
            loginLayout.Dock = DockStyle.Fill;
            loginLayout.FlowDirection = FlowDirection.TopDown;
            loginLayout.Name = "loginLayout";
            loginLayout.WrapContents = false;

            // 
            // loginPanel (Rounded Card)
            // 
            loginPanel.Anchor = AnchorStyles.None;
            loginPanel.BackColor = ThemeColors.ContentBg;
            loginPanel.FillColor = Color.White;
            loginPanel.BorderColor = ThemeColors.Divider;
            loginPanel.CornerRadius = 16;
            loginPanel.Controls.Add(loginLayout);
            loginPanel.Name = "loginPanel";
            loginPanel.Padding = new Padding(32, 26, 32, 28);
            loginPanel.Size = new Size(464, 380);

            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(loginPanel, 0, 0);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Name = "rootLayout";
            rootLayout.RowCount = 1;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // 
            // FormLogin
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeColors.ContentBg;
            ClientSize = new Size(850, 600);
            Controls.Add(rootLayout);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(600, 500);
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Cửa hàng Thực phẩm Sạch Organic Farm - Đăng nhập";

            rootLayout.ResumeLayout(false);
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            loginLayout.ResumeLayout(false);
            loginLayout.PerformLayout();
            ResumeLayout(false);
        }
    }
}
