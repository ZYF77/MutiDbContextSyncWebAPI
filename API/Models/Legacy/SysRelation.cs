using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysRelation
{
    public long Id { get; set; }

    public string RelationKey { get; set; } = null!;

    public string Description { get; set; } = null!;

    public short Type { get; set; }

    public long FirstItemId { get; set; }

    public long SecondItemId { get; set; }

    public DateTime CreateTime { get; set; }

    public long CreateUserId { get; set; }

    public short Status { get; set; }

    public string AppName { get; set; } = null!;
}
