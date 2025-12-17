using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicCuttingCurrency
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 工序ID
    /// </summary>
    public long ProcessId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    public int ProjectFlag { get; set; }

    public string Project { get; set; } = null!;

    public int Type { get; set; }

    public decimal MaxValue { get; set; }

    public decimal StdValue { get; set; }

    public decimal MinValue { get; set; }

    public decimal Value { get; set; }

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

    public int Result { get; set; }
}
