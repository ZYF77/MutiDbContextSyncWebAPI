using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 条码信息表
/// </summary>
public partial class WmsBarcodeInfo
{
    public long Id { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string BarCode { get; set; } = null!;

    /// <summary>
    /// 供应商ID
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 客户
    /// </summary>
    public long CustomerId { get; set; }

    /// <summary>
    /// 产线
    /// </summary>
    public long WorkCenterId { get; set; }

    /// <summary>
    /// 优先号
    /// </summary>
    public int Level { get; set; }

    /// <summary>
    /// 打印模板
    /// </summary>
    public string Template { get; set; } = null!;

    /// <summary>
    /// 单据ID
    /// </summary>
    public long BillId { get; set; }

    /// <summary>
    /// 单据明细Id
    /// </summary>
    public long BillSubId { get; set; }

    /// <summary>
    /// 单据类型
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 物料Id
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 包装量
    /// </summary>
    public decimal MinPackage { get; set; }

    /// <summary>
    /// 批次
    /// </summary>
    public string BatchNum { get; set; } = null!;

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
    /// 最后修改人ID
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    public string Stage { get; set; } = null!;

    /// <summary>
    /// 物料Id
    /// </summary>
    public string MaterialCodeBind { get; set; } = null!;

    /// <summary>
    /// 条码
    /// </summary>
    public string BarCodeBind { get; set; } = null!;

    /// <summary>
    /// 数量
    /// </summary>
    public decimal QuantityBind { get; set; }

    public DateTime ValidityDate { get; set; }

    /// <summary>
    /// 装箱标签
    /// </summary>
    public int Qcstatus { get; set; }

    public string TpbarCode { get; set; } = null!;

    public int Flag { get; set; }

    public string PackingBarCode { get; set; } = null!;

    /// <summary>
    /// 条码打印数量
    /// </summary>
    public decimal QrbarCodeQty { get; set; }

    /// <summary>
    /// 缸号
    /// </summary>
    public string LotNumber { get; set; } = null!;
}
