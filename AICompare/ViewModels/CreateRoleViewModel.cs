using System.ComponentModel.DataAnnotations;

namespace AICompare.ViewModels
{
    public class CreateRoleViewModel
    {
        [Required(ErrorMessage = "Role name is required")]
        [Display(Name = "Role Name")]
        public string RoleName { get; set; }
        
        // 添加诊断信息字段
        public string DiagnosticInfo { get; set; }
    }
} 