using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.DataAccess;

public interface IHotelServiceDAO
{
    Task<IReadOnlyList<HotelService>> GetAllAsync();
    Task<IReadOnlyList<HotelService>> GetActiveAsync();
    Task<HotelService?> GetByIdAsync(int id);
    Task<bool> HasUsageAsync(int serviceId);
    Task AddAsync(HotelService entity);
    Task UpdateAsync(HotelService entity);
    Task DeleteAsync(int id);
}