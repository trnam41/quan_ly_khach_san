using Microsoft.EntityFrameworkCore.Design;
using QuanLyKhachSan.DataAccess;

namespace QuanLyKhachSan.View;

public sealed class HotelDesignTimeFactory : IDesignTimeDbContextFactory<HotelDbContext>
{
    public HotelDbContext CreateDbContext(string[] args) => new();
}