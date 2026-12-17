using QuanLyKhachSan.Business;

namespace QuanLyKhachSan.View;

public partial class frmDichVu : Form
{
    private readonly IServiceCatalogService serviceCatalog = null!;
    public frmDichVu() => InitializeComponent();
    public frmDichVu(IServiceCatalogService serviceCatalog) : this()
    {
        this.serviceCatalog = serviceCatalog;
        Text = "Danh mục Dịch vụ";
    }
}