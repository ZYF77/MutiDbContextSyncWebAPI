using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicProcessAction
{
    public long ProcessId { get; set; }

    public string ActionName { get; set; } = null!;

    public string ActionCode { get; set; } = null!;

    public short Status { get; set; }

    public int Number { get; set; }

    public long Id { get; set; }
}
