using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsDisassembleSubActual
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    public long MainId { get; set; }

    public int Line { get; set; }

    public long ActualMaterialId { get; set; }

    public long ActualUnitId { get; set; }

    public decimal Quantity { get; set; }

    public decimal ActualQuantity { get; set; }

    public long WareHouseId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime ActualDate { get; set; }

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

    /// <summary>
    /// 备注
    /// </summary>
    public string Stage { get; set; } = null!;
}
