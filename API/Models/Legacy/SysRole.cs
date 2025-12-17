using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysRole
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public long CreateUserId { get; set; }

    public short Status { get; set; }

    public string AppName { get; set; } = null!;
}
