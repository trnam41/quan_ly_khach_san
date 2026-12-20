using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DataAccess.Entities;
using QuanLyKhachSan.DataAccess.Utilities;

namespace QuanLyKhachSan.DataAccess.Implements;

public class BookingDetailDAO(HotelDbContext context) : IBookingDetailDAO
{
    private readonly HotelDbContext _context = context;

    public async Task<IReadOnlyList<BookingDetail>> GetByBookingIdAsync(int bookingId)
    {
        return await _context.BookingDetails.AsNoTracking()
            .Include(d => d.HotelService)
            .Where(d => d.BookingId == bookingId)
            .OrderBy(d => d.BookingDetailId)
            .ToListAsync();
    }

    public async Task AddRangeAsync(IEnumerable<BookingDetail> details)
    {
        var items = details.ToList();
        if (items.Count == 0)
            return;

        foreach (var item in items)
            EntityValidator.ThrowIfInvalid(item.IsInValid());

        await _context.BookingDetails.AddRangeAsync(items);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteByBookingIdAsync(int bookingId)
    {
        var items = await _context.BookingDetails
            .Where(d => d.BookingId == bookingId)
            .ToListAsync();

        if (items.Count == 0)
            return;

        _context.BookingDetails.RemoveRange(items);
        await _context.SaveChangesAsync();
    }
}
