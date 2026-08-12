using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Models.Payment
{
    public class PaymentCreateRequestModel { public int BookingId { get; set; } public string? PaymentMethod { get; set; } public string? TransactionRef { get; set; } public decimal AmountPaid { get; set; } public string? PaymentSlipPath { get; set; } }
    public class PaymentCreateResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class PaymentListRequestModel { public int PageNo { get; set; } = 1; public int PageSize { get; set; } = 10; }
    public class PaymentListResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public List<PaymentDto> Data { get; set; } public int TotalCount { get; set; } }

    public class PaymentDetailRequestModel { public int PaymentId { get; set; } }
    public class PaymentDetailResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } public PaymentDto Data { get; set; } }

    public class PaymentEditRequestModel { public int PaymentId { get; set; } public int BookingId { get; set; } public string? PaymentMethod { get; set; } public string? TransactionRef { get; set; } public decimal AmountPaid { get; set; } public string? PaymentSlipPath { get; set; } }
    public class PaymentEditResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }

    public class PaymentDeleteRequestModel { public int PaymentId { get; set; } }
    public class PaymentDeleteResponseModel { public bool IsSuccess { get; set; } public string Message { get; set; } }
}
