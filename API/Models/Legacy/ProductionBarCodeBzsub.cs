using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionBarCodeBzsub
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 箱贴条码
    /// </summary>
    public string HbarcodeCp { get; set; } = null!;

    /// <summary>
    /// 产品条码
    /// </summary>
    public string Hbarcode { get; set; } = null!;

    /// <summary>
    /// 产品物料ID
    /// </summary>
    public long HitemId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Hquantity { get; set; }

    /// <summary>
    /// 生产资源ID
    /// </summary>
    public long? HresourceId { get; set; }

    /// <summary>
    /// 操作员
    /// </summary>
    public string? Hmaker { get; set; }

    /// <summary>
    /// 扫入时间
    /// </summary>
    public DateTime? Hdatetime { get; set; }

    /// <summary>
    /// 计划ID
    /// </summary>
    public long? HplanId { get; set; }
}
