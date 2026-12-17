using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.DataAccess.Implements;

public class HotelServiceDAO(HotelDbContext context) : IHotelServiceDAO
{
    private readonly HotelDbContext _context = context;

    public Task<IReadOnlyList<HotelService>> GetAllAsync() => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task<IReadOnlyList<HotelService>> GetActiveAsync() => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task<HotelService?> GetByIdAsync(int id) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task<bool> HasUsageAsync(int serviceId) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task AddAsync(HotelService entity) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task UpdateAsync(HotelService entity) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task DeleteAsync(int id) => throw new NotImplementedException("TV2 sẽ cài đặt");
}