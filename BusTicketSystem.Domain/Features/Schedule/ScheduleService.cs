using BusTicketSystem.Database.AppDbContextModels;
using BusTicketSystem.Domain.Models.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Features.Schedule
{
    public class ScheduleService : IScheduleService
    {
        private readonly AppDbContext _context;
        public ScheduleService(AppDbContext context) => _context = context;

        public ScheduleCreateResponseModel Create(ScheduleCreateRequestModel req)
        {
            var res = new ScheduleCreateResponseModel();
            try
            {
                _context.TblSchedules.Add(new TblSchedule { RouteId = req.RouteId, BusId = req.BusId, DepartureDateTime = req.DepartureDateTime, ArrivalDateTime = req.ArrivalDateTime, TicketPrice = req.TicketPrice, Status = req.Status ?? "Active", IsActive = true, IsDeleted = false, CreatedDate = DateTime.Now });
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Created successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public ScheduleListResponseModel GetList(ScheduleListRequestModel req)
        {
            var res = new ScheduleListResponseModel();
            try
            {
                var query = _context.TblSchedules.Where(x => !x.IsDeleted && x.IsActive);
                res.TotalCount = query.Count();
                res.Data = query.Skip((req.PageNo - 1) * req.PageSize).Take(req.PageSize).Select(x => new ScheduleDto { ScheduleId = x.ScheduleId, RouteId = x.RouteId, BusId = x.BusId, DepartureDateTime = x.DepartureDateTime, ArrivalDateTime = x.ArrivalDateTime, TicketPrice = x.TicketPrice, Status = x.Status }).ToList();
                res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public ScheduleDetailResponseModel GetDetail(ScheduleDetailRequestModel req)
        {
            var res = new ScheduleDetailResponseModel();
            try
            {
                var data = _context.TblSchedules.FirstOrDefault(x => x.ScheduleId == req.ScheduleId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                res.Data = new ScheduleDto { ScheduleId = data.ScheduleId, RouteId = data.RouteId, BusId = data.BusId, DepartureDateTime = data.DepartureDateTime, ArrivalDateTime = data.ArrivalDateTime, TicketPrice = data.TicketPrice, Status = data.Status }; res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public ScheduleEditResponseModel Update(ScheduleEditRequestModel req)
        {
            var res = new ScheduleEditResponseModel();
            try
            {
                var data = _context.TblSchedules.FirstOrDefault(x => x.ScheduleId == req.ScheduleId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.RouteId = req.RouteId; data.BusId = req.BusId; data.DepartureDateTime = req.DepartureDateTime; data.ArrivalDateTime = req.ArrivalDateTime; data.TicketPrice = req.TicketPrice; data.Status = req.Status; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Updated successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public ScheduleDeleteResponseModel Delete(ScheduleDeleteRequestModel req)
        {
            var res = new ScheduleDeleteResponseModel();
            try
            {
                var data = _context.TblSchedules.FirstOrDefault(x => x.ScheduleId == req.ScheduleId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.IsDeleted = true; data.IsActive = false; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Deleted successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }
    }
}
