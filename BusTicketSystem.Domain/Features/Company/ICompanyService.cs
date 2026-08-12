using BusTicketSystem.Domain.Models.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusTicketSystem.Domain.Features.Company
{
    public interface ICompanyService
    {
        CompanyCreateResponseModel Create(CompanyCreateRequestModel request);
        CompanyListResponseModel GetList(CompanyListRequestModel request);
        CompanyDetailResponseModel GetDetail(CompanyDetailRequestModel request);
        CompanyEditResponseModel Update(CompanyEditRequestModel request);
        CompanyDeleteResponseModel Delete(CompanyDeleteRequestModel request);
    }
}
