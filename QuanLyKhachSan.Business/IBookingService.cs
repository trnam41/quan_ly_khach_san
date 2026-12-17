using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.Business;

public interface IBookingService
{
    Task<IReadOnlyList<Booking>> GetAllAsync();
    Task<IReadOnlyList<Booking>> GetByRangeAsync(DateTime from, DateTime to, BookingStatus? status);
    Task<int> CreateAsync(Booking booking, List<BookingDetail> details);
    Task CheckInAsync(int bookingId);
    Task CancelAsync(int bookingId);
    Task<decimal> CheckOutAsync(int bookingId);
}