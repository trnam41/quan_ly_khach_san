using QuanLyKhachSan.Business;

namespace QuanLyKhachSan.View;

public partial class frmNhanVien : Form
{
    private readonly IAuthService authService = null!;
    public frmNhanVien() => InitializeComponent();
    public frmNhanVien(IAuthService authService) : this()
    {
        this.authService = authService;
        Text = "Quản lý Nhân viên";
    }
}