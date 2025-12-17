using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicPlanWorkingHoursNumber
{
    public long Id { get; set; }

    public long MainId { get; set; }

    public long ProcessSubId { get; set; }

    public int NumberOfRoots { get; set; }

    public decimal WorkingHours { get; set; }

    public decimal PiercingTime { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
