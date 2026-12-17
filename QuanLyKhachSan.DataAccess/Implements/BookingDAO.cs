using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.DataAccess.Implements;

public class BookingDAO(HotelDbContext context) : IBookingDAO
{
    private readonly HotelDbContext _context = context;

    public Task<IReadOnlyList<Booking>> GetAllAsync() => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task<Booking?> GetByIdAsync(int id) => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(int customerId) => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task<IReadOnlyList<Booking>> GetByRangeAsync(DateTime from, DateTime to, BookingStatus? status) => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task<bool> HasOverlapAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null) => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task<int> AddAsync(Booking entity) => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task UpdateAsync(Booking entity) => throw new NotImplementedException("TV3 sẽ cài đặt");
}