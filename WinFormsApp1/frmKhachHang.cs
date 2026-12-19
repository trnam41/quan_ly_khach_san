using QuanLyKhachSan.Business;
using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.View;

public partial class frmKhachHang : Form
{
    private readonly ICustomerService customerService = null!;
    private bool suppressSelectionChanged;
    private int historyRequestVersion;

    public frmKhachHang() => InitializeComponent();

    public frmKhachHang(ICustomerService customerService) : this()
    {
        this.customerService = customerService;
        Text = "Quản lý Khách hàng";
    }

    private sealed class BookingHistoryRow
    {
        public BookingHistoryRow(
            int bookingId,
            string roomNumber,
            string roomTypeText,
            DateTime checkInDate,
            DateTime checkOutDate,
            string statusText,
            decimal totalAmount,
            BookingStatus status)
        {
            BookingId = bookingId;
            RoomNumber = roomNumber;
            RoomTypeText = roomTypeText;
            CheckInDate = checkInDate;
            CheckOutDate = checkOutDate;
            StatusText = statusText;
            TotalAmount = totalAmount;
            Status = status;
        }

        public int BookingId { get; }
        public string RoomNumber { get; }
        public string RoomTypeText { get; }
        public DateTime CheckInDate { get; }
        public DateTime CheckOutDate { get; }
        public string StatusText { get; }
        public decimal TotalAmount { get; }
        public BookingStatus Status { get; }
    }

    private async void frmKhachHang_Load(object? sender, EventArgs e)
    {
        if (DesignMode || customerService is null)
            return;

        await FormActions.RunAsync(this, async () => await LoadCustomersAsync());
    }

    private async Task LoadCustomersAsync(string? keyword = null, int? selectCustomerId = null)
    {
        var customers = string.IsNullOrWhiteSpace(keyword)
            ? await customerService.GetAllAsync()
            : await customerService.SearchAsync(keyword);

        suppressSelectionChanged = true;
        FormActions.Bind(dgvKhachHang, customers);
        lblTongKhach.Text = $"Tổng: {customers.Count} khách hàng";

        DataGridViewRow? targetRow = null;
        if (selectCustomerId.HasValue)
        {
            foreach (DataGridViewRow row in dgvKhachHang.Rows)
            {
                if (row.DataBoundItem is Customer item && item.CustomerId == selectCustomerId.Value)
                {
                    targetRow = row;
                    break;
                }
            }
        }
        else if (dgvKhachHang.Rows.Count > 0)
        {
            targetRow = dgvKhachHang.Rows[0];
        }

        dgvKhachHang.ClearSelection();
        if (targetRow is not null)
        {
            targetRow.Selected = true;
            if (targetRow.Cells.Count > 0)
                dgvKhachHang.CurrentCell = targetRow.Cells[0];
        }

        suppressSelectionChanged = false;
        await HandleCustomerSelectionAsync();
    }

    private Customer? GetSelectedCustomer()
    {
        if (dgvKhachHang.CurrentRow?.DataBoundItem is Customer current && dgvKhachHang.CurrentRow.Selected)
            return current;

        if (dgvKhachHang.SelectedRows.Count > 0 && dgvKhachHang.SelectedRows[0].DataBoundItem is Customer selected)
            return selected;

        return null;
    }

    private async Task HandleCustomerSelectionAsync()
    {
        var selected = GetSelectedCustomer();
        if (selected is null)
        {
            ClearInputsOnly();
            ClearHistoryGrid();
            return;
        }

        PopulateInputs(selected);
        await LoadHistoryForCustomerAsync(selected);
    }

    private void PopulateInputs(Customer customer)
    {
        txtMaKH.Text = customer.CustomerId.ToString();
        txtHoTen.Text = customer.FullName;
        txtCCCD.Text = customer.IdentityCard;
        txtSoDienThoai.Text = customer.Phone;
        txtEmail.Text = customer.Email ?? string.Empty;
        txtDiaChi.Text = customer.Address ?? string.Empty;
    }

    private void ClearInputsOnly()
    {
        txtMaKH.Clear();
        txtHoTen.Clear();
        txtCCCD.Clear();
        txtSoDienThoai.Clear();
        txtEmail.Clear();
        txtDiaChi.Clear();
    }

    private void ClearHistoryGrid(string? title = null)
    {
        historyRequestVersion++;
        FormActions.Bind(dgvLichSuThue, Array.Empty<BookingHistoryRow>());
        grpLichSu.Text = title ?? "Lịch sử thuê phòng";
    }

