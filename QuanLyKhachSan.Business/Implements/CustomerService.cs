using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DataAccess;
using QuanLyKhachSan.DataAccess.Entities;
using QuanLyKhachSan.DataAccess.Utilities;

namespace QuanLyKhachSan.Business.Implements;

public sealed class CustomerService(ICustomerDAO customers, IBookingDAO bookings) : ICustomerService
{
    public Task<IReadOnlyList<Customer>> GetAllAsync() => customers.GetAllAsync();

    public Task<IReadOnlyList<Customer>> SearchAsync(string keyword) =>
        string.IsNullOrWhiteSpace(keyword)
            ? customers.GetAllAsync()
            : customers.SearchAsync(keyword.Trim());

    public async Task<IReadOnlyList<Booking>> GetHistoryAsync(int customerId)
    {
        if (customerId <= 0)
            return Array.Empty<Booking>();

        var history = await bookings.GetByCustomerIdAsync(customerId);
        return history
            .OrderByDescending(b => b.CheckInDate)
            .ThenByDescending(b => b.BookingId)
            .ToList();
    }

    public async Task AddAsync(Customer customer)
    {
        Normalize(customer);
        EntityValidator.ThrowIfInvalid(customer.IsInValid());

        if (await customers.ExistsByIdentityCardAsync(customer.IdentityCard))
            throw new InvalidOperationException($"Số CCCD/CMND '{customer.IdentityCard}' đã tồn tại trong hệ thống.");

        try
        {
            await customers.AddAsync(customer);
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException($"Số CCCD/CMND '{customer.IdentityCard}' đã tồn tại trong hệ thống.", ex);
        }
    }

    public async Task UpdateAsync(Customer customer)
    {
        Normalize(customer);
        EntityValidator.ThrowIfInvalid(customer.IsInValid());

        _ = await customers.GetByIdAsync(customer.CustomerId)
            ?? throw new InvalidOperationException("Không tìm thấy khách hàng cần cập nhật.");

        if (await customers.ExistsByIdentityCardAsync(customer.IdentityCard, customer.CustomerId))
            throw new InvalidOperationException($"Số CCCD/CMND '{customer.IdentityCard}' đã thuộc về khách hàng khác.");

        try
        {
            await customers.UpdateAsync(customer);
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException($"Số CCCD/CMND '{customer.IdentityCard}' đã thuộc về khách hàng khác.", ex);
        }
    }

    public async Task DeleteAsync(int customerId)
    {
        _ = await customers.GetByIdAsync(customerId)
            ?? throw new InvalidOperationException("Không tìm thấy khách hàng cần xóa.");

        try
        {
            var history = await bookings.GetByCustomerIdAsync(customerId);
            if (history.Count > 0)
                throw new InvalidOperationException("Khách hàng đã có lịch sử đặt phòng, không thể xóa.");
        }
        catch (NotImplementedException)
        {
            // Khi TV3 chưa gộp BookingDAO, ràng buộc khóa ngoại Restrict ở tầng CSDL vẫn chặn xóa khách đã có đơn.
        }

        try
        {
            await customers.DeleteAsync(customerId);
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Khách hàng đã có lịch sử đặt phòng, không thể xóa.", ex);
        }
    }

    private static void Normalize(Customer customer)
    {
        customer.FullName = customer.FullName?.Trim() ?? string.Empty;
        customer.IdentityCard = customer.IdentityCard?.Trim() ?? string.Empty;
        customer.Phone = customer.Phone?.Trim() ?? string.Empty;
        customer.Email = string.IsNullOrWhiteSpace(customer.Email) ? null : customer.Email.Trim();
        customer.Address = string.IsNullOrWhiteSpace(customer.Address) ? null : customer.Address.Trim();
    }
}
