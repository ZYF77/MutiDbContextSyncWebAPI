using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 送货单
/// </summary>
public partial class EdiDeliverGoodsMain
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
    /// 阶段类型Id
    /// </summary>
    public long BillTypeClassifyId { get; set; }

    /// <summary>
    /// 供应商ID
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 订单需求时间
    /// </summary>
    public DateTime DemandDate { get; set; }

    /// <summary>
    /// 到货时间
    /// </summary>
    public DateTime ArrivalDate { get; set; }

    /// <summary>
    /// 地址ID
    /// </summary>
    public long AddressId { get; set; }

    /// <summary>
    /// 收货人ID
    /// </summary>
    public long EmployeeId { get; set; }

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

    public string AttachmentFile { get; set; } = null!;

    /// <summary>
    /// ERPid
    /// </summary>
    public long Erpid { get; set; }

    public long DeptId { get; set; }
}
