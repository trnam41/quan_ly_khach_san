using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DataAccess.Entities;
using QuanLyKhachSan.DataAccess.Utilities;

namespace QuanLyKhachSan.DataAccess.Implements;

public class HotelServiceDAO(HotelDbContext context) : IHotelServiceDAO
{
    public async Task<IReadOnlyList<HotelService>> GetAllAsync()
    {
        return await context.HotelServices.AsNoTracking()
            .OrderBy(s => s.ServiceId)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<HotelService>> GetActiveAsync()
    {
        return await context.HotelServices.AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.ServiceName)
            .ToListAsync();
    }

    public async Task<HotelService?> GetByIdAsync(int id)
    {
        return await context.HotelServices.AsNoTracking()
            .FirstOrDefaultAsync(s => s.ServiceId == id);
    }

    public async Task<bool> HasUsageAsync(int serviceId)
    {
        return await context.BookingDetails.AsNoTracking()
            .AnyAsync(d => d.ServiceId == serviceId);
    }

    public async Task AddAsync(HotelService entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        await context.HotelServices.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(HotelService entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        var existing = await context.HotelServices.FirstOrDefaultAsync(s => s.ServiceId == entity.ServiceId)
            ?? throw new InvalidOperationException($"Không tìm thấy dịch vụ có mã '{entity.ServiceId}'.");

        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await context.HotelServices.FirstOrDefaultAsync(s => s.ServiceId == id)
            ?? throw new InvalidOperationException($"Không tìm thấy dịch vụ có mã '{id}'.");

        context.HotelServices.Remove(existing);
        await context.SaveChangesAsync();
    }
}
