using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVPurchaseOrderMain
{
    public long Id { get; set; }

    public string OrgCode { get; set; } = null!;

    public string RcvDocType { get; set; } = null!;

    public string SrcDocType { get; set; } = null!;

    public string IsInitEvaluation { get; set; } = null!;

    public DateOnly BusinessDate { get; set; }

    public DateOnly ArriveDate { get; set; }

    public string? Supplier { get; set; }
}
