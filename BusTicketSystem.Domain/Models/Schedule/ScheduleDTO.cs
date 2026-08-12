using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Schedule
{
    public class ScheduleDto { public int ScheduleId { get; set; } public int RouteId { get; set; } public int BusId { get; set; } public DateTime DepartureDateTime { get; set; } public DateTime ArrivalDateTime { get; set; } public decimal TicketPrice { get; set; } public string? Status { get; set; } }
}
