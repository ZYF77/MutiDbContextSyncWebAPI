using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 送货单子表
/// </summary>
public partial class EdiDeliverGoodsSub
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 送货单主表ID
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 交货数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 交货箱数
    /// </summary>
    public decimal BoxsQuantity { get; set; }

    /// <summary>
    /// 到货数量
    /// </summary>
    public decimal ArrivalQuantity { get; set; }

    /// <summary>
    /// 到货箱数
    /// </summary>
    public decimal ArrivalBoxsQuantity { get; set; }

    /// <summary>
    /// 项目
    /// </summary>
    public string Project { get; set; } = null!;

    /// <summary>
    /// 阶段
    /// </summary>
    public string Stage { get; set; } = null!;

    /// <summary>
    /// 是否首次交付,0否,1是
    /// </summary>
    public int FirstFlag { get; set; }

    /// <summary>
    /// 包装方式
    /// </summary>
    public string PackInfo { get; set; } = null!;

    /// <summary>
    /// 源单主表ID
    /// </summary>
    public long SourceOrderId { get; set; }

    /// <summary>
    /// 采购订单主表ID
    /// </summary>
    public long PurchaseOrderMainId { get; set; }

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

    /// <summary>
    /// 交货计划数量
    /// </summary>
    public decimal DeliveryPlanQuantity { get; set; }

    public decimal PackQuantity { get; set; }

    /// <summary>
    /// ERPid
    /// </summary>
    public long Erpid { get; set; }

    /// <summary>
    /// ERPsubid
    /// </summary>
    public long Erpsubid { get; set; }

    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 金额
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// 批次
    /// </summary>
    public string BatchNum { get; set; } = null!;

    /// <summary>
    /// 仓库
    /// </summary>
    public long WareHouseId { get; set; }

    /// <summary>
    /// 采购订单号
    /// </summary>
    public string FfbillNo { get; set; } = null!;

    /// <summary>
    /// 缸号
    /// </summary>
    public string LotNumber { get; set; } = null!;
}
