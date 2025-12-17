using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 销售发货/退货
/// </summary>
public partial class WmsSaleMain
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
    /// 客户ID
    /// </summary>
    public long Customerid { get; set; }

    /// <summary>
    /// 客户地址
    /// </summary>
    public string CustomerAddress { get; set; } = null!;

    /// <summary>
    /// 收货人
    /// </summary>
    public string Employee { get; set; } = null!;

    /// <summary>
    /// 收货人电话
    /// </summary>
    public string EmployeePhone { get; set; } = null!;

    public long BillTypeClassifyId { get; set; }

    public long WareHouseId { get; set; }

    public string AttachmentFile { get; set; } = null!;

    public int SyncStatus { get; set; }

    public int SourceType { get; set; }

    public string SyncRemark { get; set; } = null!;

    public string SyncNo { get; set; } = null!;

    /// <summary>
    /// 是否检验
    /// </summary>
    public long Inspect { get; set; }

    public long ApprovalUserId { get; set; }

    public long FlowTempId { get; set; }
}
