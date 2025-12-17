using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicShutdownreason
{
    public long Id { get; set; }

    public long AcquisitionId { get; set; }

    public int? Number1 { get; set; }

    public int Number { get; set; }

    public string Information { get; set; } = null!;

    public int Type { get; set; }
}
