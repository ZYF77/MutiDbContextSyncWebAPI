using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 物料关联打印模板
/// </summary>
public partial class BasicMaterialPrintTemplate
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 优先号
    /// </summary>
    public int Level { get; set; }

    /// <summary>
    /// 打印模板
    /// </summary>
    public string Template { get; set; } = null!;

    /// <summary>
    /// 单位ID
    /// </summary>
    public long UnitId { get; set; }

    /// <summary>
    /// 标准数量
    /// </summary>
    public decimal MinPackage { get; set; }

    /// <summary>
    /// 停用标记(0启用,1停用)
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

    public long BarcodeRuleId { get; set; }

    /// <summary>
    /// 说明
    /// </summary>
    public string Explain { get; set; } = null!;

    public int StockUpFlag { get; set; }
}
