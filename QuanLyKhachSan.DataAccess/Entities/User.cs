using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DataAccess.Entities;

[Table("Users")]
public class User
{
    [Key]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Tên đăng nhập không được để trống.")]
    [StringLength(50, ErrorMessage = "Tên đăng nhập tối đa 50 ký tự.")]
    [Display(Name = "Tên đăng nhập")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu không được để trống.")]
    [StringLength(200, ErrorMessage = "Mật khẩu tối đa 200 ký tự.")]
    public string PasswordHash { get; set; } = string.Empty;

    [Required(ErrorMessage = "Họ tên không được để trống.")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
    [Display(Name = "Họ tên")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Vai trò")]
    public UserRole Role { get; set; } = UserRole.Receptionist;

    [Display(Name = "Trạng thái")]
    public UserStatus Status { get; set; } = UserStatus.Active;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public List<ValidationResult>? IsInValid()
    {
        var results = new List<ValidationResult>();
        return Validator.TryValidateObject(this, new ValidationContext(this), results, true) ? null : results;
    }
}