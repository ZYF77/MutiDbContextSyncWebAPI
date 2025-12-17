using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 原因表
/// </summary>
public partial class BasicReason
{
    /// <summary>
    /// 原因ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 父件ID
    /// </summary>
    public long ParentId { get; set; }

    /// <summary>
    /// 原因编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 原因名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 原因类型ID
    /// </summary>
    public long TypeId { get; set; }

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
