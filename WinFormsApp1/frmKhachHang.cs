using QuanLyKhachSan.Business;

namespace QuanLyKhachSan.View;

public partial class frmKhachHang : Form
{
    private readonly ICustomerService customerService = null!;
    public frmKhachHang() => InitializeComponent();
    public frmKhachHang(ICustomerService customerService) : this()
    {
        this.customerService = customerService;
        Text = "Quản lý Khách hàng";
    }
}