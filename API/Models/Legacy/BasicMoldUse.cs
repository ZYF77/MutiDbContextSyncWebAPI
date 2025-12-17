using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicMoldUse
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// ID
    /// </summary>
    public long PlanId { get; set; }

    /// <summary>
    /// ID
    /// </summary>
    public long ResourceId { get; set; }

    /// <summary>
    /// ID
    /// </summary>
    public long MoldId { get; set; }

    public decimal UpperMoldQty { get; set; }

    public decimal LowerDieQty { get; set; }

    public decimal UseQty { get; set; }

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
