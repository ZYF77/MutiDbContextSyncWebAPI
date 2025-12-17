using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 采购订单子表
/// </summary>
public partial class WmsSaleOrderSub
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
    /// 交货计划数量
    /// </summary>
    public decimal DeliveryPlanQuantity { get; set; }

    /// <summary>
    /// 送货数量
    /// </summary>
    public decimal DeliveryQuantity { get; set; }

    /// <summary>
    /// 接收数量
    /// </summary>
    public decimal ReceivedQuantity { get; set; }

    /// <summary>
    /// 入库数量
    /// </summary>
    public decimal InStorageQuantity { get; set; }

    /// <summary>
    /// 不良数量
    /// </summary>
    public decimal BadQuantity { get; set; }

    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 税率
    /// </summary>
    public decimal TaxRate { get; set; }

    /// <summary>
    /// 金额
    /// </summary>
    public decimal Money { get; set; }

    /// <summary>
    /// ERPId
    /// </summary>
    public long Erpid { get; set; }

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
    /// 包装数量
    /// </summary>
    public decimal PackQuantity { get; set; }

    /// <summary>
    /// 本次交货数量
    /// </summary>
    public decimal ThisQuantity { get; set; }

    public long SourceOrderMainId { get; set; }

    public long SourceOrderSubId { get; set; }

    public string MaterialCode { get; set; } = null!;
}
