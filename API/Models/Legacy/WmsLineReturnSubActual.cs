using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsLineReturnSubActual
{
    public long Id { get; set; }

    public long MainId { get; set; }

    public long SubId { get; set; }

    public long MaterialId { get; set; }

    public string BarCode { get; set; } = null!;

    public string Batch { get; set; } = null!;

    public decimal Quantity { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
