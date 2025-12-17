using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionBarcodeInfo
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string Hbarcode { get; set; } = null!;

    /// <summary>
    /// 状态
    /// </summary>
    public int Hstatus { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long HmaterialId { get; set; }

    /// <summary>
    /// 计划ID
    /// </summary>
    public long HbillId { get; set; }

    /// <summary>
    /// 单号类型
    /// </summary>
    public int HbillType { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Hqty { get; set; }

    /// <summary>
    /// 日期
    /// </summary>
    public DateTime HdateTime { get; set; }

    /// <summary>
    /// 标签号
    /// </summary>
    public string? HtagNumber { get; set; }

    public string? HproductBatch { get; set; }

    public string? HcustomerBarcode { get; set; }

    public long? TeamRecordMainId { get; set; }

    public int? HbarcodeStatus { get; set; }
}
