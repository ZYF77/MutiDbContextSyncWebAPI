using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsSaleTransferMain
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
    /// 出库仓库
    /// </summary>
    public long OutWareHouseId { get; set; }

    /// <summary>
    /// 入库仓库
    /// </summary>
    public long InWareHouseId { get; set; }

    /// <summary>
    /// 类型（0 一步法 1 两步法）
    /// </summary>
    public int Type { get; set; }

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
    /// 来源类型（0：后台，1：app）
    /// </summary>
    public int SourceType { get; set; }

    /// <summary>
    /// 部门
    /// </summary>
    public long DeptId { get; set; }

    public int SyncStatus { get; set; }

    public string SyncRemark { get; set; } = null!;

    public string SyncNo { get; set; } = null!;

    public long CustomerId { get; set; }
}
