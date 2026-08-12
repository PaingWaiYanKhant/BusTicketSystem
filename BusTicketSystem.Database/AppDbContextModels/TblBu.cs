using System;
using System.Collections.Generic;

namespace BusTicketSystem.Database.AppDbContextModels;

public partial class TblBu
{
    public int BusId { get; set; }

    public int OperatorId { get; set; }

    public string BusType { get; set; } = null!;

    public string PlateNumber { get; set; } = null!;

    public int TotalSeats { get; set; }

    public string BusName { get; set; } = null!;

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual TblCompany Operator { get; set; } = null!;

    public virtual ICollection<TblSchedule> TblSchedules { get; set; } = new List<TblSchedule>();
}
