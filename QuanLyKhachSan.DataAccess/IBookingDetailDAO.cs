using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.DataAccess;

public interface IBookingDetailDAO
{
    Task<IReadOnlyList<BookingDetail>> GetByBookingIdAsync(int bookingId);
    Task AddRangeAsync(IEnumerable<BookingDetail> details);
    Task DeleteByBookingIdAsync(int bookingId);
}