    private async Task LoadHistoryForCustomerAsync(Customer customer)
    {
        int currentVersion = ++historyRequestVersion;
        try
        {
            var bookings = await customerService.GetHistoryAsync(customer.CustomerId);
            if (currentVersion != historyRequestVersion || IsDisposed)
                return;

            var rows = bookings.Select(b => new BookingHistoryRow(
                b.BookingId,
                b.Room?.RoomNumber ?? $"Phòng #{b.RoomId}",
                FormatRoomType(b.Room?.RoomType),
                b.CheckInDate,
                b.CheckOutDate,
                FormatBookingStatus(b.Status),
                b.TotalAmount,
                b.Status)).ToList();

            FormActions.Bind(dgvLichSuThue, rows);
            grpLichSu.Text = $"Lịch sử thuê phòng — {customer.FullName} ({rows.Count} lượt)";
        }
        catch (NotImplementedException)
        {
            if (currentVersion != historyRequestVersion || IsDisposed)
                return;

            FormActions.Bind(dgvLichSuThue, Array.Empty<BookingHistoryRow>());
            grpLichSu.Text = $"Lịch sử thuê phòng — {customer.FullName} (chờ TV3 hoàn thiện BookingDAO.GetByCustomerIdAsync)";
        }
        catch (Exception ex)
        {
            if (currentVersion != historyRequestVersion || IsDisposed)
                return;

            FormActions.Bind(dgvLichSuThue, Array.Empty<BookingHistoryRow>());
            grpLichSu.Text = $"Lịch sử thuê phòng — Không tải được dữ liệu ({ex.Message})";
        }
    }

    private Customer BuildCustomerFromInputs(int customerId = 0) => new()
    {
        CustomerId = customerId,
        FullName = txtHoTen.Text.Trim(),
        IdentityCard = txtCCCD.Text.Trim(),
        Phone = txtSoDienThoai.Text.Trim(),
        Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
        Address = string.IsNullOrWhiteSpace(txtDiaChi.Text) ? null : txtDiaChi.Text.Trim()
    };

    private async void dgvKhachHang_SelectionChanged(object? sender, EventArgs e)
    {
        if (suppressSelectionChanged)
            return;

        await HandleCustomerSelectionAsync();
    }

    private void dgvLichSuThue_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvLichSuThue.Rows.Count)
            return;

        if (dgvLichSuThue.Rows[e.RowIndex].DataBoundItem is not BookingHistoryRow row)
            return;

        e.CellStyle.BackColor = row.Status switch
        {
            BookingStatus.CheckedIn => Color.FromArgb(219, 234, 254),
            BookingStatus.Confirmed => Color.FromArgb(254, 249, 195),
            BookingStatus.CheckedOut => Color.FromArgb(220, 252, 231),
            BookingStatus.Cancelled => Color.FromArgb(241, 245, 249),
            _ => e.CellStyle.BackColor
        };
    }

    private async void btnThem_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        var entity = BuildCustomerFromInputs();
        await customerService.AddAsync(entity);

        txtTimKiem.Clear();
        await LoadCustomersAsync(selectCustomerId: entity.CustomerId > 0 ? entity.CustomerId : null);

        MessageBox.Show(this, "Đã thêm khách hàng mới thành công.", Text,
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    });

    private async void btnCapNhat_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        if (!int.TryParse(txtMaKH.Text, out int customerId) || customerId <= 0)
        {
            MessageBox.Show(this, "Vui lòng chọn một khách hàng trên lưới để cập nhật.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var entity = BuildCustomerFromInputs(customerId);
        await customerService.UpdateAsync(entity);
        await LoadCustomersAsync(txtTimKiem.Text.Trim(), customerId);

        MessageBox.Show(this, "Đã cập nhật thông tin khách hàng thành công.", Text,
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    });

    private async void btnXoa_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        var selected = GetSelectedCustomer();
        if (selected is null && !int.TryParse(txtMaKH.Text, out _))
        {
            MessageBox.Show(this, "Vui lòng chọn một khách hàng trên lưới để xóa.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int customerId = selected?.CustomerId ?? int.Parse(txtMaKH.Text);
        string displayName = selected?.FullName ?? txtHoTen.Text.Trim();

        if (!FormActions.Confirm(this, $"Bạn có chắc muốn xóa khách hàng '{displayName}' không?"))
            return;

        await customerService.DeleteAsync(customerId);
        await LoadCustomersAsync(txtTimKiem.Text.Trim());

        MessageBox.Show(this, "Đã xóa khách hàng thành công.", Text,
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    });

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        suppressSelectionChanged = true;
        dgvKhachHang.ClearSelection();
        suppressSelectionChanged = false;

        ClearInputsOnly();
        ClearHistoryGrid();
        txtHoTen.Focus();
    }

    private async void btnTimKiem_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        await LoadCustomersAsync(txtTimKiem.Text.Trim());
    });

    private async void btnTatCa_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        txtTimKiem.Clear();
        await LoadCustomersAsync();
    });

    private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnTimKiem.PerformClick();
        }
    }

    private void btnDong_Click(object? sender, EventArgs e) => Close();

    private static string FormatRoomType(RoomType? roomType) => roomType switch
    {
        RoomType.Single => "Phòng đơn",
        RoomType.Double => "Phòng đôi",
        RoomType.VIP => "Phòng VIP",
        RoomType.Suite => "Phòng Suite",
        _ => "---"
    };

    private static string FormatBookingStatus(BookingStatus status) => status switch
    {
        BookingStatus.Confirmed => "Đã xác nhận",
        BookingStatus.CheckedIn => "Đã nhận phòng",
        BookingStatus.CheckedOut => "Đã trả phòng",
        BookingStatus.Cancelled => "Đã hủy",
        _ => status.ToString()
    };
}
