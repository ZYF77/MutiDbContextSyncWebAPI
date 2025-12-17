using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WfFlowInstanceHistory
{
    public long? Id { get; set; }

    public long? MainId { get; set; }

    public DateTime? CreateDate { get; set; }

    public long? CreateUserId { get; set; }

    public DateTime? LastUpdateDate { get; set; }

    public long? LastUpdateUserId { get; set; }

    public string? Description { get; set; }

    public int? Status { get; set; }

    public long? StepNumber { get; set; }
}
