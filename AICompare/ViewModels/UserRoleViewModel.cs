namespace AICompare.ViewModels
{
    public class UserRoleViewModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public bool IsSelected { get; set; }
        
        // 通过UserManager判断的角色关系
        public bool IsInRoleByManager { get; set; }
        
        // 通过数据库直接查询的角色关系
        public bool IsInRoleByDb { get; set; }
        
        // 错误信息
        public string ErrorMessage { get; set; }
    }
} 