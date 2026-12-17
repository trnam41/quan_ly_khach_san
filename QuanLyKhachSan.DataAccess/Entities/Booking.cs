using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DataAccess.Entities;

[Table("Bookings")]
public class Booking
{
    [Key]
    public int BookingId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn khách hàng.")]
    public int CustomerId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn phòng.")]
    public int RoomId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Thiếu thông tin nhân viên lập đơn.")]
    public int UserId { get; set; }

    [Display(Name = "Ngày nhận phòng")]
    public DateTime CheckInDate { get; set; }

    [Display(Name = "Ngày trả phòng")]
    public DateTime CheckOutDate { get; set; }

    [Display(Name = "Trạng thái")]
    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;

    [Range(0, 10_000_000_000, ErrorMessage = "Tổng tiền không hợp lệ.")]
    [Display(Name = "Tổng tiền")]
    public decimal TotalAmount { get; set; }

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [ForeignKey(nameof(CustomerId))]
    public virtual Customer? Customer { get; set; }

    [ForeignKey(nameof(RoomId))]
    public virtual Room? Room { get; set; }

    [ForeignKey(nameof(UserId))]
    public virtual User? User { get; set; }

    public ICollection<BookingDetail> BookingDetails { get; set; } = new List<BookingDetail>();

    public List<ValidationResult>? IsInValid()
    {
        var results = new List<ValidationResult>();
        return Validator.TryValidateObject(this, new ValidationContext(this), results, true) ? null : results;
    }
}