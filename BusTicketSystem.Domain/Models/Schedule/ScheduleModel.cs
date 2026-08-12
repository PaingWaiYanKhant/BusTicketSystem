using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Schedule
{
    public class ScheduleCreateRequestModel { public int RouteId { get; set; } public int BusId { get; set; } public DateTime DepartureDateTime { get; set; } public DateTime ArrivalDateTime { get; set; } public decimal TicketPrice { get; set; } public string? Status { get; set; } }
    public class ScheduleCreateResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class ScheduleListRequestModel { public int PageNo { get; set; } = 1; public int PageSize { get; set; } = 10; }
    public class ScheduleListResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public List<ScheduleDto> Data { get; set; } public int TotalCount { get; set; } }

    public class ScheduleDetailRequestModel { public int ScheduleId { get; set; } }
    public class ScheduleDetailResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public ScheduleDto Data { get; set; } }

    public class ScheduleEditRequestModel { public int ScheduleId { get; set; } public int RouteId { get; set; } public int BusId { get; set; } public DateTime DepartureDateTime { get; set; } public DateTime ArrivalDateTime { get; set; } public decimal TicketPrice { get; set; } public string? Status { get; set; } }
    public class ScheduleEditResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class ScheduleDeleteRequestModel { public int ScheduleId { get; set; } }
    public class ScheduleDeleteResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }
}
