using QuanLyKhachSan.Business;

namespace QuanLyKhachSan.View;

public partial class frmPhong : Form
{
    private readonly IRoomService roomService = null!;
    public frmPhong() => InitializeComponent();
    public frmPhong(IRoomService roomService) : this()
    {
        this.roomService = roomService;
        Text = "Quản lý Phòng";
    }
}