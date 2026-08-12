using BusTicketSystem.Domain.Models.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Features.Schedule
{
    public interface IScheduleService
    {
        ScheduleCreateResponseModel Create(ScheduleCreateRequestModel request);
        ScheduleListResponseModel GetList(ScheduleListRequestModel request);
        ScheduleDetailResponseModel GetDetail(ScheduleDetailRequestModel request);
        ScheduleEditResponseModel Update(ScheduleEditRequestModel request);
        ScheduleDeleteResponseModel Delete(ScheduleDeleteRequestModel request);
    }
}
