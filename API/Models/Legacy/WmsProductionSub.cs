using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 采购订单子表
/// </summary>
public partial class WmsProductionSub
{
    /// <summary>
    /// Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 采购订单主表ID
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 单据状态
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
    /// 批次
    /// </summary>
    public string BatchNum { get; set; } = null!;

    /// <summary>
    /// 生产订单ID
    /// </summary>
    public long SourceOrderId { get; set; }

    /// <summary>
    /// 生产订单子表ID
    /// </summary>
    public long SourceOrderSubId { get; set; }
}
