using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsU9buckleSub
{
    public long Id { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 供应商ID
    /// </summary>
    public long WareHouseId { get; set; }

    public long MaterialId { get; set; }

    /// <summary>
    /// 客户
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 优先号
    /// </summary>
    public long ErpId { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public int Status { get; set; }

    public string Remark { get; set; } = null!;

    /// <summary>
    /// 创建人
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
