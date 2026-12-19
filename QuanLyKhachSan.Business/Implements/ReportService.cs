using QuanLyKhachSan.DataAccess;
using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.Business.Implements;

public sealed class ReportService(IBookingDAO bookings) : IReportService
{
    public async Task<IReadOnlyList<RevenueReportItem>> GetRevenueByRangeAsync(DateTime from, DateTime to, bool groupByMonth)
    {
        DateTime startDate = from.Date;
        DateTime endDate = to.Date.AddDays(1).AddTicks(-1);

        if (startDate > to.Date)
            throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");

        var list = await bookings.GetByRangeAsync(startDate, endDate, BookingStatus.CheckedOut);
        var checkedOutBookings = list.Where(b => b.Status == BookingStatus.CheckedOut);

        if (groupByMonth)
        {
            return checkedOutBookings
                .GroupBy(b => (b.CheckOutDate.Year, b.CheckOutDate.Month))
                .OrderBy(g => g.Key.Year)
                .ThenBy(g => g.Key.Month)
                .Select(g => new RevenueReportItem(
                    Period: $"{g.Key.Month:D2}/{g.Key.Year}",
                    BookingCount: g.Count(),
                    TotalRevenue: g.Sum(b => b.TotalAmount)))
                .ToList();
        }

        return checkedOutBookings
            .GroupBy(b => b.CheckOutDate.Date)
            .OrderBy(g => g.Key)
            .Select(g => new RevenueReportItem(
                Period: g.Key.ToString("dd/MM/yyyy"),
                BookingCount: g.Count(),
                TotalRevenue: g.Sum(b => b.TotalAmount)))
            .ToList();
    }
}
