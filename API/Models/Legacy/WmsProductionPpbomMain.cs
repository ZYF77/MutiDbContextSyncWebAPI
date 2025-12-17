using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsProductionPpbomMain
{
    public long Id { get; set; }

    /// <summary>
    /// 单据编码
    /// </summary>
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
    /// 成品ID
    /// </summary>
    public long ProductionMaterialId { get; set; }

    /// <summary>
    /// ERPID
    /// </summary>
    public long Erpid { get; set; }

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
    /// 生产订单子表ID
    /// </summary>
    public long ProductionOrderSubId { get; set; }

    /// <summary>
    /// 生产订单子表ID
    /// </summary>
    public long ProductionOrderMainId { get; set; }

    public decimal OrderQuantity { get; set; }
}
