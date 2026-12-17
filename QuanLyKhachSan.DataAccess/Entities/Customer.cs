using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DataAccess.Entities;

[Table("Customers")]
public class Customer
{
    [Key]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Họ tên khách hàng không được để trống.")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
    [Display(Name = "Họ tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "CCCD/CMND không được để trống.")]
    [StringLength(20, ErrorMessage = "CCCD/CMND tối đa 20 ký tự.")]
    [Display(Name = "CCCD")]
    public string IdentityCard { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số điện thoại không được để trống.")]
    [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [StringLength(100, ErrorMessage = "Email tối đa 100 ký tự.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(200, ErrorMessage = "Địa chỉ tối đa 200 ký tự.")]
    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public List<ValidationResult>? IsInValid()
    {
        var results = new List<ValidationResult>();
        return Validator.TryValidateObject(this, new ValidationContext(this), results, true) ? null : results;
    }
}