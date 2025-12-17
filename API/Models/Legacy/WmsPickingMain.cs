using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsPickingMain
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    public string BillCode { get; set; } = null!;

    public long BillTypeId { get; set; }

    public DateTime BillDate { get; set; }

    public long WareHouseId { get; set; }

    public long ProductionMainId { get; set; }

    public long DeptId { get; set; }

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

    public int Type { get; set; }

    public int SyncStatus { get; set; }

    public string SyncNo { get; set; } = null!;

    public string SyncRemark { get; set; } = null!;
}
