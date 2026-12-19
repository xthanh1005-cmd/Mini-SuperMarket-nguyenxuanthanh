using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        private static readonly NumberFormatInfo ViNumberFormat = new()
        {
            NumberGroupSeparator = ".",
            NumberDecimalDigits = 0
        };

        private readonly List<PosCartItemDto> _cart = new();
        private bool _isFormattingCash;

        public FormPOS()
        {
            InitializeComponent();
            SetupCartGrid();
        }

        private void FormPOS_Load(object? sender, EventArgs e)
        {
            txtBarcode.Focus();
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductId",
                DataPropertyName = "ProductId",
                HeaderText = "Mã SP",
                Width = 80
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                DataPropertyName = "ProductName",
                HeaderText = "Tên Sản Phẩm",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UnitPrice",
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn Giá",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                DataPropertyName = "Quantity",
                HeaderText = "SL",
                Width = 70,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalPrice",
                DataPropertyName = "TotalPrice",
                HeaderText = "Thành Tiền",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        // Phím tắt F9 để thanh toán nhanh
        private void FormPOS_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                btnCheckout.PerformClick();
                e.Handled = true;
            }
        }

        // Bắt sự kiện quét mã Barcode (nhấn Enter)
        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true;
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async void btnAddBarcode_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                txtBarcode.Focus();
                return;
            }

            string barcode = txtBarcode.Text.Trim();
            txtBarcode.Clear();
            await AddProductToCartByBarcodeAsync(barcode);
            txtBarcode.Focus();
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                var response = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    MessageBox.Show($"Không tìm thấy sản phẩm có mã vạch '{barcode}'!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    string err = await ReadErrorMessageAsync(response);
                    MessageBox.Show("Không thể tra cứu sản phẩm: " + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (product.StockQuantity <= 0)
                {
                    MessageBox.Show($"Sản phẩm '{product.ProductName}' đã hết hàng trong kho!", "Hết hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                if (existingItem != null)
                {
                    if (existingItem.Quantity + 1 > product.StockQuantity)
                    {
                        MessageBox.Show($"Chỉ còn {product.StockQuantity} sản phẩm '{product.ProductName}' trong kho!", "Vượt tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    existingItem.Quantity++;
                }
                else
                {
                    _cart.Add(new PosCartItemDto
                    {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        Quantity = 1
                    });
                }

                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void txtCustomerPhone_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LookupCustomerByPhoneAsync();
            }
        }

        private async void txtCustomerPhone_Leave(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCustomerPhone.Text))
            {
                await LookupCustomerByPhoneAsync();
            }
            else
            {
                lblCustomerName.Text = "Khách vãng lai";
                lblCustomerRank.Text = "Hạng thẻ: - | Điểm: 0";
            }
        }

        private async void btnFindCustomer_Click(object? sender, EventArgs e)
        {
            await LookupCustomerByPhoneAsync();
        }

        private async Task LookupCustomerByPhoneAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
            {
                lblCustomerName.Text = "Khách vãng lai";
                lblCustomerRank.Text = "Hạng thẻ: - | Điểm: 0";
                return;
            }

            try
            {
                var response = await ApiClientService.Client.GetAsync($"customers/phone/{Uri.EscapeDataString(phone)}");
                if (!response.IsSuccessStatusCode)
                {
                    lblCustomerName.Text = "Khách vãng lai (Chưa đăng ký)";
                    lblCustomerRank.Text = "Hạng thẻ: - | Điểm: 0";
                    return;
                }

                var customer = await response.Content.ReadFromJsonAsync<CustomerDto>();
                if (customer != null)
                {
                    lblCustomerName.Text = customer.CustomerName;
                    lblCustomerRank.Text = $"Hạng thẻ: {customer.MembershipRank} | Điểm: {customer.RewardPoints}";
                }
            }
            catch
            {
                lblCustomerName.Text = "Khách vãng lai";
                lblCustomerRank.Text = "Hạng thẻ: - | Điểm: 0";
            }
        }

        private void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.ToList();
            decimal total = _cart.Sum(x => x.TotalPrice);
            lblTotalAmount.Text = $"{total.ToString("N0", ViNumberFormat)} đ";
            CalculateChange();
        }

        private void btnIncreaseQty_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is PosCartItemDto item)
            {
                item.Quantity++;
                UpdateCartDisplay();
            }
        }

        private void btnDecreaseQty_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is PosCartItemDto item)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    _cart.Remove(item);
                }
                UpdateCartDisplay();
            }
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is PosCartItemDto item)
            {
                _cart.Remove(item);
                UpdateCartDisplay();
            }
        }

        private void btnCashExact_Click(object? sender, EventArgs e)
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            txtCashReceived.Text = ((long)Math.Ceiling(total)).ToString(CultureInfo.InvariantCulture);
            txtCashReceived.SelectionStart = txtCashReceived.Text.Length;
        }

        private void btnCash50k_Click(object? sender, EventArgs e) => SetQuickCash(50000);
        private void btnCash100k_Click(object? sender, EventArgs e) => SetQuickCash(100000);
        private void btnCash200k_Click(object? sender, EventArgs e) => SetQuickCash(200000);
        private void btnCash500k_Click(object? sender, EventArgs e) => SetQuickCash(500000);

        private void SetQuickCash(long amount)
        {
            txtCashReceived.Text = amount.ToString(CultureInfo.InvariantCulture);
            txtCashReceived.SelectionStart = txtCashReceived.Text.Length;
        }

        private void txtCashReceived_TextChanged(object? sender, EventArgs e)
        {
            if (_isFormattingCash) return;

            _isFormattingCash = true;
            try
            {
                string raw = txtCashReceived.Text;
                int caretIndex = txtCashReceived.SelectionStart;

                // Đếm số chữ số trước vị trí con trỏ để giữ đúng vị trí khi tự thêm dấu chấm
                int digitsBeforeCaret = 0;
                for (int i = 0; i < Math.Min(caretIndex, raw.Length); i++)
                {
                    if (char.IsDigit(raw[i])) digitsBeforeCaret++;
                }

                string digits = new string(raw.Where(char.IsDigit).ToArray());
                if (string.IsNullOrEmpty(digits))
                {
                    txtCashReceived.Text = string.Empty;
                    txtCashReceived.SelectionStart = 0;
                }
                else if (decimal.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out decimal amount))
                {
                    string formatted = amount.ToString("N0", ViNumberFormat);
                    txtCashReceived.Text = formatted;

                    int newCaret = 0;
                    int digitsSeen = 0;
                    while (newCaret < formatted.Length && digitsSeen < digitsBeforeCaret)
                    {
                        if (char.IsDigit(formatted[newCaret])) digitsSeen++;
                        newCaret++;
                    }
                    txtCashReceived.SelectionStart = newCaret;
                }
            }
            finally
            {
                _isFormattingCash = false;
            }

            CalculateChange();
        }

        private void CalculateChange()
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            string digits = new string(txtCashReceived.Text.Where(char.IsDigit).ToArray());
            if (decimal.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out decimal cashReceived))
            {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change.ToString("N0", ViNumberFormat)} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnCheckout.Enabled = false;

                var orderRequest = new
                {
                    CashierUsername = SessionManager.CurrentUsername,
                    CustomerPhone = txtCustomerPhone.Text.Trim(),
                    Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
                };

                var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thanh toán thành công và đã in hóa đơn!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetCartAndCustomer();
                }
                else
                {
                    string err = await ReadErrorMessageAsync(response);
                    MessageBox.Show("Thanh toán thất bại!\n" + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckout.Enabled = true;
            }
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0) return;

            if (MessageBox.Show("Bạn có chắc muốn hủy toàn bộ giỏ hàng hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ResetCartAndCustomer();
            }
        }

        private void ResetCartAndCustomer()
        {
            _cart.Clear();
            UpdateCartDisplay();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerRank.Text = "Hạng thẻ: - | Điểm: 0";
            txtBarcode.Focus();
        }

        private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
        {
            string content = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(content))
            {
                return $"HTTP {(int)response.StatusCode}";
            }

            try
            {
                using var doc = JsonDocument.Parse(content);
                if (doc.RootElement.TryGetProperty("message", out var msg))
                {
                    return msg.GetString() ?? content;
                }
            }
            catch (JsonException)
            {
            }

            return content;
        }
    }

    public class PosCartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
