using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.DataAccess;

public interface IBookingDAO
{
    Task<IReadOnlyList<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(int customerId);
    Task<IReadOnlyList<Booking>> GetByRangeAsync(DateTime from, DateTime to, BookingStatus? status);
    Task<bool> HasOverlapAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null);
    Task<int> AddAsync(Booking entity);
    Task UpdateAsync(Booking entity);
}