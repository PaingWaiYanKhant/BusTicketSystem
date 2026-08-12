namespace BusTicketSystem.WebApi.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using BusTicketSystem.Domain.Features.BusStation;
    using BusTicketSystem.Domain.Models.BusStation;

    [Route("api/[controller]")]
    [ApiController]
    public class BusStationsController : ControllerBase
    {
        private readonly IBusStationService _service;
        public BusStationsController(IBusStationService service) => _service = service;

        [HttpPost("create")] public IActionResult Create([FromBody] BusStationCreateRequestModel req) { var res = _service.Create(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("list")] public IActionResult List([FromBody] BusStationListRequestModel req) { var res = _service.GetList(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("detail")] public IActionResult Detail([FromBody] BusStationDetailRequestModel req) { var res = _service.GetDetail(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("edit")] public IActionResult Edit([FromBody] BusStationEditRequestModel req) { var res = _service.Update(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("delete")] public IActionResult Delete([FromBody] BusStationDeleteRequestModel req) { var res = _service.Delete(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
    }
}