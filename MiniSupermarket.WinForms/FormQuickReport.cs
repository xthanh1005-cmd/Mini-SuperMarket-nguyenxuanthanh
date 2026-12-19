using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            // Phân quyền hai lớp (Defense-in-Depth): Chặn trực tiếp nếu không phải Admin
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show(
                    "Bạn không có quyền xem dữ liệu tài chính của siêu thị!",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                Close();
                return;
            }

            dtpReportDate.Value = DateTime.Today;
            await LoadQuickReportAsync();
        }

        private async void btnRunReport_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show(
                    "Bạn không có quyền xem dữ liệu tài chính của siêu thị!",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                return;
            }

            await LoadQuickReportAsync();
        }

        private async Task LoadQuickReportAsync()
        {
            try
            {
                btnRunReport.Enabled = false;
                lblStatus.Text = "Đang tải dữ liệu báo cáo...";

                string dateParam = dtpReportDate.Value.ToString("yyyy-MM-dd");
                var report = await ApiClientService.Client.GetFromJsonAsync<QuickReportDto>(
                    $"orders/quick-report?date={dateParam}");

                if (report == null)
                {
                    ResetKpiDisplay();
                    lblStatus.Text = "Không nhận được dữ liệu từ máy chủ.";
                    return;
                }

                lblTotalOrders.Text = report.TotalOrders.ToString("N0");
                lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                lblBestSeller.Text = report.BestSellerQuantity > 0
                    ? $"{report.BestSellerProductName}\n({report.BestSellerQuantity} SP)"
                    : "Chưa có dữ liệu";

                dgvReportOrders.DataSource = report.Orders;
                FormatOrderColumns();

                lblStatus.Text = report.TotalOrders > 0
                    ? $"Cập nhật thành công ngày {dtpReportDate.Value:dd/MM/yyyy}."
                    : $"Chưa có hóa đơn phát sinh trong ngày {dtpReportDate.Value:dd/MM/yyyy}.";
            }
            catch (Exception ex)
            {
                ResetKpiDisplay();
                lblStatus.Text = "Lỗi tải báo cáo.";
                MessageBox.Show(
                    "Không thể tải báo cáo doanh thu!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnRunReport.Enabled = true;
            }
        }

        private void ResetKpiDisplay()
        {
            lblTotalOrders.Text = "0";
            lblTotalRevenue.Text = "0 đ";
            lblBestSeller.Text = "Chưa có dữ liệu";
            dgvReportOrders.DataSource = null;
        }

        private void FormatOrderColumns()
        {
            if (dgvReportOrders.Columns["OrderId"] is DataGridViewColumn colId)
                colId.HeaderText = "Mã HĐ";
            if (dgvReportOrders.Columns["OrderDate"] is DataGridViewColumn colDate)
            {
                colDate.HeaderText = "Thời gian";
                colDate.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvReportOrders.Columns["CustomerName"] is DataGridViewColumn colCustomer)
                colCustomer.HeaderText = "Khách hàng";
            if (dgvReportOrders.Columns["StaffName"] is DataGridViewColumn colStaff)
                colStaff.HeaderText = "Thu ngân";
            if (dgvReportOrders.Columns["ItemCount"] is DataGridViewColumn colQty)
                colQty.HeaderText = "Số lượng SP";
            if (dgvReportOrders.Columns["TotalAmount"] is DataGridViewColumn colTotal)
            {
                colTotal.HeaderText = "Tổng tiền";
                colTotal.DefaultCellStyle.Format = "N0";
            }
            if (dgvReportOrders.Columns["Status"] is DataGridViewColumn colStatus)
                colStatus.HeaderText = "Trạng thái";
            if (dgvReportOrders.Columns["Note"] is DataGridViewColumn colNote)
                colNote.HeaderText = "Ghi chú";
        }
    }

    public class QuickReportDto
    {
        public string Date { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSellerProductName { get; set; } = "Chưa có dữ liệu";
        public int BestSellerQuantity { get; set; }
        public List<QuickReportOrderDto> Orders { get; set; } = new();
    }

    public class QuickReportOrderDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Note { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string StaffName { get; set; } = string.Empty;
        public int ItemCount { get; set; }
    }
}
