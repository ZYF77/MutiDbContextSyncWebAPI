using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsLineReturnSub
{
    public long Id { get; set; }

    public long MainId { get; set; }

    public long MaterialId { get; set; }

    public decimal Quantity { get; set; }

    public decimal ActualQuantity { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    /// <summary>
    /// 缸号
    /// </summary>
    public string LotNumber { get; set; } = null!;
}
