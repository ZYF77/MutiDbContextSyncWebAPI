using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsProductionPpbomSub
{
    public long Id { get; set; }

    /// <summary>
    /// 主表ID
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 行号
    /// </summary>
    public int Line { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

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
    /// 创建人ID
    /// </summary>
    public long CreateUserId { get; set; }

    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 最后更新人ID
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后更新日期
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    /// <summary>
    /// 实际用量
    /// </summary>
    public decimal PracticalQuantity { get; set; }

    public decimal StdQuantity { get; set; }

    public decimal LossRate { get; set; }

    /// <summary>
    /// 领料数量
    /// </summary>
    public decimal PickQuantity { get; set; }

    /// <summary>
    /// 退回数量
    /// </summary>
    public decimal ReturnQuantity { get; set; }

    /// <summary>
    /// 不良数量
    /// </summary>
    public decimal BadQuantity { get; set; }

    public int IsSubstitute { get; set; }

    public long Erpsubid { get; set; }

    /// <summary>
    /// 出库仓库
    /// </summary>
    public long OutWareHouseId { get; set; }

    /// <summary>
    /// 缸号
    /// </summary>
    public string LotNumber { get; set; } = null!;
}
