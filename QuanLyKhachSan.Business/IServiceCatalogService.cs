using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.Business;

public interface IServiceCatalogService
{
    Task<IReadOnlyList<HotelService>> GetAllAsync();
    Task<IReadOnlyList<HotelService>> GetActiveAsync();
    Task AddAsync(HotelService service);
    Task UpdateAsync(HotelService service);
    Task DeleteAsync(int serviceId);
}