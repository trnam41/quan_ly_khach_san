using System.Security.Cryptography;
using QuanLyKhachSan.DataAccess;
using QuanLyKhachSan.DataAccess.Entities;
using QuanLyKhachSan.DataAccess.Utilities;

namespace QuanLyKhachSan.Business.Implements;

public sealed class AuthService(IUserDAO users, IDataBaseDAO database) : IAuthService
{
    private const int Iterations = 600_000;

    public async Task<User?> SignInAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            return null;

        var user = await users.GetByUsernameAsync(username.Trim());
        if (user is null)
            return null;

        if (user.Status == UserStatus.Locked)
            throw new InvalidOperationException("Tài khoản này đã bị khóa. Vui lòng liên hệ quản trị viên.");

        bool matched = await Task.Run(() => Verify(password, user.PasswordHash));
        if (!matched)
            return null;

        user.PasswordHash = string.Empty;
        return user;
    }

    public async Task<IReadOnlyList<User>> GetAllStaffAsync()
    {
        var list = await users.GetAllAsync();
        foreach (var item in list)
            item.PasswordHash = string.Empty;
        return list;
    }

    public async Task CreateStaffAsync(User user, string password)
    {
        user.Username = user.Username.Trim();
        user.FullName = user.FullName.Trim();

        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            throw new ArgumentException("Mật khẩu phải có ít nhất 6 ký tự.");

        user.PasswordHash = await HashPasswordAsync(password);
        user.Status = UserStatus.Active;
        EntityValidator.ThrowIfInvalid(user.IsInValid());

        await database.BeginTransactionAsync();
        try
        {
            if (await users.GetByUsernameAsync(user.Username) is not null)
                throw new InvalidOperationException($"Tên đăng nhập '{user.Username}' đã tồn tại.");

            await users.AddAsync(user);
            await database.CommitTransactionAsync();
        }
        catch (Exception original)
        {
            try
            {
                await database.RollbackTransactionAsync();
            }
            catch (Exception rollback)
            {
                throw new AggregateException("Giao dịch và thao tác hoàn tác đều gặp lỗi.", original, rollback);
            }
            throw;
        }
    }

    public async Task UpdateRoleAsync(int userId, UserRole role)
    {
        var existing = await users.GetByIdAsync(userId)
            ?? throw new InvalidOperationException("Không tìm thấy tài khoản nhân viên.");

        existing.Role = role;
        await users.UpdateAsync(existing);
    }

    public async Task SetLockedAsync(int userId, bool locked)
    {
        var existing = await users.GetByIdAsync(userId)
            ?? throw new InvalidOperationException("Không tìm thấy tài khoản nhân viên.");

        if (locked && string.Equals(existing.Username, "admin", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Không thể khóa tài khoản quản trị viên gốc (admin).");

        existing.Status = locked ? UserStatus.Locked : UserStatus.Active;
        await users.UpdateAsync(existing);
    }

    public async Task ResetPasswordAsync(int userId, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            throw new ArgumentException("Mật khẩu mới phải có ít nhất 6 ký tự.");

        var existing = await users.GetByIdAsync(userId)
            ?? throw new InvalidOperationException("Không tìm thấy tài khoản nhân viên.");

        existing.PasswordHash = await HashPasswordAsync(newPassword);
        await users.UpdateAsync(existing);
    }

    private static async Task<string> HashPasswordAsync(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = await Task.Run(() => Hash(password, salt));
        return $"pbkdf2:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    private static byte[] Hash(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);

    private static bool Verify(string password, string stored)
    {
        var parts = stored.Split(':');
        if (parts is not ["pbkdf2", var salt, var hash])
            return false;

        try
        {
            return CryptographicOperations.FixedTimeEquals(
                Hash(password, Convert.FromBase64String(salt)),
                Convert.FromBase64String(hash));
        }
        catch (FormatException)
        {
            return false;
        }
    }
}