using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 物料附加表
/// </summary>
public partial class BasicMaterialAttached
{
    public long Id { get; set; }

    public string Remind { get; set; } = null!;

    public long Marea { get; set; }

    public decimal PackageQty { get; set; }

    public string Ck { get; set; } = null!;

    public decimal MinUnpacking { get; set; }

    public decimal MaxUnpacking { get; set; }

    public string PackType { get; set; } = null!;

    public string SinglePackWeight { get; set; } = null!;

    public string Describe { get; set; } = null!;

    public long ProjectId { get; set; }

    public long MaterialId { get; set; }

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
