using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsManualMaterialReturnMain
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
    /// 供应商ID
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 出库仓库
    /// </summary>
    public long OutWareHouseId { get; set; }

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

    public string SyncNo { get; set; } = null!;

    public int SyncStatus { get; set; }

    public string SyncRemark { get; set; } = null!;

    public int Type { get; set; }
}
