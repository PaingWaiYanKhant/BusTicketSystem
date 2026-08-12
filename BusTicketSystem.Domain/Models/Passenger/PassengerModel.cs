using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Passenger
{
    public class PassengerCreateRequestModel
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Nrcnumber { get; set; }
    }

    public class PassengerCreateResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }

    public class PassengerListRequestModel
    {
        public int PageNo { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class PassengerListResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<PassengerDto> Data { get; set; }
        public int TotalCount { get; set; }
    }

    public class PassengerDetailRequestModel
    {
        public int PassengerId { get; set; }
    }

    public class PassengerDetailResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public PassengerDto Data { get; set; }
    }

    public class PassengerEditRequestModel
    {
        public int PassengerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Nrcnumber { get; set; }
    }

    public class PassengerEditResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }

    public class PassengerDeleteRequestModel
    {
        public int PassengerId { get; set; }
    }

    public class PassengerDeleteResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }
}


