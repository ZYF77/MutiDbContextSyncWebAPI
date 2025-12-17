using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class QcInspectionSheetSub
{
    public long Id { get; set; }

    /// <summary>
    /// 检验单ID
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 检验项目
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 检验类型
    /// </summary>
    public int Type { get; set; }

    /// <summary>
    /// 最大值
    /// </summary>
    public decimal MaxValue { get; set; }

    /// <summary>
    /// 最小值
    /// </summary>
    public decimal MinValue { get; set; }

    /// <summary>
    /// 标准值
    /// </summary>
    public decimal StdValue { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 状态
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
    /// 最后更新人ID
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }
}
