using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicPlanWorkingHoursLineLength
{
    public long Id { get; set; }

    public long MainId { get; set; }

    /// <summary>
    /// 根数
    /// </summary>
    public decimal LineLengthMax { get; set; }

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

    /// <summary>
    /// 根数
    /// </summary>
    public decimal LineLengthMin { get; set; }
}
