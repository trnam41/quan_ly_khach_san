using QuanLyKhachSan.Business;

namespace QuanLyKhachSan.View;

public partial class frmDangNhap : Form
{
    private readonly IAuthService authService = null!;

    public frmDangNhap() => InitializeComponent();

    public frmDangNhap(IAuthService authService) : this()
    {
        this.authService = authService;
    }

    private async void btnDangNhap_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        var user = await authService.SignInAsync(txtTenDangNhap.Text.Trim(), txtMatKhau.Text);
        if (user is null)
        {
            MessageBox.Show(this, "Tên đăng nhập hoặc mật khẩu không đúng.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMatKhau.Clear();
            txtMatKhau.Focus();
            return;
        }

        Program.CurrentUser = user;
        if (Owner is frmChinh mainForm)
            mainForm.ApplySignedInState(user);

        DialogResult = DialogResult.OK;
    });

    private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e) =>
        txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;

    private void btnDong_Click(object? sender, EventArgs e) => Close();
}