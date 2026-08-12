using BusTicketSystem.Database.AppDbContextModels;
using BusTicketSystem.Domain.Models.Route;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Features.Route
{
    public class RouteService : IRouteService
    {
        private readonly AppDbContext _context;
        public RouteService(AppDbContext context) => _context = context;

        public RouteCreateResponseModel Create(RouteCreateRequestModel req)
        {
            var res = new RouteCreateResponseModel();
            try
            {
                _context.TblRoutes.Add(new TblRoute { DepartureLocationId = req.DepartureLocationId, ArrivalLocationId = req.ArrivalLocationId, DistanceKm = req.DistanceKm, IsActive = true, IsDeleted = false, CreatedDate = DateTime.Now });
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Created successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public RouteListResponseModel GetList(RouteListRequestModel req)
        {
            var res = new RouteListResponseModel();
            try
            {
                var query = _context.TblRoutes.Where(x => !x.IsDeleted && x.IsActive);
                res.TotalCount = query.Count();
                res.Data = query.Skip((req.PageNo - 1) * req.PageSize).Take(req.PageSize).Select(x => new RouteDto { RouteId = x.RouteId, DepartureLocationId = x.DepartureLocationId, ArrivalLocationId = x.ArrivalLocationId, DistanceKm = x.DistanceKm }).ToList();
                res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public RouteDetailResponseModel GetDetail(RouteDetailRequestModel req)
        {
            var res = new RouteDetailResponseModel();
            try
            {
                var data = _context.TblRoutes.FirstOrDefault(x => x.RouteId == req.RouteId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                res.Data = new RouteDto { RouteId = data.RouteId, DepartureLocationId = data.DepartureLocationId, ArrivalLocationId = data.ArrivalLocationId, DistanceKm = data.DistanceKm }; res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public RouteEditResponseModel Update(RouteEditRequestModel req)
        {
            var res = new RouteEditResponseModel();
            try
            {
                var data = _context.TblRoutes.FirstOrDefault(x => x.RouteId == req.RouteId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.DepartureLocationId = req.DepartureLocationId; data.ArrivalLocationId = req.ArrivalLocationId; data.DistanceKm = req.DistanceKm; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Updated successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public RouteDeleteResponseModel Delete(RouteDeleteRequestModel req)
        {
            var res = new RouteDeleteResponseModel();
            try
            {
                var data = _context.TblRoutes.FirstOrDefault(x => x.RouteId == req.RouteId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.IsDeleted = true; data.IsActive = false; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Deleted successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }
    }
}
