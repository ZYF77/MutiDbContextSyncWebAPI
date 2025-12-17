using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVWcseditPriority
{
    public long Id { get; set; }

    public long TaskId { get; set; }

    public int Priority { get; set; }
}
