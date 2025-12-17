using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsProcessPlanBillMesWeld
{
    public long HinterId { get; set; }

    public long HresourceId { get; set; }

    public long HweldInformationId { get; set; }

    public DateTime Hdate { get; set; }

    public int Hno { get; set; }

    public decimal Hqty { get; set; }

    public string? Hremark { get; set; }

    public int Hstatus { get; set; }

    public decimal? HreportQty { get; set; }

    public string? Hmaker { get; set; }

    public DateTime? HmakeDate { get; set; }

    public decimal? Hhour { get; set; }

    public long? HplanId { get; set; }
}
