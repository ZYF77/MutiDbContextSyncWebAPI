using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicMaterialSupplierSub
{
    public long Id { get; set; }

    /// <summary>
    /// 主表ID
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 层级
    /// </summary>
    public int Level { get; set; }

    /// <summary>
    /// 标签类型
    /// </summary>
    public string Template { get; set; } = null!;

    /// <summary>
    /// 单位
    /// </summary>
    public long UnitId { get; set; }

    /// <summary>
    /// 条码规则
    /// </summary>
    public long BarcodeRuleId { get; set; }

    /// <summary>
    /// 最小包装
    /// </summary>
    public decimal MinPackage { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 状态
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    public long CreateUserId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 最后更新人
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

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
    /// 包装方式
    /// </summary>
    public string PackInfo { get; set; } = null!;

    /// <summary>
    /// 说明
    /// </summary>
    public string Explain { get; set; } = null!;

    public int StockUpFlag { get; set; }

    /// <summary>
    /// 箱重
    /// </summary>
    public decimal BoxWeight { get; set; }

    /// <summary>
    /// 拖重
    /// </summary>
    public decimal SupportWeight { get; set; }
}
