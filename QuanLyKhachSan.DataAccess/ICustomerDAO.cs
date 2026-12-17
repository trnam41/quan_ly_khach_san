using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.DataAccess;

public interface ICustomerDAO
{
    Task<IReadOnlyList<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
    Task<IReadOnlyList<Customer>> SearchAsync(string keyword);
    Task<bool> ExistsByIdentityCardAsync(string identityCard, int? excludeCustomerId = null);
    Task AddAsync(Customer entity);
    Task UpdateAsync(Customer entity);
    Task DeleteAsync(int id);
}