using System.Text;
using QuanLyKhachSan.Business;
using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.View;

public partial class frmThanhToan : Form
{
    private readonly IBookingService bookingService = null!;
    private List<Booking> allBookings = new();
    private bool isInitializing;

    public frmThanhToan() => InitializeComponent();

    public frmThanhToan(IBookingService bookingService) : this()
    {
        this.bookingService = bookingService;
        Text = "Check-out & Thanh toán";
    }

    private async void frmThanhToan_Load(object? sender, EventArgs e)
    {
        if (DesignMode || bookingService is null)
            return;

        isInitializing = true;
        try
        {
            dgvPhieuThue.AutoGenerateColumns = false;
            dgvChiTietDichVu.AutoGenerateColumns = false;
            BindStatusFilter();
        }
        finally
        {
            isInitializing = false;
        }

        await FormActions.RunAsync(this, () => LoadBookingsAsync());
    }

    private void BindStatusFilter()
    {
        var items = new List<StatusFilterOption>
        {
            new(BookingStatus.CheckedIn, "Đang lưu trú (Chờ trả phòng)"),
            new(BookingStatus.CheckedOut, "Đã trả phòng (Đã thanh toán)"),
            new(null, "Tất cả trạng thái")
        };

        cboLocTrangThai.DataSource = items;
        cboLocTrangThai.DisplayMember = nameof(StatusFilterOption.Text);
        cboLocTrangThai.ValueMember = nameof(StatusFilterOption.Value);
        cboLocTrangThai.SelectedIndex = 0;
    }

    private async Task LoadBookingsAsync(int? selectBookingId = null)
    {
        allBookings = (await bookingService.GetAllAsync()).ToList();
        ApplyFilter(selectBookingId);
    }

