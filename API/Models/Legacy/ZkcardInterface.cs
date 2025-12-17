using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ZkcardInterface
{
    public long HinterId { get; set; }

    public string IccardId { get; set; } = null!;

    public string Hname { get; set; } = null!;

    public string? Hno { get; set; }
}
