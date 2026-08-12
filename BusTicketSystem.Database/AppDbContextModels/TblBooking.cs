using System;
using System.Collections.Generic;

namespace BusTicketSystem.Database.AppDbContextModels;

public partial class TblBooking
{
    public int BookingId { get; set; }

    public int PassengerId { get; set; }

    public int ScheduleId { get; set; }

    public DateTime? BookingDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string? Status { get; set; }

    public string? PaymentSlipPath { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual TblPassenger Passenger { get; set; } = null!;

    public virtual TblSchedule Schedule { get; set; } = null!;

    public virtual ICollection<TblBookingSeat> TblBookingSeats { get; set; } = new List<TblBookingSeat>();

    public virtual ICollection<TblPayment> TblPayments { get; set; } = new List<TblPayment>();
}
