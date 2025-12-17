using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicLineStockSetting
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
    /// 仓库代码
    /// </summary>
    public string Whid { get; set; } = null!;

    public string Type { get; set; } = null!;

    /// <summary>
    /// 料号
    /// </summary>
    public string MaterialId { get; set; } = null!;

    /// <summary>
    /// 最大库存
    /// </summary>
    public decimal MaxQty { get; set; }

    /// <summary>
    /// 最小库存
    /// </summary>
    public decimal MinQty { get; set; }

    public decimal AlterQty { get; set; }
}
