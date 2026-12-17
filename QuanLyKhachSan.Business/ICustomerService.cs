using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.Business;

public interface ICustomerService
{
    Task<IReadOnlyList<Customer>> GetAllAsync();
    Task<IReadOnlyList<Customer>> SearchAsync(string keyword);
    Task<IReadOnlyList<Booking>> GetHistoryAsync(int customerId);
    Task AddAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task DeleteAsync(int customerId);
}