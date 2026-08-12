using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Bus
{
    public class BusDto { public int BusId { get; set; } public int OperatorId { get; set; } public string BusType { get; set; } public string PlateNumber { get; set; } public int TotalSeats { get; set; } public string BusName { get; set; } }
}
