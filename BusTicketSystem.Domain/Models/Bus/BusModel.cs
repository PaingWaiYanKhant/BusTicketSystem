using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Bus
{
    public class BusCreateRequestModel { public int OperatorId { get; set; } public string BusType { get; set; } public string PlateNumber { get; set; } public int TotalSeats { get; set; } public string BusName { get; set; } }
    public class BusCreateResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class BusListRequestModel { public int PageNo { get; set; } = 1; public int PageSize { get; set; } = 10; }
    public class BusListResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public List<BusDto> Data { get; set; } public int TotalCount { get; set; } }

    public class BusDetailRequestModel { public int BusId { get; set; } }
    public class BusDetailResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public BusDto Data { get; set; } }

    public class BusEditRequestModel { public int BusId { get; set; } public int OperatorId { get; set; } public string BusType { get; set; } public string PlateNumber { get; set; } public int TotalSeats { get; set; } public string BusName { get; set; } }
    public class BusEditResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class BusDeleteRequestModel { public int BusId { get; set; } }
    public class BusDeleteResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }
}
