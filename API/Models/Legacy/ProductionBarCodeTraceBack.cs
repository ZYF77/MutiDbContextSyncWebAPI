using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionBarCodeTraceBack
{
    /// <summary>
    /// 自增ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 产品ID
    /// </summary>
    public long HproductId { get; set; }

    /// <summary>
    /// 产品条码
    /// </summary>
    public string HproductBarCode { get; set; } = null!;

    /// <summary>
    /// 物料ID
    /// </summary>
    public long HmaterialId { get; set; }

    /// <summary>
    /// 物料条码
    /// </summary>
    public string HmaterialBarCode { get; set; } = null!;

    /// <summary>
    /// 使用数量
    /// </summary>
    public decimal HmaterialQty { get; set; }

    /// <summary>
    /// 关键件唯一码
    /// </summary>
    public string? HkeyPartsBarCode { get; set; }

    /// <summary>
    /// 时间
    /// </summary>
    public DateTime HdateTime { get; set; }

    /// <summary>
    /// 操作员编码
    /// </summary>
    public string Hmaker { get; set; } = null!;

    /// <summary>
    /// 区域ID
    /// </summary>
    public long HprocessId { get; set; }

    /// <summary>
    /// 生产资源ID
    /// </summary>
    public long HresourceId { get; set; }

    /// <summary>
    /// 产线ID
    /// </summary>
    public long? HworkCenterId { get; set; }
}
