using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsCircularPackaging
{
    public long Id { get; set; }

    /// <summary>
    /// 单据编码
    /// </summary>
    public string RecycledPackagingMaterial { get; set; } = null!;

    /// <summary>
    /// 单据名称
    /// </summary>
    public string UnclassifiedStores { get; set; } = null!;

    /// <summary>
    /// 备注
    /// </summary>
    public decimal PackageQuantity { get; set; }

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
