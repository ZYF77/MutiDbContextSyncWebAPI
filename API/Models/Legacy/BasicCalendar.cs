using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicCalendar
{
    public long Id { get; set; }

    /// <summary>
    /// 部门id
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// 日期
    /// </summary>
    public DateOnly SignDate { get; set; }

    /// <summary>
    /// 0:工作日1:休息日
    /// </summary>
    public int SignType { get; set; }

    /// <summary>
    /// 启用标识
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 创建人
    /// </summary>
    public long CreateUserId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 最后修改人
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }
}
