using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class GyVResource
{
    public string? HprocNumber { get; set; }

    public string? HprocName { get; set; }

    public string? HdeptNumber { get; set; }

    public string? HdeptName { get; set; }

    public string? HworkCenterNumber { get; set; }

    public string? HworkCenterName { get; set; }

    public long HinterId { get; set; }

    public string Hnumber { get; set; } = null!;

    public string Hname { get; set; } = null!;

    public long WorkCenterId { get; set; }

    public string Hremark { get; set; } = null!;

    public int Hstopflag { get; set; }

    public decimal HworkTimes { get; set; }

    public string Hoperator { get; set; } = null!;

    public string KomaxPara { get; set; } = null!;

    public int HconfirmStock { get; set; }

    public decimal Hproportion { get; set; }

    public string Hexplain { get; set; } = null!;

    public long HpositionId { get; set; }

    public long HarpositionId { get; set; }

    public int Htype { get; set; }

    public long? ResourceId { get; set; }

    public int? Status { get; set; }

    public long? HdxId { get; set; }

    public string? HdxNumber { get; set; }

    public string? HdxName { get; set; }

    public long? HdzLid { get; set; }

    public string? HdzLnumber { get; set; }

    public string? HdzLname { get; set; }

    public long? HdzRid { get; set; }

    public string? HdzRnumber { get; set; }

    public string? HdzRname { get; set; }

    public long? HmfsLid { get; set; }

    public string? HmfsLnumber { get; set; }

    public string? HmfsLname { get; set; }

    public long? HmfsRid { get; set; }

    public string? HmfsRnumber { get; set; }

    public string? HmfsRname { get; set; }

    public long? HmjLid { get; set; }

    public string? HmjLnumber { get; set; }

    public long? HmjRid { get; set; }

    public string? HmjRnumber { get; set; }

    public string? HcurDxBarcode { get; set; }

    public string? HcurDzLBarcode { get; set; }

    public string? HcurDzRBarcode { get; set; }

    public string? HcurMfsLBarcode { get; set; }

    public string? HcurMfsRBarcode { get; set; }

    public string? HcurMjLBarcode { get; set; }

    public string? HcurMjRBarcode { get; set; }

    public DateTime? HlastupdatetimeDx { get; set; }

    public DateTime? HlastupdatetimeDz1 { get; set; }

    public DateTime? HlastupdatetimeDz2 { get; set; }

    public DateTime? HlastupdatetimeMfs1 { get; set; }

    public DateTime? HlastupdatetimeMfs2 { get; set; }

    public int? HlastupdateqtyDx { get; set; }

    public int? HlastupdateqtyDz1 { get; set; }

    public int? HlastupdateqtyDz2 { get; set; }

    public int? HlastupdateqtyMfs1 { get; set; }

    public int? HlastupdateqtyMfs2 { get; set; }

    public int? HlastUpdateQtyMould1 { get; set; }

    public int? HlastUpdateQtyMould2 { get; set; }

    public DateTime? HlastUpdateTimeMould1 { get; set; }

    public DateTime? HlastUpdateTimeMould2 { get; set; }
}
