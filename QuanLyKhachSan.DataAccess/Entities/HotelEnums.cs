using System.ComponentModel.DataAnnotations;

namespace QuanLyKhachSan.DataAccess.Entities;

public enum UserRole
{
    [Display(Name = "Quản trị viên")]
    Admin,

    [Display(Name = "Lễ tân")]
    Receptionist
}

public enum UserStatus
{
    [Display(Name = "Đang hoạt động")]
    Active,

    [Display(Name = "Đã khóa")]
    Locked
}

public enum RoomType
{
    [Display(Name = "Phòng đơn")]
    Single,

    [Display(Name = "Phòng đôi")]
    Double,

    [Display(Name = "Phòng VIP")]
    VIP,

    [Display(Name = "Phòng Suite")]
    Suite
}

public enum RoomStatus
{
    [Display(Name = "Sẵn sàng")]
    Available,

    [Display(Name = "Đang có khách")]
    Occupied,

    [Display(Name = "Đang bảo trì")]
    Maintenance
}

public enum BookingStatus
{
    [Display(Name = "Đã xác nhận")]
    Confirmed,

    [Display(Name = "Đã nhận phòng")]
    CheckedIn,

    [Display(Name = "Đã trả phòng")]
    CheckedOut,

    [Display(Name = "Đã hủy")]
    Cancelled
}