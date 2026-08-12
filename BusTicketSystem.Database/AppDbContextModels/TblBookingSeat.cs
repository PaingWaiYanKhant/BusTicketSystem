using System;
using System.Collections.Generic;

namespace BusTicketSystem.Database.AppDbContextModels;

public partial class TblBookingSeat
{
    public int SeatId { get; set; }

    public int BookingId { get; set; }

    public string SeatNumber { get; set; } = null!;

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual TblBooking Booking { get; set; } = null!;
}
