using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.DataAccess.Implements;

public class BookingDetailDAO(HotelDbContext context) : IBookingDetailDAO
{
    private readonly HotelDbContext _context = context;

    public Task<IReadOnlyList<BookingDetail>> GetByBookingIdAsync(int bookingId) => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task AddRangeAsync(IEnumerable<BookingDetail> details) => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task DeleteByBookingIdAsync(int bookingId) => throw new NotImplementedException("TV3 sẽ cài đặt");
}