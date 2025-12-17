using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionParameterSub
{
    public long? Id { get; set; }

    public long? MainId { get; set; }

    public long? ProcId { get; set; }

    public int? Type { get; set; }

    public decimal? MaxValue { get; set; }

    public decimal? StdValue { get; set; }

    public decimal? MinValue { get; set; }

    public string? Remark { get; set; }

    public decimal? ActualValue { get; set; }

    public long? AcquisitionId { get; set; }

    public long? Resourceid { get; set; }
}
