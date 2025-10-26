using BusXAPI.Application.Repositories.Journeys;
using BusXAPI.Application.Repositories.Tickets;
using BusXAPI.Application.RequestParameters;
using BusXAPI.Domain.Entities;
using BusXAPI.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Persistence.Repositories.Tickets
{
    public class TicketReadRepository : ReadRepository<Ticket>, ITicketReadRepository
    {
        public TicketReadRepository(BusXDbContext context) : base(context)
        {
        }

        public async Task<bool> ProcessCheckoutAsync(CheckoutRequest model)
        {
            var selectedSeatIds = model.SeatIds;
            var currentGender = model.Gender;

            foreach (var seatId in selectedSeatIds)
            {
               
                var sameGroupSeats = SeatGroupService.GetSeatsInSameGroup(seatId);

               
                var existingTickets = await _context.Tickets
                    .Where(t => t.JourneyId == model.JourneyId && sameGroupSeats.Contains(t.SeatNo))
                    .ToListAsync();

                if (existingTickets.Any(t => !string.Equals(t.Gender, currentGender, StringComparison.OrdinalIgnoreCase)))
                {
                    var group = SeatGroupService.GetGroupBySeat(seatId);
                    throw new Exception($"'{group}' grubundaki koltuklarda farklı cinsiyet seçimi yapılamaz.");
                }

                bool seatTaken = existingTickets.Any(t => t.SeatNo == seatId);
                if (seatTaken)
                    throw new Exception($"Koltuk {seatId} zaten dolu.");

           
                var ticket = new Ticket
                {
                    JourneyId = model.JourneyId,
                    SeatNo = seatId,
                    PassengerName = model.PassengerName,
                    Pnr = model.Pnr,
                    Gender = currentGender,
                    CreatedAt = DateTime.Now
                };

                _context.Tickets.Add(ticket);
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}

