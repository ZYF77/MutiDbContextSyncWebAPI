using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsManualMaterialReturnSub
{
    public long Id { get; set; }

    public long MainId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 入库数量
    /// </summary>
    public decimal Rkqty { get; set; }

    /// <summary>
    /// 拒收数量
    /// </summary>
    public decimal RejectedQty { get; set; }

    /// <summary>
    /// 退货补货数量
    /// </summary>
    public decimal ReturnAndReplenishmentQty { get; set; }

    /// <summary>
    /// 退货扣款数量
    /// </summary>
    public decimal RefundDeductionQty { get; set; }

    /// <summary>
    /// 实际数量
    /// </summary>
    public decimal ActualQuantity { get; set; }

    /// <summary>
    /// 接收数量
    /// </summary>
    public long UnitId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 状态
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    public long CreateUserId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 最后更新人
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    public long BillId { get; set; }

    /// <summary>
    /// 源单主表ID
    /// </summary>
    public long PurchaseMainId { get; set; }

    /// <summary>
    /// 源单子表ID
    /// </summary>
    public long PurchaseSubId { get; set; }
}
