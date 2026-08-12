namespace BusTicketSystem.WebApi.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using BusTicketSystem.Domain.Features.Route;
    using BusTicketSystem.Domain.Models.Route;

    [Route("api/[controller]")]
    [ApiController]
    public class RoutesController : ControllerBase
    {
        private readonly IRouteService _service;
        public RoutesController(IRouteService service) => _service = service;

        [HttpPost("create")] public IActionResult Create([FromBody] RouteCreateRequestModel req) { var res = _service.Create(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("list")] public IActionResult List([FromBody] RouteListRequestModel req) { var res = _service.GetList(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("detail")] public IActionResult Detail([FromBody] RouteDetailRequestModel req) { var res = _service.GetDetail(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("edit")] public IActionResult Edit([FromBody] RouteEditRequestModel req) { var res = _service.Update(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("delete")] public IActionResult Delete([FromBody] RouteDeleteRequestModel req) { var res = _service.Delete(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
    }
}