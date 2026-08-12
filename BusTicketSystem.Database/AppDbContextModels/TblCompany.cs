using System;
using System.Collections.Generic;

namespace BusTicketSystem.Database.AppDbContextModels;

public partial class TblCompany
{
    public int OperatorId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? ContactPhone { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<TblBu> TblBus { get; set; } = new List<TblBu>();
}
