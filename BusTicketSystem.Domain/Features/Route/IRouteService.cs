using BusTicketSystem.Domain.Models.Route;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Features.Route
{
    public interface IRouteService
    {
        RouteCreateResponseModel Create(RouteCreateRequestModel request);
        RouteListResponseModel GetList(RouteListRequestModel request);
        RouteDetailResponseModel GetDetail(RouteDetailRequestModel request);
        RouteEditResponseModel Update(RouteEditRequestModel request);
        RouteDeleteResponseModel Delete(RouteDeleteRequestModel request);
    }
}
