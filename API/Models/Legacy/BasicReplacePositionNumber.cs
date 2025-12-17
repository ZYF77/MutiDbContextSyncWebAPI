using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicReplacePositionNumber
{
    public long HinterId { get; set; }

    public string HreplaceFrontNumber { get; set; } = null!;

    public string HreplaceAfterNumber { get; set; } = null!;

    public long HpositionId { get; set; }

    public string? Hremark { get; set; }
}
