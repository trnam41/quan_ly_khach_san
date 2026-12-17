using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.Business;

public interface IAuthService
{
    Task<User?> SignInAsync(string username, string password);
    Task<IReadOnlyList<User>> GetAllStaffAsync();
    Task CreateStaffAsync(User user, string password);
    Task UpdateRoleAsync(int userId, UserRole role);
    Task SetLockedAsync(int userId, bool locked);
    Task ResetPasswordAsync(int userId, string newPassword);
}