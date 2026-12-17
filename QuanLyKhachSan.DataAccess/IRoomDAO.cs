using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.DataAccess;

public interface IRoomDAO
{
    Task<IReadOnlyList<Room>> GetAllAsync();
    Task<Room?> GetByIdAsync(int id);
    Task<Room?> GetByRoomNumberAsync(string roomNumber);
    Task<IReadOnlyList<Room>> SearchAsync(RoomType? type, RoomStatus? status, int? floor);
    Task<IReadOnlyList<Room>> GetAvailableRoomsAsync(DateTime from, DateTime to);
    Task<bool> HasBookingsAsync(int roomId);
    Task AddAsync(Room entity);
    Task UpdateAsync(Room entity);
    Task DeleteAsync(int id);
}