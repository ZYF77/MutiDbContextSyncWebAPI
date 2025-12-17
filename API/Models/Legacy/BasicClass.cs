using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicClass
{
    /// <summary>
    /// 主键Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 班次编码
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 班次名称
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 启用标识
    /// </summary>
    public int? Status { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 上班时间
    /// </summary>
    public TimeOnly? Begintime { get; set; }

    /// <summary>
    /// 下班时间
    /// </summary>
    public TimeOnly? Endtime { get; set; }
}
