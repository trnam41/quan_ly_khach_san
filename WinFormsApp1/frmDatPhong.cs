using QuanLyKhachSan.Business;

namespace QuanLyKhachSan.View;

public partial class frmDatPhong : Form
{
    private readonly IBookingService bookingService = null!;
    private readonly IRoomService roomService = null!;
    private readonly ICustomerService customerService = null!;
    private readonly IServiceCatalogService serviceCatalog = null!;
    public frmDatPhong() => InitializeComponent();
    public frmDatPhong(IBookingService bookingService, IRoomService roomService,
        ICustomerService customerService, IServiceCatalogService serviceCatalog) : this()
    {
        this.bookingService = bookingService;
        this.roomService = roomService;
        this.customerService = customerService;
        this.serviceCatalog = serviceCatalog;
        Text = "Đặt phòng & Check-in";
    }
}