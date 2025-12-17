using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VProductionTaskBill
{
    public long Id { get; set; }

    public long HmaterialId { get; set; }

    public string HtaskBillNo { get; set; } = null!;

    public DateTime Hdate { get; set; }

    public int Hstatus { get; set; }

    public string HstatusText { get; set; } = null!;

    public decimal Hqty { get; set; }

    public decimal HreportQty { get; set; }

    public decimal HsubReportQty { get; set; }

    public decimal? SurplusQty { get; set; }

    public string Hremark { get; set; } = null!;

    public DateTime? HcreateDate { get; set; }

    public long? HcreateUserId { get; set; }

    public DateTime? HlastUpdateDate { get; set; }

    public long? HlastUpdateUserId { get; set; }

    public string HmaterialName { get; set; } = null!;

    public string HmaterialNumber { get; set; } = null!;

    public string HmaterialModel { get; set; } = null!;

    public decimal Hminpackage { get; set; }

    public string? HproductBatch { get; set; }

    public long HworkCenterId { get; set; }

    public string Hnumber { get; set; } = null!;

    public string Hname { get; set; } = null!;
}
