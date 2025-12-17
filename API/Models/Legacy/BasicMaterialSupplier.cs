using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 物料关联对应供应商
/// </summary>
public partial class BasicMaterialSupplier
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
    /// 供应商ID
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 长
    /// </summary>
    public decimal SizeLength { get; set; }

    /// <summary>
    /// 宽
    /// </summary>
    public decimal SizeWidth { get; set; }

    /// <summary>
    /// 高
    /// </summary>
    public decimal SizeHeight { get; set; }

    /// <summary>
    /// 配送周期
    /// </summary>
    public int DeliveryCycle { get; set; }

    /// <summary>
    /// 包装信息
    /// </summary>
    public string PackInfo { get; set; } = null!;

    /// <summary>
    /// 包装附件
    /// </summary>
    public string PackAppendix { get; set; } = null!;

    /// <summary>
    /// 供应商物料代码
    /// </summary>
    public string SupplierMaterialCode { get; set; } = null!;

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
}
