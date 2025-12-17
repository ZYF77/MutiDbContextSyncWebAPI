using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 交货计划表
/// </summary>
public partial class EdiDeliveryPlan
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 单据编码
    /// </summary>
    public string BillCode { get; set; } = null!;

    /// <summary>
    /// 单据类型ID
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 单据日期
    /// </summary>
    public DateOnly BillDate { get; set; }

    public long BillTypeClassifyId { get; set; }

    /// <summary>
    /// 预计到货时间
    /// </summary>
    public DateOnly DeliveryDate { get; set; }

    /// <summary>
    /// 采购部门ID
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// 供应商ID
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 采购人ID
    /// </summary>
    public long EmployeeId { get; set; }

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
    /// 源单主表ID
    /// </summary>
    public long SourceOrderMainId { get; set; }

    /// <summary>
    /// 源单子表ID
    /// </summary>
    public long SourceOrderSubId { get; set; }

    /// <summary>
    /// 交货地点
    /// </summary>
    public long AddressId { get; set; }

    /// <summary>
    /// 包装数量
    /// </summary>
    public decimal PackQuantity { get; set; }
}
