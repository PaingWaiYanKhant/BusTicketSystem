using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.BookingSeat
{
    public class BookingSeatCreateRequestModel { public int BookingId { get; set; } public string SeatNumber { get; set; } }
    public class BookingSeatCreateResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class BookingSeatListRequestModel { public int PageNo { get; set; } = 1; public int PageSize { get; set; } = 10; }
    public class BookingSeatListResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public List<BookingSeatDto> Data { get; set; } public int TotalCount { get; set; } }

    public class BookingSeatDetailRequestModel { public int SeatId { get; set; } }
    public class BookingSeatDetailResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public BookingSeatDto Data { get; set; } }

    public class BookingSeatEditRequestModel { public int SeatId { get; set; } public int BookingId { get; set; } public string SeatNumber { get; set; } }
    public class BookingSeatEditResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class BookingSeatDeleteRequestModel { public int SeatId { get; set; } }
    public class BookingSeatDeleteResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }
}
