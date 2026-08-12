using BusTicketSystem.Database.AppDbContextModels;
using BusTicketSystem.Domain.Models.BookingSeat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Features.BookingSeat
{
    public class BookingSeatService : IBookingSeatService
    {
        private readonly AppDbContext _context;
        public BookingSeatService(AppDbContext context) => _context = context;

        public BookingSeatCreateResponseModel Create(BookingSeatCreateRequestModel req)
        {
            var res = new BookingSeatCreateResponseModel();
            try
            {
                _context.TblBookingSeats.Add(new TblBookingSeat { BookingId = req.BookingId, SeatNumber = req.SeatNumber, IsActive = true, IsDeleted = false, CreatedDate = DateTime.Now });
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Created successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public BookingSeatListResponseModel GetList(BookingSeatListRequestModel req)
        {
            var res = new BookingSeatListResponseModel();
            try
            {
                var query = _context.TblBookingSeats.Where(x => !x.IsDeleted && x.IsActive);
                res.TotalCount = query.Count();
                res.Data = query.Skip((req.PageNo - 1) * req.PageSize).Take(req.PageSize).Select(x => new BookingSeatDto { SeatId = x.SeatId, BookingId = x.BookingId, SeatNumber = x.SeatNumber }).ToList();
                res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public BookingSeatDetailResponseModel GetDetail(BookingSeatDetailRequestModel req)
        {
            var res = new BookingSeatDetailResponseModel();
            try
            {
                var data = _context.TblBookingSeats.FirstOrDefault(x => x.SeatId == req.SeatId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                res.Data = new BookingSeatDto { SeatId = data.SeatId, BookingId = data.BookingId, SeatNumber = data.SeatNumber }; res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public BookingSeatEditResponseModel Update(BookingSeatEditRequestModel req)
        {
            var res = new BookingSeatEditResponseModel();
            try
            {
                var data = _context.TblBookingSeats.FirstOrDefault(x => x.SeatId == req.SeatId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.BookingId = req.BookingId; data.SeatNumber = req.SeatNumber; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Updated successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public BookingSeatDeleteResponseModel Delete(BookingSeatDeleteRequestModel req)
        {
            var res = new BookingSeatDeleteResponseModel();
            try
            {
                var data = _context.TblBookingSeats.FirstOrDefault(x => x.SeatId == req.SeatId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.IsDeleted = true; data.IsActive = false; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Deleted successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }
    }
}
