using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DataAccess.Entities;

[Table("BookingDetails")]
public class BookingDetail
{
    [Key]
    public int BookingDetailId { get; set; }

    public int BookingId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn dịch vụ.")]
    public int ServiceId { get; set; }

    [Range(1, 1000, ErrorMessage = "Số lượng phải lớn hơn 0.")]
    [Display(Name = "Số lượng")]
    public int Quantity { get; set; } = 1;

    [Range(0, 1_000_000_000, ErrorMessage = "Đơn giá không hợp lệ.")]
    [Display(Name = "Đơn giá")]
    public decimal UnitPrice { get; set; }

    [ForeignKey(nameof(BookingId))]
    public virtual Booking? Booking { get; set; }

    [ForeignKey(nameof(ServiceId))]
    public virtual HotelService? HotelService { get; set; }

    public List<ValidationResult>? IsInValid()
    {
        var results = new List<ValidationResult>();
        return Validator.TryValidateObject(this, new ValidationContext(this), results, true) ? null : results;
    }
}