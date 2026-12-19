using System.Text;
using QuanLyKhachSan.Business;

namespace QuanLyKhachSan.View;

public partial class frmBaoCao : Form
{
    private readonly IReportService reportService = null!;
    private IReadOnlyList<ReportGridRow> currentRows = Array.Empty<ReportGridRow>();
    private bool isInitialized;
    private bool suppressFilterEvents;

    public frmBaoCao() => InitializeComponent();

    public frmBaoCao(IReportService reportService) : this()
    {
        this.reportService = reportService;
        Text = "Báo cáo Doanh thu";
    }

    private sealed class ReportGridRow
    {
        public ReportGridRow(string period, int bookingCount, decimal totalRevenue, decimal averageRevenue)
        {
            Period = period;
            BookingCount = bookingCount;
            TotalRevenue = totalRevenue;
            AverageRevenue = averageRevenue;
        }

        public string Period { get; }
        public int BookingCount { get; }
        public decimal TotalRevenue { get; }
        public decimal AverageRevenue { get; }
    }

    private async void frmBaoCao_Load(object? sender, EventArgs e)
    {
        if (DesignMode || reportService is null)
            return;

        ApplyCurrentMonthRange();
        isInitialized = true;

        try
        {
            await LoadReportDataAsync();
        }
        catch
        {
            // Nếu chưa kết nối DB lúc mở form, người dùng vẫn có thể chỉnh bộ lọc và bấm Thống kê.
        }
    }

    private void ApplyCurrentMonthRange()
    {
        DateTime today = DateTime.Today;
        DateTime firstDay = new(today.Year, today.Month, 1);
        DateTime lastDay = firstDay.AddMonths(1).AddDays(-1);
        dtpTuNgay.Value = firstDay;
        dtpDenNgay.Value = lastDay;
    }

    private async Task LoadReportDataAsync(bool showPendingNotice = false)
    {
        bool groupByMonth = radTheoThang.Checked;
        try
        {
            var items = await reportService.GetRevenueByRangeAsync(
                dtpTuNgay.Value.Date,
                dtpDenNgay.Value.Date,
                groupByMonth);

            BindReportRows(items);
        }
        catch (NotImplementedException)
        {
            BindReportRows(Array.Empty<RevenueReportItem>());
            grpKetQua.Text = "Chi tiết doanh thu theo kỳ (chờ TV3 hoàn thiện BookingDAO.GetByRangeAsync)";

            if (showPendingNotice)
            {
                MessageBox.Show(this,
                    "Chức năng truy vấn đơn theo khoảng ngày (BookingDAO.GetByRangeAsync) thuộc phạm vi của TV3.\nSau khi gộp nhánh develop với TV3, số liệu báo cáo sẽ tự động hiển thị đầy đủ.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    private void BindReportRows(IReadOnlyList<RevenueReportItem> items)
    {
        bool groupByMonth = radTheoThang.Checked;
        string unitName = groupByMonth ? "tháng" : "ngày";
        colKy.HeaderText = groupByMonth ? "Tháng (MM/yyyy)" : "Ngày trả phòng";

        currentRows = items
            .Select(x => new ReportGridRow(
                x.Period,
                x.BookingCount,
                x.TotalRevenue,
                x.BookingCount > 0 ? Math.Round(x.TotalRevenue / x.BookingCount, 0) : 0m))
            .ToList();

        FormActions.Bind(dgvBaoCao, currentRows);

        int totalBookings = currentRows.Sum(x => x.BookingCount);
        decimal totalRevenue = currentRows.Sum(x => x.TotalRevenue);

        lblTongSoKy.Text = $"{currentRows.Count:N0} {unitName}";
        lblTongLuotThue.Text = $"{totalBookings:N0} lượt";
        lblTongDoanhThu.Text = $"{totalRevenue:N0} VNĐ";
        grpKetQua.Text =
            $"Chi tiết doanh thu từ {dtpTuNgay.Value:dd/MM/yyyy} đến {dtpDenNgay.Value:dd/MM/yyyy} ({currentRows.Count} {unitName})";
    }

    private async void btnThongKe_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        await LoadReportDataAsync(showPendingNotice: true);
    });

    private async void btnThangNay_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        suppressFilterEvents = true;
        ApplyCurrentMonthRange();
        radTheoNgay.Checked = true;
        suppressFilterEvents = false;

        await LoadReportDataAsync();
    });

    private async void btnNamNay_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        int year = DateTime.Today.Year;
        suppressFilterEvents = true;
        dtpTuNgay.Value = new DateTime(year, 1, 1);
        dtpDenNgay.Value = new DateTime(year, 12, 31);
        radTheoThang.Checked = true;
        suppressFilterEvents = false;

        await LoadReportDataAsync();
    });

    private async void radNhomTheo_CheckedChanged(object? sender, EventArgs e)
    {
        if (!isInitialized || suppressFilterEvents || sender is not RadioButton { Checked: true })
            return;

        await FormActions.RunAsync(this, async () => await LoadReportDataAsync());
    }

    private async void btnXuatCsv_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        if (currentRows.Count == 0)
        {
            MessageBox.Show(this, "Chưa có dữ liệu báo cáo để xuất ra tệp.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string modeSlug = radTheoThang.Checked ? "Thang" : "Ngay";
        string suggestedName = $"BaoCaoDoanhThu_{modeSlug}_{dtpTuNgay.Value:yyyyMMdd}_{dtpDenNgay.Value:yyyyMMdd}.csv";
        string? filePath = FormActions.ChooseExport(this, suggestedName);
        if (string.IsNullOrWhiteSpace(filePath))
            return;

        var sb = new StringBuilder();
        sb.AppendLine("KyBaoCao,SoLuotThue,TongDoanhThuVND,DoanhThuTrungBinhVND");
        foreach (var row in currentRows)
        {
            sb.AppendLine($"\"{row.Period}\",{row.BookingCount},{row.TotalRevenue:0.##},{row.AverageRevenue:0.##}");
        }

        int totalBookings = currentRows.Sum(x => x.BookingCount);
        decimal totalRevenue = currentRows.Sum(x => x.TotalRevenue);
        sb.AppendLine($"\"TONG CONG\",{totalBookings},{totalRevenue:0.##},");

        await File.WriteAllTextAsync(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        MessageBox.Show(this, $"Đã xuất báo cáo thành công:\n{filePath}", Text,
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    });

    private void btnDong_Click(object? sender, EventArgs e) => Close();
}
