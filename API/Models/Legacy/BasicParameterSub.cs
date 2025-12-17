using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicParameterSub
{
    public long? Id { get; set; }

    public long? MainId { get; set; }

    public long? ProcId { get; set; }

    public long? AcquisitionId { get; set; }

    /// <summary>
    /// 类型（0：数值，1：是否）
    /// </summary>
    public int? Type { get; set; }

    public decimal? MaxValue { get; set; }

    public decimal? StdValue { get; set; }

    public decimal? MinValue { get; set; }

    public string? Remark { get; set; }

    public long? Resourceid { get; set; }
}
