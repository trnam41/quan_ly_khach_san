using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.DataAccess;

public interface IUserDAO
{
    Task<IReadOnlyList<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByUsernameAsync(string username);
    Task AddAsync(User entity);
    Task UpdateAsync(User entity);
    Task DeleteAsync(int id);
}