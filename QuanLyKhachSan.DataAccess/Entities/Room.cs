using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DataAccess.Entities;

[Table("Rooms")]
public class Room
{
    [Key]
    public int RoomId { get; set; }

    [Required(ErrorMessage = "Số phòng không được để trống.")]
    [StringLength(20, ErrorMessage = "Số phòng tối đa 20 ký tự.")]
    [Display(Name = "Số phòng")]
    public string RoomNumber { get; set; } = string.Empty;

    [Display(Name = "Loại phòng")]
    public RoomType RoomType { get; set; } = RoomType.Single;

    [Range(1, 50, ErrorMessage = "Tầng phải nằm trong khoảng từ 1 đến 50.")]
    [Display(Name = "Tầng")]
    public int Floor { get; set; } = 1;

    [Range(1, 1_000_000_000, ErrorMessage = "Giá mỗi đêm phải lớn hơn 0.")]
    [Display(Name = "Giá / đêm")]
    public decimal PricePerNight { get; set; }

    [Display(Name = "Trạng thái")]
    public RoomStatus Status { get; set; } = RoomStatus.Available;

    [StringLength(250, ErrorMessage = "Mô tả tối đa 250 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public List<ValidationResult>? IsInValid()
    {
        var results = new List<ValidationResult>();
        return Validator.TryValidateObject(this, new ValidationContext(this), results, true) ? null : results;
    }
}