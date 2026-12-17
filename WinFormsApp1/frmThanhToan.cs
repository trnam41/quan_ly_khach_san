using QuanLyKhachSan.Business;

namespace QuanLyKhachSan.View;

public partial class frmThanhToan : Form
{
    private readonly IBookingService bookingService = null!;
    public frmThanhToan() => InitializeComponent();
    public frmThanhToan(IBookingService bookingService) : this()
    {
        this.bookingService = bookingService;
        Text = "Check-out & Thanh toán";
    }
}