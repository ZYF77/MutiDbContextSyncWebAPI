using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 条码状态表
/// </summary>
public partial class WmsBarcodeQuan
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string BarCode { get; set; } = null!;

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 仓库ID
    /// </summary>
    public long WareHouseId { get; set; }

    /// <summary>
    /// 库位ID
    /// </summary>
    public long WareAreaId { get; set; }

    /// <summary>
    /// 机台ID
    /// </summary>
    public long ResourceId { get; set; }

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
    /// 最后修改人ID
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    /// <summary>
    /// 加急状态
    /// </summary>
    public int Qcstatus { get; set; }
}
