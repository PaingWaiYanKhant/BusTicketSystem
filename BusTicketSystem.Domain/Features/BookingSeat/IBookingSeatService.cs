using BusTicketSystem.Domain.Models.BookingSeat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Features.BookingSeat
{
    public interface IBookingSeatService
    {
        BookingSeatCreateResponseModel Create(BookingSeatCreateRequestModel request);
        BookingSeatListResponseModel GetList(BookingSeatListRequestModel request);
        BookingSeatDetailResponseModel GetDetail(BookingSeatDetailRequestModel request);
        BookingSeatEditResponseModel Update(BookingSeatEditRequestModel request);
        BookingSeatDeleteResponseModel Delete(BookingSeatDeleteRequestModel request);
    }
}
