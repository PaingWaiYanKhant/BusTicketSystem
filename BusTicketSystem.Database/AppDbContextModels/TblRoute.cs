using System;
using System.Collections.Generic;

namespace BusTicketSystem.Database.AppDbContextModels;

public partial class TblRoute
{
    public int RouteId { get; set; }

    public int DepartureLocationId { get; set; }

    public int ArrivalLocationId { get; set; }

    public int? DistanceKm { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual TblBusStation ArrivalLocation { get; set; } = null!;

    public virtual TblBusStation DepartureLocation { get; set; } = null!;

    public virtual ICollection<TblSchedule> TblSchedules { get; set; } = new List<TblSchedule>();
}
