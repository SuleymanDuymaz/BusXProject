using BusXAPI.Application.Repositories.Journeys;
using BusXAPI.Application.Repositories.Stations;
using BusXAPI.Domain.Entities;
using BusXAPI.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Persistence.Repositories.Journeys
{
    public class JourneyWriteRepository : WriteRepository<Journey>, IJourneyWriteRepository
    {
        public JourneyWriteRepository(BusXDbContext context) : base(context)
        {
        }
    }
}
