using System.Collections.Generic;

namespace Data.Entities
{
    public class AIModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Provider { get; set; }
        public string Description { get; set; }
        public string ApiEndpoint { get; set; }
        public bool IsActive { get; set; } = true;

        // 导航属性
        public virtual ICollection<Response> Responses { get; set; }
    }
} 