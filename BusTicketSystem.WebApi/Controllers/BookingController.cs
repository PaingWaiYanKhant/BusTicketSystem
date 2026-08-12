using BusTicketSystem.Domain.Features.Booking;
using BusTicketSystem.Domain.Models.Booking;
using Microsoft.AspNetCore.Mvc;

namespace BusTicketSystem.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost("create")]
        public IActionResult Create([FromBody] BookingCreateRequestModel request)
        {
            var response = _bookingService.CreateBooking(request);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("list")]
        public IActionResult List([FromBody] BookingListRequestModel request)
        {
            var response = _bookingService.GetBookings(request);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("detail")]
        public IActionResult Detail([FromBody] BookingDetailRequestModel request)
        {
            var response = _bookingService.GetBookingDetail(request);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("edit")]
        public IActionResult Edit([FromBody] BookingEditRequestModel request)
        {
            var response = _bookingService.UpdateBooking(request);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("delete")]
        public IActionResult Delete([FromBody] BookingDeleteRequestModel request)
        {
            var response = _bookingService.DeleteBooking(request);
            if (!response.IsSuccess) return BadRequest(response);
            return Ok(response);
        }
    }
}