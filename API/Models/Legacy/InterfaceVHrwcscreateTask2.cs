using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVHrwcscreateTask2
{
    public long Id { get; set; }

    public string TaskNo { get; set; } = null!;

    public string FromStn { get; set; } = null!;

    public string ToStn { get; set; } = null!;

    public int TaskType { get; set; }

    public int TaskPriority { get; set; }

    public string Wlcode { get; set; } = null!;

    public string Info1 { get; set; } = null!;

    public string Info2 { get; set; } = null!;
}
