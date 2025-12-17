using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 库位档案
/// </summary>
public partial class BasicWareArea
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 库位编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 库位名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 仓库ID
    /// </summary>
    public long WareHouseId { get; set; }

    /// <summary>
    /// 库位分类ID
    /// </summary>
    public long WareAreaTypeId { get; set; }

    /// <summary>
    /// 是否多物料入库(0否,1是)
    /// </summary>
    public int MixtureFlag { get; set; }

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
    /// 层
    /// </summary>
    public int Storey { get; set; }

    /// <summary>
    /// 位置
    /// </summary>
    public int Position { get; set; }

    /// <summary>
    /// 优先号
    /// </summary>
    public int Level { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 停用标记(0启用,1停用)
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
    /// 是否为待上架库位（0否 1是）
    /// </summary>
    public int GroundingFlag { get; set; }

    public long EquipmentId { get; set; }

    public long DoubleWareAreaId { get; set; }

    public int StackerNo { get; set; }
}
