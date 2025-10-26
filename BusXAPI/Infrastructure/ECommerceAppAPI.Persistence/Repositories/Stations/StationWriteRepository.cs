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
    public class StationWriteRepository : WriteRepository<Station>, IStationWriteRepository
    {
        public StationWriteRepository(BusXDbContext context) : base(context)
        {
        }
    }
}
