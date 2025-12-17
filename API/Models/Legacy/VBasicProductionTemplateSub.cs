using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VBasicProductionTemplateSub
{
    public long? Id { get; set; }

    public long? MainId { get; set; }

    public long? ProcId { get; set; }

    public string Parameter { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Aremark { get; set; }

    public int? Type { get; set; }

    public decimal? MaxValue { get; set; }

    public decimal? StdValue { get; set; }

    public decimal? MinValue { get; set; }

    public string? Remark { get; set; }

    public string Process { get; set; } = null!;

    public string Result { get; set; } = null!;

    public long? WorkCenterId { get; set; }

    public string? ParamValue { get; set; }

    public DateTime? HlastUpdateDate { get; set; }

    public long? Acquisitionid { get; set; }

    public long? Resourceid { get; set; }

    public long ResourceSubId { get; set; }
}
