using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DataAccess.Entities;
using QuanLyKhachSan.DataAccess.Utilities;

namespace QuanLyKhachSan.DataAccess.Implements;

public class CustomerDAO(HotelDbContext context) : ICustomerDAO
{
    public async Task<IReadOnlyList<Customer>> GetAllAsync()
    {
        return await context.Customers.AsNoTracking()
            .OrderBy(c => c.CustomerId)
            .ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await context.Customers.AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerId == id);
    }

    public async Task<IReadOnlyList<Customer>> SearchAsync(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return await GetAllAsync();

        string term = keyword.Trim();
        return await context.Customers.AsNoTracking()
            .Where(c => c.FullName.Contains(term)
                || c.IdentityCard.Contains(term)
                || c.Phone.Contains(term)
                || (c.Email != null && c.Email.Contains(term)))
            .OrderBy(c => c.CustomerId)
            .ToListAsync();
    }

    public async Task<bool> ExistsByIdentityCardAsync(string identityCard, int? excludeCustomerId = null)
    {
        if (string.IsNullOrWhiteSpace(identityCard))
            return false;

        string normalized = identityCard.Trim();
        IQueryable<Customer> query = context.Customers.AsNoTracking()
            .Where(c => c.IdentityCard == normalized);

        if (excludeCustomerId.HasValue)
            query = query.Where(c => c.CustomerId != excludeCustomerId.Value);

        return await query.AnyAsync();
    }

    public async Task AddAsync(Customer entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        await context.Customers.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Customer entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        var existing = await context.Customers.FirstOrDefaultAsync(c => c.CustomerId == entity.CustomerId)
            ?? throw new InvalidOperationException($"Không tìm thấy khách hàng có mã '{entity.CustomerId}'.");

        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await context.Customers.FirstOrDefaultAsync(c => c.CustomerId == id)
            ?? throw new InvalidOperationException($"Không tìm thấy khách hàng có mã '{id}'.");

        context.Customers.Remove(existing);
        await context.SaveChangesAsync();
    }
}
