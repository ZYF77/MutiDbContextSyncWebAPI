using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class QcInspectionSheetMain
{
    public long Id { get; set; }

    /// <summary>
    /// 单据编码
    /// </summary>
    public string BillCode { get; set; } = null!;

    /// <summary>
    /// 单据类型
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 日清
    /// </summary>
    public DateTime BillDate { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 请检单ID
    /// </summary>
    public long InspectionId { get; set; }

    /// <summary>
    /// 单据数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 合格数量
    /// </summary>
    public decimal QualifiedQuantity { get; set; }

    /// <summary>
    /// 不合格数量
    /// </summary>
    public decimal UnqualifiedQuantity { get; set; }

    /// <summary>
    /// 让步放行数量
    /// </summary>
    public decimal ConcessionQuantity { get; set; }

    /// <summary>
    /// 检验员ID
    /// </summary>
    public long EmployeeId { get; set; }

    /// <summary>
    /// 检验结果
    /// </summary>
    public int Qcstatus { get; set; }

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
    /// 创建日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 最后更新人ID
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }
}
