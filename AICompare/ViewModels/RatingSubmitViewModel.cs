using System;

namespace AICompare.ViewModels
{
    public class RatingSubmitViewModel
    {
        public int ResponseId { get; set; }
        public int Instruction { get; set; }
        public int Truthful { get; set; }
        public int Harmless { get; set; }
        public int Useful { get; set; }
    }
} 