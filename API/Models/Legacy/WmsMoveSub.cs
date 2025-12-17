using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 结算表
/// </summary>
public partial class WmsMoveSub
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
    /// 快递单号
    /// </summary>
    public string ExpressNumber { get; set; } = null!;

    /// <summary>
    /// 采购部门ID
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// 供应商ID
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 结算人ID
    /// </summary>
    public long EmployId { get; set; }

    /// <summary>
    /// 行号
    /// </summary>
    public int Line { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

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
}
