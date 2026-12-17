using QuanLyKhachSan.DataAccess;
using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.Business.Implements;

public sealed class ServiceCatalogService(IHotelServiceDAO services) : IServiceCatalogService
{
    private readonly IHotelServiceDAO _services = services;

    public Task<IReadOnlyList<HotelService>> GetAllAsync() => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task<IReadOnlyList<HotelService>> GetActiveAsync() => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task AddAsync(HotelService service) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task UpdateAsync(HotelService service) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task DeleteAsync(int serviceId) => throw new NotImplementedException("TV2 sẽ cài đặt");
}