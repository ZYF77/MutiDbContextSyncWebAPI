using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsSparePartsInOutMain
{
    public long InOutMainId { get; set; }

    public string BillCode { get; set; } = null!;

    public string BillNum { get; set; } = null!;

    public DateOnly BillDate { get; set; }

    public string? HreasontypeId { get; set; }

    public DateTime? HreasontypeDate { get; set; }

    public long? HfacilityId { get; set; }

    public string Maker { get; set; } = null!;

    public string? Hremark { get; set; }

    public string? Checker { get; set; }

    public DateOnly? CheckDate { get; set; }

    public string? CloseMan { get; set; }

    public DateOnly? CloseDate { get; set; }

    public int? Hstate { get; set; }

    public bool? Hcheck1 { get; set; }

    public bool? Hcheck2 { get; set; }

    public bool? Hcheck3 { get; set; }

    public bool? Hcheck4 { get; set; }

    public bool? Hcheck5 { get; set; }

    public bool? Hcheck6 { get; set; }

    public bool? Hcheck7 { get; set; }

    public bool? Hcheck8 { get; set; }

    public bool? Hcheck9 { get; set; }

    public bool? Hcheck10 { get; set; }

    public bool? Hcheck11 { get; set; }

    public bool? Hcheck12 { get; set; }

    public bool? Hcheck13 { get; set; }

    public bool? Hcheck14 { get; set; }

    public bool? Hcheck15 { get; set; }

    public bool? Hcheck16 { get; set; }

    public bool? Hcheck17 { get; set; }

    public bool? HtestRun { get; set; }

    public bool? Hinspection { get; set; }

    public string? Hsupplier { get; set; }

    public string? Hcollect { get; set; }

    public DateTime? HcollectDate { get; set; }

    public string? HthePart { get; set; }

    public DateTime? HthePartDate { get; set; }

    public string? Hoperation { get; set; }

    public DateTime? HoperationDate { get; set; }

    public string? HqualityInspection { get; set; }

    public DateTime? HqualityInspectionDate { get; set; }

    public string? Hopinion { get; set; }

    public bool? Hcheck18 { get; set; }

    public bool? Hcheck19 { get; set; }

    public bool? Hcheck20 { get; set; }

    public bool? Hcheck21 { get; set; }

    public bool? Hcheck22 { get; set; }

    public bool? Hcheck23 { get; set; }

    public bool? Hcheck24 { get; set; }

    public bool? Hcheck25 { get; set; }

    public bool? Hcheck26 { get; set; }

    public bool? Hcheck27 { get; set; }

    public bool? Hcheck28 { get; set; }

    public bool? Hcheck29 { get; set; }

    public bool? Hcheck30 { get; set; }

    public bool? Hcheck31 { get; set; }

    public long? HpositionId { get; set; }

    public string? Hdz { get; set; }

    public double? Hjs { get; set; }

    public string? Hmjke { get; set; }

    public long? Hmjid { get; set; }

    public string? HmaintenanceResults { get; set; }

    public string? HtheReasonThat { get; set; }

    public string? HotherArea { get; set; }

    public string? Harea { get; set; }

    public string? HotherType { get; set; }

    public string? Htype { get; set; }

    public string? Hrecipients { get; set; }

    public string? Hoperator { get; set; }

    public int? HnumberOf { get; set; }

    public string? HimpactDate { get; set; }

    public int HinterId { get; set; }

    public int? HsystemTest { get; set; }
}
