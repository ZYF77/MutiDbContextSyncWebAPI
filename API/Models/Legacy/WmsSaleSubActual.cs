using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsSaleSubActual
{
    /// <summary>
    /// 主键
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 收获单Id
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 收货单子表ID
    /// </summary>
    public long SubId { get; set; }

    /// <summary>
    /// 物料id
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 仓库
    /// </summary>
    public long WareHouseId { get; set; }

    /// <summary>
    /// 物料条码
    /// </summary>
    public string Barcode { get; set; } = null!;

    /// <summary>
    /// 交货数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 交货箱数
    /// </summary>
    public decimal BoxsQuantity { get; set; }

    /// <summary>
    /// 到货数量
    /// </summary>
    public decimal ArrivalQuantity { get; set; }

    /// <summary>
    /// 到货箱数
    /// </summary>
    public decimal ArrivalBoxsQuantity { get; set; }

    /// <summary>
    /// 包装量
    /// </summary>
    public decimal MinPackage { get; set; }

    /// <summary>
    /// 条码层级
    /// </summary>
    public int Level { get; set; }

    /// <summary>
    /// 打印模板
    /// </summary>
    public string Template { get; set; } = null!;

    /// <summary>
    /// 状态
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

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 批次
    /// </summary>
    public string BatchNum { get; set; } = null!;

    public string CustomerCode { get; set; } = null!;
}
