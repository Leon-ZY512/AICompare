using System.ComponentModel.DataAnnotations;

namespace AICompare.ViewModels
{
    public class UpdateProfileViewModel
    {
        [Required(ErrorMessage = "用户名是必填项")]
        [Display(Name = "用户名")]
        public string Username { get; set; }

        [Display(Name = "性别")]
        public string Gender { get; set; }

        [Display(Name = "城市")]
        public string City { get; set; }

        [Display(Name = "邮政编码")]
        public string PostalCode { get; set; }
    }
} 