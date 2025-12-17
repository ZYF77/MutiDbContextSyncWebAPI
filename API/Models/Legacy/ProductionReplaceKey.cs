using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionReplaceKey
{
    public long Id { get; set; }

    public string Hbarcode { get; set; } = null!;

    public long HresourceId { get; set; }

    public long HpositionId { get; set; }

    public string HkeyBefore { get; set; } = null!;

    public string HkeyAfter { get; set; } = null!;

    public string Hmaker { get; set; } = null!;

    public DateTime Hdate { get; set; }
}
