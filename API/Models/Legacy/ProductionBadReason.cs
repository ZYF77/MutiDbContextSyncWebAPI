using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionBadReason
{
    public int HinterId { get; set; }

    public string Hbarcode { get; set; } = null!;

    public long HreasonId { get; set; }

    public DateTime HdateTime { get; set; }

    public string Hmaker { get; set; } = null!;

    public long HresourceId { get; set; }

    public long HprocId { get; set; }

    public int Htype { get; set; }
}
