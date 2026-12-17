namespace QuanLyKhachSan.DataAccess;

public interface IDataBaseDAO
{
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}