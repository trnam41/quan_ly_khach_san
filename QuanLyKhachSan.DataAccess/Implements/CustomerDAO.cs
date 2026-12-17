using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.DataAccess.Implements;

public class CustomerDAO(HotelDbContext context) : ICustomerDAO
{
    private readonly HotelDbContext _context = context;

    public Task<IReadOnlyList<Customer>> GetAllAsync() => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task<Customer?> GetByIdAsync(int id) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task<IReadOnlyList<Customer>> SearchAsync(string keyword) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task<bool> ExistsByIdentityCardAsync(string identityCard, int? excludeCustomerId = null) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task AddAsync(Customer entity) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task UpdateAsync(Customer entity) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task DeleteAsync(int id) => throw new NotImplementedException("TV2 sẽ cài đặt");
}