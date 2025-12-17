using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class QcInspection
{
    public long Id { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 供应商ID
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 收货数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 合格数量
    /// </summary>
    public decimal Okquantity { get; set; }

    /// <summary>
    /// 不合格数量
    /// </summary>
    public decimal Ngquantity { get; set; }

    /// <summary>
    /// 采购订单主表ID
    /// </summary>
    public long PurchaseOrderMainId { get; set; }

    /// <summary>
    /// 采购订单子表ID
    /// </summary>
    public long PurchaseOrderSubId { get; set; }

    /// <summary>
    /// 送货单主表ID
    /// </summary>
    public long DeliverGoodsMainId { get; set; }

    /// <summary>
    /// 送货单子表ID
    /// </summary>
    public long DeliverGoodsSubId { get; set; }

    /// <summary>
    /// 日期
    /// </summary>
    public DateTime Qcdate { get; set; }

    /// <summary>
    /// 是否检验类型
    /// </summary>
    public int Tpye { get; set; }

    /// <summary>
    /// 检验状态
    /// </summary>
    public int Qcstatus { get; set; }

    /// <summary>
    /// 状态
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
    /// 最后更新人ID
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    public long BillTypeId { get; set; }

    public long WareHouseId { get; set; }
}
