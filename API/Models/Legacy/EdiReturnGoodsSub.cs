using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 退货单子表
/// </summary>
public partial class EdiReturnGoodsSub
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 退货单主表ID
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 退货数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 退货箱数
    /// </summary>
    public decimal BoxsQuantity { get; set; }

    /// <summary>
    /// 接收数量
    /// </summary>
    public decimal ReceiveQuantity { get; set; }

    /// <summary>
    /// 接收箱数
    /// </summary>
    public decimal ReceiveBoxsQuantity { get; set; }

    /// <summary>
    /// 退货原因
    /// </summary>
    public string Reason { get; set; } = null!;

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
}
