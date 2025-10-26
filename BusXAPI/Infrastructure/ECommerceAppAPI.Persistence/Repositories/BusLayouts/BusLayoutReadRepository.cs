using BusXAPI.Application.Repositories.BusLayouts;
using BusXAPI.Application.Repositories.Journeys;
using BusXAPI.Domain.Entities;
using BusXAPI.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Persistence.Repositories.BusLayouts
{
    public class BusLayoutReadRepository : ReadRepository<BusLayout>, IBusLayoutReadRepository
    {
        public BusLayoutReadRepository(BusXDbContext context) : base(context)
        {
        }
    }
}
