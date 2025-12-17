using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicFuseSub
{
    public long Id { get; set; }

    public int MainId { get; set; }

    public long MaterialId { get; set; }

    public long PlanId { get; set; }

    public long PositionId { get; set; }

    public string Project { get; set; } = null!;

    public int Type { get; set; }

    public decimal MaxValue { get; set; }

    public decimal StdValue { get; set; }

    public decimal MinValue { get; set; }

    public string Value { get; set; } = null!;

    public bool Result { get; set; }

    public string TestValue { get; set; } = null!;
}
