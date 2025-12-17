using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicDayReport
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
}
