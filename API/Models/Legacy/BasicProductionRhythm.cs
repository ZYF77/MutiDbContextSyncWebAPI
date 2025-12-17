using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicProductionRhythm
{
    /// <summary>
    /// 主键
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 工厂
    /// </summary>
    public long EntityId { get; set; }

    /// <summary>
    /// 产线名
    /// </summary>
    public long? LineId { get; set; }

    /// <summary>
    /// 产品料号
    /// </summary>
    public string ProductId { get; set; } = null!;

    /// <summary>
    /// 每小时产出
    /// </summary>
    public decimal HourYield { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>
    /// 创建人员
    /// </summary>
    public string? UserId { get; set; }
}
