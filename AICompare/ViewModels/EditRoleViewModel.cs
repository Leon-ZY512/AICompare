using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AICompare.ViewModels
{
    public class EditRoleViewModel
    {
        public EditRoleViewModel()
        {
            Users = new List<string>();
        }

        public string Id { get; set; }

        [Required(ErrorMessage = "Role name is required")]
        [Display(Name = "Role Name")]
        public string RoleName { get; set; }

        public List<string> Users { get; set; }
        
        // 诊断信息
        public string DiagnosticInfo { get; set; }
    }
} 