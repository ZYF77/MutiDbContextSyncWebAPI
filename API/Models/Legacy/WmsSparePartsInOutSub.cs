using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsSparePartsInOutSub
{
    public long InOutMainId { get; set; }

    public int InOutSubId { get; set; }

    public int HsparePartsId { get; set; }

    public double Hquantity { get; set; }

    public decimal? Hprice { get; set; }

    public decimal? Hmoney { get; set; }

    public int? HwhId { get; set; }

    public long? HmareaId { get; set; }

    public string? Hremark { get; set; }

    public string? SourceBillNo { get; set; }

    public string? SourceBillType { get; set; }

    public string? SourceBillTypeTitle { get; set; }

    public long? SourceBillMainId { get; set; }

    public long? SourceBillSubId { get; set; }
}
