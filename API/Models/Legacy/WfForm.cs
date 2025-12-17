using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WfForm
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime ExpireTime { get; set; }

    public string Description { get; set; } = null!;

    public short FormType { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateTime { get; set; }

    public short Status { get; set; }
}
