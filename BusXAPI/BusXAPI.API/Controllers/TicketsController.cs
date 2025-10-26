    using BusXAPI.Application.Repositories.Stations;
using BusXAPI.Application.Repositories.Tickets;
using BusXAPI.Application.RequestParameters;
using BusXAPI.Domain.Entities;
using BusXAPI.Persistence.Repositories.Stations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace BusXAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        readonly private ITicketReadRepository _ticketReadRepository;
        readonly private ITicketWriteRepository _ticketWriteRepository;

        public TicketsController(ITicketReadRepository ticketReadRepository, ITicketWriteRepository ticketWriteRepository)
        {
            _ticketReadRepository = ticketReadRepository;
            _ticketWriteRepository = ticketWriteRepository;
        }

      
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var station = _ticketReadRepository.GetAll(false);

            return Ok(station);

          
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                foreach (var seatId in request.SeatIds)
                {
                    
                    bool seatTaken = await _ticketReadRepository
                        .GetWhere(t => t.JourneyId == request.JourneyId && t.SeatNo == seatId, tracking: false)
                        .AnyAsync();

                    if (seatTaken)
                    {
                        return Conflict($"Koltuk {seatId} zaten dolu.");
                    }

                   
                    var sameGroupSeats = SeatGroupService.GetSeatsInSameGroup(seatId); 

                    var existingTickets = await _ticketReadRepository
                        .GetWhere(t => t.JourneyId == request.JourneyId && sameGroupSeats.Contains(t.SeatNo), tracking: false)
                        .ToListAsync();

                  
                    if (existingTickets.Any(t => !string.Equals(t.Gender, request.Gender, StringComparison.OrdinalIgnoreCase)))
                    {
                        var group = SeatGroupService.GetGroupBySeat(seatId);
                        return Conflict($"'{group}' grubundaki koltuklarda farklı cinsiyet seçimi yapılamaz.");
                    }

                    
                    await _ticketWriteRepository.AddAsync(new Ticket
                    {
                        Pnr = request.Pnr,
                        JourneyId = request.JourneyId,
                        SeatNo = seatId,
                        Gender = request.Gender,
                        PassengerName = request.PassengerName,
                        CreatedAt = DateTime.Now,
                    });
                }

             
                await _ticketWriteRepository.SaveAsync();
                return StatusCode((int)HttpStatusCode.Created);
            }
            catch (DbUpdateException)
            {
                return Conflict("Seçilen koltuk(lar) dolu, lütfen başka koltuk seçin.");
            }
            catch (Exception ex)
            {
                return Conflict(ex.Message); 
            }
        }




    }
}
