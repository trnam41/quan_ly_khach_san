using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DataAccess;
using QuanLyKhachSan.DataAccess.Entities;
using QuanLyKhachSan.DataAccess.Utilities;

namespace QuanLyKhachSan.Business.Implements;

public sealed class ServiceCatalogService(IHotelServiceDAO services) : IServiceCatalogService
{
    public Task<IReadOnlyList<HotelService>> GetAllAsync() => services.GetAllAsync();

    public Task<IReadOnlyList<HotelService>> GetActiveAsync() => services.GetActiveAsync();

    public async Task AddAsync(HotelService service)
    {
        Normalize(service);
        EntityValidator.ThrowIfInvalid(service.IsInValid());

        var all = await services.GetAllAsync();
        if (all.Any(s => string.Equals(s.ServiceName, service.ServiceName, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Dịch vụ '{service.ServiceName}' đã tồn tại.");

        await services.AddAsync(service);
    }

    public async Task UpdateAsync(HotelService service)
    {
        Normalize(service);
        EntityValidator.ThrowIfInvalid(service.IsInValid());

        _ = await services.GetByIdAsync(service.ServiceId)
            ?? throw new InvalidOperationException("Không tìm thấy dịch vụ cần cập nhật.");

        var all = await services.GetAllAsync();
        if (all.Any(s => s.ServiceId != service.ServiceId
            && string.Equals(s.ServiceName, service.ServiceName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Tên dịch vụ '{service.ServiceName}' đã thuộc về dịch vụ khác.");
        }

        await services.UpdateAsync(service);
    }

    public async Task DeleteAsync(int serviceId)
    {
        var existing = await services.GetByIdAsync(serviceId)
            ?? throw new InvalidOperationException("Không tìm thấy dịch vụ cần xóa.");

        if (await services.HasUsageAsync(serviceId))
        {
            existing.IsActive = false;
            await services.UpdateAsync(existing);
            return;
        }

        try
        {
            await services.DeleteAsync(serviceId);
        }
        catch (DbUpdateException)
        {
            existing.IsActive = false;
            await services.UpdateAsync(existing);
        }
    }

    private static void Normalize(HotelService service)
    {
        service.ServiceName = service.ServiceName?.Trim() ?? string.Empty;
        service.Unit = service.Unit?.Trim() ?? string.Empty;
    }
}
