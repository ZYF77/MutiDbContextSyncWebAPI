using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TechnologyRoutingInfoZz
{
    public long Id { get; set; }

    public long MaterialId { get; set; }

    public long ProcessFlowId { get; set; }

    public long ResourceId { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public DateTime ActiveDate { get; set; }

    public DateTime CloseDate { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
