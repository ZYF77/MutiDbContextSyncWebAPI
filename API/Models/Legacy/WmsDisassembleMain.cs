using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsDisassembleMain
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    public string BillCode { get; set; } = null!;

    public long BillTypeId { get; set; }

    public DateTime BillDate { get; set; }

    public long MaterialId { get; set; }

    public decimal Quantity { get; set; }

    public long UnitId { get; set; }

    public long DeptId { get; set; }

    public DateTime PlanStartDate { get; set; }

    public DateTime PlanEndDate { get; set; }

    public long WorkCenterId { get; set; }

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

    public long WareHouseId { get; set; }
}
