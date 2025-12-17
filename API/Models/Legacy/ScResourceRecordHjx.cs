using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScResourceRecordHjx
{
    public long HinterId { get; set; }

    public string HbarCode { get; set; } = null!;

    public DateTime HdateTime { get; set; }

    public string Hmaker { get; set; } = null!;

    public long HplanId { get; set; }

    public long HresourceId { get; set; }

    public long HitemId { get; set; }

    public string? HitemNumber { get; set; }

    public string? Hremark { get; set; }
}
