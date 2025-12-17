using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 交货计划表
/// </summary>
public partial class IqcInspection
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 送货单主表ID
    /// </summary>
    public long DeliverGoodsMainId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string BarCode { get; set; } = null!;

    /// <summary>
    /// 检验结果
    /// </summary>
    public string Result { get; set; } = null!;

    /// <summary>
    /// 单据状态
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
}
