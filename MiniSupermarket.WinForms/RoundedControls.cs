using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    internal static class GraphicsPathHelper
    {
        public static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            float maxRadius = Math.Min(bounds.Width, bounds.Height) / 2f;
            float r = Math.Max(0f, Math.Min(radius, maxRadius));

            if (r <= 0.1f)
            {
                path.AddRectangle(bounds);
                return path;
            }

            float d = r * 2f;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Panel bo góc mềm mại, chống răng cưa GDI+
    /// </summary>
    public class RoundedPanel : Panel
    {
        private int _cornerRadius = 12;
        private Color _fillColor = Color.White;
        private Color _borderColor = Color.Transparent;
        private float _borderThickness = 1f;

        public RoundedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color FillColor
        {
            get => _fillColor;
            set { _fillColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float BorderThickness
        {
            get => _borderThickness;
            set { _borderThickness = Math.Max(0f, value); Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Paint parent background first so corners blend seamlessly
            Color parentBg = Parent?.BackColor ?? ThemeColors.ContentBg;
            e.Graphics.Clear(parentBg);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float inset = _borderThickness > 0 && _borderColor.A > 0 ? _borderThickness / 2f + 0.5f : 0.5f;
            var rect = new RectangleF(inset, inset, Width - inset * 2f - 0.5f, Height - inset * 2f - 0.5f);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using var path = GraphicsPathHelper.CreateRoundedRect(rect, _cornerRadius);
            using (var brush = new SolidBrush(_fillColor))
            {
                e.Graphics.FillPath(brush, path);
            }

            if (_borderThickness > 0 && _borderColor.A > 0)
            {
                using var pen = new Pen(_borderColor, _borderThickness);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    /// <summary>
    /// Nút bấm bo góc mịn, không viền focus nét đứt mặc định của Windows
    /// </summary>
    public class RoundedButton : Button
    {
        private int _cornerRadius = 10;
        private bool _isHovered;
        private bool _isPressed;

        public RoundedButton()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        protected override bool ShowFocusCues => false;

        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovered = false;
            _isPressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            _isPressed = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _isPressed = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color parentBg = Parent?.BackColor ?? ThemeColors.ContentBg;
            g.Clear(parentBg);

            Color fillColor = BackColor;
            if (!Enabled)
            {
                fillColor = ControlPaint.Light(BackColor, 0.35f);
            }
            else if (_isPressed)
            {
                Color hover = FlatAppearance.MouseOverBackColor.IsEmpty
                    ? ControlPaint.Dark(BackColor, 0.08f)
                    : FlatAppearance.MouseOverBackColor;
                fillColor = ControlPaint.Dark(hover, 0.06f);
            }
            else if (_isHovered)
            {
                fillColor = FlatAppearance.MouseOverBackColor.IsEmpty
                    ? ControlPaint.Light(BackColor, 0.08f)
                    : FlatAppearance.MouseOverBackColor;
            }

            float borderSize = FlatAppearance.BorderSize;
            float inset = borderSize > 0 ? borderSize / 2f + 0.5f : 0.5f;
            var rect = new RectangleF(inset, inset, Width - inset * 2f - 0.5f, Height - inset * 2f - 0.5f);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using var path = GraphicsPathHelper.CreateRoundedRect(rect, _cornerRadius);
            using (var brush = new SolidBrush(fillColor))
            {
                g.FillPath(brush, path);
            }

            if (borderSize > 0)
            {
                Color borderColor = FlatAppearance.BorderColor.IsEmpty
                    ? ThemeColors.NeutralBorder
                    : FlatAppearance.BorderColor;
                using var pen = new Pen(borderColor, borderSize);
                g.DrawPath(pen, path);
            }

            var textRect = new Rectangle(
                Padding.Left,
                Padding.Top,
                Math.Max(0, Width - Padding.Horizontal),
                Math.Max(0, Height - Padding.Vertical));

            TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            switch (TextAlign)
            {
                case ContentAlignment.MiddleLeft:
                    flags |= TextFormatFlags.Left | TextFormatFlags.VerticalCenter;
                    break;
                case ContentAlignment.MiddleRight:
                    flags |= TextFormatFlags.Right | TextFormatFlags.VerticalCenter;
                    break;
                case ContentAlignment.TopCenter:
                    flags |= TextFormatFlags.HorizontalCenter | TextFormatFlags.Top;
                    break;
                case ContentAlignment.BottomCenter:
                    flags |= TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom;
                    break;
                default:
                    flags |= TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
                    break;
            }

            Color textColor = Enabled ? ForeColor : Color.FromArgb(145, 165, 155);
            TextRenderer.DrawText(g, Text, Font, textRect, textColor, flags);
        }
    }

    /// <summary>
    /// Ô nhập liệu bo góc chuẩn cao 36px (hỗ trợ Multiline & biểu tượng kính lúp)
    /// </summary>
    public class RoundedTextBox : UserControl
    {
        private readonly TextBox _inner;
        private int _cornerRadius = 9;
        private Color _borderColor = ThemeColors.InputBorder;
        private Color _focusBorderColor = ThemeColors.InputFocusBorder;
        private bool _showSearchIcon;
        private bool _isFocused;

        public new event EventHandler? TextChanged;
        public new event KeyEventHandler? KeyDown;
        public new event EventHandler? Leave;

        public RoundedTextBox()
        {
            _inner = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = ThemeColors.TextPrimary,
                Font = new Font("Segoe UI", 9.5F)
            };

            _inner.TextChanged += (s, e) => TextChanged?.Invoke(this, e);
            _inner.KeyDown += (s, e) => KeyDown?.Invoke(this, e);
            _inner.Enter += (s, e) => { _isFocused = true; Invalidate(); };
            _inner.Leave += (s, e) =>
            {
                _isFocused = false;
                Invalidate();
                Leave?.Invoke(this, e);
            };

            DoubleBuffered = true;
            ResizeRedraw = true;
            AutoScaleMode = AutoScaleMode.None;
            Size = new Size(246, 36);
            BackColor = Color.White;
            Cursor = Cursors.IBeam;
            Controls.Add(_inner);

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            UpdateInnerLayout();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color FocusBorderColor
        {
            get => _focusBorderColor;
            set { _focusBorderColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowSearchIcon
        {
            get => _showSearchIcon;
            set { _showSearchIcon = value; UpdateInnerLayout(); Invalidate(); }
        }

        [System.Diagnostics.CodeAnalysis.AllowNull]
        public override string Text
        {
            get => _inner.Text;
            set => _inner.Text = value ?? string.Empty;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PlaceholderText
        {
            get => _inner.PlaceholderText;
            set => _inner.PlaceholderText = value ?? string.Empty;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ReadOnly
        {
            get => _inner.ReadOnly;
            set
            {
                _inner.ReadOnly = value;
                SyncBackground();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public char PasswordChar
        {
            get => _inner.PasswordChar;
            set => _inner.PasswordChar = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseSystemPasswordChar
        {
            get => _inner.UseSystemPasswordChar;
            set => _inner.UseSystemPasswordChar = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Multiline
        {
            get => _inner.Multiline;
            set { _inner.Multiline = value; UpdateInnerLayout(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ScrollBars ScrollBars
        {
            get => _inner.ScrollBars;
            set => _inner.ScrollBars = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionStart
        {
            get => _inner.SelectionStart;
            set => _inner.SelectionStart = value;
        }

        public void Clear() => _inner.Clear();
        public void SelectAll() => _inner.SelectAll();
        public new bool Focus() => _inner.Focus();

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (_inner != null)
            {
                _inner.Font = Font;
                UpdateInnerLayout();
            }
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            base.OnForeColorChanged(e);
            if (_inner != null) _inner.ForeColor = ForeColor;
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _inner.Enabled = Enabled;
            SyncBackground();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateInnerLayout();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _inner.Focus();
        }

        private void SyncBackground()
        {
            Color bg = (!Enabled || _inner.ReadOnly) ? ThemeColors.InputReadOnlyBg : Color.White;
            _inner.BackColor = bg;
            Invalidate();
        }

        private void UpdateInnerLayout()
        {
            if (_inner == null) return;
            int leftPad = _showSearchIcon ? 32 : 11;
            int rightPad = 10;

            if (_inner.Multiline)
            {
                _inner.Location = new Point(leftPad, 8);
                _inner.Size = new Size(Math.Max(10, Width - leftPad - rightPad), Math.Max(16, Height - 16));
            }
            else
            {
                int textHeight = _inner.PreferredHeight;
                int y = Math.Max(4, (Height - textHeight) / 2);
                _inner.Location = new Point(leftPad, y);
                _inner.Width = Math.Max(10, Width - leftPad - rightPad);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color parentBg = Parent?.BackColor ?? ThemeColors.ContentBg;
            e.Graphics.Clear(parentBg);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color bg = (!Enabled || _inner.ReadOnly) ? ThemeColors.InputReadOnlyBg : Color.White;
            bool highlight = _isFocused && !_inner.ReadOnly && Enabled;
            Color border = highlight ? _focusBorderColor : _borderColor;
            float borderWidth = highlight ? 1.6f : 1f;

            float inset = 1f;
            var rect = new RectangleF(inset, inset, Width - inset * 2f - 0.5f, Height - inset * 2f - 0.5f);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using var path = GraphicsPathHelper.CreateRoundedRect(rect, _cornerRadius);
            using (var brush = new SolidBrush(bg))
            {
                g.FillPath(brush, path);
            }
            using (var pen = new Pen(border, borderWidth))
            {
                g.DrawPath(pen, path);
            }

            if (_showSearchIcon)
            {
                Color iconColor = highlight ? ThemeColors.PrimaryGreen : ThemeColors.TextMuted;
                using var pen = new Pen(iconColor, 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                float cy = Height / 2f;
                g.DrawEllipse(pen, 11f, cy - 6.5f, 10.5f, 10.5f);
                g.DrawLine(pen, 20f, cy + 2.5f, 24f, cy + 6.5f);
            }
        }
    }

    /// <summary>
    /// Dropdown ComboBox bo góc chuẩn cao 36px, danh sách xổ xuống tông xanh lá nhạt hiện đại
    /// </summary>
    public class RoundedComboBox : UserControl
    {
        private readonly Panel _clipHost;
        private readonly ComboBox _inner;
        private int _cornerRadius = 9;
        private Color _borderColor = ThemeColors.InputBorder;
        private Color _focusBorderColor = ThemeColors.InputFocusBorder;
        private bool _isFocused;
        private bool _isHovered;

        public event EventHandler? SelectedIndexChanged;

        public RoundedComboBox()
        {
            _inner = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 28,
                BackColor = Color.White,
                ForeColor = ThemeColors.TextPrimary,
                Font = new Font("Segoe UI", 9.5F)
            };

            _inner.DrawItem += Inner_DrawItem;
            _inner.SelectedIndexChanged += (s, e) => SelectedIndexChanged?.Invoke(this, e);
            _inner.DropDown += (s, e) =>
            {
                _inner.DropDownWidth = Math.Max(Width, 230);
                _isFocused = true;
                Invalidate();
            };
            _inner.DropDownClosed += (s, e) => { _isFocused = _inner.Focused; Invalidate(); };
            _inner.Enter += (s, e) => { _isFocused = true; Invalidate(); };
            _inner.Leave += (s, e) => { _isFocused = false; Invalidate(); };
            _inner.MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };
            _inner.MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };

            _clipHost = new Panel
            {
                BackColor = Color.White
            };
            _clipHost.Controls.Add(_inner);

            DoubleBuffered = true;
            ResizeRedraw = true;
            AutoScaleMode = AutoScaleMode.None;
            Size = new Size(246, 36);
            BackColor = Color.White;
            Cursor = Cursors.Hand;
            Controls.Add(_clipHost);

            MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };
            MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };
            MouseDown += (s, e) =>
            {
                if (Enabled)
                {
                    _inner.Focus();
                    _inner.DroppedDown = true;
                }
            };

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            UpdateInnerLayout();
        }

        private void Inner_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool isComboEditArea = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
            bool isSelected = !isComboEditArea && (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color bg;
            Color fg;
            Font font = e.Font ?? Font;

            if (isComboEditArea)
            {
                bg = Enabled ? Color.White : ThemeColors.InputReadOnlyBg;
                fg = Enabled ? ThemeColors.TextPrimary : ThemeColors.TextMuted;
            }
            else if (isSelected)
            {
                bg = ThemeColors.SecondaryGreen;
                fg = Color.White;
                font = new Font(font, FontStyle.Bold);
            }
            else
            {
                bg = (e.Index % 2 == 0) ? Color.White : Color.FromArgb(242, 250, 245);
                fg = ThemeColors.TextPrimary;
            }

            using (var bgBrush = new SolidBrush(bg))
            {
                g.FillRectangle(bgBrush, e.Bounds);
            }

            string text = _inner.GetItemText(_inner.Items[e.Index]) ?? string.Empty;
            var textRect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 14), e.Bounds.Height);
            TextRenderer.DrawText(
                g,
                text,
                font,
                textRect,
                fg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            if (isSelected)
            {
                font.Dispose();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        public ComboBox.ObjectCollection Items => _inner.Items;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object? DataSource
        {
            get => _inner.DataSource;
            set => _inner.DataSource = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DisplayMember
        {
            get => _inner.DisplayMember;
            set => _inner.DisplayMember = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ValueMember
        {
            get => _inner.ValueMember;
            set => _inner.ValueMember = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex
        {
            get => _inner.SelectedIndex;
            set => _inner.SelectedIndex = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object? SelectedItem
        {
            get => _inner.SelectedItem;
            set => _inner.SelectedItem = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object? SelectedValue
        {
            get => _inner.SelectedValue;
            set
            {
                if (value != null) _inner.SelectedValue = value;
                else _inner.SelectedIndex = -1;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ComboBoxStyle DropDownStyle
        {
            get => _inner.DropDownStyle;
            set => _inner.DropDownStyle = value;
        }

        [System.Diagnostics.CodeAnalysis.AllowNull]
        public override string Text
        {
            get => _inner.Text;
            set => _inner.Text = value ?? string.Empty;
        }

        public int FindStringExact(string s) => _inner.FindStringExact(s);

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (_inner != null)
            {
                _inner.Font = Font;
                UpdateInnerLayout();
            }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _inner.Enabled = Enabled;
            Color bg = Enabled ? Color.White : ThemeColors.InputReadOnlyBg;
            _clipHost.BackColor = bg;
            _inner.BackColor = bg;
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateInnerLayout();
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            UpdateInnerLayout();
        }

        private void UpdateInnerLayout()
        {
            if (_inner == null || _clipHost == null) return;
            // Clip native ComboBox borders & arrow button completely inside _clipHost, draw crisp vector chevron on the right
            int innerHeight = _inner.Height;
            int hostWidth = Math.Max(20, Width - 36);
            int hostHeight = Math.Max(16, innerHeight - 8);
            int hostY = Math.Max(3, (Height - hostHeight) / 2);

            _clipHost.Location = new Point(6, hostY);
            _clipHost.Size = new Size(hostWidth, hostHeight);

            _inner.Location = new Point(-2, -4);
            _inner.Width = hostWidth + 28;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color parentBg = Parent?.BackColor ?? ThemeColors.ContentBg;
            e.Graphics.Clear(parentBg);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color bg = Enabled ? Color.White : ThemeColors.InputReadOnlyBg;
            bool highlight = (_isFocused || _isHovered) && Enabled;
            Color border = highlight ? _focusBorderColor : _borderColor;
            float borderWidth = _isFocused && Enabled ? 1.6f : 1f;

            float inset = 1f;
            var rect = new RectangleF(inset, inset, Width - inset * 2f - 0.5f, Height - inset * 2f - 0.5f);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using var path = GraphicsPathHelper.CreateRoundedRect(rect, _cornerRadius);
            using (var brush = new SolidBrush(bg))
            {
                g.FillPath(brush, path);
            }
            using (var pen = new Pen(border, borderWidth))
            {
                g.DrawPath(pen, path);
            }

            // Crisp green chevron on the right side
            Color chevronColor = Enabled
                ? (highlight ? ThemeColors.PrimaryGreen : ThemeColors.TextMuted)
                : Color.FromArgb(165, 185, 175);
            using var chevronPen = new Pen(chevronColor, 1.8f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            float cx = Width - 17f;
            float cy = Height / 2f;
            g.DrawLines(chevronPen, new[]
            {
                new PointF(cx - 4.5f, cy - 2f),
                new PointF(cx, cy + 2.5f),
                new PointF(cx + 4.5f, cy - 2f)
            });
        }
    }
}
