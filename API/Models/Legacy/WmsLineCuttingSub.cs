using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsLineCuttingSub
{
    public long Id { get; set; }

    public long MainId { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string BarCode { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 最小包装量
    /// </summary>
    public decimal MinPackage { get; set; }
}
