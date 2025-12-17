using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicSupplierForwarderSub
{
    public long Id { get; set; }

    public long MainId { get; set; }

    /// <summary>
    /// 货代供应商ID
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 比例
    /// </summary>
    public int Scale { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    public long CreateUserId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 最后更新人
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    public string Remark { get; set; } = null!;
}
