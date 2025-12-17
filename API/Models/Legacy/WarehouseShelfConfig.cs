using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 仓库货架配置表，用于管理仓库、货架和出货口的对应关系
/// </summary>
public partial class WarehouseShelfConfig
{
    /// <summary>
    /// 主键ID，自增
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 仓库编码
    /// </summary>
    public string WarehouseCode { get; set; } = null!;

    /// <summary>
    /// 货架号
    /// </summary>
    public string ShelfNumber { get; set; } = null!;

    /// <summary>
    /// 出货口编号
    /// </summary>
    public string? ShippingPort { get; set; }

    /// <summary>
    /// 前后出货标识：1-前出货，0-后出货
    /// </summary>
    public bool? IsFrontShipping { get; set; }

    public string? Remark { get; set; }
}
