using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicNewEmployee
{
    public long Id { get; set; }

    public long PositionId { get; set; }

    public decimal Start { get; set; }

    public decimal End { get; set; }

    public decimal Coefficient { get; set; }
}
