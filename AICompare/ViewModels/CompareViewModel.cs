using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace AICompare.ViewModels
{
    public class CompareViewModel
    {
        public string Question { get; set; }
        public int CategoryId { get; set; }
        public List<string> SelectedModels { get; set; } = new List<string>();
        public SelectList Categories { get; set; }
    }
} 