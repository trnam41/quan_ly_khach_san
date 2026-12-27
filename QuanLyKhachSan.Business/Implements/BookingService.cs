using QuanLyKhachSan.DataAccess;
using QuanLyKhachSan.DataAccess.Entities;
using QuanLyKhachSan.DataAccess.Utilities;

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

    public Task<IReadOnlyList<Booking>> GetAllAsync() => _bookings.GetAllAsync();

    public Task<IReadOnlyList<Booking>> GetByRangeAsync(DateTime from, DateTime to, BookingStatus? status)
    {
        if (to < from)
            throw new ArgumentException("Ngày kết thúc không được nhỏ hơn ngày bắt đầu.");

        return _bookings.GetByRangeAsync(from, to, status);
    }

    public async Task<int> CreateAsync(Booking booking, List<BookingDetail> bookingDetails)
    {
        ArgumentNullException.ThrowIfNull(booking);

        if (booking.CheckOutDate <= booking.CheckInDate)
            throw new ArgumentException("Ngày trả phòng phải sau ngày nhận phòng.");

        EntityValidator.ThrowIfInvalid(booking.IsInValid());

        if (bookingDetails is { Count: > 0 })
        {
            foreach (var detail in bookingDetails)
            {
                EntityValidator.ThrowIfInvalid(detail.IsInValid());
                if (detail.Quantity <= 0)
                    throw new ArgumentException("Số lượng dịch vụ phải lớn hơn 0.");
                if (detail.UnitPrice < 0)
                    throw new ArgumentException("Đơn giá dịch vụ không được âm.");
            }
        }

        await _database.BeginTransactionAsync();
        try
        {
            var room = await _rooms.GetByIdAsync(booking.RoomId)
                ?? throw new InvalidOperationException("Không tìm thấy phòng đã chọn.");

            if (room.Status == RoomStatus.Maintenance)
                throw new InvalidOperationException($"Phòng {room.RoomNumber} đang bảo trì, không thể đặt.");

            bool hasOverlap = await _bookings.HasOverlapAsync(
                booking.RoomId,
                booking.CheckInDate,
                booking.CheckOutDate);

            if (hasOverlap)
                throw new InvalidOperationException($"Phòng {room.RoomNumber} đã có lịch đặt trùng trong khoảng ngày đã chọn.");

            // Lưu phiếu đặt ở trạng thái Confirmed (chỉ đổi Rooms.Status sang Occupied khi Check-in)
            var newBooking = new Booking
            {
                CustomerId = booking.CustomerId,
                RoomId = booking.RoomId,
                UserId = booking.UserId,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                Status = BookingStatus.Confirmed,
                TotalAmount = 0m,
                CreatedAt = DateTime.Now
            };

            int bookingId = await _bookings.AddAsync(newBooking);

            if (bookingDetails is { Count: > 0 })
            {
                var detailItems = bookingDetails.Select(d => new BookingDetail
                {
                    BookingId = bookingId,
                    ServiceId = d.ServiceId,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice
                }).ToList();

                await _details.AddRangeAsync(detailItems);
            }

            await _database.CommitTransactionAsync();
            return bookingId;
        }
        catch
        {
            await _database.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task CheckInAsync(int bookingId)
    {
        if (bookingId <= 0)
            throw new ArgumentException("Mã phiếu đặt phòng không hợp lệ.");

        await _database.BeginTransactionAsync();
        try
        {
            var booking = await _bookings.GetByIdAsync(bookingId)
                ?? throw new InvalidOperationException($"Không tìm thấy phiếu đặt phòng #{bookingId}.");

            if (booking.Status != BookingStatus.Confirmed)
                throw new InvalidOperationException("Chỉ có thể nhận phòng (Check-in) cho phiếu ở trạng thái 'Đã xác nhận'.");

            var room = await _rooms.GetByIdAsync(booking.RoomId)
                ?? throw new InvalidOperationException($"Không tìm thấy phòng của phiếu đặt #{bookingId}.");

            if (room.Status == RoomStatus.Maintenance)
                throw new InvalidOperationException($"Phòng {room.RoomNumber} đang bảo trì, không thể nhận phòng.");

            if (room.Status == RoomStatus.Occupied)
                throw new InvalidOperationException($"Phòng {room.RoomNumber} đang có khách lưu trú. Vui lòng thực hiện Check-out đơn hiện tại trước.");

            booking.Status = BookingStatus.CheckedIn;
            room.Status = RoomStatus.Occupied;

            await _bookings.UpdateAsync(booking);
            await _rooms.UpdateAsync(room);

            await _database.CommitTransactionAsync();
        }
        catch
        {
            await _database.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task CancelAsync(int bookingId)
    {
        if (bookingId <= 0)
            throw new ArgumentException("Mã phiếu đặt phòng không hợp lệ.");

        await _database.BeginTransactionAsync();
        try
        {
            var booking = await _bookings.GetByIdAsync(bookingId)
                ?? throw new InvalidOperationException($"Không tìm thấy phiếu đặt phòng #{bookingId}.");

            if (booking.Status != BookingStatus.Confirmed)
                throw new InvalidOperationException("Chỉ có thể hủy phiếu đặt phòng ở trạng thái 'Đã xác nhận'.");

            booking.Status = BookingStatus.Cancelled;
            await _bookings.UpdateAsync(booking);

            // Trả phòng về Available nếu phòng đang bị giữ mà không còn đơn CheckedIn nào khác
            var room = await _rooms.GetByIdAsync(booking.RoomId);
            if (room is not null && room.Status == RoomStatus.Occupied)
            {
                var allBookings = await _bookings.GetAllAsync();
                bool hasOtherCheckedIn = allBookings.Any(b =>
                    b.BookingId != booking.BookingId
                    && b.RoomId == room.RoomId
                    && b.Status == BookingStatus.CheckedIn);

                if (!hasOtherCheckedIn)
                {
                    room.Status = RoomStatus.Available;
                    await _rooms.UpdateAsync(room);
                }
            }

            await _database.CommitTransactionAsync();
        }
        catch
        {
            await _database.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<decimal> CheckOutAsync(int bookingId)
    {
        if (bookingId <= 0)
            throw new ArgumentException("Mã phiếu đặt phòng không hợp lệ.");

        await _database.BeginTransactionAsync();
        try
        {
            var booking = await _bookings.GetByIdAsync(bookingId)
                ?? throw new InvalidOperationException($"Không tìm thấy phiếu đặt phòng #{bookingId}.");

            if (booking.Status != BookingStatus.CheckedIn)
                throw new InvalidOperationException("Chỉ có thể trả phòng (Check-out) cho phiếu ở trạng thái 'Đã nhận phòng'.");

            var room = await _rooms.GetByIdAsync(booking.RoomId)
                ?? throw new InvalidOperationException($"Không tìm thấy phòng của phiếu đặt #{bookingId}.");

            var bookingDetails = await _details.GetByBookingIdAsync(bookingId);

            int nights = Math.Max(1, (booking.CheckOutDate.Date - booking.CheckInDate.Date).Days);
            decimal roomAmount = nights * room.PricePerNight;
            decimal serviceAmount = bookingDetails.Sum(d => d.Quantity * d.UnitPrice);
            decimal totalAmount = roomAmount + serviceAmount;

            booking.TotalAmount = totalAmount;
            booking.Status = BookingStatus.CheckedOut;
            room.Status = RoomStatus.Available;

            await _bookings.UpdateAsync(booking);
            await _rooms.UpdateAsync(room);

            await _database.CommitTransactionAsync();
            return totalAmount;
        }
        catch
        {
            await _database.RollbackTransactionAsync();
            throw;
        }
    }
}
