using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Payment
{
    public class PaymentDto { public int PaymentId { get; set; } public int BookingId { get; set; } public string? PaymentMethod { get; set; } public string? TransactionRef { get; set; } public decimal AmountPaid { get; set; } public DateTime? PaymentDate { get; set; } public string? PaymentSlipPath { get; set; } }
}
