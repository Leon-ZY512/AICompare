using System.Collections.Generic;

namespace Data.Entities
{
    public class CompareAjaxRequest
    {
        public string Question { get; set; }
        public List<string> Models { get; set; }
        public int? CategoryId { get; set; }
    }
} 