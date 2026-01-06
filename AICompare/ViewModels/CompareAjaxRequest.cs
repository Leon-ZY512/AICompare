using System.Collections.Generic;

namespace AICompare.ViewModels
{
    public class CompareAjaxRequest
    {
        public string Question { get; set; }
        public List<string> Models { get; set; }
        public int? CategoryId { get; set; }
    }
} 