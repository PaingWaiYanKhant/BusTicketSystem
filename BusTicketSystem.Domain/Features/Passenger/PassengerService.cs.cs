using System;
using System.Linq;
using BusTicketSystem.Database.AppDbContextModels;
using BusTicketSystem.Domain.Models.Passenger;

namespace BusTicketSystem.Domain.Features.Passenger
{
    public class PassengerService : IPassengerService
    {
        private readonly AppDbContext _context;

        public PassengerService(AppDbContext context)
        {
            _context = context;
        }

        // 1. Create Passenger
        public PassengerCreateResponseModel CreatePassenger(PassengerCreateRequestModel request)
        {
            var response = new PassengerCreateResponseModel();
            try
            {
                var newPassenger = new TblPassenger
                {
                    Name = request.Name,
                    Phone = request.Phone,
                    Nrcnumber = request.Nrcnumber,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedDate = DateTime.Now
                };

                _context.TblPassengers.Add(newPassenger);
                _context.SaveChanges();

                response.IsSuccess = true;
                response.Message = "Passenger is created successfully.";
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            return response;
        }

        // 2. Get Passenger List (Filtered by Soft Delete)
        public PassengerListResponseModel GetPassengers(PassengerListRequestModel request)
        {
            var response = new PassengerListResponseModel();
            try
            {
                var query = _context.TblPassengers.Where(x => !x.IsDeleted && x.IsActive).AsQueryable();

                response.TotalCount = query.Count();

                var data = query
                    .Skip((request.PageNo - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .Select(x => new PassengerDto
                    {
                        PassengerId = x.PassengerId,
                        Name = x.Name,
                        Phone = x.Phone,
                        Nrcnumber = x.Nrcnumber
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

        // 3. Get Passenger Detail
        public PassengerDetailResponseModel GetPassengerDetail(PassengerDetailRequestModel request)
        {
            var response = new PassengerDetailResponseModel();
            try
            {
                var passenger = _context.TblPassengers.FirstOrDefault(x => x.PassengerId == request.PassengerId && !x.IsDeleted && x.IsActive);
                if (passenger == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Passenger not found or has been deleted.";
                    return response;
                }

                response.Data = new PassengerDto
                {
                    PassengerId = passenger.PassengerId,
                    Name = passenger.Name,
                    Phone = passenger.Phone,
                    Nrcnumber = passenger.Nrcnumber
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

        // 4. Update Passenger
        public PassengerEditResponseModel UpdatePassenger(PassengerEditRequestModel request)
        {
            var response = new PassengerEditResponseModel();
            try
            {
                var passenger = _context.TblPassengers.FirstOrDefault(x => x.PassengerId == request.PassengerId && !x.IsDeleted);
                if (passenger == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Passenger not found or has been deleted.";
                    return response;
                }

                passenger.Name = request.Name;
                passenger.Phone = request.Phone;
                passenger.Nrcnumber = request.Nrcnumber;
                passenger.UpdatedDate = DateTime.Now;

                _context.TblPassengers.Update(passenger);
                _context.SaveChanges();

                response.IsSuccess = true;
                response.Message = "Passenger is updated successfully.";
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            return response;
        }

        // 5. Delete Passenger (Soft Delete)
        public PassengerDeleteResponseModel DeletePassenger(PassengerDeleteRequestModel request)
        {
            var response = new PassengerDeleteResponseModel();
            try
            {
                var passenger = _context.TblPassengers.FirstOrDefault(x => x.PassengerId == request.PassengerId && !x.IsDeleted);
                if (passenger == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Passenger not found or already deleted.";
                    return response;
                }

                // Soft Delete Logic
                passenger.IsDeleted = true;
                passenger.IsActive = false;
                passenger.UpdatedDate = DateTime.Now;

                _context.TblPassengers.Update(passenger);
                _context.SaveChanges();

                response.IsSuccess = true;
                response.Message = "Passenger is deleted successfully.";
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