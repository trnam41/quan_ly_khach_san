using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DataAccess.Entities;
using QuanLyKhachSan.DataAccess.Utilities;

namespace QuanLyKhachSan.DataAccess.Implements;

public class RoomDAO(HotelDbContext context) : IRoomDAO
{
    public async Task<IReadOnlyList<Room>> GetAllAsync()
    {
        return await context.Rooms.AsNoTracking()
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        return await context.Rooms.AsNoTracking()
            .FirstOrDefaultAsync(r => r.RoomId == id);
    }

    public async Task<Room?> GetByRoomNumberAsync(string roomNumber)
    {
        if (string.IsNullOrWhiteSpace(roomNumber))
            return null;

        return await context.Rooms.AsNoTracking()
            .FirstOrDefaultAsync(r => r.RoomNumber == roomNumber);
    }

    public async Task<IReadOnlyList<Room>> SearchAsync(RoomType? type, RoomStatus? status, int? floor)
    {
        IQueryable<Room> query = context.Rooms.AsNoTracking();

        if (type.HasValue)
            query = query.Where(r => r.RoomType == type.Value);
        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);
        if (floor.HasValue)
            query = query.Where(r => r.Floor == floor.Value);

        return await query.OrderBy(r => r.RoomNumber).ToListAsync();
    }

    public async Task<IReadOnlyList<Room>> GetAvailableRoomsAsync(DateTime from, DateTime to)
    {
        return await context.Rooms.AsNoTracking()
            .Where(r => r.Status != RoomStatus.Maintenance
                && !context.Bookings.Any(b => b.RoomId == r.RoomId
                    && b.Status != BookingStatus.Cancelled
                    && b.Status != BookingStatus.CheckedOut
                    && b.CheckInDate < to
                    && b.CheckOutDate > from))
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();
    }

    public async Task<bool> HasBookingsAsync(int roomId)
    {
        return await context.Bookings.AsNoTracking().AnyAsync(b => b.RoomId == roomId);
    }

    public async Task AddAsync(Room entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        await context.Rooms.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Room entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        var existing = await context.Rooms.FirstOrDefaultAsync(r => r.RoomId == entity.RoomId)
            ?? throw new InvalidOperationException($"Không tìm thấy phòng có mã '{entity.RoomId}'.");

        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await context.Rooms.FirstOrDefaultAsync(r => r.RoomId == id)
            ?? throw new InvalidOperationException($"Không tìm thấy phòng có mã '{id}'.");

        context.Rooms.Remove(existing);
        await context.SaveChangesAsync();
    }
}