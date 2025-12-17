using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 采购出/入库
/// </summary>
public partial class WmsPurchaseMain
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
    /// 部门Id
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 采购人Id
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
    /// 入库仓库ID
    /// </summary>
    public long WareHouseId { get; set; }

    /// <summary>
    /// 供应商地址ID
    /// </summary>
    public long SupplierAddressId { get; set; }

    /// <summary>
    /// 联系方式
    /// </summary>
    public string Contact { get; set; } = null!;

    /// <summary>
    /// 物流信息
    /// </summary>
    public string LogisticsInfo { get; set; } = null!;

    /// <summary>
    /// 退货原因
    /// </summary>
    public string Cause { get; set; } = null!;

    /// <summary>
    /// 拍照图片
    /// </summary>
    public string AttachmentFile { get; set; } = null!;

    public int SyncStatus { get; set; }

    public string SyncRemark { get; set; } = null!;

    public string SyncNo { get; set; } = null!;
}
