using System;
using System.Linq;
using BusTicketSystem.Database.AppDbContextModels;
using BusTicketSystem.Domain.Models.Bus;

namespace BusTicketSystem.Domain.Features.Bus
{
    public class BusService : IBusService
    {
        private readonly AppDbContext _context;
        public BusService(AppDbContext context) => _context = context;

        public BusCreateResponseModel Create(BusCreateRequestModel req)
        {
            var res = new BusCreateResponseModel();
            try
            {
                _context.TblBus.Add(new TblBu { OperatorId = req.OperatorId, BusType = req.BusType, PlateNumber = req.PlateNumber, TotalSeats = req.TotalSeats, BusName = req.BusName, IsActive = true, IsDeleted = false, CreatedDate = DateTime.Now });
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Created successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public BusListResponseModel GetList(BusListRequestModel req)
        {
            var res = new BusListResponseModel();
            try
            {
                var query = _context.TblBus.Where(x => !x.IsDeleted && x.IsActive);
                res.TotalCount = query.Count();
                res.Data = query.Skip((req.PageNo - 1) * req.PageSize).Take(req.PageSize).Select(x => new BusDto { BusId = x.BusId, OperatorId = x.OperatorId, BusType = x.BusType, PlateNumber = x.PlateNumber, TotalSeats = x.TotalSeats, BusName = x.BusName }).ToList();
                res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public BusDetailResponseModel GetDetail(BusDetailRequestModel req)
        {
            var res = new BusDetailResponseModel();
            try
            {
                var data = _context.TblBus.FirstOrDefault(x => x.BusId == req.BusId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                res.Data = new BusDto { BusId = data.BusId, OperatorId = data.OperatorId, BusType = data.BusType, PlateNumber = data.PlateNumber, TotalSeats = data.TotalSeats, BusName = data.BusName }; res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public BusEditResponseModel Update(BusEditRequestModel req)
        {
            var res = new BusEditResponseModel();
            try
            {
                var data = _context.TblBus.FirstOrDefault(x => x.BusId == req.BusId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.OperatorId = req.OperatorId; data.BusType = req.BusType; data.PlateNumber = req.PlateNumber; data.TotalSeats = req.TotalSeats; data.BusName = req.BusName; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Updated successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public BusDeleteResponseModel Delete(BusDeleteRequestModel req)
        {
            var res = new BusDeleteResponseModel();
            try
            {
                var data = _context.TblBus.FirstOrDefault(x => x.BusId == req.BusId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.IsDeleted = true; data.IsActive = false; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Deleted successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }
    }
}