using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Passenger
{
    public class PassengerDto
    {
        public int PassengerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Nrcnumber { get; set; }
    }
}
