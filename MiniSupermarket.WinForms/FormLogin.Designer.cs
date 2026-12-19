using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle, lblSubtitle, lblUsername, lblPassword;
        private TextBox txtUsername, txtPassword;
        private Button btnLogin;
        private TableLayoutPanel rootLayout, loginLayout;
        private Panel loginPanel;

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
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            rootLayout = new TableLayoutPanel();
            loginPanel = new Panel();
            loginLayout = new TableLayoutPanel();
            rootLayout.SuspendLayout();
            loginPanel.SuspendLayout();
            loginLayout.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = ThemeColors.TextPrimary;
            lblTitle.Location = new Point(3, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(442, 70);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🌿 Hệ thống Cửa hàng\nThực phẩm Sạch Organic Farm";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(3, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(442, 38);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUsername
            // 
            lblUsername.Dock = DockStyle.Bottom;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.Location = new Point(3, 122);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(442, 24);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Tên đăng nhập";
            // 
            // lblPassword
            // 
            lblPassword.Dock = DockStyle.Bottom;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.Location = new Point(3, 198);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(442, 24);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Mật khẩu";
            // 
            // txtUsername
            // 
            txtUsername.Dock = DockStyle.Top;
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(0, 150);
            txtUsername.Margin = new Padding(0, 4, 0, 8);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Nhập tên đăng nhập";
            txtUsername.Size = new Size(448, 32);
            txtUsername.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.Dock = DockStyle.Top;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(0, 226);
            txtPassword.Margin = new Padding(0, 4, 0, 8);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Nhập mật khẩu";
            txtPassword.Size = new Size(448, 32);
            txtPassword.TabIndex = 5;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = ThemeColors.PrimaryGreen;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Dock = DockStyle.Bottom;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = ThemeColors.PrimaryGreenHover;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(28, 306);
            btnLogin.Margin = new Padding(0, 10, 0, 0);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(448, 44);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 3;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            rootLayout.Controls.Add(loginPanel, 1, 1);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Location = new Point(0, 0);
            rootLayout.Name = "rootLayout";
            rootLayout.RowCount = 3;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 18F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 64F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 18F));
            rootLayout.Size = new Size(850, 600);
            rootLayout.TabIndex = 0;
            // 
            // loginPanel (Dock order: Fill -> Bottom)
            // 
            loginPanel.BackColor = Color.White;
            loginPanel.Controls.Add(loginLayout);
            loginPanel.Controls.Add(btnLogin);
            loginPanel.Dock = DockStyle.Fill;
            loginPanel.Location = new Point(173, 111);
            loginPanel.Name = "loginPanel";
            loginPanel.Padding = new Padding(28);
            loginPanel.Size = new Size(504, 378);
            loginPanel.TabIndex = 0;
            // 
            // loginLayout
            // 
            loginLayout.ColumnCount = 1;
            loginLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            loginLayout.Controls.Add(lblTitle, 0, 0);
            loginLayout.Controls.Add(lblSubtitle, 0, 1);
            loginLayout.Controls.Add(lblUsername, 0, 2);
            loginLayout.Controls.Add(txtUsername, 0, 3);
            loginLayout.Controls.Add(lblPassword, 0, 4);
            loginLayout.Controls.Add(txtPassword, 0, 5);
            loginLayout.Dock = DockStyle.Fill;
            loginLayout.Location = new Point(28, 28);
            loginLayout.Name = "loginLayout";
            loginLayout.RowCount = 6;
            loginLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 22F));
            loginLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            loginLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            loginLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            loginLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            loginLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            loginLayout.Size = new Size(448, 322);
            loginLayout.TabIndex = 1;
            // 
            // FormLogin
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ThemeColors.ContentBg;
            ClientSize = new Size(850, 600);
            Controls.Add(rootLayout);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(600, 500);
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Cửa hàng Thực phẩm Sạch Organic Farm - Đăng nhập";
            rootLayout.ResumeLayout(false);
            loginPanel.ResumeLayout(false);
            loginLayout.ResumeLayout(false);
            loginLayout.PerformLayout();
            ResumeLayout(false);
        }
    }
}