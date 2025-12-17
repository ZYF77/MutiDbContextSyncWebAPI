using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsLineCutting
{
    public long Id { get; set; }

    public string BillCode { get; set; } = null!;

    /// <summary>
    /// 单据类型
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 单据日期
    /// </summary>
    public DateOnly BillDate { get; set; }

    /// <summary>
    /// 物料
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 批次
    /// </summary>
    public string BatchNum { get; set; } = null!;

    /// <summary>
    /// 领用套数
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string BarCode { get; set; } = null!;

    /// <summary>
    /// 仓库
    /// </summary>
    public long WareHouseId { get; set; }

    /// <summary>
    /// 领用类型
    /// </summary>
    public long ReasonId { get; set; }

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
    /// 创建日期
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
    /// 模板ID
    /// </summary>
    public long Template { get; set; }

    public string Stage { get; set; } = null!;
}
