using BusXAPI.Application.RequestParameters;
using BusXAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Application.Repositories.Tickets
{
    public interface ITicketReadRepository : IReadRepository<Ticket>
    {
        Task<bool> ProcessCheckoutAsync(CheckoutRequest model);
    }
}
