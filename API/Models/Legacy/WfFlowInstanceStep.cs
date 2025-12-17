using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WfFlowInstanceStep
{
    public long Id { get; set; }

    public long MainId { get; set; }

    public string Name { get; set; } = null!;

    public string StepType { get; set; } = null!;

    public string StepNumber { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string Position { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public string? FormField { get; set; }
}
