using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Company
{
    public class CompanyCreateRequestModel { public string CompanyName { get; set; } public string? ContactPhone { get; set; } }
    public class CompanyCreateResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class CompanyListRequestModel { public int PageNo { get; set; } = 1; public int PageSize { get; set; } = 10; }
    public class CompanyListResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public List<CompanyDto> Data { get; set; } public int TotalCount { get; set; } }

    public class CompanyDetailRequestModel { public int OperatorId { get; set; } }
    public class CompanyDetailResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public CompanyDto Data { get; set; } }

    public class CompanyEditRequestModel { public int OperatorId { get; set; } public string CompanyName { get; set; } public string? ContactPhone { get; set; } }
    public class CompanyEditResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class CompanyDeleteRequestModel { public int OperatorId { get; set; } }
    public class CompanyDeleteResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }
}
