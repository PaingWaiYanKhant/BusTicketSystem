using BusTicketSystem.Database.AppDbContextModels;
using BusTicketSystem.Domain.Models.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Features.Payment
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _context;
        public PaymentService(AppDbContext context) => _context = context;

        public PaymentCreateResponseModel Create(PaymentCreateRequestModel req)
        {
            var res = new PaymentCreateResponseModel();
            try
            {
                _context.TblPayments.Add(new TblPayment { BookingId = req.BookingId, PaymentMethod = req.PaymentMethod, TransactionRef = req.TransactionRef, AmountPaid = req.AmountPaid, PaymentSlipPath = req.PaymentSlipPath, PaymentDate = DateTime.Now, IsActive = true, IsDeleted = false, CreatedDate = DateTime.Now });
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Created successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public PaymentListResponseModel GetList(PaymentListRequestModel req)
        {
            var res = new PaymentListResponseModel();
            try
            {
                var query = _context.TblPayments.Where(x => !x.IsDeleted && x.IsActive);
                res.TotalCount = query.Count();
                res.Data = query.Skip((req.PageNo - 1) * req.PageSize).Take(req.PageSize).Select(x => new PaymentDto { PaymentId = x.PaymentId, BookingId = x.BookingId, PaymentMethod = x.PaymentMethod, TransactionRef = x.TransactionRef, AmountPaid = x.AmountPaid, PaymentDate = x.PaymentDate, PaymentSlipPath = x.PaymentSlipPath }).ToList();
                res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public PaymentDetailResponseModel GetDetail(PaymentDetailRequestModel req)
        {
            var res = new PaymentDetailResponseModel();
            try
            {
                var data = _context.TblPayments.FirstOrDefault(x => x.PaymentId == req.PaymentId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                res.Data = new PaymentDto { PaymentId = data.PaymentId, BookingId = data.BookingId, PaymentMethod = data.PaymentMethod, TransactionRef = data.TransactionRef, AmountPaid = data.AmountPaid, PaymentDate = data.PaymentDate, PaymentSlipPath = data.PaymentSlipPath }; res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public PaymentEditResponseModel Update(PaymentEditRequestModel req)
        {
            var res = new PaymentEditResponseModel();
            try
            {
                var data = _context.TblPayments.FirstOrDefault(x => x.PaymentId == req.PaymentId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.BookingId = req.BookingId; data.PaymentMethod = req.PaymentMethod; data.TransactionRef = req.TransactionRef; data.AmountPaid = req.AmountPaid; data.PaymentSlipPath = req.PaymentSlipPath; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Updated successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public PaymentDeleteResponseModel Delete(PaymentDeleteRequestModel req)
        {
            var res = new PaymentDeleteResponseModel();
            try
            {
                var data = _context.TblPayments.FirstOrDefault(x => x.PaymentId == req.PaymentId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.IsDeleted = true; data.IsActive = false; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Deleted successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }
    }

}
