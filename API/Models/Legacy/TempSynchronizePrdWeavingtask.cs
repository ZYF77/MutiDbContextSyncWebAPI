using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempSynchronizePrdWeavingtask
{
    public DateTime? Taskmakedate { get; set; }

    public string Weavingtaskid { get; set; } = null!;

    public string Warpplanid { get; set; } = null!;

    public string Weavingplanid { get; set; } = null!;

    public string? Orderid { get; set; }

    public string? Productid { get; set; }

    public double? Productquantity { get; set; }

    public double? Warpaxislength { get; set; }

    public int? Productrollnum { get; set; }

    public string? Sheetsentflag { get; set; }

    public DateTime? Sheetsentdate { get; set; }

    public DateTime? Planedenddate { get; set; }

    public double? Finishquantity { get; set; }

    public int? Finishrollnum { get; set; }

    public string? Taskendflag { get; set; }

    public DateTime? Taskenddate { get; set; }

    public string? Taskendperson { get; set; }

    public string? Taskremark { get; set; }

    public double? Outweaveprice { get; set; }
}
