using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicTestHistory
{
    public long Id { get; set; }

    public string BarCode { get; set; } = null!;

    public long MaterialId { get; set; }

    public long ResourceId { get; set; }

    public long PositionId { get; set; }

    public long BillId { get; set; }

    public decimal TestQty { get; set; }

    public DateTime Date { get; set; }

    public string Result { get; set; } = null!;

    public string ResultType { get; set; } = null!;

    public string Maker { get; set; } = null!;

    public string Makers { get; set; } = null!;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime StartDateTime { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime EndDateTime { get; set; }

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
}
