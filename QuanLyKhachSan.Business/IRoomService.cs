using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.Business;

public interface IRoomService
{
    Task<IReadOnlyList<Room>> GetAllAsync();
    Task<IReadOnlyList<Room>> SearchAsync(RoomType? type, RoomStatus? status, int? floor);
    Task<IReadOnlyList<Room>> GetAvailableRoomsAsync(DateTime from, DateTime to);
    Task AddAsync(Room room);
    Task UpdateAsync(Room room);
    Task DeleteAsync(int roomId);
    Task SetMaintenanceAsync(int roomId, bool maintenance);
}