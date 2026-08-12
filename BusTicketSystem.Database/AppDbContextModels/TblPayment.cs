using System;
using System.Collections.Generic;

namespace BusTicketSystem.Database.AppDbContextModels;

public partial class TblPayment
{
    public int PaymentId { get; set; }

    public int BookingId { get; set; }

    public string? PaymentMethod { get; set; }

    public string? TransactionRef { get; set; }

    public decimal AmountPaid { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? PaymentSlipPath { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual TblBooking Booking { get; set; } = null!;
}
