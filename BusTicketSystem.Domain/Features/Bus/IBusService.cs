using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusTicketSystem.Domain.Models.Bus;

namespace BusTicketSystem.Domain.Features.Bus
{
    public interface IBusService
    {
        BusCreateResponseModel Create(BusCreateRequestModel request);
        BusListResponseModel GetList(BusListRequestModel request);
        BusDetailResponseModel GetDetail(BusDetailRequestModel request);
        BusEditResponseModel Update(BusEditRequestModel request);
        BusDeleteResponseModel Delete(BusDeleteRequestModel request);
    }
}
