using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsRollMarkingInformation
{
    public int Id { get; set; }

    public string ProductionOrder { get; set; } = null!;

    public string Roll { get; set; } = null!;

    public decimal Position { get; set; }

    public decimal Interval { get; set; }
}
