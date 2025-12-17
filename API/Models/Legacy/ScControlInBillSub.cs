using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScControlInBillSub
{
    public long HinterId { get; set; }

    public long HsubId { get; set; }

    public long HitemId { get; set; }

    public string Hbarcode { get; set; } = null!;

    public decimal Hqty { get; set; }

    public decimal HctlQty { get; set; }

    public string? Hremark { get; set; }

    public string? Hrepair { get; set; }

    public long? HresourceId { get; set; }

    public long? HpositionId { get; set; }

    public long? HcontrolPositionId { get; set; }
}
