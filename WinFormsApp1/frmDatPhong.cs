using QuanLyKhachSan.Business;
using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.View;

public partial class frmDatPhong : Form
{
    private readonly IBookingService bookingService = null!;
    private readonly IRoomService roomService = null!;
    private readonly ICustomerService customerService = null!;
    private readonly IServiceCatalogService serviceCatalog = null!;

    private readonly List<SelectedServiceRow> selectedServices = new();
    private List<Booking> allBookings = new();
    private bool isInitializing;

    public frmDatPhong() => InitializeComponent();

    public frmDatPhong(
        IBookingService bookingService,
        IRoomService roomService,
        ICustomerService customerService,
        IServiceCatalogService serviceCatalog) : this()
    {
        this.bookingService = bookingService;
        this.roomService = roomService;
        this.customerService = customerService;
        this.serviceCatalog = serviceCatalog;
        Text = "Đặt phòng & Check-in";
    }

    private async void frmDatPhong_Load(object? sender, EventArgs e)
    {
        if (DesignMode || bookingService is null)
            return;

        isInitializing = true;
        try
        {
            dgvDichVuChon.AutoGenerateColumns = false;
            dgvDatPhong.AutoGenerateColumns = false;
            dgvDichVuDon.AutoGenerateColumns = false;

            DateTime today = DateTime.Today;
            dtpNgayNhan.MinDate = today;
            dtpNgayTra.MinDate = today.AddDays(1);
            dtpNgayNhan.Value = today;
            dtpNgayTra.Value = today.AddDays(1);

            BindStatusFilter();
            UpdateEstimates();
        }
        finally
        {
            isInitializing = false;
        }

        await FormActions.RunAsync(this, async () =>
        {
            var missingModules = new List<string>();

            await LoadCustomersAsync(missingModules);
            await LoadActiveServicesAsync(missingModules);
            await LoadAvailableRoomsAsync();
            await LoadBookingsAsync();

            lblThongBao.Text = missingModules.Count > 0
                ? $"Lưu ý: Đang chờ tích hợp từ TV2 ({string.Join(", ", missingModules)})."
                : string.Empty;
        });
    }

    private void BindStatusFilter()
    {
        var items = new List<StatusFilterOption>
        {
            new(null, "Tất cả trạng thái"),
            new(BookingStatus.Confirmed, GetStatusText(BookingStatus.Confirmed)),
            new(BookingStatus.CheckedIn, GetStatusText(BookingStatus.CheckedIn)),
            new(BookingStatus.CheckedOut, GetStatusText(BookingStatus.CheckedOut)),
            new(BookingStatus.Cancelled, GetStatusText(BookingStatus.Cancelled))
        };

        cboLocTrangThai.DataSource = items;
        cboLocTrangThai.DisplayMember = nameof(StatusFilterOption.Text);
        cboLocTrangThai.ValueMember = nameof(StatusFilterOption.Value);
        cboLocTrangThai.SelectedIndex = 0;
    }

    private async Task LoadCustomersAsync(List<string> missingModules)
    {
        try
        {
            var customers = await customerService.GetAllAsync();
            var options = customers
                .OrderBy(c => c.FullName)
                .Select(c => new CustomerOption(c.CustomerId, $"{c.FullName} — {c.IdentityCard}"))
                .ToList();

            cboKhachHang.DataSource = options;
            cboKhachHang.DisplayMember = nameof(CustomerOption.Display);
            cboKhachHang.ValueMember = nameof(CustomerOption.CustomerId);
            if (options.Count > 0)
                cboKhachHang.SelectedIndex = 0;
        }
        catch (NotImplementedException)
        {
            cboKhachHang.DataSource = null;
            missingModules.Add("Khách hàng");
        }
    }

    private async Task LoadActiveServicesAsync(List<string> missingModules)
    {
        try
        {
            var services = await serviceCatalog.GetActiveAsync();
            var options = services
                .Select(s => new ServiceOption(
                    s.ServiceId,
                    s.ServiceName,
                    s.Unit,
                    s.UnitPrice,
                    $"{s.ServiceName} ({s.UnitPrice:N0} đ/{s.Unit})"))
                .ToList();

            cboDichVu.DataSource = options;
            cboDichVu.DisplayMember = nameof(ServiceOption.Display);
            cboDichVu.ValueMember = nameof(ServiceOption.ServiceId);
            if (options.Count > 0)
                cboDichVu.SelectedIndex = 0;
        }
        catch (NotImplementedException)
        {
            cboDichVu.DataSource = null;
            missingModules.Add("Danh mục dịch vụ");
        }
    }

