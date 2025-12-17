using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVPurchaseOrderSub
{
    public long Id { get; set; }

    public string? SrcDocNo { get; set; }

    public string SrcDocType { get; set; } = null!;

    public int? SrcDocLineNo { get; set; }

    public int? SrcDocSubLineNo { get; set; }

    public string SrcDocVer { get; set; } = null!;

    public string? ItemCode { get; set; }

    public string? ItemVersion { get; set; }

    public decimal PlanQtyTu { get; set; }

    public decimal ArriveQtyTu { get; set; }

    public decimal RcvQtyTu { get; set; }

    public decimal EyeballingQtyTu { get; set; }
}
