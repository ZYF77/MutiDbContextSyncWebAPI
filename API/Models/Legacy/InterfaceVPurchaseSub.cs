using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVPurchaseSub
{
    public long Subid { get; set; }

    public long Id { get; set; }

    public string? SrcDocNo { get; set; }

    public int? SrcDocLineNo { get; set; }

    public DateOnly? BusinessDate { get; set; }

    public DateOnly? ArriveDate { get; set; }

    public string? Wh { get; set; }

    public string WhMan { get; set; } = null!;

    public decimal TransQty { get; set; }

    public int? Iqcflag { get; set; }

    public DateTime MCheckedTime { get; set; }

    public decimal MDeliveryQcqtyTu { get; set; }

    public string? MQCbillNo { get; set; }

    public string MQCconclusion { get; set; } = null!;

    public string MQClotCode { get; set; } = null!;

    public decimal? MQCqtyTu { get; set; }

    public int MRtnDeductQtyTu { get; set; }

    public int MRtnFillQtyTu { get; set; }
}
