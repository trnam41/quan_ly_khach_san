#nullable disable

namespace QuanLyKhachSan.View;

partial class frmChinh
{
    private System.ComponentModel.IContainer components = null;
    private MenuStrip mnsChinh;
    private ToolStripMenuItem mnuDangNhap;
    private ToolStripMenuItem mnuQuanLy;
    private ToolStripMenuItem mnuPhong;
    private ToolStripMenuItem mnuKhachHang;
    private ToolStripMenuItem mnuDichVu;
    private ToolStripMenuItem mnuDatPhong;
    private ToolStripMenuItem mnuThanhToan;
    private ToolStripMenuItem mnuQuanTri;
    private ToolStripMenuItem mnuNhanVien;
    private ToolStripMenuItem mnuThongKe;
    private ToolStripMenuItem mnuBaoCao;
    private StatusStrip stsChinh;
    private ToolStripStatusLabel lblNguoiDung;
    private ToolStripStatusLabel lblVaiTro;
    private ToolStripStatusLabel lblThoiGian;
    private System.Windows.Forms.Timer tmrDongHo;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        mnsChinh = new MenuStrip();
        mnuDangNhap = new ToolStripMenuItem();
        mnuQuanLy = new ToolStripMenuItem();
        mnuPhong = new ToolStripMenuItem();
        mnuKhachHang = new ToolStripMenuItem();
        mnuDichVu = new ToolStripMenuItem();
        mnuDatPhong = new ToolStripMenuItem();
        mnuThanhToan = new ToolStripMenuItem();
        mnuQuanTri = new ToolStripMenuItem();
        mnuNhanVien = new ToolStripMenuItem();
        mnuThongKe = new ToolStripMenuItem();
        mnuBaoCao = new ToolStripMenuItem();
        stsChinh = new StatusStrip();
        lblNguoiDung = new ToolStripStatusLabel();
        lblVaiTro = new ToolStripStatusLabel();
        lblThoiGian = new ToolStripStatusLabel();
        tmrDongHo = new System.Windows.Forms.Timer(components);
        mnsChinh.SuspendLayout();
        stsChinh.SuspendLayout();
        SuspendLayout();

        // MenuStrip
        mnsChinh.Items.AddRange(new ToolStripItem[] { mnuDangNhap, mnuQuanLy, mnuQuanTri, mnuThongKe });
        mnsChinh.Location = new Point(0, 0);
        mnsChinh.Name = "mnsChinh";
        mnsChinh.Size = new Size(1000, 28);
        mnsChinh.TabIndex = 0;

        mnuDangNhap.Name = "mnuDangNhap";
        mnuDangNhap.Text = "Đăng nhập";
        mnuDangNhap.Click += mnuDangNhap_Click;

        mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[]
            { mnuPhong, mnuKhachHang, mnuDichVu, mnuDatPhong, mnuThanhToan });
        mnuQuanLy.Enabled = false;
        mnuQuanLy.Name = "mnuQuanLy";
        mnuQuanLy.Text = "Quản lý";

        mnuPhong.Name = "mnuPhong";
        mnuPhong.Text = "Quản lý Phòng";
        mnuPhong.Click += mnuPhong_Click;

        mnuKhachHang.Name = "mnuKhachHang";
        mnuKhachHang.Text = "Quản lý Khách hàng";
        mnuKhachHang.Click += mnuKhachHang_Click;

        mnuDichVu.Name = "mnuDichVu";
        mnuDichVu.Text = "Danh mục Dịch vụ";
        mnuDichVu.Click += mnuDichVu_Click;

        mnuDatPhong.Name = "mnuDatPhong";
        mnuDatPhong.Text = "Đặt phòng & Check-in";
        mnuDatPhong.Click += mnuDatPhong_Click;

        mnuThanhToan.Name = "mnuThanhToan";
        mnuThanhToan.Text = "Check-out & Thanh toán";
        mnuThanhToan.Click += mnuThanhToan_Click;

        mnuQuanTri.DropDownItems.AddRange(new ToolStripItem[] { mnuNhanVien });
        mnuQuanTri.Enabled = false;
        mnuQuanTri.Name = "mnuQuanTri";
        mnuQuanTri.Text = "Quản trị";

        mnuNhanVien.Name = "mnuNhanVien";
        mnuNhanVien.Text = "Quản lý Nhân viên";
        mnuNhanVien.Click += mnuNhanVien_Click;

        mnuThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuBaoCao });
        mnuThongKe.Enabled = false;
        mnuThongKe.Name = "mnuThongKe";
        mnuThongKe.Text = "Thống kê & Báo cáo";

        mnuBaoCao.Name = "mnuBaoCao";
        mnuBaoCao.Text = "Báo cáo Doanh thu";
        mnuBaoCao.Click += mnuBaoCao_Click;

        // StatusStrip (thanh Bottom)
        stsChinh.Items.AddRange(new ToolStripItem[] { lblNguoiDung, lblVaiTro, lblThoiGian });
        stsChinh.Location = new Point(0, 574);
        stsChinh.Name = "stsChinh";
        stsChinh.Size = new Size(1000, 26);

        lblNguoiDung.BorderSides = ToolStripStatusLabelBorderSides.Right;
        lblNguoiDung.Name = "lblNguoiDung";
        lblNguoiDung.Text = "Chưa đăng nhập";

        lblVaiTro.BorderSides = ToolStripStatusLabelBorderSides.Right;
        lblVaiTro.Name = "lblVaiTro";
        lblVaiTro.Text = "Vai trò: ---";

        lblThoiGian.Name = "lblThoiGian";
        lblThoiGian.Spring = true;
        lblThoiGian.Text = "--/--/---- --:--:--";
        lblThoiGian.TextAlign = ContentAlignment.MiddleRight;

        // Timer
        tmrDongHo.Enabled = true;
        tmrDongHo.Interval = 1000;
        tmrDongHo.Tick += tmrDongHo_Tick;

        // frmChinh
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 600);
        Controls.Add(stsChinh);
        Controls.Add(mnsChinh);
        MainMenuStrip = mnsChinh;
        Name = "frmChinh";
        Text = "Hệ thống Quản lý Khách sạn";
        WindowState = FormWindowState.Maximized;
        Load += frmChinh_Load;
        mnsChinh.ResumeLayout(false);
        mnsChinh.PerformLayout();
        stsChinh.ResumeLayout(false);
        stsChinh.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}