using Microsoft.Extensions.DependencyInjection;
using QuanLyKhachSan.Business;
using QuanLyKhachSan.Business.Implements;
using QuanLyKhachSan.DataAccess;
using QuanLyKhachSan.DataAccess.Implements;

namespace QuanLyKhachSan.View;

internal static class ServiceRegistration
{
    public static IServiceCollection AddHotelServices(this IServiceCollection services)
    {
        // BASE
        services.AddDbContext<HotelDbContext>();
        services.AddScoped<IDataBaseDAO, DataBaseDAO>();

        // TV1: Tài khoản & Phòng
        services.AddScoped<IUserDAO, UserDAO>();
        services.AddScoped<IRoomDAO, RoomDAO>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRoomService, RoomService>();

        // TV2: Khách hàng, Dịch vụ & Báo cáo
        services.AddScoped<ICustomerDAO, CustomerDAO>();
        services.AddScoped<IHotelServiceDAO, HotelServiceDAO>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IServiceCatalogService, ServiceCatalogService>();
        services.AddScoped<IReportService, ReportService>();

        // TV3: Đặt phòng, Check-in & Check-out
        services.AddScoped<IBookingDAO, BookingDAO>();
        services.AddScoped<IBookingDetailDAO, BookingDetailDAO>();
        services.AddScoped<IBookingService, BookingService>();

        return services;
    }
}