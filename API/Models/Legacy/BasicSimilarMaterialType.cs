using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicSimilarMaterialType
{
    /// <summary>
    /// 主键
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 工厂
    /// </summary>
    public long EntityId { get; set; }

    /// <summary>
    /// 物料类型
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// 物料类型编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 种类限制数
    /// </summary>
    public int TypeQty { get; set; }
}
