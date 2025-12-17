using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionBarCodeBzmain
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 箱贴条码
    /// </summary>
    public string HbarCodeCp { get; set; } = null!;

    /// <summary>
    /// 产品物料ID
    /// </summary>
    public long HitemId { get; set; }

    /// <summary>
    /// 产品物料编码
    /// </summary>
    public string Hnumber { get; set; } = null!;

    /// <summary>
    /// 最小包装
    /// </summary>
    public decimal Hminpackage { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Hquantity { get; set; }

    /// <summary>
    /// 装箱状态
    /// </summary>
    public int Hstatus { get; set; }

    /// <summary>
    /// 工作中心
    /// </summary>
    public long HworkCenterId { get; set; }

    public string? HpackageKey { get; set; }

    public string? HproductBatch { get; set; }
}
