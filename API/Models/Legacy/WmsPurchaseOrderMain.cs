using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 采购订单主表
/// </summary>
public partial class WmsPurchaseOrderMain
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
    /// 单据类型
    /// </summary>
    public long BillTypeClassifyId { get; set; }

    /// <summary>
    /// 预计到货时间
    /// </summary>
    public DateOnly DeliveryDate { get; set; }

    /// <summary>
    /// 采购部门ID
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// 供应商ID
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 采购人ID
    /// </summary>
    public long EmployeeId { get; set; }

    /// <summary>
    /// ERPId
    /// </summary>
    public long Erpid { get; set; }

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
    /// 交货地点
    /// </summary>
    public long AddressId { get; set; }

    /// <summary>
    /// 本次到货时间
    /// </summary>
    public DateOnly ThisDeliveryDate { get; set; }

    public int SourceType { get; set; }

    public int SyncStatus { get; set; }

    public long ApprovalUserId { get; set; }

    public long? FlowTempId { get; set; }
}
