using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionResourceMaterial
{
    /// <summary>
    /// 主键ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 生产资源ID
    /// </summary>
    public long HresourceId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long HmaterialId { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string Hbarcode { get; set; } = null!;

    /// <summary>
    /// 人员编码
    /// </summary>
    public string HmakerNumber { get; set; } = null!;

    /// <summary>
    /// 人员日期
    /// </summary>
    public DateTime HmakerDate { get; set; }

    public string? HkeyPartsBarcode { get; set; }
}
