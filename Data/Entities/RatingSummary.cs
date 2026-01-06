namespace Data.Entities
{
    public class RatingSummary
    {
        public int InstructionScore { get; set; }
        public int TruthfulnessScore { get; set; }
        public int HarmlessnessScore { get; set; }
        public int UsefulnessScore { get; set; }
        public double AverageScore => (InstructionScore + TruthfulnessScore + HarmlessnessScore + UsefulnessScore) / 4.0;
    }
} 