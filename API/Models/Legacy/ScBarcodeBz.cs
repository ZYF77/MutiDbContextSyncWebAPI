using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScBarcodeBz
{
    public int HinterId { get; set; }

    public long HitemId { get; set; }

    public string HbarcodeCp { get; set; } = null!;

    public string Hbarcode { get; set; } = null!;

    public int Hquantity { get; set; }

    public int Hminpackage { get; set; }

    public string? Hmaker { get; set; }

    public int? Hstatus { get; set; }

    public long? HresourceId { get; set; }

    public string HpackageKey { get; set; } = null!;

    public DateTime? Hdatetime { get; set; }
}
