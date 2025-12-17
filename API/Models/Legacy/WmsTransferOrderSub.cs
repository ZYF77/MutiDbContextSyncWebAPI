using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsTransferOrderSub
{
    public long Id { get; set; }

    public long MainId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 需求数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 实际数量
    /// </summary>
    public decimal ActualQuantity { get; set; }

    /// <summary>
    /// 实际箱数
    /// </summary>
    public decimal ActualBoxsQuantity { get; set; }

    /// <summary>
    /// 接收数量
    /// </summary>
    public decimal ReceivedQuantity { get; set; }

    /// <summary>
    /// 接收箱数
    /// </summary>
    public decimal ReceivedBoxsQuantity { get; set; }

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
    /// 源单类型
    /// </summary>
    public long SourceTypeId { get; set; }

    /// <summary>
    /// 源单主表ID
    /// </summary>
    public long SourceMainId { get; set; }

    /// <summary>
    /// 源单子表Id
    /// </summary>
    public long SourceSubId { get; set; }

    /// <summary>
    /// 替代料行
    /// </summary>
    public int Stituteline { get; set; }

    /// <summary>
    /// 缸号
    /// </summary>
    public string LotNumber { get; set; } = null!;

    /// <summary>
    /// 批次
    /// </summary>
    public string Batch { get; set; } = null!;

    /// <summary>
    /// 需求数量
    /// </summary>
    public decimal AllocatedQuantity { get; set; }
}
