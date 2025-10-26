using BusXAPI.Application.Repositories.Journeys;
using BusXAPI.Domain.Entities;
using BusXAPI.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;
using BusXAPI.Main.Aspect.CachingAspect;

namespace BusXAPI.Persistence.Repositories.Journeys
{
    public class JourneyReadRepository : ReadRepository<Journey>, IJourneyReadRepository
    {
        public JourneyReadRepository(BusXDbContext context) : base(context)
        {
        }
        [CacheAspect(duration: 1)]
        public IQueryable<Journey> GetWhere(Expression<Func<Journey, bool>> method, bool tracking = true)
        {
            var query = Table.Where(method).AsQueryable();
            if (!tracking)
            {
                query = query.AsNoTracking();
            }
            return query;
        }
    }
}