    private void ApplyFilter(int? selectBookingId = null)
    {
        BookingStatus? statusFilter = (cboLocTrangThai.SelectedItem as StatusFilterOption)?.Value;
        string keyword = txtTimKiem.Text.Trim();

        IEnumerable<Booking> query = allBookings;
        if (statusFilter.HasValue)
            query = query.Where(b => b.Status == statusFilter.Value);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(b =>
                b.BookingId.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || (b.Customer?.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false)
                || (b.Customer?.IdentityCard.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false)
                || (b.Room?.RoomNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        var rows = query.Select(b =>
        {
            int nights = CalculateNights(b);
            decimal roomAmount = nights * (b.Room?.PricePerNight ?? 0m);
            decimal serviceAmount = b.BookingDetails.Sum(d => d.Quantity * d.UnitPrice);
            decimal displayTotal = b.Status == BookingStatus.CheckedOut && b.TotalAmount > 0
                ? b.TotalAmount
                : b.Status == BookingStatus.Cancelled
                    ? 0m
                    : roomAmount + serviceAmount;

            return new PaymentGridRow(
                b.BookingId,
                b.Customer?.FullName ?? $"#{b.CustomerId}",
                b.Room?.RoomNumber ?? $"#{b.RoomId}",
                b.CheckInDate,
                b.CheckOutDate,
                nights,
                b.Status,
                GetStatusText(b.Status),
                roomAmount,
                serviceAmount,
                displayTotal,
                b);
        }).ToList();

        FormActions.Bind(dgvPhieuThue, rows);

        lblValSoDon.Text = rows.Count.ToString("N0");
        lblValTongTien.Text = $"{rows.Sum(r => r.DisplayTotal):N0} đ";

        if (selectBookingId.HasValue)
        {
            foreach (DataGridViewRow row in dgvPhieuThue.Rows)
            {
                if (row.DataBoundItem is PaymentGridRow item && item.BookingId == selectBookingId.Value)
                {
                    row.Selected = true;
                    dgvPhieuThue.CurrentCell = row.Cells[0];
                    ShowDetail(item);
                    return;
                }
            }
        }

        if (dgvPhieuThue.Rows.Count > 0)
        {
            dgvPhieuThue.Rows[0].Selected = true;
            if (dgvPhieuThue.Rows[0].DataBoundItem is PaymentGridRow first)
                ShowDetail(first);
        }
        else
        {
            ShowDetail(null);
        }
    }

    private void ShowDetail(PaymentGridRow? row)
    {
        if (row is null)
        {
            lblInfoMaDon.Text = "Mã đơn: ---";
            lblInfoTrangThai.Text = "Trạng thái: ---";
            lblInfoKhachHang.Text = "Khách hàng: ---";
            lblInfoLienHe.Text = "CCCD / SĐT: ---";
            lblInfoPhong.Text = "Phòng: ---";
            lblInfoThoiGian.Text = "Thời gian lưu trú: ---";
            lblInfoNhanVien.Text = "Nhân viên lập: ---";
            lblValTienPhong.Text = "0 đ";
            lblValTienDichVu.Text = "0 đ";
            lblValTongThanhToan.Text = "0 đ";
            dgvChiTietDichVu.DataSource = null;
            btnCheckOut.Enabled = false;
            btnXuatHoaDon.Enabled = false;
            return;
        }

        Booking b = row.Booking;
        lblInfoMaDon.Text = $"Mã đơn: #{b.BookingId}";
        lblInfoTrangThai.Text = $"Trạng thái: {row.StatusText}";
        lblInfoKhachHang.Text = $"Khách hàng: {b.Customer?.FullName ?? $"#{b.CustomerId}"}";
        lblInfoLienHe.Text = $"CCCD / SĐT: {b.Customer?.IdentityCard ?? "---"}  |  {b.Customer?.Phone ?? "---"}";
        lblInfoPhong.Text = $"Phòng: {b.Room?.RoomNumber ?? $"#{b.RoomId}"} ({GetRoomTypeText(b.Room?.RoomType)}) — {(b.Room?.PricePerNight ?? 0m):N0} đ/đêm";
        lblInfoThoiGian.Text = $"Lưu trú: {b.CheckInDate:dd/MM/yyyy} → {b.CheckOutDate:dd/MM/yyyy} ({row.Nights} đêm)";
        lblInfoNhanVien.Text = $"Nhân viên lập: {b.User?.FullName ?? $"#{b.UserId}"}";

        var detailRows = b.BookingDetails
            .OrderBy(d => d.BookingDetailId)
            .Select(d => new ServiceDetailRow(
                d.HotelService?.ServiceName ?? $"Dịch vụ #{d.ServiceId}",
                d.HotelService?.Unit ?? string.Empty,
                d.Quantity,
                d.UnitPrice,
                d.Quantity * d.UnitPrice))
            .ToList();

        FormActions.Bind(dgvChiTietDichVu, detailRows);

        lblValTienPhong.Text = $"{row.RoomAmount:N0} đ ({row.Nights} đêm)";
        lblValTienDichVu.Text = $"{row.ServiceAmount:N0} đ";
        lblValTongThanhToan.Text = $"{row.DisplayTotal:N0} đ";

        btnCheckOut.Enabled = b.Status == BookingStatus.CheckedIn;
        btnXuatHoaDon.Enabled = b.Status == BookingStatus.CheckedIn || b.Status == BookingStatus.CheckedOut;
    }

    private void cboLocTrangThai_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (isInitializing)
            return;

        ApplyFilter();
    }

    private void btnTimKiem_Click(object? sender, EventArgs e) => ApplyFilter();

    private async void btnTaiLai_Click(object? sender, EventArgs e)
    {
        await FormActions.RunAsync(this, async () =>
        {
            txtTimKiem.Clear();
            await LoadBookingsAsync();
        });
    }

    private void dgvPhieuThue_SelectionChanged(object? sender, EventArgs e)
    {
        var selected = dgvPhieuThue.CurrentRow?.DataBoundItem as PaymentGridRow;
        ShowDetail(selected);
    }

    private void dgvPhieuThue_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvPhieuThue.Rows[e.RowIndex].DataBoundItem is not PaymentGridRow row)
            return;

