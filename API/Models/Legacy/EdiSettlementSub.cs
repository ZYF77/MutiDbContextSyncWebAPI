using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 结算表子表
/// </summary>
public partial class EdiSettlementSub
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 结算表主表ID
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
    /// 单价
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 税率
    /// </summary>
    public decimal TaxRate { get; set; }

    /// <summary>
    /// ASN号
    /// </summary>
    public string Asncode { get; set; } = null!;

    /// <summary>
    /// 采购订单子表ID
    /// </summary>
    public long PurchaseOrderSubId { get; set; }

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

    public long DeliverGoodsSubId { get; set; }

    /// <summary>
    /// 附件
    /// </summary>
    public string PackAppendix { get; set; } = null!;

    /// <summary>
    /// 快递单号
    /// </summary>
    public string DeliveryNo { get; set; } = null!;

    /// <summary>
    /// 发票号
    /// </summary>
    public string InvoiceNo { get; set; } = null!;
}
