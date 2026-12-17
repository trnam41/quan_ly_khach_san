using System.Data;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhachSan.DataAccess.Implements;

public sealed class DataBaseDAO(HotelDbContext context) : IDataBaseDAO
{
    public async Task BeginTransactionAsync() =>
        await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

    public Task CommitTransactionAsync() => context.Database.CommitTransactionAsync();

    public async Task RollbackTransactionAsync()
    {
        try
        {
            await context.Database.RollbackTransactionAsync();
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }
}