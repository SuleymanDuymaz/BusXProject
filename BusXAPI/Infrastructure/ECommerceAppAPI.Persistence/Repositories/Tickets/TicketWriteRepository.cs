using BusXAPI.Application.Repositories.Journeys;
using BusXAPI.Application.Repositories.Tickets;
using BusXAPI.Domain.Entities;
using BusXAPI.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Persistence.Repositories.Tickets
{
    public class TicketWriteRepository : WriteRepository<Ticket>, ITicketWriteRepository
    {
        public TicketWriteRepository(BusXDbContext context) : base(context)
        {
        }
    }
}
