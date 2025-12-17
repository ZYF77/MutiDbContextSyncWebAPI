using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 原因类型表
/// </summary>
public partial class BasicReasonType
{
    /// <summary>
    /// 原因类型ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 原因类型编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 原因类型名称
    /// </summary>
    public string Name { get; set; } = null!;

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
    /// 创建日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 最后修改人ID
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改日期
    /// </summary>
    public DateTime LastUpdateDate { get; set; }
}
