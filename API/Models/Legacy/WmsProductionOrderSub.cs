using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsProductionOrderSub
{
    public long Id { get; set; }

    /// <summary>
    /// 主表ID
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 行号
    /// </summary>
    public int Line { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 已领数量
    /// </summary>
    public decimal CollectingQuantity { get; set; }

    /// <summary>
    /// 到货数量
    /// </summary>
    public decimal ArrivalQuantity { get; set; }

    public decimal PackQuantity { get; set; }

    /// <summary>
    /// ERPID
    /// </summary>
    public long Erpid { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 状态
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
    /// 最后更新人ID
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后更新日期
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    /// <summary>
    /// 勾选状态
    /// </summary>
    public int CheckStatus { get; set; }
}
