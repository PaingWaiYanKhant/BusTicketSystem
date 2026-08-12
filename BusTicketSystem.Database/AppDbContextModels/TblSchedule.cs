using System;
using System.Collections.Generic;

namespace BusTicketSystem.Database.AppDbContextModels;

public partial class TblSchedule
{
    public int ScheduleId { get; set; }

    public int RouteId { get; set; }

    public int BusId { get; set; }

    public DateTime DepartureDateTime { get; set; }

    public DateTime ArrivalDateTime { get; set; }

    public decimal TicketPrice { get; set; }

    public string? Status { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual TblBu Bus { get; set; } = null!;

    public virtual TblRoute Route { get; set; } = null!;

    public virtual ICollection<TblBooking> TblBookings { get; set; } = new List<TblBooking>();
}
