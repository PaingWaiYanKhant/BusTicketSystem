using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusTicketSystem.Domain.Models.Booking;

namespace BusTicketSystem.Domain.Features.Booking
{
    public interface IBookingService
    {
        BookingCreateResponseModel CreateBooking(BookingCreateRequestModel request);
        BookingListResponseModel GetBookings(BookingListRequestModel request);
        BookingDetailResponseModel GetBookingDetail(BookingDetailRequestModel request);
        BookingEditResponseModel UpdateBooking(BookingEditRequestModel request);
        BookingDeleteResponseModel DeleteBooking(BookingDeleteRequestModel request);
    }
}