    private async Task LoadAvailableRoomsAsync()
    {
        DateTime from = dtpNgayNhan.Value.Date;
        DateTime to = dtpNgayTra.Value.Date;
        if (to <= from)
        {
            cboPhong.DataSource = null;
            UpdateEstimates();
            return;
        }

        var availableRooms = await roomService.GetAvailableRoomsAsync(from, to);
        var options = availableRooms
            .Select(r => new RoomOption(
                r.RoomId,
                r.RoomNumber,
                r.PricePerNight,
                $"Phòng {r.RoomNumber} — {GetRoomTypeText(r.RoomType)} ({r.PricePerNight:N0} đ/đêm)"))
            .ToList();

        cboPhong.DataSource = options;
        cboPhong.DisplayMember = nameof(RoomOption.Display);
        cboPhong.ValueMember = nameof(RoomOption.RoomId);
        if (options.Count > 0)
            cboPhong.SelectedIndex = 0;

        UpdateEstimates();
    }

    private async Task LoadBookingsAsync(int? selectBookingId = null)
    {
        allBookings = (await bookingService.GetAllAsync()).ToList();
        ApplyBookingFilter(selectBookingId);
    }

    private void ApplyBookingFilter(int? selectBookingId = null)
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

        var rows = query.Select(b => new BookingGridRow(
            b.BookingId,
            b.Customer?.FullName ?? $"#{b.CustomerId}",
            b.Room?.RoomNumber ?? $"#{b.RoomId}",
            b.CheckInDate,
            b.CheckOutDate,
            b.Status,
            GetStatusText(b.Status),
            b.TotalAmount,
            b.User?.FullName ?? $"#{b.UserId}",
            b)).ToList();

        FormActions.Bind(dgvDatPhong, rows);

