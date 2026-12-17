using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DataAccess.Entities;

[Table("HotelServices")]
public class HotelService
{
    [Key]
    public int ServiceId { get; set; }

    [Required(ErrorMessage = "Tên dịch vụ không được để trống.")]
    [StringLength(100, ErrorMessage = "Tên dịch vụ tối đa 100 ký tự.")]
    [Display(Name = "Tên dịch vụ")]
    public string ServiceName { get; set; } = string.Empty;

    [Range(0, 1_000_000_000, ErrorMessage = "Đơn giá phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Đơn giá")]
    public decimal UnitPrice { get; set; }

    [Required(ErrorMessage = "Đơn vị tính không được để trống.")]
    [StringLength(30, ErrorMessage = "Đơn vị tính tối đa 30 ký tự.")]
    [Display(Name = "Đơn vị")]
    public string Unit { get; set; } = "Lần";

    [Display(Name = "Đang cung cấp")]
    public bool IsActive { get; set; } = true;

    public ICollection<BookingDetail> BookingDetails { get; set; } = new List<BookingDetail>();

    public List<ValidationResult>? IsInValid()
    {
        var results = new List<ValidationResult>();
        return Validator.TryValidateObject(this, new ValidationContext(this), results, true) ? null : results;
    }
}