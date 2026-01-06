using System;

namespace Data.Entities
{
    public class AIResponse
    {
        public int Id { get; set; }
        public string ModelName { get; set; }
        public string Question { get; set; }
        public string Response { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public double ProcessingTime { get; set; }
    }
}