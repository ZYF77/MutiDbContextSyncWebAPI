using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysDictionary
{
    public long Id { get; set; }

    public string Description { get; set; } = null!;

    public string KeyCode { get; set; } = null!;

    public string KeyName { get; set; } = null!;

    public string KeyValue { get; set; } = null!;

    public short Status { get; set; }

    public string Type { get; set; } = null!;

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
