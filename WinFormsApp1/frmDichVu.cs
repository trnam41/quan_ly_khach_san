using QuanLyKhachSan.Business;
using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.View;

public partial class frmDichVu : Form
{
    private readonly IServiceCatalogService serviceCatalog = null!;
    private IReadOnlyList<HotelService> allServices = Array.Empty<HotelService>();
    private bool suppressSelectionChanged;

    public frmDichVu() => InitializeComponent();

    public frmDichVu(IServiceCatalogService serviceCatalog) : this()
    {
        this.serviceCatalog = serviceCatalog;
        Text = "Danh mục Dịch vụ";
    }

    private sealed class ServiceGridRow
    {
        public ServiceGridRow(int serviceId, string serviceName, string unit, decimal unitPrice, string statusText, HotelService source)
        {
            ServiceId = serviceId;
            ServiceName = serviceName;
            Unit = unit;
            UnitPrice = unitPrice;
            StatusText = statusText;
            Source = source;
        }

        public int ServiceId { get; }
        public string ServiceName { get; }
        public string Unit { get; }
        public decimal UnitPrice { get; }
        public string StatusText { get; }
        public HotelService Source { get; }
    }

    private async void frmDichVu_Load(object? sender, EventArgs e)
    {
        if (DesignMode || serviceCatalog is null)
            return;

        suppressSelectionChanged = true;
        cboLocTrangThai.SelectedIndex = 0;
        suppressSelectionChanged = false;

        await FormActions.RunAsync(this, async () => await ReloadServicesAsync());
    }

    private async Task ReloadServicesAsync(int? selectServiceId = null)
    {
        allServices = await serviceCatalog.GetAllAsync();
        BindFilteredGrid(selectServiceId);
    }

    private void BindFilteredGrid(int? selectServiceId = null)
    {
        IEnumerable<HotelService> filtered = allServices;

        string keyword = txtTimKiem.Text.Trim();
        if (!string.IsNullOrEmpty(keyword))
        {
            filtered = filtered.Where(s =>
                s.ServiceName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || s.Unit.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (cboLocTrangThai.SelectedIndex == 1)
            filtered = filtered.Where(s => s.IsActive);
        else if (cboLocTrangThai.SelectedIndex == 2)
            filtered = filtered.Where(s => !s.IsActive);

        var rows = filtered
            .Select(s => new ServiceGridRow(
                s.ServiceId,
                s.ServiceName,
                s.Unit,
                s.UnitPrice,
                s.IsActive ? "Đang cung cấp" : "Ngưng cung cấp",
                s))
            .ToList();

        suppressSelectionChanged = true;
        FormActions.Bind(dgvDichVu, rows);
        grpDanhSach.Text = $"Danh sách dịch vụ khách sạn ({rows.Count} dịch vụ)";

        DataGridViewRow? targetRow = null;
        if (selectServiceId.HasValue)
        {
            foreach (DataGridViewRow row in dgvDichVu.Rows)
            {
                if (row.DataBoundItem is ServiceGridRow item && item.ServiceId == selectServiceId.Value)
                {
                    targetRow = row;
                    break;
                }
            }
        }
        else if (dgvDichVu.Rows.Count > 0)
        {
            targetRow = dgvDichVu.Rows[0];
        }

        dgvDichVu.ClearSelection();
        if (targetRow is not null)
        {
            targetRow.Selected = true;
            if (targetRow.Cells.Count > 0)
                dgvDichVu.CurrentCell = targetRow.Cells[0];
        }

        suppressSelectionChanged = false;
        ApplySelectedRowToInputs();
    }

    private HotelService? GetSelectedService()
    {
        if (dgvDichVu.CurrentRow?.DataBoundItem is ServiceGridRow current && dgvDichVu.CurrentRow.Selected)
            return current.Source;

        if (dgvDichVu.SelectedRows.Count > 0 && dgvDichVu.SelectedRows[0].DataBoundItem is ServiceGridRow selected)
            return selected.Source;

        return null;
    }

    private void ApplySelectedRowToInputs()
    {
        var selected = GetSelectedService();
        if (selected is null)
        {
            ClearInputsOnly();
            return;
        }

        txtMaDichVu.Text = selected.ServiceId.ToString();
        txtTenDichVu.Text = selected.ServiceName;
        cboDonVi.Text = selected.Unit;
        nudDonGia.Value = Math.Clamp(selected.UnitPrice, nudDonGia.Minimum, nudDonGia.Maximum);
        chkDangCungCap.Checked = selected.IsActive;
    }

    private void ClearInputsOnly()
    {
        txtMaDichVu.Clear();
        txtTenDichVu.Clear();
        cboDonVi.Text = "Lần";
        nudDonGia.Value = 0m;
        chkDangCungCap.Checked = true;
    }

    private HotelService BuildEntityFromInputs(int serviceId = 0) => new()
    {
        ServiceId = serviceId,
        ServiceName = txtTenDichVu.Text.Trim(),
        Unit = cboDonVi.Text.Trim(),
        UnitPrice = nudDonGia.Value,
        IsActive = chkDangCungCap.Checked
    };

    private void dgvDichVu_SelectionChanged(object? sender, EventArgs e)
    {
        if (suppressSelectionChanged)
            return;

        ApplySelectedRowToInputs();
    }

    private void dgvDichVu_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvDichVu.Rows.Count)
            return;

        if (dgvDichVu.Rows[e.RowIndex].DataBoundItem is ServiceGridRow item && !item.Source.IsActive)
        {
            e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
            e.CellStyle.SelectionForeColor = Color.FromArgb(241, 245, 249);
        }
    }

