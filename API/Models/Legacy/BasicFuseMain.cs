using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicFuseMain
{
    public long Id { get; set; }

    public long BillTypeId { get; set; }

    public string BillCode { get; set; } = null!;

    public long PlanId { get; set; }

    public long PositionId { get; set; }

    public int TypeQc { get; set; }

    public long ResourceRecordId { get; set; }

    public string Maker { get; set; } = null!;

    public DateTime Date { get; set; }
}