        var gridRow = dgvPhieuThue.Rows[e.RowIndex];
        switch (row.Status)
        {
            case BookingStatus.Confirmed:
                gridRow.DefaultCellStyle.BackColor = Color.FromArgb(239, 246, 255);
                gridRow.DefaultCellStyle.ForeColor = Color.FromArgb(30, 64, 175);
                break;
            case BookingStatus.CheckedIn:
                gridRow.DefaultCellStyle.BackColor = Color.FromArgb(240, 253, 244);
                gridRow.DefaultCellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                break;
            case BookingStatus.CheckedOut:
                gridRow.DefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
                gridRow.DefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
                break;
            case BookingStatus.Cancelled:
                gridRow.DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
                gridRow.DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                break;
        }
    }

    private async void btnCheckOut_Click(object? sender, EventArgs e)
    {
        if (dgvPhieuThue.CurrentRow?.DataBoundItem is not PaymentGridRow row)
            return;

        string prompt =
            $"Xác nhận trả phòng (Check-out) và thanh toán?\n\n" +
            $"• Mã đơn: #{row.BookingId}\n" +
            $"• Khách hàng: {row.CustomerName}\n" +
            $"• Phòng: {row.RoomNumber} ({row.Nights} đêm)\n" +
            $"• Tiền phòng: {row.RoomAmount:N0} đ\n" +
            $"• Tiền dịch vụ: {row.ServiceAmount:N0} đ\n" +
            $"• TỔNG THANH TOÁN: {row.DisplayTotal:N0} đ";

        if (!FormActions.Confirm(this, prompt))
            return;

        await FormActions.RunAsync(this, async () =>
        {
            decimal total = await bookingService.CheckOutAsync(row.BookingId);
            MessageBox.Show(
                this,
                $"Check-out phiếu #{row.BookingId} (Phòng {row.RoomNumber}) thành công!\nTổng tiền thanh toán: {total:N0} đ",
                Text,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            await LoadBookingsAsync(row.BookingId);
        });
    }

    private async void btnXuatHoaDon_Click(object? sender, EventArgs e)
    {
        if (dgvPhieuThue.CurrentRow?.DataBoundItem is not PaymentGridRow row)
            return;

        string? filePath = FormActions.ChooseExport(this, $"HoaDon_Don{row.BookingId}_Phong{row.RoomNumber}.csv");
        if (string.IsNullOrWhiteSpace(filePath))
            return;

        await FormActions.RunAsync(this, async () =>
        {
            var sb = new StringBuilder();
            sb.AppendLine("HOA DON THANH TOAN KHACH SAN");
            sb.AppendLine($"Ma don,{row.BookingId}");
            sb.AppendLine($"Khach hang,\"{EscapeCsv(row.CustomerName)}\"");
            sb.AppendLine($"CCCD,\"{EscapeCsv(row.Booking.Customer?.IdentityCard)}\"");
            sb.AppendLine($"So dien thoai,\"{EscapeCsv(row.Booking.Customer?.Phone)}\"");
            sb.AppendLine($"Phong,\"{EscapeCsv(row.RoomNumber)}\"");
            sb.AppendLine($"Ngay nhan,{row.CheckInDate:dd/MM/yyyy}");
            sb.AppendLine($"Ngay tra,{row.CheckOutDate:dd/MM/yyyy}");
            sb.AppendLine($"So dem,{row.Nights}");
            sb.AppendLine($"Trang thai,\"{EscapeCsv(row.StatusText)}\"");
            sb.AppendLine();
            sb.AppendLine("CHI TIET DICH VU");
            sb.AppendLine("Ten dich vu,Don vi,So luong,Don gia,Thanh tien");

            foreach (var d in row.Booking.BookingDetails.OrderBy(x => x.BookingDetailId))
            {
                string serviceName = d.HotelService?.ServiceName ?? $"Dich vu #{d.ServiceId}";
                string unit = d.HotelService?.Unit ?? string.Empty;
                decimal subTotal = d.Quantity * d.UnitPrice;
                sb.AppendLine($"\"{EscapeCsv(serviceName)}\",\"{EscapeCsv(unit)}\",{d.Quantity},{d.UnitPrice:0.##},{subTotal:0.##}");
            }

            sb.AppendLine();
            sb.AppendLine($"Tien phong,,,{row.RoomAmount:0.##}");
            sb.AppendLine($"Tien dich vu,,,{row.ServiceAmount:0.##}");
            sb.AppendLine($"Tong thanh toan,,,{row.DisplayTotal:0.##}");

            await File.WriteAllTextAsync(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            MessageBox.Show(this, $"Đã xuất hóa đơn thành công:\n{filePath}", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void btnDong_Click(object? sender, EventArgs e) => Close();

    private static int CalculateNights(Booking booking) =>
        Math.Max(1, (booking.CheckOutDate.Date - booking.CheckInDate.Date).Days);

    private static string EscapeCsv(string? value) =>
        (value ?? string.Empty).Replace("\"", "\"\"");

    private static string GetStatusText(BookingStatus status) => status switch
    {
        BookingStatus.Confirmed => "Đã xác nhận",
        BookingStatus.CheckedIn => "Đã nhận phòng",
        BookingStatus.CheckedOut => "Đã trả phòng",
        BookingStatus.Cancelled => "Đã hủy",
        _ => status.ToString()
    };

    private static string GetRoomTypeText(RoomType? type) => type switch
    {
        RoomType.Single => "Phòng đơn",
        RoomType.Double => "Phòng đôi",
        RoomType.VIP => "Phòng VIP",
        RoomType.Suite => "Phòng Suite",
        _ => "---"
    };

    private sealed record StatusFilterOption(BookingStatus? Value, string Text);

    private sealed record PaymentGridRow(
        int BookingId,
        string CustomerName,
        string RoomNumber,
        DateTime CheckInDate,
        DateTime CheckOutDate,
        int Nights,
        BookingStatus Status,
        string StatusText,
        decimal RoomAmount,
        decimal ServiceAmount,
        decimal DisplayTotal,
        Booking Booking);

    private sealed record ServiceDetailRow(
        string ServiceName,
        string Unit,
        int Quantity,
        decimal UnitPrice,
        decimal SubTotal);
}
