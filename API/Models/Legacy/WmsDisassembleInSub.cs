using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsDisassembleInSub
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    public long MainId { get; set; }

    public long SubMaterialId { get; set; }

    public long WareHouseId { get; set; }

    public decimal SubQuantity { get; set; }

    public int StorageType { get; set; }

    public int OutputType { get; set; }

    public decimal Ngquantity { get; set; }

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

    public long SubId { get; set; }

    public string Stage { get; set; } = null!;
}
