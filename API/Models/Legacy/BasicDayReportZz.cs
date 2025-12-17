using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicDayReportZz
{
    public int HinterId { get; set; }

    public DateTime Hdate { get; set; }

    public int HclassMainId { get; set; }

    public int HclassSubId { get; set; }

    public long HresourceId { get; set; }

    public int Hstatus { get; set; }

    public DateTime HdateTime { get; set; }

    public string Hmaker { get; set; } = null!;

    public int Hstaffs { get; set; }

    public int HstaffsAc { get; set; }

    public int? Hgroup { get; set; }

    public int? Hsupport { get; set; }

    public int? Hnew { get; set; }

    public int? Hovertime { get; set; }

    public decimal? Hovertimedate { get; set; }

    public int? HsupportOvertime { get; set; }

    public decimal? HsupportOvertimeDate { get; set; }

    public string? HsupportSource { get; set; }

    public int? HqualifiedRecord { get; set; }

    public int? HbadRecord { get; set; }
}
