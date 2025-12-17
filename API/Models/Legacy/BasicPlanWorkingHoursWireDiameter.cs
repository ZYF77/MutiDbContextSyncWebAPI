using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicPlanWorkingHoursWireDiameter
{
    public long Id { get; set; }

    public long MainId { get; set; }

    /// <summary>
    /// 线径范围
    /// </summary>
    public decimal LineDiameterRangeMax { get; set; }

    /// <summary>
    /// 线径范围
    /// </summary>
    public decimal LineDiameterRangeMin { get; set; }

    /// <summary>
    /// 工时
    /// </summary>
    public decimal WorkingHours { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
