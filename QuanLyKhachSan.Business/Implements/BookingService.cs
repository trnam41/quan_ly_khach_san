using QuanLyKhachSan.DataAccess;
using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.Business.Implements;

public sealed class BookingService(
    IBookingDAO bookings,
    IBookingDetailDAO details,
    IRoomDAO rooms,
    IDataBaseDAO database) : IBookingService
{
    private readonly IBookingDAO _bookings = bookings;
    private readonly IBookingDetailDAO _details = details;
    private readonly IRoomDAO _rooms = rooms;
    private readonly IDataBaseDAO _database = database;

    public Task<IReadOnlyList<Booking>> GetAllAsync() => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task<IReadOnlyList<Booking>> GetByRangeAsync(DateTime from, DateTime to, BookingStatus? status) => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task<int> CreateAsync(Booking booking, List<BookingDetail> bookingDetails) => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task CheckInAsync(int bookingId) => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task CancelAsync(int bookingId) => throw new NotImplementedException("TV3 sẽ cài đặt");
    public Task<decimal> CheckOutAsync(int bookingId) => throw new NotImplementedException("TV3 sẽ cài đặt");
}