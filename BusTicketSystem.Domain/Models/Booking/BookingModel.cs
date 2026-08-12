using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Booking
{
    public class BookingCreateRequestModel
    {
        public int PassengerId { get; set; }
        public int ScheduleId { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Status { get; set; }
        public string? PaymentSlipPath { get; set; }
    }

    public class BookingCreateResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }

    // --- List ---
    public class BookingListRequestModel
    {
        public int PageNo { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class BookingListResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<BookingDto> Data { get; set; }
        public int TotalCount { get; set; }
    }

    // --- Detail ---
    public class BookingDetailRequestModel
    {
        public int BookingId { get; set; }
    }

    public class BookingDetailResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public BookingDto Data { get; set; }
    }

    // --- Edit ---
    public class BookingEditRequestModel
    {
        public int BookingId { get; set; }
        public int PassengerId { get; set; }
        public int ScheduleId { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Status { get; set; }
        public string? PaymentSlipPath { get; set; }
    }

    public class BookingEditResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }

    // --- Delete ---
    public class BookingDeleteRequestModel
    {
        public int BookingId { get; set; }
    }

    public class BookingDeleteResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }
}
