#nullable disable

namespace QuanLyKhachSan.View;

partial class frmDangNhap
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTieuDe;
    private Label lblTenDangNhap;
    private TextBox txtTenDangNhap;
    private Label lblMatKhau;
    private TextBox txtMatKhau;
    private CheckBox chkHienMatKhau;
    private Button btnDangNhap;
    private Button btnDong;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTieuDe = new Label();
        lblTenDangNhap = new Label();
        txtTenDangNhap = new TextBox();
        lblMatKhau = new Label();
        txtMatKhau = new TextBox();
        chkHienMatKhau = new CheckBox();
        btnDangNhap = new Button();
        btnDong = new Button();
        SuspendLayout();

        lblTieuDe.Dock = DockStyle.Top;
        lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTieuDe.Height = 55;
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Text = "ĐĂNG NHẬP HỆ THỐNG";
        lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

        lblTenDangNhap.AutoSize = true;
        lblTenDangNhap.Location = new Point(35, 75);
        lblTenDangNhap.Name = "lblTenDangNhap";
        lblTenDangNhap.Text = "Tên đăng nhập:";

        txtTenDangNhap.Location = new Point(150, 72);
        txtTenDangNhap.Name = "txtTenDangNhap";
        txtTenDangNhap.Size = new Size(210, 27);
        txtTenDangNhap.TabIndex = 0;

        lblMatKhau.AutoSize = true;
        lblMatKhau.Location = new Point(35, 118);
        lblMatKhau.Name = "lblMatKhau";
        lblMatKhau.Text = "Mật khẩu:";

        txtMatKhau.Location = new Point(150, 115);
        txtMatKhau.Name = "txtMatKhau";
        txtMatKhau.Size = new Size(210, 27);
        txtMatKhau.TabIndex = 1;
        txtMatKhau.UseSystemPasswordChar = true;

        chkHienMatKhau.AutoSize = true;
        chkHienMatKhau.Location = new Point(150, 152);
        chkHienMatKhau.Name = "chkHienMatKhau";
        chkHienMatKhau.TabIndex = 2;
        chkHienMatKhau.Text = "Hiện mật khẩu";
        chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;

        btnDangNhap.Location = new Point(150, 190);
        btnDangNhap.Name = "btnDangNhap";
        btnDangNhap.Size = new Size(105, 34);
        btnDangNhap.TabIndex = 3;
        btnDangNhap.Text = "Đăng nhập";
        btnDangNhap.Click += btnDangNhap_Click;

        btnDong.Location = new Point(265, 190);
        btnDong.Name = "btnDong";
        btnDong.Size = new Size(95, 34);
        btnDong.TabIndex = 4;
        btnDong.Text = "Đóng";
        btnDong.Click += btnDong_Click;

        AcceptButton = btnDangNhap;
        CancelButton = btnDong;
        ClientSize = new Size(400, 250);
        Controls.Add(btnDong);
        Controls.Add(btnDangNhap);
        Controls.Add(chkHienMatKhau);
        Controls.Add(txtMatKhau);
        Controls.Add(lblMatKhau);
        Controls.Add(txtTenDangNhap);
        Controls.Add(lblTenDangNhap);
        Controls.Add(lblTieuDe);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmDangNhap";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đăng nhập hệ thống";
        ResumeLayout(false);
        PerformLayout();
    }
}