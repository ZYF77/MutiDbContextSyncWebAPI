using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicBarcodeInformation
{
    public long Id { get; set; }

    /// <summary>
    /// 工厂
    /// </summary>
    public long EntityId { get; set; }

    /// <summary>
    /// 条码编号
    /// </summary>
    public string Barcode { get; set; } = null!;

    /// <summary>
    /// 条码类型
    /// </summary>
    public string BarcodeType { get; set; } = null!;

    /// <summary>
    /// 单位
    /// </summary>
    public string Unit { get; set; } = null!;

    /// <summary>
    /// 条码批次
    /// </summary>
    public string Batch { get; set; } = null!;

    /// <summary>
    /// 库位标签(仓库号,仓储类型,仓位三个字段在接口中作为一个字段，值拼接在一起显示)
    /// </summary>
    public string WhLabel { get; set; } = null!;

    /// <summary>
    /// 是否寄售(X是寄售，空是非寄售)
    /// </summary>
    public string Flag { get; set; } = null!;

    /// <summary>
    /// 条码状态(G 状态条码允许退料，退料完成之后状态变成H；H状态允许发料，下架，移库等业务操作；其他状态不允许货物移动)
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// 条码数量
    /// </summary>
    public string Quantity { get; set; } = null!;
}
