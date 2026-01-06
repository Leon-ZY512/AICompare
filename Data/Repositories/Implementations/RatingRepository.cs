using Data.Context;
using Data.Entities;
using Data.Repositories.Interfaces;
using System.Linq;
using System;

namespace Data.Repositories.Implementations
{
    public class RatingRepository : Repository<Rating>, IRatingRepository
    {
        public RatingRepository(AppDbContext context) : base(context)
        {
        }

        public void AddRating(Rating rating)
        {
            try 
            {
                Rating existingRating = null;
                
                // 使用ApplicationUserId查找现有评分
                if (!string.IsNullOrEmpty(rating.ApplicationUserId))
                {
                    existingRating = _context.Ratings
                        .FirstOrDefault(r => r.ResponseId == rating.ResponseId && 
                                       r.ApplicationUserId == rating.ApplicationUserId);
                }
                
                if (existingRating != null)
                {
                    // 更新现有评分
                    existingRating.InstructionScore = rating.InstructionScore;
                    existingRating.TruthfulnessScore = rating.TruthfulnessScore;
                    existingRating.HarmlessnessScore = rating.HarmlessnessScore;
                    existingRating.UsefulnessScore = rating.UsefulnessScore;
                    existingRating.AverageScore = rating.AverageScore;
                    _context.SaveChanges();
                    return;
                }
                
                // 添加新评分
                _context.Ratings.Add(rating);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddRating: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        public Rating GetRatingByResponseAndUser(int responseId, string applicationUserId)
        {
            return _context.Ratings
                .FirstOrDefault(r => r.ResponseId == responseId && r.ApplicationUserId == applicationUserId);
        }
    }
} 