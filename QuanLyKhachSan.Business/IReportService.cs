namespace QuanLyKhachSan.Business;

public sealed record RevenueReportItem(string Period, int BookingCount, decimal TotalRevenue);

public interface IReportService
{
    Task<IReadOnlyList<RevenueReportItem>> GetRevenueByRangeAsync(DateTime from, DateTime to, bool groupByMonth);
}