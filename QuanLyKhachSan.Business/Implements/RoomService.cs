using QuanLyKhachSan.DataAccess;
using QuanLyKhachSan.DataAccess.Entities;
using QuanLyKhachSan.DataAccess.Utilities;

namespace QuanLyKhachSan.Business.Implements;

public sealed class RoomService(IRoomDAO rooms) : IRoomService
{
    public Task<IReadOnlyList<Room>> GetAllAsync() => rooms.GetAllAsync();

    public Task<IReadOnlyList<Room>> SearchAsync(RoomType? type, RoomStatus? status, int? floor) =>
        rooms.SearchAsync(type, status, floor);

    public async Task<IReadOnlyList<Room>> GetAvailableRoomsAsync(DateTime from, DateTime to)
    {
        if (to <= from)
            throw new ArgumentException("Ngày trả phòng phải sau ngày nhận phòng.");

        return await rooms.GetAvailableRoomsAsync(from, to);
    }

    public async Task AddAsync(Room room)
    {
        room.RoomNumber = room.RoomNumber.Trim();
        room.Description = room.Description?.Trim();
        EntityValidator.ThrowIfInvalid(room.IsInValid());

        if (await rooms.GetByRoomNumberAsync(room.RoomNumber) is not null)
            throw new InvalidOperationException($"Số phòng '{room.RoomNumber}' đã tồn tại.");

        await rooms.AddAsync(room);
    }

    public async Task UpdateAsync(Room room)
    {
        room.RoomNumber = room.RoomNumber.Trim();
        room.Description = room.Description?.Trim();
        EntityValidator.ThrowIfInvalid(room.IsInValid());

        var current = await rooms.GetByIdAsync(room.RoomId)
            ?? throw new InvalidOperationException("Không tìm thấy phòng cần cập nhật.");

        var duplicated = await rooms.GetByRoomNumberAsync(room.RoomNumber);
        if (duplicated is not null && duplicated.RoomId != room.RoomId)
            throw new InvalidOperationException($"Số phòng '{room.RoomNumber}' đã thuộc về phòng khác.");

        // Giữ nguyên trạng thái Occupied nếu phòng đang có khách
        if (current.Status == RoomStatus.Occupied && room.Status != RoomStatus.Occupied)
            throw new InvalidOperationException("Không thể đổi trạng thái phòng đang có khách. Hãy thực hiện Check-out trước.");

        await rooms.UpdateAsync(room);
    }

    public async Task DeleteAsync(int roomId)
    {
        var existing = await rooms.GetByIdAsync(roomId)
            ?? throw new InvalidOperationException("Không tìm thấy phòng cần xóa.");

        if (existing.Status == RoomStatus.Occupied)
            throw new InvalidOperationException("Không thể xóa phòng đang có khách lưu trú.");

        if (await rooms.HasBookingsAsync(roomId))
            throw new InvalidOperationException("Phòng đã có lịch sử đặt phòng, không thể xóa. Hãy chuyển sang trạng thái Bảo trì.");

        await rooms.DeleteAsync(roomId);
    }

    public async Task SetMaintenanceAsync(int roomId, bool maintenance)
    {
        var existing = await rooms.GetByIdAsync(roomId)
            ?? throw new InvalidOperationException("Không tìm thấy phòng.");

        if (existing.Status == RoomStatus.Occupied)
            throw new InvalidOperationException("Không thể chuyển phòng đang có khách sang trạng thái bảo trì.");

        existing.Status = maintenance ? RoomStatus.Maintenance : RoomStatus.Available;
        await rooms.UpdateAsync(existing);
    }
}