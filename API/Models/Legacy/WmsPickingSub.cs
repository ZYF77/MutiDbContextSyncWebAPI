using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsPickingSub
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    public long MainId { get; set; }

    public int Line { get; set; }

    public long MaterialId { get; set; }

    public long UnitId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Station { get; set; } = null!;

    public long SubWareHouseId { get; set; }

    public decimal Quantity { get; set; }

    public decimal ActualQuantity { get; set; }

    /// <summary>
    /// 用料清单主表ID
    /// </summary>
    public long ProductionPpbomMainId { get; set; }

    /// <summary>
    /// 用料清单子表ID
    /// </summary>
    public long ProductionPpbomSubId { get; set; }

    /// <summary>
    /// 生产入库单主表ID
    /// </summary>
    public long ProductionMainId { get; set; }

    /// <summary>
    /// 生产入库单子表ID
    /// </summary>
    public long ProductionSubId { get; set; }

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
    /// 缸号
    /// </summary>
    public string LotNumber { get; set; } = null!;
}
