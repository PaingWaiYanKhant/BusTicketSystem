using System;
using System.Linq;
using BusTicketSystem.Database.AppDbContextModels;
using BusTicketSystem.Domain.Models.Booking;

namespace BusTicketSystem.Domain.Features.Booking
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext _context;

        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        // 1. Create Booking
        public BookingCreateResponseModel CreateBooking(BookingCreateRequestModel request)
        {
            var response = new BookingCreateResponseModel();
            try
            {
                var newBooking = new TblBooking
                {
                    PassengerId = request.PassengerId,
                    ScheduleId = request.ScheduleId,
                    TotalAmount = request.TotalAmount,
                    Status = string.IsNullOrWhiteSpace(request.Status) ? "Pending" : request.Status,
                    PaymentSlipPath = request.PaymentSlipPath,
                    BookingDate = DateTime.Now,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedDate = DateTime.Now
                };

                _context.TblBookings.Add(newBooking);
                _context.SaveChanges();

                response.IsSuccess = true;
                response.Message = "Booking is created successfully.";
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            return response;
        }

        // 2. Get Booking List (Filtered by Soft Delete)
        public BookingListResponseModel GetBookings(BookingListRequestModel request)
        {
            var response = new BookingListResponseModel();
            try
            {
                // Soft delete check
                var query = _context.TblBookings.Where(x => !x.IsDeleted && x.IsActive).AsQueryable();

                response.TotalCount = query.Count();

                var data = query
                    .Skip((request.PageNo - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .Select(x => new BookingDto
                    {
                        BookingId = x.BookingId,
                        PassengerId = x.PassengerId,
                        ScheduleId = x.ScheduleId,
                        BookingDate = x.BookingDate,
                        TotalAmount = x.TotalAmount,
                        Status = x.Status,
                        PaymentSlipPath = x.PaymentSlipPath
                    }).ToList();

                response.Data = data;
                response.IsSuccess = true;
                response.Message = "Success";
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            return response;
        }

        // 3. Get Booking Detail
        public BookingDetailResponseModel GetBookingDetail(BookingDetailRequestModel request)
        {
            var response = new BookingDetailResponseModel();
            try
            {
                var booking = _context.TblBookings.FirstOrDefault(x => x.BookingId == request.BookingId && !x.IsDeleted && x.IsActive);
                if (booking == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Booking not found or has been deleted.";
                    return response;
                }

                response.Data = new BookingDto
                {
                    BookingId = booking.BookingId,
                    PassengerId = booking.PassengerId,
                    ScheduleId = booking.ScheduleId,
                    BookingDate = booking.BookingDate,
                    TotalAmount = booking.TotalAmount,
                    Status = booking.Status,
                    PaymentSlipPath = booking.PaymentSlipPath
                };

                response.IsSuccess = true;
                response.Message = "Success";
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            return response;
        }

        // 4. Update Booking
        public BookingEditResponseModel UpdateBooking(BookingEditRequestModel request)
        {
            var response = new BookingEditResponseModel();
            try
            {
                var booking = _context.TblBookings.FirstOrDefault(x => x.BookingId == request.BookingId && !x.IsDeleted);
                if (booking == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Booking not found or has been deleted.";
                    return response;
                }

                booking.PassengerId = request.PassengerId;
                booking.ScheduleId = request.ScheduleId;
                booking.TotalAmount = request.TotalAmount;
                booking.Status = request.Status;
                booking.PaymentSlipPath = request.PaymentSlipPath;
                booking.UpdatedDate = DateTime.Now;

                _context.TblBookings.Update(booking);
                _context.SaveChanges();

                response.IsSuccess = true;
                response.Message = "Booking is updated successfully.";
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            return response;
        }

        // 5. Delete Booking (Soft Delete)
        public BookingDeleteResponseModel DeleteBooking(BookingDeleteRequestModel request)
        {
            var response = new BookingDeleteResponseModel();
            try
            {
                var booking = _context.TblBookings.FirstOrDefault(x => x.BookingId == request.BookingId && !x.IsDeleted);
                if (booking == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Booking not found or already deleted.";
                    return response;
                }

                // Soft Delete
                booking.IsDeleted = true;
                booking.IsActive = false;
                booking.UpdatedDate = DateTime.Now;

                _context.TblBookings.Update(booking);
                _context.SaveChanges();

                response.IsSuccess = true;
                response.Message = "Booking is deleted successfully.";
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            return response;
        }
    }
}