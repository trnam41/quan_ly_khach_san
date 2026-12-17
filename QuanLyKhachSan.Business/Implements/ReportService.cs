using QuanLyKhachSan.DataAccess;

namespace QuanLyKhachSan.Business.Implements;

public sealed class ReportService(IBookingDAO bookings) : IReportService
{
    private readonly IBookingDAO _bookings = bookings;

    public Task<IReadOnlyList<RevenueReportItem>> GetRevenueByRangeAsync(DateTime from, DateTime to, bool groupByMonth) =>
        throw new NotImplementedException("TV2 sẽ cài đặt");
}