using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    /// <summary>
    /// Bảng màu xanh lá nhạt chủ đề Thực phẩm Sạch Organic Farm & hàm tạo style dùng chung
    /// </summary>
    public static class ThemeColors
    {
        public static readonly Color SidebarBg = Color.FromArgb(221, 240, 228);        // #DDF0E4
        public static readonly Color SidebarFooterBg = Color.FromArgb(204, 232, 215);  // #CCE8D7
        public static readonly Color SidebarBorder = Color.FromArgb(182, 220, 197);    // #B6DCC5
        public static readonly Color SidebarText = Color.FromArgb(27, 67, 50);         // #1B4332
        public static readonly Color SidebarHoverBg = Color.FromArgb(196, 228, 208);   // #C4E4D0
        public static readonly Color SidebarActiveBg = Color.FromArgb(82, 183, 136);   // #52B788
        public static readonly Color SidebarActiveText = Color.White;

        public static readonly Color ContentBg = Color.FromArgb(244, 250, 246);        // #F4FAF6
        public static readonly Color CrudPanelBg = Color.FromArgb(248, 252, 249);      // #F8FCF9
        public static readonly Color HeaderBg = Color.White;
        public static readonly Color Divider = Color.FromArgb(207, 232, 217);          // #CFE8D9

        public static readonly Color PrimaryGreen = Color.FromArgb(64, 145, 108);      // #40916C
        public static readonly Color PrimaryGreenHover = Color.FromArgb(45, 106, 79);  // #2D6A4F
        public static readonly Color SecondaryGreen = Color.FromArgb(82, 183, 136);    // #52B788
        public static readonly Color SecondaryGreenHover = Color.FromArgb(64, 145, 108);
        public static readonly Color SoftGreen = Color.FromArgb(116, 198, 157);        // #74C69D

        public static readonly Color DangerSoftBg = Color.FromArgb(254, 226, 226);     // #FEE2E2
        public static readonly Color DangerBorder = Color.FromArgb(248, 180, 180);     // #F8B4B4
        public static readonly Color DangerText = Color.FromArgb(185, 28, 28);         // #B91C1C
        public static readonly Color DangerHoverBg = Color.FromArgb(252, 202, 202);

        public static readonly Color NeutralBg = Color.White;
        public static readonly Color NeutralBorder = Color.FromArgb(183, 228, 199);    // #B7E4C7
        public static readonly Color NeutralHoverBg = Color.FromArgb(230, 244, 235);

        public static readonly Color InputBorder = Color.FromArgb(199, 229, 211);      // #C7E5D3
        public static readonly Color InputFocusBorder = Color.FromArgb(64, 145, 108);  // #40916C
        public static readonly Color InputReadOnlyBg = Color.FromArgb(238, 245, 240);  // #EEF5F0

        public static readonly Color GridHeaderBg = Color.FromArgb(82, 183, 136);      // #52B788
        public static readonly Color GridHeaderText = Color.White;
        public static readonly Color GridAltRowBg = Color.FromArgb(237, 247, 241);     // #EDF7F1
        public static readonly Color GridSelectionBg = Color.FromArgb(183, 228, 199);  // #B7E4C7
        public static readonly Color GridSelectionText = Color.FromArgb(27, 67, 50);   // #1B4332
        public static readonly Color GridLineColor = Color.FromArgb(216, 235, 223);

        public static readonly Color TextPrimary = Color.FromArgb(27, 67, 50);         // #1B4332
        public static readonly Color TextMuted = Color.FromArgb(82, 121, 104);         // #527968

        public static void StylePrimaryButton(Button btn)
        {
            btn.BackColor = PrimaryGreen;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = PrimaryGreenHover;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleSecondaryButton(Button btn)
        {
            btn.BackColor = SecondaryGreen;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = SecondaryGreenHover;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleDangerButton(Button btn)
        {
            btn.BackColor = DangerSoftBg;
            btn.ForeColor = DangerText;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = DangerBorder;
            btn.FlatAppearance.MouseOverBackColor = DangerHoverBg;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleNeutralButton(Button btn)
        {
            btn.BackColor = NeutralBg;
            btn.ForeColor = TextPrimary;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = NeutralBorder;
            btn.FlatAppearance.MouseOverBackColor = NeutralHoverBg;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = GridLineColor;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = GridHeaderText;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = GridHeaderText;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.RowTemplate.Height = 32;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = GridSelectionBg;
            dgv.DefaultCellStyle.SelectionForeColor = GridSelectionText;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAltRowBg;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = GridSelectionBg;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = GridSelectionText;
        }
    }
}