        if (selectBookingId.HasValue)
        {
            foreach (DataGridViewRow row in dgvDatPhong.Rows)
            {
                if (row.DataBoundItem is BookingGridRow item && item.BookingId == selectBookingId.Value)
                {
                    row.Selected = true;
                    dgvDatPhong.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }
        else if (dgvDatPhong.Rows.Count > 0)
        {
            dgvDatPhong.Rows[0].Selected = true;
        }
        else
        {
            dgvDichVuDon.DataSource = null;
            UpdateBookingActionButtons(null);
        }
    }

    private void UpdateEstimates()
    {
        int nights = Math.Max(1, (dtpNgayTra.Value.Date - dtpNgayNhan.Value.Date).Days);
        decimal roomPrice = (cboPhong.SelectedItem as RoomOption)?.PricePerNight ?? 0m;
        decimal roomAmount = nights * roomPrice;
        decimal serviceAmount = selectedServices.Sum(s => s.SubTotal);
        decimal grandTotal = roomAmount + serviceAmount;

        lblTamTinhPhong.Text = $"Số đêm: {nights}  |  Tiền phòng tạm tính: {roomAmount:N0} đ";
        lblTamTinhTong.Text = $"Dịch vụ: {serviceAmount:N0} đ  |  Tổng tạm tính: {grandTotal:N0} đ";
    }

    private void UpdateBookingActionButtons(Booking? booking)
    {
        bool canAct = booking is not null && booking.Status == BookingStatus.Confirmed;
        btnCheckIn.Enabled = canAct;
        btnHuyDon.Enabled = canAct;

        if (booking is null)
        {
            lblTrangThaiDon.Text = "Chọn một phiếu đặt để xem chi tiết hoặc thao tác.";
            return;
        }

        int nights = Math.Max(1, (booking.CheckOutDate.Date - booking.CheckInDate.Date).Days);
        lblTrangThaiDon.Text = $"Phiếu #{booking.BookingId} · Phòng {booking.Room?.RoomNumber ?? booking.RoomId.ToString()} · {nights} đêm · {GetStatusText(booking.Status)}";
    }

    private void dtpNgay_ValueChanged(object? sender, EventArgs e)
    {
        if (isInitializing)
            return;

        if (dtpNgayTra.Value.Date <= dtpNgayNhan.Value.Date)
        {
            isInitializing = true;
            try
            {
                dtpNgayTra.Value = dtpNgayNhan.Value.Date.AddDays(1);
            }
            finally
            {
                isInitializing = false;
            }
        }

        UpdateEstimates();
    }

    private async void btnTimPhongTrong_Click(object? sender, EventArgs e)
    {
        await FormActions.RunAsync(this, async () =>
        {
            if (dtpNgayTra.Value.Date <= dtpNgayNhan.Value.Date)
                throw new ArgumentException("Ngày trả phòng phải sau ngày nhận phòng.");

            await LoadAvailableRoomsAsync();

            if (cboPhong.Items.Count == 0)
                MessageBox.Show(this, "Không còn phòng trống trong khoảng ngày đã chọn.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void cboPhong_SelectedIndexChanged(object? sender, EventArgs e) => UpdateEstimates();

    private void btnThemDichVu_Click(object? sender, EventArgs e)
    {
        if (cboDichVu.SelectedItem is not ServiceOption service)
        {
            MessageBox.Show(this, "Chưa có dịch vụ khả dụng để thêm.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int quantity = (int)nudSoLuong.Value;
        var existing = selectedServices.FirstOrDefault(s => s.ServiceId == service.ServiceId);
        if (existing is not null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            selectedServices.Add(new SelectedServiceRow
            {
                ServiceId = service.ServiceId,
                ServiceName = service.ServiceName,
                Unit = service.Unit,
                Quantity = quantity,
                UnitPrice = service.UnitPrice
            });
        }

        FormActions.Bind(dgvDichVuChon, selectedServices);
        nudSoLuong.Value = 1;
        UpdateEstimates();
    }

    private void btnXoaDichVu_Click(object? sender, EventArgs e)
    {
        if (dgvDichVuChon.CurrentRow?.DataBoundItem is not SelectedServiceRow row)
            return;

        selectedServices.RemoveAll(s => s.ServiceId == row.ServiceId);
        FormActions.Bind(dgvDichVuChon, selectedServices);
        UpdateEstimates();
    }

    private async void btnTaoDatPhong_Click(object? sender, EventArgs e)
    {
        await FormActions.RunAsync(this, async () =>
        {
            int userId = Program.CurrentUser?.UserId ?? 0;
            if (userId <= 0)
                throw new InvalidOperationException("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.");

            if (cboKhachHang.SelectedItem is not CustomerOption customer)
                throw new InvalidOperationException("Vui lòng chọn khách hàng.");

            if (cboPhong.SelectedItem is not RoomOption room)
                throw new InvalidOperationException("Vui lòng tìm và chọn phòng trống.");

            DateTime checkIn = dtpNgayNhan.Value.Date;
            DateTime checkOut = dtpNgayTra.Value.Date;
            if (checkOut <= checkIn)
                throw new ArgumentException("Ngày trả phòng phải sau ngày nhận phòng.");

            var booking = new Booking
            {
                CustomerId = customer.CustomerId,
                RoomId = room.RoomId,
                UserId = userId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut
            };

            var details = selectedServices.Select(s => new BookingDetail
            {
                ServiceId = s.ServiceId,
                Quantity = s.Quantity,
                UnitPrice = s.UnitPrice
            }).ToList();

            int newBookingId = await bookingService.CreateAsync(booking, details);

            MessageBox.Show(
                this,
                $"Đã tạo phiếu đặt phòng #{newBookingId} cho phòng {room.RoomNumber} thành công!",
                Text,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            selectedServices.Clear();
            FormActions.Bind(dgvDichVuChon, selectedServices);
            await LoadAvailableRoomsAsync();
            await LoadBookingsAsync(newBookingId);
        });
    }

    private async void btnLamMoi_Click(object? sender, EventArgs e)
    {
        await FormActions.RunAsync(this, async () =>
        {
            isInitializing = true;
            try
            {
                dtpNgayNhan.Value = DateTime.Today;
                dtpNgayTra.Value = DateTime.Today.AddDays(1);
                nudSoLuong.Value = 1;
            }
            finally
            {
                isInitializing = false;
            }

            selectedServices.Clear();
            FormActions.Bind(dgvDichVuChon, selectedServices);

            if (cboKhachHang.Items.Count > 0)
                cboKhachHang.SelectedIndex = 0;
            if (cboDichVu.Items.Count > 0)
                cboDichVu.SelectedIndex = 0;

            await LoadAvailableRoomsAsync();
        });
    }

    private void cboLocTrangThai_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (isInitializing)
            return;

        ApplyBookingFilter();
    }

    private void btnTimKiem_Click(object? sender, EventArgs e) => ApplyBookingFilter();

    private async void btnTaiLai_Click(object? sender, EventArgs e)
    {
        await FormActions.RunAsync(this, async () =>
        {
            txtTimKiem.Clear();
            await LoadAvailableRoomsAsync();
            await LoadBookingsAsync();
        });
    }

    private void dgvDatPhong_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvDatPhong.CurrentRow?.DataBoundItem is not BookingGridRow row)
        {
            dgvDichVuDon.DataSource = null;
            UpdateBookingActionButtons(null);
            return;
        }

        var detailRows = row.Booking.BookingDetails
            .OrderBy(d => d.BookingDetailId)
            .Select(d => new BookingDetailDisplayRow(
                d.HotelService?.ServiceName ?? $"Dịch vụ #{d.ServiceId}",
                d.HotelService?.Unit ?? string.Empty,
                d.Quantity,
                d.UnitPrice,
                d.Quantity * d.UnitPrice))
            .ToList();

        FormActions.Bind(dgvDichVuDon, detailRows);
        UpdateBookingActionButtons(row.Booking);
    }

    private void dgvDatPhong_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDatPhong.Rows[e.RowIndex].DataBoundItem is not BookingGridRow row)
            return;

        var gridRow = dgvDatPhong.Rows[e.RowIndex];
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

    private async void btnCheckIn_Click(object? sender, EventArgs e)
    {
        if (dgvDatPhong.CurrentRow?.DataBoundItem is not BookingGridRow row)
            return;

        if (!FormActions.Confirm(this, $"Xác nhận nhận phòng (Check-in) cho phiếu #{row.BookingId} — Phòng {row.RoomNumber}?"))
            return;

        await FormActions.RunAsync(this, async () =>
        {
            await bookingService.CheckInAsync(row.BookingId);
            MessageBox.Show(this, $"Check-in phiếu #{row.BookingId} (Phòng {row.RoomNumber}) thành công!", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadAvailableRoomsAsync();
            await LoadBookingsAsync(row.BookingId);
        });
    }

    private async void btnHuyDon_Click(object? sender, EventArgs e)
    {
        if (dgvDatPhong.CurrentRow?.DataBoundItem is not BookingGridRow row)
            return;

        if (!FormActions.Confirm(this, $"Bạn có chắc chắn muốn hủy phiếu đặt #{row.BookingId} — Phòng {row.RoomNumber}?"))
            return;

        await FormActions.RunAsync(this, async () =>
        {
            await bookingService.CancelAsync(row.BookingId);
            MessageBox.Show(this, $"Đã hủy phiếu đặt #{row.BookingId}.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadAvailableRoomsAsync();
            await LoadBookingsAsync(row.BookingId);
        });
    }

    private void btnDong_Click(object? sender, EventArgs e) => Close();

    private static string GetStatusText(BookingStatus status) => status switch
    {
        BookingStatus.Confirmed => "Đã xác nhận",
        BookingStatus.CheckedIn => "Đã nhận phòng",
        BookingStatus.CheckedOut => "Đã trả phòng",
        BookingStatus.Cancelled => "Đã hủy",
        _ => status.ToString()
    };

    private static string GetRoomTypeText(RoomType type) => type switch
    {
        RoomType.Single => "Phòng đơn",
        RoomType.Double => "Phòng đôi",
        RoomType.VIP => "Phòng VIP",
        RoomType.Suite => "Phòng Suite",
        _ => type.ToString()
    };

    private sealed record StatusFilterOption(BookingStatus? Value, string Text);
    private sealed record CustomerOption(int CustomerId, string Display);
    private sealed record RoomOption(int RoomId, string RoomNumber, decimal PricePerNight, string Display);
    private sealed record ServiceOption(int ServiceId, string ServiceName, string Unit, decimal UnitPrice, string Display);

    private sealed class SelectedServiceRow
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal => Quantity * UnitPrice;
    }

    private sealed record BookingGridRow(
        int BookingId,
        string CustomerName,
        string RoomNumber,
        DateTime CheckInDate,
        DateTime CheckOutDate,
        BookingStatus Status,
        string StatusText,
        decimal TotalAmount,
        string StaffName,
        Booking Booking);

    private sealed record BookingDetailDisplayRow(
        string ServiceName,
        string Unit,
        int Quantity,
        decimal UnitPrice,
        decimal SubTotal);
}
