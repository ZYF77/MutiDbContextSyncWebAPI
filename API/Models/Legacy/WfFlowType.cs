using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WfFlowType
{
    public long Id { get; set; }

    public string TypeName { get; set; } = null!;

    public string Description { get; set; } = null!;

    public short ShowColumn { get; set; }

    public short ShowTypeDefault { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateTime { get; set; }
}
