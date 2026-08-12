using System;
using System.Collections.Generic;

namespace BusTicketSystem.Database.AppDbContextModels;

public partial class TblBusStation
{
    public int LocationId { get; set; }

    public string CityName { get; set; } = null!;

    public string? TerminalName { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<TblRoute> TblRouteArrivalLocations { get; set; } = new List<TblRoute>();

    public virtual ICollection<TblRoute> TblRouteDepartureLocations { get; set; } = new List<TblRoute>();
}