    private async void btnThem_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        var entity = BuildEntityFromInputs();
        await serviceCatalog.AddAsync(entity);
        await ReloadServicesAsync(entity.ServiceId > 0 ? entity.ServiceId : null);

        MessageBox.Show(this, "Đã thêm dịch vụ mới thành công.", Text,
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    });

    private async void btnCapNhat_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        if (!int.TryParse(txtMaDichVu.Text, out int serviceId) || serviceId <= 0)
        {
            MessageBox.Show(this, "Vui lòng chọn một dịch vụ trên lưới để cập nhật.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var entity = BuildEntityFromInputs(serviceId);
        await serviceCatalog.UpdateAsync(entity);
        await ReloadServicesAsync(serviceId);

        MessageBox.Show(this, "Đã cập nhật thông tin dịch vụ thành công.", Text,
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    });

    private async void btnXoa_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        var selected = GetSelectedService();
        if (selected is null && (!int.TryParse(txtMaDichVu.Text, out int parsedId) || (selected = allServices.FirstOrDefault(s => s.ServiceId == parsedId)) is null))
        {
            MessageBox.Show(this, "Vui lòng chọn một dịch vụ trên lưới để xóa.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!FormActions.Confirm(this, $"Bạn có chắc muốn xóa dịch vụ '{selected.ServiceName}' không?"))
            return;

        int targetId = selected.ServiceId;
        await serviceCatalog.DeleteAsync(targetId);
        await ReloadServicesAsync(targetId);

        var afterDelete = allServices.FirstOrDefault(s => s.ServiceId == targetId);
        if (afterDelete is not null && !afterDelete.IsActive)
        {
            MessageBox.Show(this,
                $"Dịch vụ '{selected.ServiceName}' đã phát sinh trong đơn đặt phòng nên được chuyển sang trạng thái 'Ngưng cung cấp' thay vì xóa cứng.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show(this, "Đã xóa dịch vụ thành công.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    });

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        suppressSelectionChanged = true;
        dgvDichVu.ClearSelection();
        suppressSelectionChanged = false;

        ClearInputsOnly();
        txtTenDichVu.Focus();
    }

    private void btnTimKiem_Click(object? sender, EventArgs e) => BindFilteredGrid();

    private void cboLocTrangThai_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (suppressSelectionChanged)
            return;

        BindFilteredGrid();
    }

    private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            BindFilteredGrid();
        }
    }

    private async void btnTaiLai_Click(object? sender, EventArgs e) => await FormActions.RunAsync(this, async () =>
    {
        txtTimKiem.Clear();
        suppressSelectionChanged = true;
        cboLocTrangThai.SelectedIndex = 0;
        suppressSelectionChanged = false;

        await ReloadServicesAsync();
    });

    private void btnDong_Click(object? sender, EventArgs e) => Close();
}
