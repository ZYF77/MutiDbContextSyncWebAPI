using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 预测计划表
/// </summary>
public partial class EdiForecastSchedule
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 单号
    /// </summary>
    public string BillCode { get; set; } = null!;

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 项目号
    /// </summary>
    public string Project { get; set; } = null!;

    /// <summary>
    /// 预测日期
    /// </summary>
    public DateOnly ForecastDate { get; set; }

    /// <summary>
    /// 预测数量
    /// </summary>
    public decimal ForecastQuantity { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 停用标记(0启用,1停用)
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 创建人ID
    /// </summary>
    public long CreateUserId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 最后修改人ID
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }
}
