using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicMaterialWareHouseInventory
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public string MaterialCode { get; set; } = null!;

    /// <summary>
    /// 仓库ID
    /// </summary>
    public long WareHouseId { get; set; }

    /// <summary>
    /// 最大库存
    /// </summary>
    public decimal MaximumInventory { get; set; }

    /// <summary>
    /// 最下库存
    /// </summary>
    public decimal MinimumInventory { get; set; }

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
