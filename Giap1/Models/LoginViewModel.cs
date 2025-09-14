using System.ComponentModel.DataAnnotations;

namespace Giap1.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Tên đăng nhập sai")]
        [EmailAddress]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Sai tên đăng nhập")]
        [DataType(DataType.Password)]
        public string? Passwork { get; set; }
        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}
