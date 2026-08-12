namespace BusTicketSystem.WebApi.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using BusTicketSystem.Domain.Features.Schedule;
    using BusTicketSystem.Domain.Models.Schedule;

    [Route("api/[controller]")]
    [ApiController]
    public class SchedulesController : ControllerBase
    {
        private readonly IScheduleService _service;
        public SchedulesController(IScheduleService service) => _service = service;

        [HttpPost("create")] public IActionResult Create([FromBody] ScheduleCreateRequestModel req) { var res = _service.Create(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("list")] public IActionResult List([FromBody] ScheduleListRequestModel req) { var res = _service.GetList(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("detail")] public IActionResult Detail([FromBody] ScheduleDetailRequestModel req) { var res = _service.GetDetail(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("edit")] public IActionResult Edit([FromBody] ScheduleEditRequestModel req) { var res = _service.Update(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("delete")] public IActionResult Delete([FromBody] ScheduleDeleteRequestModel req) { var res = _service.Delete(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
    }
}