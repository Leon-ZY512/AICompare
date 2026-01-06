using System;
using System.Collections.Generic;

namespace AICompare.ViewModels
{
    public class ComparisonHistoryViewModel
    {
        public int Id { get; set; }
        public string Question { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<AIResponseSummary> Responses { get; set; }
        public bool HasRatings { get; set; }
    }

    public class AIResponseSummary
    {
        public int Id { get; set; }
        public string ModelName { get; set; }
        public string Response { get; set; }
        public RatingSummary Rating { get; set; }
    }

    public class RatingSummary
    {
        public int InstructionScore { get; set; }
        public int TruthfulnessScore { get; set; }
        public int HarmlessnessScore { get; set; }
        public int UsefulnessScore { get; set; }
        public double AverageScore => (InstructionScore + TruthfulnessScore + HarmlessnessScore + UsefulnessScore) / 4.0;
    }
} 