using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WfFlowTemp
{
    public long Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int IsActive { get; set; }

    public string Version { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public string JsonData { get; set; } = null!;
}
