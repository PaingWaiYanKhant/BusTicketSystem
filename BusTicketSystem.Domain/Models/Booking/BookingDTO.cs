using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Booking
{
    public class BookingDto
    {
        public int BookingId { get; set; }
        public int PassengerId { get; set; }
        public int ScheduleId { get; set; }
        public DateTime? BookingDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Status { get; set; }
        public string? PaymentSlipPath { get; set; }
    }
}
