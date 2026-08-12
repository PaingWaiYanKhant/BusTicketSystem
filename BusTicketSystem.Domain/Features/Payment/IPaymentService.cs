using BusTicketSystem.Domain.Models.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Features.Payment
{
    public interface IPaymentService
    {
        PaymentCreateResponseModel Create(PaymentCreateRequestModel request);
        PaymentListResponseModel GetList(PaymentListRequestModel request);
        PaymentDetailResponseModel GetDetail(PaymentDetailRequestModel request);
        PaymentEditResponseModel Update(PaymentEditRequestModel request);
        PaymentDeleteResponseModel Delete(PaymentDeleteRequestModel request);
    }
}
