using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionApsVersion
{
    /// <summary>
    /// 主键ID
    /// </summary>
    public long Id { get; set; }

    public string Versions { get; set; } = null!;

    /// <summary>
    /// 班次日期
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// 工序ID
    /// </summary>
    public long ProcessId { get; set; }

    /// <summary>
    /// 车间Id
    /// </summary>
    public long DeptId { get; set; }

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

    public int IssueStatus { get; set; }
}
