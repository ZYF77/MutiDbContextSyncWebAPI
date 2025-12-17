using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsErpPurchaseMain
{
    public long Id { get; set; }

    /// <summary>
    /// 单据编号
    /// </summary>
    public string BillCode { get; set; } = null!;

    /// <summary>
    /// 单据类型
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 单据时间
    /// </summary>
    public DateOnly BillDate { get; set; }

    /// <summary>
    /// 部门
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// 供应商
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 人员
    /// </summary>
    public long EmployeeId { get; set; }

    /// <summary>
    /// erpid
    /// </summary>
    public long Erpid { get; set; }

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
    /// 修改人
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 修改时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    /// <summary>
    /// 入库仓库
    /// </summary>
    public long WareHouseId { get; set; }
}
