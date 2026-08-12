using BusTicketSystem.Domain.Models.BusStation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Features.BusStation
{
    public interface IBusStationService
    {
        BusStationCreateResponseModel Create(BusStationCreateRequestModel request);
        BusStationListResponseModel GetList(BusStationListRequestModel request);
        BusStationDetailResponseModel GetDetail(BusStationDetailRequestModel request);
        BusStationEditResponseModel Update(BusStationEditRequestModel request);
        BusStationDeleteResponseModel Delete(BusStationDeleteRequestModel request);
    }
}
