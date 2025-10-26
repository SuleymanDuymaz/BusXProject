using BusXAPI.Application.Repositories.Stations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusXAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StationsController : ControllerBase
    {
        readonly private IStationReadRepository _stationReadRepository;
        readonly private IStationWriteRepository _stationWriteRepository;
        public StationsController(IStationReadRepository stationReadRepository, IStationWriteRepository stationWriteRepository)
        {
            _stationReadRepository = stationReadRepository;
            _stationWriteRepository = stationWriteRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
        var station = _stationReadRepository.GetAll(false);
         return Ok(station);
         
        }
    }
}
