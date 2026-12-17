using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DataAccess.Entities;
using QuanLyKhachSan.DataAccess.Utilities;

namespace QuanLyKhachSan.DataAccess.Implements;

public class UserDAO(HotelDbContext context) : IUserDAO
{
    public async Task<IReadOnlyList<User>> GetAllAsync()
    {
        return await context.Users.AsNoTracking()
            .OrderBy(u => u.UserId)
            .ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserId == id);
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        return await context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task AddAsync(User entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        await context.Users.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User entity)
    {
        EntityValidator.ThrowIfInvalid(entity.IsInValid());
        var existing = await context.Users.FirstOrDefaultAsync(u => u.UserId == entity.UserId)
            ?? throw new InvalidOperationException($"Không tìm thấy nhân viên có mã '{entity.UserId}'.");

        context.Entry(existing).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await context.Users.FirstOrDefaultAsync(u => u.UserId == id)
            ?? throw new InvalidOperationException($"Không tìm thấy nhân viên có mã '{id}'.");

        context.Users.Remove(existing);
        await context.SaveChangesAsync();
    }
}