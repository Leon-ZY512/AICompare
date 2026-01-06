using Data.Entities;
using System.Collections.Generic;

namespace Data.Repositories.Interfaces
{
    public interface IRatingRepository : IRepository<Rating>
    {
        void AddRating(Rating rating);
        Rating GetRatingByResponseAndUser(int responseId, string applicationUserId);
    }
} 