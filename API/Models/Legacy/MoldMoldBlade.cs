using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class MoldMoldBlade
{
    public long Id { get; set; }

    public long MainId { get; set; }

    public string BladeCode { get; set; } = null!;

    public string LifeValue { get; set; } = null!;

    public string LifeLevel { get; set; } = null!;

    public int UsageFrequency { get; set; }

    public int MaintenanceValue { get; set; }

    public DateTime LastMaintenanceDate { get; set; }

    public int Type { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
