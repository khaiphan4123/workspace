using System.ComponentModel.DataAnnotations;

namespace DH171095.Models.Metadata
{
    public class UserMetadata
    {
        [Required(ErrorMessage = "Tên đăng nhập là bắt buộc")]
        [StringLength(255, ErrorMessage = "Tên đăng nhập không được vượt quá 255 ký tự")]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 đến 50 ký tự")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Vai trò là bắt buộc")]
        [StringLength(1, ErrorMessage = "Vai trò chỉ được 1 ký tự")]
        [Display(Name = "Vai trò")]
        public string UserRole { get; set; }
    }
}

