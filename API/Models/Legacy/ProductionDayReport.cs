using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionDayReport
{
    /// <summary>
    /// 主键ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 日期
    /// </summary>
    public DateOnly Hdate { get; set; }

    /// <summary>
    /// 班次ID
    /// </summary>
    public int HclassSubId { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public int Hstasus { get; set; }

    /// <summary>
    /// 开班时间
    /// </summary>
    public DateTime HdateTimeS { get; set; }

    /// <summary>
    /// 开班人员
    /// </summary>
    public string HmakerS { get; set; } = null!;

    /// <summary>
    /// 结班时间
    /// </summary>
    public DateTime? HdateTimeE { get; set; }

    /// <summary>
    /// 结班人员
    /// </summary>
    public string? HmakerE { get; set; }

    public long? HresourceId { get; set; }
}
