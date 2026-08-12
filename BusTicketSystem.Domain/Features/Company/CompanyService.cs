using BusTicketSystem.Database.AppDbContextModels;
using BusTicketSystem.Domain.Models.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Features.Company
{
    public class CompanyService : ICompanyService
    {
        private readonly AppDbContext _context;
        public CompanyService(AppDbContext context) => _context = context;

        public CompanyCreateResponseModel Create(CompanyCreateRequestModel req)
        {
            var res = new CompanyCreateResponseModel();
            try
            {
                _context.TblCompanies.Add(new TblCompany { CompanyName = req.CompanyName, ContactPhone = req.ContactPhone, IsActive = true, IsDeleted = false, CreatedDate = DateTime.Now });
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Created successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public CompanyListResponseModel GetList(CompanyListRequestModel req)
        {
            var res = new CompanyListResponseModel();
            try
            {
                var query = _context.TblCompanies.Where(x => !x.IsDeleted && x.IsActive);
                res.TotalCount = query.Count();
                res.Data = query.Skip((req.PageNo - 1) * req.PageSize).Take(req.PageSize).Select(x => new CompanyDto { OperatorId = x.OperatorId, CompanyName = x.CompanyName, ContactPhone = x.ContactPhone }).ToList();
                res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public CompanyDetailResponseModel GetDetail(CompanyDetailRequestModel req)
        {
            var res = new CompanyDetailResponseModel();
            try
            {
                var data = _context.TblCompanies.FirstOrDefault(x => x.OperatorId == req.OperatorId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                res.Data = new CompanyDto { OperatorId = data.OperatorId, CompanyName = data.CompanyName, ContactPhone = data.ContactPhone }; res.IsSuccess = true; res.Message = "Success";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public CompanyEditResponseModel Update(CompanyEditRequestModel req)
        {
            var res = new CompanyEditResponseModel();
            try
            {
                var data = _context.TblCompanies.FirstOrDefault(x => x.OperatorId == req.OperatorId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.CompanyName = req.CompanyName; data.ContactPhone = req.ContactPhone; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Updated successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }

        public CompanyDeleteResponseModel Delete(CompanyDeleteRequestModel req)
        {
            var res = new CompanyDeleteResponseModel();
            try
            {
                var data = _context.TblCompanies.FirstOrDefault(x => x.OperatorId == req.OperatorId && !x.IsDeleted);
                if (data == null) { res.IsSuccess = false; res.Message = "Not found."; return res; }
                data.IsDeleted = true; data.IsActive = false; data.UpdatedDate = DateTime.Now;
                _context.SaveChanges(); res.IsSuccess = true; res.Message = "Deleted successfully.";
            }
            catch (Exception ex) { res.IsSuccess = false; res.Message = ex.Message; }
            return res;
        }
    }
}

