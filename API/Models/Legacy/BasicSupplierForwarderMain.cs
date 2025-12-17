using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicSupplierForwarderMain
{
    public long Id { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 供应商ID
    /// </summary>
    public long SupplierId { get; set; }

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
    /// 最后更新人
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    public long BillTypeId { get; set; }

    public string Remark { get; set; } = null!;
}
