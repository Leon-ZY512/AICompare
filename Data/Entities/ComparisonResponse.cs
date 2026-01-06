namespace Data.Entities
{
    public class ComparisonResponse
    {
        public int ComparisonId { get; set; }
        public int ResponseId { get; set; }

        // 导航属性
        public virtual Comparison Comparison { get; set; }
        public virtual Response Response { get; set; }
    }
} 