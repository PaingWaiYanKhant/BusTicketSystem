namespace BusTicketSystem.WebApi.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using BusTicketSystem.Domain.Features.Payment;
    using BusTicketSystem.Domain.Models.Payment;

    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _service;
        public PaymentsController(IPaymentService service) => _service = service;

        [HttpPost("create")] public IActionResult Create([FromBody] PaymentCreateRequestModel req) { var res = _service.Create(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("list")] public IActionResult List([FromBody] PaymentListRequestModel req) { var res = _service.GetList(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("detail")] public IActionResult Detail([FromBody] PaymentDetailRequestModel req) { var res = _service.GetDetail(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("edit")] public IActionResult Edit([FromBody] PaymentEditRequestModel req) { var res = _service.Update(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("delete")] public IActionResult Delete([FromBody] PaymentDeleteRequestModel req) { var res = _service.Delete(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
    }
}