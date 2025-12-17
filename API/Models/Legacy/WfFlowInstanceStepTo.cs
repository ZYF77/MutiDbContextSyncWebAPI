using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WfFlowInstanceStepTo
{
    public long Id { get; set; }

    public long FromId { get; set; }

    public long ToId { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public long? MainId { get; set; }

    public string? Condition { get; set; }
}
