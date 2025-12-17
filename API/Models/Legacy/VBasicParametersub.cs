using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VBasicParametersub
{
    public long? Id { get; set; }

    public long? MainId { get; set; }

    public long? ProcId { get; set; }

    public string Parameter { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int? Type { get; set; }

    public decimal? MaxValue { get; set; }

    public decimal? StdValue { get; set; }

    public decimal? MinValue { get; set; }

    public string? Remark { get; set; }

    public string Process { get; set; } = null!;

    public long? MaterialId { get; set; }

    public long? AcquisitionId { get; set; }

    public long? Resourceid { get; set; }

    public string? ParamValue { get; set; }

    public DateTime? HlastUpdateDate { get; set; }

    public long ResourceSubId { get; set; }
}
