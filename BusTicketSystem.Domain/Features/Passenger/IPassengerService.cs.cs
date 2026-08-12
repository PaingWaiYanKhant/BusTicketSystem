using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusTicketSystem.Domain.Models.Passenger;
using BusTicketSystem.Domain.Models.Passenger;

    namespace BusTicketSystem.Domain.Features.Passenger
    {
    public interface IPassengerService
    {
        PassengerCreateResponseModel CreatePassenger(PassengerCreateRequestModel request);
        PassengerListResponseModel GetPassengers(PassengerListRequestModel request);
        PassengerDetailResponseModel GetPassengerDetail(PassengerDetailRequestModel request);
        PassengerEditResponseModel UpdatePassenger(PassengerEditRequestModel request);
        PassengerDeleteResponseModel DeletePassenger(PassengerDeleteRequestModel request);
    }
}
