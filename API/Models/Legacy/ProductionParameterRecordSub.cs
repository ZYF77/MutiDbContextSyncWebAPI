using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionParameterRecordSub
{
    public long? Id { get; set; }

    public long? MainId { get; set; }

    public long? ProcId { get; set; }

    /// <summary>
    /// 类型（0：数值，1：是否）
    /// </summary>
    public int? Type { get; set; }

    public decimal? MaxValue { get; set; }

    public decimal? StdValue { get; set; }

    public decimal? MinValue { get; set; }

    public decimal? ActualValue { get; set; }

    /// <summary>
    /// 是否合格（0：合格，1：不合格）
    /// </summary>
    public int? Result { get; set; }

    public string? Remark { get; set; }

    public long? AcquisitionId { get; set; }

    public long? Resourceid { get; set; }
}
