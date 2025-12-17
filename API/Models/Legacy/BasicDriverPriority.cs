using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicDriverPriority
{
    public long Id { get; set; }

    public long Code { get; set; }

    public long Driver { get; set; }
}
