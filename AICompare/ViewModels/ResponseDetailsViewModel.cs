using System;

namespace AICompare.ViewModels
{
    public class ResponseDetailsViewModel
    {
        public int? ResponseId { get; set; }
        public string ModelName { get; set; }
        public string Response { get; set; }
        public string ResponseHtml { get; set; }
        public bool ShowRateButton { get; set; } = true;
    }
} 