using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DataAccess.Entities;
using QuanLyKhachSan.DataAccess.Utilities;

namespace QuanLyKhachSan.DataAccess.Implements;

public class BookingDAO(HotelDbContext context) : IBookingDAO
{
    private readonly HotelDbContext _context = context;

    private IQueryable<Booking> QueryWithIncludes() =>
        _context.Bookings.AsNoTracking()
            .Include(b => b.Customer)
            .Include(b => b.Room)
            .Include(b => b.User)
            .Include(b => b.BookingDetails)
                .ThenInclude(d => d.HotelService);

    public async Task<IReadOnlyList<Booking>> GetAllAsync()
    {
        return await QueryWithIncludes()
            .OrderByDescending(b => b.CreatedAt)
            .ThenByDescending(b => b.BookingId)
            .ToListAsync();
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await QueryWithIncludes()
            .FirstOrDefaultAsync(b => b.BookingId == id);
    }

    public async Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(int customerId)
    {
        return await QueryWithIncludes()
            .Where(b => b.CustomerId == customerId)
            .OrderByDescending(b => b.CheckInDate)
            .ThenByDescending(b => b.BookingId)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Booking>> GetByRangeAsync(DateTime from, DateTime to, BookingStatus? status)
    {
        IQueryable<Booking> query = QueryWithIncludes();

        if (status.HasValue)
        {
            query = query.Where(b => b.Status == status.Value);

            if (status.Value == BookingStatus.CheckedOut)
            {
                query = query.Where(b => b.CheckOutDate >= from && b.CheckOutDate <= to);
                return await query
                    .OrderBy(b => b.CheckOutDate)
                    .ThenBy(b => b.BookingId)
                    .ToListAsync();
            }
        }

        query = query.Where(b => b.CheckInDate <= to && b.CheckOutDate >= from);
        return await query
            .OrderByDescending(b => b.CheckInDate)
            .ThenByDescending(b => b.BookingId)
            .ToListAsync();
    }

    public async Task<bool> HasOverlapAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null)
    {
        IQueryable<Booking> query = _context.Bookings.AsNoTracking()
            .Where(b => b.RoomId == roomId
                && b.Status != BookingStatus.Cancelled
                && b.Status != BookingStatus.CheckedOut
                && b.CheckInDate < checkOut
                && b.CheckOutDate > checkIn);

        if (excludeBookingId.HasValue)
            query = query.Where(b => b.BookingId != excludeBookingId.Value);

        return await query.AnyAsync();
    }

    public async Task<int> AddAsync(Booking entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        await _context.Bookings.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity.BookingId;
    }

    public async Task UpdateAsync(Booking entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        var existing = await _context.Bookings.FirstOrDefaultAsync(b => b.BookingId == entity.BookingId)
            ?? throw new InvalidOperationException($"Không tìm thấy phiếu đặt phòng có mã '{entity.BookingId}'.");

        _context.Entry(existing).CurrentValues.SetValues(entity);
        await _context.SaveChangesAsync();
    }
}
