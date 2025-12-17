using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicVProcessAction
{
    public long Id { get; set; }

    public long ProcessId { get; set; }

    public string ActionCode { get; set; } = null!;

    public string ActionName { get; set; } = null!;

    public short Status { get; set; }

    public string? ProcessCode { get; set; }

    public string? ProcessName { get; set; }

    public int Ordering { get; set; }

    public string? Actions { get; set; }
}
