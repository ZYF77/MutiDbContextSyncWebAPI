using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VBasicChallengeSub
{
    public long Id { get; set; }

    public long MainId { get; set; }

    public long Acquisitionid { get; set; }

    public string Parameter { get; set; } = null!;

    public string Qcode { get; set; } = null!;

    public string Qhqcname { get; set; } = null!;

    public int Type { get; set; }

    public decimal? MaxValue { get; set; }

    public decimal? StdValue { get; set; }

    public decimal? MinValue { get; set; }

    public string Remark { get; set; } = null!;

    public string? ParamValue { get; set; }

    public DateTime? HlastUpdateDate { get; set; }

    public string Process { get; set; } = null!;

    public long? Resourceid { get; set; }

    public string ResourceCode { get; set; } = null!;

    public string ResourceName { get; set; } = null!;

    public long ResourceSubId { get; set; }
}
