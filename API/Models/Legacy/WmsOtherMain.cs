using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 结算表
/// </summary>
public partial class WmsOtherMain
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 单据编码
    /// </summary>
    public string BillCode { get; set; } = null!;

    /// <summary>
    /// 单据类型ID
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 单据日期
    /// </summary>
    public DateOnly BillDate { get; set; }

    /// <summary>
    /// 费用领用类型
    /// </summary>
    public int Tpye { get; set; }

    public long OutWareHouseId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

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

    /// <summary>
    /// 来源类型（0：后台，1：app）
    /// </summary>
    public int SourceType { get; set; }

    /// <summary>
    /// 领用部门ID
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// 生产订单ID
    /// </summary>
    public long ProductionMainid { get; set; }

    public int SyncStatus { get; set; }

    public string SyncRemark { get; set; } = null!;

    public string SyncNo { get; set; } = null!;
}
