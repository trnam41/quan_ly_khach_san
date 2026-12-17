using QuanLyKhachSan.Business;

namespace QuanLyKhachSan.View;

public partial class frmBaoCao : Form
{
    private readonly IReportService reportService = null!;
    public frmBaoCao() => InitializeComponent();
    public frmBaoCao(IReportService reportService) : this()
    {
        this.reportService = reportService;
        Text = "Báo cáo Doanh thu";
    }
}