using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.View;

public partial class frmChinh : Form
{
    private readonly IFormDialogs dialogs = null!;
    private User? account;

    public frmChinh() => InitializeComponent();

    internal frmChinh(IFormDialogs dialogs) : this()
    {
        this.dialogs = dialogs;
    }

    private void frmChinh_Load(object? sender, EventArgs e)
    {
        lblThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
    }

    private void tmrDongHo_Tick(object? sender, EventArgs e)
    {
        lblThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
    }

    private void mnuDangNhap_Click(object? sender, EventArgs e)
    {
        if (account is null)
        {
            dialogs.Show<frmDangNhap, DialogResult>(form => form.ShowDialog(this));
            return;
        }

        // Đăng xuất
        Program.CurrentUser = null;
        account = null;
        Text = "Hệ thống Quản lý Khách sạn";
        mnuDangNhap.Text = "Đăng nhập";
        mnuQuanLy.Enabled = false;
        mnuQuanTri.Enabled = false;
        mnuQuanTri.Visible = true;
        mnuThongKe.Enabled = false;
        mnuThongKe.Visible = true;
        lblNguoiDung.Text = "Chưa đăng nhập";
        lblVaiTro.Text = "Vai trò: ---";
    }

    internal void ApplySignedInState(User user)
    {
        account = user;
        bool isAdmin = user.Role == UserRole.Admin;
        string roleName = isAdmin ? "Quản trị viên" : "Lễ tân";

        Text = $"Hệ thống Quản lý Khách sạn — {user.FullName} ({roleName})";
        mnuDangNhap.Text = "Đăng xuất";
        mnuQuanLy.Enabled = true;

        // Phân quyền: Lễ tân không thấy menu Quản trị & Báo cáo
        mnuQuanTri.Visible = isAdmin;
        mnuQuanTri.Enabled = isAdmin;
        mnuThongKe.Visible = isAdmin;
        mnuThongKe.Enabled = isAdmin;

        lblNguoiDung.Text = $"Nhân viên: {user.FullName}";
        lblVaiTro.Text = $"Vai trò: {roleName}";
    }

    private void Open<T>() where T : Form
    {
        if (account is null)
            return;

        dialogs.Show<T, DialogResult>(form => form.ShowDialog(this));
    }

    private void mnuPhong_Click(object? sender, EventArgs e) => Open<frmPhong>();
    private void mnuKhachHang_Click(object? sender, EventArgs e) => Open<frmKhachHang>();
    private void mnuDichVu_Click(object? sender, EventArgs e) => Open<frmDichVu>();
    private void mnuDatPhong_Click(object? sender, EventArgs e) => Open<frmDatPhong>();
    private void mnuThanhToan_Click(object? sender, EventArgs e) => Open<frmThanhToan>();
    private void mnuNhanVien_Click(object? sender, EventArgs e) => Open<frmNhanVien>();
    private void mnuBaoCao_Click(object? sender, EventArgs e) => Open<frmBaoCao>();
}