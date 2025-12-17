using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VProductionBarcodePack
{
    public long Id { get; set; }

    public long HbillId { get; set; }

    public string Hbarcode { get; set; } = null!;

    public long HmaterialId { get; set; }

    public string Hnumber { get; set; } = null!;

    public string Hname { get; set; } = null!;

    public string Hmodel { get; set; } = null!;

    public int Hstatus { get; set; }

    public int HbillType { get; set; }

    public decimal Hqty { get; set; }

    public DateTime HdateTime { get; set; }

    public string? HtagNumber { get; set; }

    public string? HproductBatch { get; set; }

    public string? HcustomerBarcode { get; set; }

    public long HprocId { get; set; }

    public string ProcCode { get; set; } = null!;

    public string ProcName { get; set; } = null!;
}
