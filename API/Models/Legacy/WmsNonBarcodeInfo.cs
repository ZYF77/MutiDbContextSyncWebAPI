using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsNonBarcodeInfo
{
    public long Id { get; set; }

    public long MaterialId { get; set; }

    public decimal Quantity { get; set; }

    public string BatchNum { get; set; } = null!;

    public long WareHouseId { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    /// <summary>
    /// (0 原料 ，1成品)
    /// </summary>
    public int Type { get; set; }

    public string Stage { get; set; } = null!;
}
