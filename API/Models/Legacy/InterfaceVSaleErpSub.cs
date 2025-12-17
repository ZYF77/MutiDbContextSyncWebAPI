using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVSaleErpSub
{
    public long Id { get; set; }

    public string SrcDocType { get; set; } = null!;

    public string? SrcDocNo { get; set; }

    public int? SrcDocLineNo { get; set; }

    public string? Wh { get; set; }

    public string LotCode { get; set; } = null!;

    public string SOisConsign { get; set; } = null!;

    public decimal? CurShipQty1 { get; set; }

    public string CurShipQty2 { get; set; } = null!;

    public string? ItemCode { get; set; }

    public string? ItemVersion { get; set; }

    public string? SAsn2 { get; set; }

    public string? CustomerPono { get; set; }

    public string? Stage { get; set; }

    public string? Project { get; set; }
}
