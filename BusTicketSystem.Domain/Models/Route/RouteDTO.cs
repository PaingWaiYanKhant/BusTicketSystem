using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Route
{
    public class RouteDto { public int RouteId { get; set; } public int DepartureLocationId { get; set; } public int ArrivalLocationId { get; set; } public int? DistanceKm { get; set; } }
}
