using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// BOM信息
/// </summary>
public partial class TechnologyBom
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 父级ID
    /// </summary>
    public long ParentMaterialId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 损耗
    /// </summary>
    public decimal LossQuantity { get; set; }

    /// <summary>
    /// 生效时间
    /// </summary>
    public DateOnly ActiveDate { get; set; }

    /// <summary>
    /// 失效时间
    /// </summary>
    public DateOnly LossDate { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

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

    public string ParentBomVersion { get; set; } = null!;

    public string BomVersion { get; set; } = null!;

    /// <summary>
    /// 阶段
    /// </summary>
    public string Stage { get; set; } = null!;

    public string Line { get; set; } = null!;

    public int Type { get; set; }
}
