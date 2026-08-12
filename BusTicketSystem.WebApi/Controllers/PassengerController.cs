using BusTicketSystem.Domain.Features.Passenger;
using BusTicketSystem.Domain.Models.Passenger;
using Microsoft.AspNetCore.Mvc;

namespace BusTicketSystem.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassengerController : ControllerBase
    {
        private readonly IPassengerService _passengerService;

        public PassengerController(IPassengerService passengerService)
        {
            _passengerService = passengerService;
        }

        [HttpPost("create")]
        public IActionResult Create([FromBody] PassengerCreateRequestModel request)
        {
            var response = _passengerService.CreatePassenger(request);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("list")]
        public IActionResult List([FromBody] PassengerListRequestModel request)
        {
            var response = _passengerService.GetPassengers(request);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("detail")]
        public IActionResult Detail([FromBody] PassengerDetailRequestModel request)
        {
            var response = _passengerService.GetPassengerDetail(request);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("edit")]
        public IActionResult Edit([FromBody] PassengerEditRequestModel request)
        {
            var response = _passengerService.UpdatePassenger(request);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("delete")]
        public IActionResult Delete([FromBody] PassengerDeleteRequestModel request)
        {
            var response = _passengerService.DeletePassenger(request);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }
    }
}