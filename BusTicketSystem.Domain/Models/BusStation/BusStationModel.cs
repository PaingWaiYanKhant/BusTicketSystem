using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.BusStation
{
    public class BusStationCreateRequestModel { public string CityName { get; set; } public string? TerminalName { get; set; } }
    public class BusStationCreateResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class BusStationListRequestModel { public int PageNo { get; set; } = 1; public int PageSize { get; set; } = 10; }
    public class BusStationListResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public List<BusStationDto> Data { get; set; } public int TotalCount { get; set; } }

    public class BusStationDetailRequestModel { public int LocationId { get; set; } }
    public class BusStationDetailResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public BusStationDto Data { get; set; } }

    public class BusStationEditRequestModel { public int LocationId { get; set; } public string CityName { get; set; } public string? TerminalName { get; set; } }
    public class BusStationEditResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class BusStationDeleteRequestModel { public int LocationId { get; set; } }
    public class BusStationDeleteResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }
}
