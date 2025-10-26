using BusXAPI.Application.Repositories;
using BusXAPI.Application.Repositories.Stations;
using BusXAPI.Domain.Entities;
using BusXAPI.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Persistence.Repositories.Stations
{
    public class StationReadRepository : ReadRepository<Station>, IStationReadRepository
    {
        public StationReadRepository(BusXDbContext context) : base(context)
        {
        }
    }
}
