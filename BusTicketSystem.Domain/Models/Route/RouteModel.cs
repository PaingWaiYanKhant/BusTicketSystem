using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Route
{
    public class RouteCreateRequestModel { public int DepartureLocationId { get; set; } public int ArrivalLocationId { get; set; } public int? DistanceKm { get; set; } }
    public class RouteCreateResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class RouteListRequestModel { public int PageNo { get; set; } = 1; public int PageSize { get; set; } = 10; }
    public class RouteListResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public List<RouteDto> Data { get; set; } public int TotalCount { get; set; } }

    public class RouteDetailRequestModel { public int RouteId { get; set; } }
    public class RouteDetailResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public RouteDto Data { get; set; } }

    public class RouteEditRequestModel { public int RouteId { get; set; } public int DepartureLocationId { get; set; } public int ArrivalLocationId { get; set; } public int? DistanceKm { get; set; } }
    public class RouteEditResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class RouteDeleteRequestModel { public int RouteId { get; set; } }
    public class RouteDeleteResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }
}
