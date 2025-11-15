using System.ComponentModel.DataAnnotations;

namespace DH171095.Models.Metadata
{
    public class CategoryMetadata
    {
        [Required(ErrorMessage = "Tên danh mục là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự")]
        [Display(Name = "Tên danh mục")]
        public string CategoryName { get; set; }
    }
}

