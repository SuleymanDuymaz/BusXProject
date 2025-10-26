using BusXAPI.Application.Repositories.Journeys;
using BusXAPI.Application.Repositories.Stations;
using BusXAPI.Persistence.Repositories.Stations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BusXAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JourneysController : ControllerBase
    {
        readonly private IJourneyReadRepository _journeyReadRepository;
        readonly private IJourneyWriteRepository _journeyWriteRepository;
        private readonly ILogger<JourneysController> _logger;
        public JourneysController(IJourneyReadRepository journeyReadRepository, IJourneyWriteRepository journeyWriteRepository,
            ILogger<JourneysController> logger)
        {
            _journeyReadRepository = journeyReadRepository;
            _journeyWriteRepository = journeyWriteRepository;
            _logger = logger;
        }
        [HttpGet]

        public async Task<IActionResult> GetWhere([FromQuery]int from, [FromQuery] int to, [FromQuery] DateOnly date)
        {
            _logger.LogInformation("GetWhere endpoint çağrıldı.");

            try
            {
                var localDate = DateTime.Now;
                var journeys = _journeyReadRepository.GetWhere(
                p => p.FromStationId == from && p.ToStationId == to && p.Date == date
            );
                _logger.LogInformation("Rota oluşturuldu");
                return Ok(journeys);

            }
            catch(Exception ex) 
            {
                _logger.LogError(ex, "Rota oluşturulurken hata oluştu.");
                return StatusCode(500, "Hata oluştu");
            }
       
        }

        [HttpGet("{id}/seats")]
        public async Task<IActionResult> GetSeats(int id)
        {
            var journey = await _journeyReadRepository.GetAll()
                .Include(j => j.BusLayout)
                .Include(j => j.Tickets)
                .Include(j => j.BusLayout.SeatCells)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (journey == null)
                return NotFound();


            var seats = journey.BusLayout.SeatCells
                .Where(s => s.JourneyId == journey.Id)
                .Select(s => new
                {
                    s.Floor,
                    s.Row,
                    s.Col,
                    s.No,
                    s.Type,
                    s.GenderLock,
                    s.IsSold
                })
                .OrderBy(s => s.Floor).ThenBy(s => s.Row).ThenBy(s => s.Col)
                .ToList();

            return Ok(new
            {
                journey.Id,
                journey.FromStationId,
                journey.ToStationId,
                journey.Date,
                journey.Departure,
                journey.Provider,
                journey.BusLayout.Type,
                journey.BusLayout.TotalSeats,
                journey.BusLayout.TotalFloors,
                Seats = seats
            });
        }
    }
}
