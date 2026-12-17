using QuanLyKhachSan.DataAccess;
using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.Business.Implements;

public sealed class CustomerService(ICustomerDAO customers, IBookingDAO bookings) : ICustomerService
{
    private readonly ICustomerDAO _customers = customers;
    private readonly IBookingDAO _bookings = bookings;

    public Task<IReadOnlyList<Customer>> GetAllAsync() => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task<IReadOnlyList<Customer>> SearchAsync(string keyword) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task<IReadOnlyList<Booking>> GetHistoryAsync(int customerId) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task AddAsync(Customer customer) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task UpdateAsync(Customer customer) => throw new NotImplementedException("TV2 sẽ cài đặt");
    public Task DeleteAsync(int customerId) => throw new NotImplementedException("TV2 sẽ cài đặt");
}