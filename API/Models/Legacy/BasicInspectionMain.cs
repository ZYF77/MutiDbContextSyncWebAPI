using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicInspectionMain
{
    public int HinterId { get; set; }

    public string HbillNo { get; set; } = null!;

    public DateTime HbillDate { get; set; }

    public long HfacilityId { get; set; }

    public string Hmaker { get; set; } = null!;

    public DateTime HmakerDate { get; set; }

    public string? Hremark { get; set; }
}
