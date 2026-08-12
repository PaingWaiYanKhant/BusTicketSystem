using BusTicketSystem.Database.AppDbContextModels;
using BusTicketSystem.Domain.Models.BusStation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Features.BusStation
{
    public class BusStationService : IBusStationService
    {
        private readonly AppDbContext _context;
        public BusStationService(AppDbContext context) => _context = context;

        public BusStationCreateResponseModel Create(BusStationCreateRequestModel req)
        {
            var res = new BusStationCreateResponseModel();
            try
            {
                _context.TblBusStations.Add(new TblBusStation { CityName = req.CityName, TerminalName = req.TerminalName, IsActive = true, IsDeleted = false, CreatedDate = DateTime.Now });
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Created successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public BusStationListResponseModel GetList(BusStationListRequestModel req)
        {
            var res = new BusStationListResponseModel();
            try
            {
                var query = _context.TblBusStations.Where(x => !x.IsDeleted && x.IsActive);
                res.TotalCount = query.Count();
                res.Data = query.Skip((req.PageNo - 1) * req.PageSize).Take(req.PageSize).Select(x => new BusStationDto { LocationId = x.LocationId, CityName = x.CityName, TerminalName = x.TerminalName }).ToList();
                res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public BusStationDetailResponseModel GetDetail(BusStationDetailRequestModel req)
        {
            var res = new BusStationDetailResponseModel();
            try
            {
                var data = _context.TblBusStations.FirstOrDefault(x => x.LocationId == req.LocationId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                res.Data = new BusStationDto { LocationId = data.LocationId, CityName = data.CityName, TerminalName = data.TerminalName }; res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public BusStationEditResponseModel Update(BusStationEditRequestModel req)
        {
            var res = new BusStationEditResponseModel();
            try
            {
                var data = _context.TblBusStations.FirstOrDefault(x => x.LocationId == req.LocationId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.CityName = req.CityName; data.TerminalName = req.TerminalName; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Updated successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public BusStationDeleteResponseModel Delete(BusStationDeleteRequestModel req)
        {
            var res = new BusStationDeleteResponseModel();
            try
            {
                var data = _context.TblBusStations.FirstOrDefault(x => x.LocationId == req.LocationId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.IsDeleted = true; data.IsActive = false; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Deleted successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }
    }
}

