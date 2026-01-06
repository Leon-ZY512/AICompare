using Data.Context;
using Data.Entities;
using Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Data.Repositories.Implementations
{
    public class ComparisonHistoryRepository : Repository<Comparison>, IComparisonHistoryRepository
    {
        public ComparisonHistoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Comparison>> GetComparisonHistory(string userId)
        {
            return await _context.Comparisons
                .Include(c => c.Question)
                .Include(c => c.ComparisonResponses)
                    .ThenInclude(cr => cr.Response)
                        .ThenInclude(r => r.Model)
                .Where(c => c.ApplicationUserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Comparison>> GetUserComparisonHistory(string userId)
        {
            return await _context.Comparisons
                .Include(c => c.Question)
                .Include(c => c.ComparisonResponses)
                    .ThenInclude(cr => cr.Response)
                        .ThenInclude(r => r.Model)
                .Include(c => c.ComparisonResponses)
                    .ThenInclude(cr => cr.Response)
                        .ThenInclude(r => r.Ratings)
                .Where(c => c.ApplicationUserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public ComparisonHistory SaveComparisonHistory(Comparison comparison, List<AIResponse> responses)
        {
            var comparisonHistory = new ComparisonHistory
            {
                ApplicationUserId = comparison.ApplicationUserId,
                Question = comparison.Question.Content,
                CategoryId = comparison.Question.CategoryId ?? 0,
                CreatedAt = comparison.CreatedAt,
                Responses = responses,
                SelectedModels = string.Join(",", responses.Select(r => r.ModelName))
            };

            _context.Add(comparisonHistory);
            _context.SaveChanges();

            return comparisonHistory;
        }

        public ComparisonHistory GetComparisonHistoryById(int id)
        {
            return _context.Set<ComparisonHistory>()
                .FirstOrDefault(ch => ch.Id == id);
        }

        public ComparisonHistory ConvertToComparisonHistory(Comparison comparison)
        {
            // 确保已加载相关数据
            if (comparison.Question == null || comparison.ComparisonResponses == null)
            {
                comparison = _context.Comparisons
                    .Include(c => c.Question)
                    .Include(c => c.ComparisonResponses)
                        .ThenInclude(cr => cr.Response)
                            .ThenInclude(r => r.Model)
                    .FirstOrDefault(c => c.Id == comparison.Id);
            }

            if (comparison == null)
                return null;

            var responses = comparison.ComparisonResponses
                .Select(cr => new AIResponse
                {
                    ModelName = cr.Response.Model.Name,
                    Question = comparison.Question.Content,
                    Response = cr.Response.Content,
                    ProcessingTime = 0 // 默认设置为0，因为这是一个转换
                }).ToList();

            var comparisonHistory = new ComparisonHistory
            {
                ApplicationUserId = comparison.ApplicationUserId,
                Question = comparison.Question.Content,
                CategoryId = comparison.Question.CategoryId ?? 0,
                CreatedAt = comparison.CreatedAt,
                Responses = responses,
                SelectedModels = string.Join(",", responses.Select(r => r.ModelName))
            };

            return comparisonHistory;
        }
    }

    // Extension method to convert Rating to RatingSummary
    public static class RatingExtensions
    {
        public static Data.Entities.RatingSummary ToRatingSummary(this Rating rating)
        {
            if (rating == null)
                return null;

            return new Data.Entities.RatingSummary
            {
                InstructionScore = rating.InstructionScore,
                TruthfulnessScore = rating.TruthfulnessScore,
                HarmlessnessScore = rating.HarmlessnessScore,
                UsefulnessScore = rating.UsefulnessScore
            };
        }
    }
} 