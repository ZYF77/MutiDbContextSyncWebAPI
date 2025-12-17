using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScQchistoryZz
{
    public long HinterId { get; set; }

    public string Hbarcode { get; set; } = null!;

    public long HbillId { get; set; }

    public long HresourceId { get; set; }

    public long HpositionId { get; set; }

    public long HtestHistoryId { get; set; }

    public long HreasonId { get; set; }

    public string HreasonRemark { get; set; } = null!;

    public string Hremark { get; set; } = null!;

    public DateTime HdateTime { get; set; }

    public int Hstatus { get; set; }

    public string Hmaker { get; set; } = null!;

    public string Hmakers { get; set; } = null!;

    public int Hqcstatus { get; set; }

    public int HreWorkStatus { get; set; }

    public string HreWorkMaker { get; set; } = null!;

    public DateTime HreWorkDate { get; set; }
}
