using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVProductionMain
{
    public long Id { get; set; }

    public string OrgCode { get; set; } = null!;

    public string RcvDocType { get; set; } = null!;

    public decimal? CompleteQty { get; set; }

    public DateOnly BusinessDate { get; set; }

    public DateOnly CompleteDate { get; set; }

    public string Direction { get; set; } = null!;

    public string? Mocode { get; set; }

    public string? RcvLotNo { get; set; }

    public string? Wh { get; set; }
}
