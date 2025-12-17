using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VWmsSaleSubActual
{
    public long MaterialId { get; set; }

    public decimal? Quantity { get; set; }

    public long Subid { get; set; }

    public string? Stage { get; set; }
}
