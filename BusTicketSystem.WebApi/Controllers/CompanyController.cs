namespace BusTicketSystem.WebApi.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using BusTicketSystem.Domain.Features.Company;
    using BusTicketSystem.Domain.Models.Company;

    [Route("api/[controller]")]
    [ApiController]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService _service;
        public CompaniesController(ICompanyService service) => _service = service;

        [HttpPost("create")] public IActionResult Create([FromBody] CompanyCreateRequestModel req) { var res = _service.Create(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("list")] public IActionResult List([FromBody] CompanyListRequestModel req) { var res = _service.GetList(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("detail")] public IActionResult Detail([FromBody] CompanyDetailRequestModel req) { var res = _service.GetDetail(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("edit")] public IActionResult Edit([FromBody] CompanyEditRequestModel req) { var res = _service.Update(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
        [HttpPost("delete")] public IActionResult Delete([FromBody] CompanyDeleteRequestModel req) { var res = _service.Delete(req); return res.IsSuccess ? Ok(res) : BadRequest(res); }
    }
}